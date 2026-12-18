using UnityEngine;

namespace YavNav
{
    [RequireComponent(typeof(BattleUnit))]
    public sealed class UnitEffects : MonoBehaviour
    {
        [SerializeField] SpriteRenderer shadow;
        BattleUnit unit;
        Vector3 lungeDirection;
        double impactTime = double.NegativeInfinity;
        double flashTime = double.NegativeInfinity;
        double deathTime = double.PositiveInfinity;

        void Awake() => unit = GetComponent<BattleUnit>();

        internal void Lunge(AttackHit hit)
        {
            lungeDirection = (hit.Target.transform.position - transform.position).normalized;
            impactTime = hit.ImpactTime;
        }

        internal void Flash() => flashTime = Time.timeAsDouble;

        internal void FadeOut() => deathTime = Time.timeAsDouble;

        void LateUpdate()
        {
            double now = Time.timeAsDouble;
            float relative = (float)(now - impactTime);
            float reach = relative < 0
                ? Mathf.SmoothStep(0, 1, 1 + relative / AttackHit.TravelTime)
                : Mathf.SmoothStep(1, 0, relative / .16f);
            float flash = 1 - Mathf.Clamp01((float)(now - flashTime) / .16f);
            float fade = Mathf.Clamp01((float)(now - deathTime) / .42f);

            // The token stays in its cell. Only its illustrated child lunges.
            Vector3 offset = lungeDirection * (.46f * reach) + Vector3.down * (.18f * fade);
            unit.Visual.transform.localPosition = (Vector3)unit.Data.VisualOffset +
                transform.InverseTransformVector(offset);
            Color tint = Color.Lerp(Color.white, new Color(1f, .14f, .09f), flash);
            tint.a = 1 - fade;
            unit.Visual.color = tint;
            if (fade > 0) shadow.color = new Color(1, 1, 1, 1 - fade);
            if (fade >= 1) gameObject.SetActive(false);
        }
    }
}
