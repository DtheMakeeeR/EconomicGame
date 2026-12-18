using UnityEngine;

namespace YavNav
{
    public readonly struct AttackHit
    {
        public const float TravelTime = .2f;
        public readonly double ImpactTime;
        public readonly bool IsRanged;
        public readonly BattleUnit Attacker;
        public readonly BattleUnit Target;
        public readonly float Damage;
        public readonly bool Critical;

        internal AttackHit(BattleUnit attacker, BattleUnit target, bool critical, double now)
        {
            ImpactTime = now + TravelTime;
            IsRanged = attacker.Data.UsesBow;
            Attacker = attacker;
            Target = target;
            Critical = critical;
            Damage = DamageCalculator.Calculate(attacker.Stats, target.Stats, critical);
        }
    }

    public sealed class UnitCombat
    {
        readonly BattleUnit unit;
        double readyAt;

        internal UnitCombat(BattleUnit unit) => this.unit = unit;

        internal bool TryAttack(double now, out AttackHit hit)
        {
            hit = default;
            if (unit.Movement.IsMoving || now < readyAt) return false;

            var target = unit.Target;
            if (!target || !target.IsAlive || target.Team == unit.Team) return false;

            var stats = unit.Stats;
            if (stats.AttackSpeed <= 0 ||
                unit.Cell.Coordinates.DistanceTo(target.Cell.Coordinates) > stats.AttackRange)
                return false;

            bool critical = stats.CriticalChance >= 100f ||
                (stats.CriticalChance > 0f && Random.value * 100f < stats.CriticalChance);
            hit = new AttackHit(unit, target, critical, now);
            readyAt = now + 1.0 / stats.AttackSpeed;
            return true;
        }
    }
}
