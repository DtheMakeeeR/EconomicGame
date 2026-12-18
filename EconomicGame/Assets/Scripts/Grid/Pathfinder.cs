using System.Collections.Generic;

namespace YavNav
{
    // One search at a time, reusing the queue for the entire encounter.
    public sealed class Pathfinder
    {
        readonly BattleGrid grid;
        readonly Queue<HexCell> frontier = new();
        readonly Dictionary<HexCell, HexCell> firstStep = new();

        public Pathfinder(BattleGrid grid) => this.grid = grid;

        // A null step on success means the starting cell is already in range.
        public bool TryFindStep(HexCell start, HexCell target, int range, out HexCell step)
        {
            step = null;
            if (grid.GetDistance(start, target) <= range) return true;

            frontier.Clear();
            firstStep.Clear();
            frontier.Enqueue(start);
            firstStep.Add(start, null);

            while (frontier.Count > 0)
            {
                var cell = frontier.Dequeue();
                var neighbors = grid.GetNeighbors(cell);
                for (int i = 0; i < neighbors.Count; i++)
                {
                    var next = neighbors[i];
                    if (!next.IsFree || firstStep.ContainsKey(next)) continue;
                    var first = cell == start ? next : firstStep[cell];
                    if (grid.GetDistance(next, target) <= range)
                    {
                        step = first;
                        return true;
                    }
                    firstStep.Add(next, first);
                    frontier.Enqueue(next);
                }
            }
            return false;
        }
    }
}
