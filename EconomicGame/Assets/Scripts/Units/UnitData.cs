using UnityEngine;

namespace YavNav
{
    [CreateAssetMenu(menuName = "YavNav/Unit", fileName = "NewUnit")]
    public sealed class UnitData : ScriptableObject
    {
        [SerializeField] string displayName;
        [SerializeField] Sprite sprite;
        [SerializeField] bool usesBow;
        [SerializeField, Min(.01f)] float visualScale = .55f;
        [SerializeField] Vector2 visualOffset = new Vector2(0, .3f);
        [SerializeField] UnitStats baseStats = new UnitStats();

        public string DisplayName => displayName;
        public Sprite Sprite => sprite;
        public bool UsesBow => usesBow;
        public float VisualScale => visualScale;
        public Vector2 VisualOffset => visualOffset;
        public UnitStats CreateStats() => baseStats.CreateForBattle();
    }
}
