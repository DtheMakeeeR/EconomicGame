using UnityEngine;

namespace YavNav
{
    public sealed class UnitMovement
    {
        readonly BattleUnit unit;
        float progress;

        public HexCell Destination { get; private set; }
        public bool IsMoving => Destination != null;

        internal UnitMovement(BattleUnit unit) => this.unit = unit;

        internal void BeginStep(HexCell next)
        {
            if (IsMoving || unit.Cell.Coordinates.DistanceTo(next.Coordinates) != 1) return;
            if (!next.TryReserve(unit)) return;
            Destination = next;
            progress = 0;
        }

        // The origin remains occupied until this step finishes.
        internal bool Advance(float seconds)
        {
            if (!IsMoving) return false;
            progress = Mathf.Min(1f, progress + seconds * unit.Stats.MoveSpeed);
            unit.transform.position = Vector3.Lerp(unit.Cell.transform.position,
                Destination.transform.position, progress);
            if (progress < 1f) return false;

            unit.CompleteStep(Destination);
            Destination = null;
            return true;
        }

        internal void Cancel()
        {
            if (!IsMoving) return;
            Destination.ReleaseReservation(unit);
            Destination = null;
            if (unit.Cell) unit.transform.localPosition = Vector3.zero;
        }
    }
}
