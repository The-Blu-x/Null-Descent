namespace NullDescent;

public static class CharacterMenu
{
    public static void Open(Entity player, int mapWidth)
    {
        int menuX = mapWidth + 3;
        int menuWidth = 66;
        int selectedIndex = 0;
        Console.CursorVisible = false;

        void ClearRightPanel()
        {
            Console.ResetColor();
            for (int y = 0; y < 25; y++)
            {
                Console.SetCursorPosition(menuX, y);
                Console.Write(new string(' ', menuWidth));
            }
        }

        while (true)
        {
            ClearRightPanel();
            var attr = player.Attributes;

            Console.SetCursorPosition(menuX, 0);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"CECHY POSTACI [LVL {player.Level}]".PadRight(36));
            Console.ForegroundColor = player.UnspentStatPoints > 0 ? ConsoleColor.Yellow : ConsoleColor.DarkGray;
            Console.Write($"PUNKTY DO ROZDANIA: {player.UnspentStatPoints}".PadRight(menuWidth - 36));

            (string Name, int Value, string Effect)[] rows =
            [
                ("Żywotność    (VIT)", attr.Vitality,     $"Max HP: {player.MaxHealth} (+4/pkt)"),
                ("Inteligencja (INT)", attr.Intelligence, $"FOV: +{attr.FovRadiusBonus} kratki"),
                ("Wytrzymałość (END)", attr.Endurance,    $"Pancerz: {player.TotalArmor}% (+1%/2pkt)"),
                ("Siła         (STR)", attr.Strength,     $"Atak Fiz.: {player.TotalAttackPower:F1} (+0.5/pkt)"),
                ("Zręczność    (DEX)", attr.Dexterity,    $"Zwinność: {player.TotalAgility} (Unik/CD)"),
                ("Magia        (MAG)", attr.Magic,        $"Atak Mag.: {player.TotalMagicPower:F1} (+1.0/pkt)"),
                ("Wiara        (FTH)", attr.Faith,        $"Odp. Mag.: {player.TotalMagicResist:F0}% | Lecz. x{attr.HealingMultiplier:F2}"),
                ("Szczęście    (LCK)", attr.Luck,         $"Krytyk (1k6): {player.TotalCritChance * 100:F0}%")
            ];

            for (int i = 0; i < rows.Length; i++)
            {
                Console.SetCursorPosition(menuX, i + 2);
                bool isSel = i == selectedIndex;

                if (isSel)
                {
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.ForegroundColor = ConsoleColor.Gray;
                }

                string preview = player.UnspentStatPoints > 0 ? $"{rows[i].Value,2} -> {rows[i].Value + 1,2}" : $"{rows[i].Value,2}";
                string line = $" {rows[i].Name}  {preview,-10} | {rows[i].Effect}";
                if (line.Length > menuWidth) line = line[..menuWidth];
                Console.Write(line.PadRight(menuWidth));
            }

            Console.ResetColor();
            Console.SetCursorPosition(menuX, 11);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"XP: {player.CurrentXp}/{player.XpToNextLevel} | [W/S] Wybierz | [ENTER] +1 pkt | [C/ESC] Wróć".PadRight(menuWidth));

            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.UpArrow || key == ConsoleKey.W)
            {
                selectedIndex = (selectedIndex - 1 + rows.Length) % rows.Length;
            }
            else if (key == ConsoleKey.DownArrow || key == ConsoleKey.S)
            {
                selectedIndex = (selectedIndex + 1) % rows.Length;
            }
            else if ((key == ConsoleKey.Enter || key == ConsoleKey.RightArrow || key == ConsoleKey.D) && player.UnspentStatPoints > 0)
            {
                player.UnspentStatPoints--;
                switch (selectedIndex)
                {
                    case 0:
                        attr.Vitality++;
                        player.CurrentHealth += 4;
                        break;
                    case 1: attr.Intelligence++; break;
                    case 2: attr.Endurance++; break;
                    case 3: attr.Strength++; break;
                    case 4: attr.Dexterity++; break;
                    case 5: attr.Magic++; break;
                    case 6: attr.Faith++; break;
                    case 7: attr.Luck++; break;
                }
            }
            else if (key == ConsoleKey.C || key == ConsoleKey.Escape)
            {
                ClearRightPanel();
                return;
            }
        }
    }
}