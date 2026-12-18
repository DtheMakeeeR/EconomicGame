using UnityEngine;

namespace YavNav
{
    public enum DeploymentSide { Player, Enemy }

    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class HexCell : MonoBehaviour
    {
        [SerializeField] HexCoordinates coordinates;
        [SerializeField] DeploymentSide side;

        public HexCoordinates Coordinates => coordinates;
        public DeploymentSide Side => side;
        public SpriteRenderer View { get; private set; }
        public BattleUnit Occupant { get; internal set; }
        public BattleUnit ReservedBy { get; private set; }
        public bool IsFree => !Occupant && !ReservedBy;

        internal bool TryReserve(BattleUnit unit)
        {
            if (!IsFree) return false;
            ReservedBy = unit;
            return true;
        }

        internal void ReleaseReservation(BattleUnit unit)
        {
            if (ReservedBy == unit) ReservedBy = null;
        }

        void Awake() => View = GetComponent<SpriteRenderer>();
    }
}
