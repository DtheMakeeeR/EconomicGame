using UnityEngine;

namespace YavNav
{
    public static class DamageCalculator
    {
        public static float Calculate(UnitStats attacker, UnitStats defender, bool critical)
        {
            float armor = attacker.DamageType == DamageType.Magical
                ? defender.MagicArmor : defender.PhysicalArmor;
            float damage = attacker.Damage * (critical ? attacker.CriticalMultiplier : 1f);
            return damage * 100f / (100f + Mathf.Max(0f, armor));
        }
    }
}
