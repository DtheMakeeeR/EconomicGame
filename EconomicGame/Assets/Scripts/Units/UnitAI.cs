namespace YavNav
{
    public sealed class UnitAI
    {
        readonly BattleGrid grid;
        readonly Pathfinder pathfinder;

        public UnitAI(BattleGrid grid)
        {
            this.grid = grid;
            pathfinder = new Pathfinder(grid);
        }

        public void PlanStep(BattleUnit unit, BattleUnit[] units)
        {
            if (unit.Movement.IsMoving) return;

            BattleUnit target = null;
            HexCell next = null;
            int closest = int.MaxValue;
            int range = unit.Stats.AttackRange;
            foreach (var enemy in units)
            {
                if (!enemy || !enemy.IsAlive || enemy.Team == unit.Team) continue;

                int distance = grid.GetDistance(unit.Cell, enemy.Cell);
                if (distance > closest || (distance == closest && target &&
                    enemy.Stats.CurrentHealth >= target.Stats.CurrentHealth)) continue;

                // Wait if the enemy has already committed to stepping into reach.
                HexCell step = null;
                var incoming = enemy.Movement.Destination;
                if ((!incoming || grid.GetDistance(unit.Cell, incoming) > range) &&
                    !pathfinder.TryFindStep(unit.Cell, enemy.Cell, range, out step)) continue;

                target = enemy;
                closest = distance;
                next = step;
            }

            unit.Target = target;
            if (!target) return;
            float dx = target.Cell.transform.position.x - unit.Cell.transform.position.x;
            if (dx != 0)
                unit.Visual.flipX = unit.Team == BattleTeam.Player ? dx < 0 : dx > 0;
            if (next) unit.Movement.BeginStep(next);
        }
    }
}
