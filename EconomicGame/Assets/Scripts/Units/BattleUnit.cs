using UnityEngine;

namespace YavNav
{
    public enum BattleTeam { Player, Enemy }

    [ExecuteAlways]
    public sealed class BattleUnit : MonoBehaviour
    {
        [SerializeField] UnitData data;
        [SerializeField] BattleTeam team;
        [SerializeField] SpriteRenderer visual;

        public UnitData Data => data;
        public BattleTeam Team => team;
        public UnitStats Stats { get; private set; }
        public SpriteRenderer Visual => visual;
        public HexCell Cell { get; private set; }
        public UnitMovement Movement { get; private set; }
        public UnitCombat Combat { get; private set; }
        public UnitEffects Effects { get; private set; }
        public bool IsAlive => isActiveAndEnabled && Stats != null && Stats.CurrentHealth > 0;
        public BattleUnit Target { get; internal set; }

        void OnEnable()
        {
            ApplyAppearance();
            if (!Application.IsPlaying(gameObject)) return;
            Stats ??= data.CreateStats();
            Movement ??= new UnitMovement(this);
            Combat ??= new UnitCombat(this);
            Effects = GetComponent<UnitEffects>();
            Cell = transform.parent ? transform.parent.GetComponent<HexCell>() : null;
            if (!Cell || !Cell.IsFree)
            {
                Debug.LogError($"Cannot place {name}: expected an empty hex.", this);
                enabled = false;
                return;
            }
            Cell.Occupant = this;
        }

        internal void Die()
        {
            // Free the cells immediately, even when the sprite is still fading mid-step.
            Vector3 position = transform.position;
            enabled = false;
            transform.position = position;
            Effects.FadeOut();
        }

        void OnDisable()
        {
            Movement?.Cancel();
            if (Cell && Cell.Occupant == this) Cell.Occupant = null;
            Cell = null;
            Target = null;
        }

#if UNITY_EDITOR
        // Refresh scene and prefab previews after changing the assigned asset in the Inspector.
        void Update()
        {
            if (!Application.IsPlaying(gameObject)) ApplyAppearance();
        }
#endif

        void ApplyAppearance()
        {
            if (!visual || !data) return;
            if (visual.sprite != data.Sprite) visual.sprite = data.Sprite;
            Vector3 scale = new Vector3(data.VisualScale, data.VisualScale, 1);
            if (visual.transform.localScale != scale) visual.transform.localScale = scale;
            if (visual.transform.localPosition != (Vector3)data.VisualOffset)
                visual.transform.localPosition = data.VisualOffset;
        }

        internal void Deploy(HexCell cell)
        {
            if (cell == Cell || cell.ReservedBy || Movement.IsMoving) return;
            var other = cell.Occupant;
            if (other && (other.Team != Team || other.Movement.IsMoving)) return;
            if (other) other.AttachTo(Cell);
            else Cell.Occupant = null;
            AttachTo(cell);
        }

        internal void CompleteStep(HexCell destination)
        {
            Cell.Occupant = null;
            destination.ReleaseReservation(this);
            AttachTo(destination);
        }

        void AttachTo(HexCell cell)
        {
            Cell = cell;
            cell.Occupant = this;
            transform.SetParent(cell.transform, false);
            transform.localPosition = Vector3.zero;
        }
    }
}
