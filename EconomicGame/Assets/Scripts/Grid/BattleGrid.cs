using System.Collections.Generic;
using UnityEngine;

namespace YavNav
{
    public sealed class BattleGrid : MonoBehaviour
    {
        static readonly HexCoordinates[] Directions =
        {
            new HexCoordinates(1, 0), new HexCoordinates(0, 1),
            new HexCoordinates(-1, 1), new HexCoordinates(-1, 0),
            new HexCoordinates(0, -1), new HexCoordinates(1, -1)
        };

        [SerializeField, Min(.01f)] float radius = 1.11f;
        readonly Dictionary<HexCoordinates, HexCell> cells = new();
        readonly Dictionary<HexCell, List<HexCell>> neighbors = new();

        public IReadOnlyCollection<HexCell> Cells => cells.Values;

        void Awake()
        {
            foreach (var cell in GetComponentsInChildren<HexCell>())
                cells.Add(cell.Coordinates, cell);

            foreach (var cell in cells.Values)
            {
                var adjacent = new List<HexCell>(6);
                var origin = cell.Coordinates;
                foreach (var direction in Directions)
                {
                    var next = new HexCoordinates(origin.Q + direction.Q, origin.R + direction.R);
                    if (cells.TryGetValue(next, out var neighbor)) adjacent.Add(neighbor);
                }
                neighbors.Add(cell, adjacent);
            }
        }

        public HexCell GetCell(HexCoordinates coordinates) =>
            cells.TryGetValue(coordinates, out var cell) ? cell : null;

        public IReadOnlyList<HexCell> GetNeighbors(HexCell cell) => neighbors[cell];

        public int GetDistance(HexCell from, HexCell to) =>
            from.Coordinates.DistanceTo(to.Coordinates);

        public HexCell GetCellAtPosition(Vector3 position)
        {
            const float sin60 = .8660254f;
            float halfHeight = radius * sin60;
            foreach (var cell in cells.Values)
            {
                Vector3 delta = transform.InverseTransformVector(position - cell.transform.position);
                float y = Mathf.Abs(delta.y);
                if (y <= halfHeight && Mathf.Abs(delta.x) * sin60 + y * .5f <= halfHeight)
                    return cell;
            }
            return null;
        }
    }
}
