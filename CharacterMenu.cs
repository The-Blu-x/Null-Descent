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
            string[] statNames = Loc.StatNames;

            Console.SetCursorPosition(menuX, 0);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(Loc.CharHeader(player.Level).PadRight(36));
            Console.ForegroundColor = player.UnspentStatPoints > 0 ? ConsoleColor.Yellow : ConsoleColor.DarkGray;
            Console.Write(Loc.CharUnspent(player.UnspentStatPoints).PadRight(menuWidth - 36));

            int[] values =
            [
                attr.Vitality,
                attr.Intelligence,
                attr.Endurance,
                attr.Strength,
                attr.Dexterity,
                attr.Magic,
                attr.Faith,
                attr.Luck
            ];

            for (int i = 0; i < statNames.Length; i++)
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

                string preview = player.UnspentStatPoints > 0 ? $"{values[i],2} -> {values[i] + 1,2}" : $"{values[i],2}";
                string effect = Loc.StatEffect(i, player);
                string line = $" {statNames[i]}  {preview,-10} | {effect}";
                if (line.Length > menuWidth) line = line[..menuWidth];
                Console.Write(line.PadRight(menuWidth));
            }

            Console.ResetColor();
            Console.SetCursorPosition(menuX, 11);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            string footer = Loc.CharFooter(player.CurrentXp, player.XpToNextLevel);
            if (footer.Length > menuWidth) footer = footer[..menuWidth];
            Console.Write(footer.PadRight(menuWidth));

            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.UpArrow || key == ConsoleKey.W)
            {
                selectedIndex = (selectedIndex - 1 + statNames.Length) % statNames.Length;
            }
            else if (key == ConsoleKey.DownArrow || key == ConsoleKey.S)
            {
                selectedIndex = (selectedIndex + 1) % statNames.Length;
            }
            else if (key == ConsoleKey.L)
            {
                Loc.Toggle();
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