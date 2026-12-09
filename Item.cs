namespace NullDescent;

public class Item(int id, string name, char symbol, int positionX, int positionY, bool equippable, string type)
{
    public int Id { get; set; } = id;
    public string Name { get; set; } = name;
    public char Symbol { get; set; } = symbol;
    public int PositionX { get; set; } = positionX;
    public int PositionY { get; set; } = positionY;
    public bool Equippable { get; set; } = equippable;
    public string Type { get; set; } = type;
    public string Description { get; set; } = string.Empty;
    public string Stats { get; set; } = string.Empty;

    public int DamageBonus => ParseStat("DMG");
    public int ArmorBonus => ParseStat("ARM");
    public int MagicResistBonus => ParseStat("MR");
    public int HealthBonus => ParseStat("HP");
    public int AgilityBonus => ParseStat("AGI");

    // Extracts numeric stat values from the Stats string (e.g., "ARM:25;MR:15")
    private int ParseStat(string key)
    {
        if (string.IsNullOrWhiteSpace(Stats)) return 0;
        foreach (var part in Stats.Split(';'))
        {
            var kv = part.Split(':');
            if (kv.Length == 2 && kv[0].Trim().Equals(key, StringComparison.OrdinalIgnoreCase) && int.TryParse(kv[1].Trim(), out int val))
                return val;
        }
        return 0;
    }
}