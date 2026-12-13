using System.Globalization;

namespace NullDescent;

public static class DataLoader
{
    public static List<Entity> LoadEntityTemplates(string filePath)
    {
        var list = new List<Entity>();
        if (!File.Exists(filePath)) return list;

        string[] lines = File.ReadAllLines(filePath);
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            string[] p = lines[i].Split(',');
            if (p.Length >= 6)
            {
                double baseDmg = double.TryParse(p[5].Trim(), CultureInfo.InvariantCulture, out double dmg) ? dmg : 1.0;
                EntityBehavior behavior = p.Length >= 7 && Enum.TryParse(p[6].Trim(), true, out EntityBehavior b)
                    ? b
                    : EntityBehavior.Hostile;
                int baseArmor = p.Length >= 8 && int.TryParse(p[7].Trim(), out int arm) ? arm : 0;
                int baseAgility = p.Length >= 9 && int.TryParse(p[8].Trim(), out int agi) ? agi : 10;
                int level = p.Length >= 10 && int.TryParse(p[9].Trim(), out int lvl) ? lvl : 1;
                int tier = p.Length >= 11 && int.TryParse(p[10].Trim(), out int t) ? t : 1;
                long xp = p.Length >= 12 && long.TryParse(p[11].Trim(), out long xpVal) && xpVal > 0
                    ? xpVal
                    : Math.Max(15, level * 20L);
                int minFloor = p.Length >= 13 && int.TryParse(p[12].Trim(), out int minF) ? minF : 1;
                int maxFloor = p.Length >= 14 && int.TryParse(p[13].Trim(), out int maxF) ? maxF : 5;

                list.Add(new Entity(
                    int.Parse(p[0].Trim()),
                    p[1].Trim(),
                    p[2].Trim()[0],
                    int.Parse(p[3].Trim()),
                    int.Parse(p[4].Trim()),
                    baseDmg,
                    null,
                    0, 0,
                    false,
                    behavior,
                    true,
                    baseArmor,
                    0,
                    baseAgility,
                    level,
                    tier,
                    xp,
                    minFloor,
                    maxFloor));
            }
        }
        return list;
    }

    public static List<Item> LoadItemTemplates(string filePath)
    {
        var list = new List<Item>();
        if (!File.Exists(filePath)) return list;

        string[] lines = File.ReadAllLines(filePath);
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            string[] p = lines[i].Split(',');
            if (p.Length >= 5)
            {
                list.Add(new Item(int.Parse(p[0].Trim()), p[1].Trim(), p[2].Trim()[0], 0, 0, bool.Parse(p[3].Trim()), p[4].Trim())
                {
                    Description = p.Length >= 6 ? p[5].Trim() : string.Empty,
                    Stats = p.Length >= 7 ? p[6].Trim() : string.Empty
                });
            }
        }
        return list;
    }

    public static List<Tile> LoadTileTemplates(string filePath)
    {
        var list = new List<Tile>();
        if (!File.Exists(filePath)) return list;

        string[] lines = File.ReadAllLines(filePath);
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            string[] p = lines[i].Split(',');
            if (p.Length >= 6)
            {
                Enum.TryParse(p[2].Trim(), true, out ConsoleColor color);
                list.Add(new Tile(p[0].Trim(), p[1].Trim()[0], color, bool.Parse(p[3].Trim()), bool.Parse(p[4].Trim()), bool.Parse(p[5].Trim())));
            }
        }
        return list;
    }
}