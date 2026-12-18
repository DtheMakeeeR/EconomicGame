using System.Collections.Generic;
using UnityEngine;

namespace YavNav
{
    [RequireComponent(typeof(BattleGrid))]
    public sealed class BattleManager : MonoBehaviour
    {
        [SerializeField] BattleDeployment deployment;
        [SerializeField] BattleOverlay overlay;
        [SerializeField] BattleResultsView resultsView;
#if UNITY_EDITOR
        [SerializeField] bool logAttacks = true;
#endif
        BattleUnit[] units;
        readonly Queue<AttackHit> pending = new();
        UnitAI ai;
        bool needsPlan = true;
        double startedAt = -1;
        double finishedAt = -1;
        int playerCount, enemyCount;
        const double ResultsDelay = .9;

        void Awake()
        {
            units = GetComponentsInChildren<BattleUnit>();
            ai = new UnitAI(GetComponent<BattleGrid>());
        }

        void Update()
        {
            if (!deployment.IsLocked || Time.deltaTime <= 0f) return;

            double now = Time.timeAsDouble;
            if (startedAt < 0)
            {
                startedAt = now;
                CountSurvivors(out playerCount, out enemyCount);
            }

            // Resolve all arrivals before reserving cells for the next steps.
            foreach (var unit in units)
                if (unit && unit.IsAlive && unit.Movement.Advance(Time.deltaTime))
                    needsPlan = true;

            ResolveImpacts(now);
            CountSurvivors(out int allies, out int enemies);
            if (allies == 0 || enemies == 0)
            {
                // An arrow already in flight can still turn a win into a draw.
                if (pending.Count > 0) return;
                if (finishedAt < 0) finishedAt = now;
                if (now - finishedAt < ResultsDelay) return;

                enabled = false;
                resultsView.Show(new BattleResult(playerCount, allies, enemyCount, enemies,
                    finishedAt - startedAt));
                return;
            }

            if (needsPlan)
            {
                needsPlan = false;
                foreach (var unit in units)
                    if (unit && unit.IsAlive)
                        ai.PlanStep(unit, units);
            }

            foreach (var unit in units)
            {
                if (!unit || !unit.IsAlive || !unit.Combat.TryAttack(now, out var hit)) continue;
                pending.Enqueue(hit);
                if (hit.IsRanged) overlay.LaunchArrow(hit);
                else unit.Effects.Lunge(hit);
            }
        }

        void CountSurvivors(out int allies, out int enemies)
        {
            allies = enemies = 0;
            foreach (var unit in units)
            {
                if (!unit || !unit.IsAlive) continue;
                if (unit.Team == BattleTeam.Player) allies++;
                else enemies++;
            }
        }

        void ResolveImpacts(double now)
        {
            if (pending.Count == 0 || pending.Peek().ImpactTime > now) return;
            // Equal travel times preserve launch order. Resolve the whole volley before deaths.
            while (pending.Count > 0 && pending.Peek().ImpactTime <= now)
            {
                var hit = pending.Dequeue();
                if (!hit.Target || !hit.Target.IsAlive) continue;
                if (!hit.IsRanged && (!hit.Attacker || !hit.Attacker.isActiveAndEnabled)) continue;
                hit.Target.Stats.TakeDamage(hit.Damage);
                hit.Target.Effects.Flash();
                overlay.ShowDamage(hit);
#if UNITY_EDITOR
                if (logAttacks)
                {
                    string kind = hit.Critical ? "Критический удар" : "Удар";
                    Debug.Log($"{kind} | {hit.Attacker.Data.DisplayName} → {hit.Target.Data.DisplayName} " +
                        $"−{hit.Damage:0.##} ОЗ. Осталось {hit.Target.Stats.CurrentHealth:0.##} ОЗ.", hit.Target);
                }
#endif
            }

            foreach (var unit in units)
            {
                if (!unit || !unit.isActiveAndEnabled || unit.Stats.CurrentHealth > 0) continue;
                unit.Die();
                needsPlan = true;
            }

            if (!needsPlan) return;
            foreach (var unit in units)
            {
                if (!unit || !unit.IsAlive || !unit.Target || unit.Target.IsAlive) continue;
                unit.Target = null;
            }
        }
    }
}
