using UnityEngine;

namespace YavNav
{
    public enum DamageType { Physical, Magical }

    [System.Serializable]
    public sealed class UnitStats
    {
        [Min(1)] public float MaxHealth = 100;
        [Min(0)] public float Damage = 10;
        public DamageType DamageType;
        [Min(0.01f), Tooltip("Атак в секунду")] public float AttackSpeed = 1;
        [Min(1), Tooltip("Дальность в клетках")] public int AttackRange = 1;
        [Min(0.01f), Tooltip("Клеток в секунду")] public float MoveSpeed = 2;
        [Range(0, 100), Tooltip("Шанс критического удара в процентах")] public float CriticalChance = 10;
        [Min(1)] public float CriticalMultiplier = 1.5f;
        [Min(0)] public float PhysicalArmor;
        [Min(0)] public float MagicArmor;

        public float CurrentHealth { get; private set; }

        internal void TakeDamage(float amount)
        {
            CurrentHealth = Mathf.Max(0f, CurrentHealth - Mathf.Max(0f, amount));
        }

        // All attributes are value types. Each fighter gets a separate mutable copy.
        internal UnitStats CreateForBattle()
        {
            var copy = (UnitStats)MemberwiseClone();
            copy.CurrentHealth = copy.MaxHealth;
            return copy;
        }
    }
}
