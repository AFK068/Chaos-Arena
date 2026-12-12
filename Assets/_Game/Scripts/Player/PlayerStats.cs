using ChaosArena.Shared;

public static class PlayerStats
{
    private static readonly ProgressRepository Progress = new(new PlayerPrefsProgressStorage());

    public static int BestFloor => Progress.BestFloor;
    public static int TotalRuns => Progress.TotalRuns;
    public static int TotalCoins => Progress.TotalCoins;
    public static int TotalKills => Progress.TotalKills;

    public static void RecordRun(RunStats run)
    {
        if (run == null) throw new System.ArgumentNullException(nameof(run));
        Progress.RecordRun(run.Floor, run.Coins, run.Kills);
    }

    public static void Reset()
    {
        Progress.Reset();
    }
}
