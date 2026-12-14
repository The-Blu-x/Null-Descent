namespace NullDescent;

public sealed class RunStats
{
    public int Kills { get; set; }
    public long TotalXpEarned { get; set; }
    public int DamageDealt { get; set; }
    public int DamageTaken { get; set; }
    public int HitsLanded { get; set; }
    public int CritsLanded { get; set; }
    public int DodgesPerformed { get; set; }
    public int HealingDone { get; set; }
    public double ElapsedSeconds { get; set; }
    public int ReachedLevel { get; set; } = 1;
    public string? LastKillerName { get; set; }
    public int? LastKillerLevel { get; set; }

    public void Reset()
    {
        Kills = 0;
        TotalXpEarned = 0;
        DamageDealt = 0;
        DamageTaken = 0;
        HitsLanded = 0;
        CritsLanded = 0;
        DodgesPerformed = 0;
        HealingDone = 0;
        ElapsedSeconds = 0.0;
        ReachedLevel = 1;
        LastKillerName = null;
        LastKillerLevel = null;
    }
}