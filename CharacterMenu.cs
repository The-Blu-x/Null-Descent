namespace NullDescent;

public static class CharacterMenu
{
    public static void Open(Entity player, GameRenderer renderer)
    {
        int menuX = renderer.RightPanelInnerX;
        int menuWidth = renderer.RightPanelInnerWidth;
        int startY = 10;
        int maxRows = Math.Max(13, (Console.WindowHeight - 1) - startY);
        int selectedIndex = 0;
        Console.CursorVisible = false;

        void ClearRightPanel()
        {
            TermColor.SetPair(TermColor.Gray, TermColor.Black);
            for (int y = startY; y < startY + maxRows; y++)
            {
                Console.SetCursorPosition(menuX, y);
                Console.Write(new string(' ', menuWidth));
            }
            TermColor.ResetAll();
        }

        while (true)
        {
            ClearRightPanel();
            var attr = player.Attributes;
            string[] statNames = Loc.StatNames;

            Console.SetCursorPosition(menuX, startY);
            TermColor.SetPair(TermColor.Cyan, TermColor.Black);
            int headerLeftW = Math.Max(20, menuWidth - 16);
            Console.Write(Loc.CharHeader(player.Level).PadRight(headerLeftW));
            TermColor.SetFg(player.UnspentStatPoints > 0 ? TermColor.Yellow : TermColor.DarkGray);
            Console.Write(Loc.CharUnspent(player.UnspentStatPoints).PadLeft(menuWidth - headerLeftW));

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
                Console.SetCursorPosition(menuX, startY + 2 + i);
                bool isSel = i == selectedIndex;

                if (isSel)
                {
                    TermColor.SetPair(TermColor.White, TermColor.DarkBlue);
                }
                else
                {
                    TermColor.SetPair(TermColor.Gray, TermColor.Black);
                }

                string preview = player.UnspentStatPoints > 0 ? $"{values[i],2} -> {values[i] + 1,2}" : $"{values[i],2}";
                string effect = Loc.StatEffect(i, player);
                string line = $" {statNames[i]}  {preview,-10} | {effect}";
                if (line.Length > menuWidth) line = line[..menuWidth];
                Console.Write(line.PadRight(menuWidth));
            }

            Console.SetCursorPosition(menuX, startY + 11);
            TermColor.SetPair(TermColor.DarkGray, TermColor.Black);
            string footer = Loc.CharFooter(player.CurrentXp, player.XpToNextLevel);
            if (footer.Length > menuWidth) footer = footer[..menuWidth];
            Console.Write(footer.PadRight(menuWidth));
            TermColor.ResetAll();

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