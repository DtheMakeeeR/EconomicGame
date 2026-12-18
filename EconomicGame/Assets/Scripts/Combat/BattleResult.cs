namespace YavNav
{
    public enum BattleOutcome { Victory, Defeat, Draw }

    public readonly struct BattleResult
    {
        public readonly BattleOutcome Outcome;
        public readonly int PlayerCount;
        public readonly int Survivors;
        public readonly int EnemyCount;
        public readonly int Defeated;
        public readonly double Duration;

        public BattleResult(int playerCount, int survivors, int enemyCount, int enemiesLeft, double duration)
        {
            PlayerCount = playerCount;
            Survivors = survivors;
            EnemyCount = enemyCount;
            Defeated = enemyCount - enemiesLeft;
            Duration = duration;
            Outcome = survivors > 0 ? BattleOutcome.Victory :
                enemiesLeft > 0 ? BattleOutcome.Defeat : BattleOutcome.Draw;
        }
    }
}
