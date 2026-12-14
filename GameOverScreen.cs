namespace NullDescent;

public enum GameOverAction
{
    NewRun,
    MainMenu,
    Exit
}

public static class GameOverScreen
{
    public static GameOverAction Show(Entity player, RunStats stats)
    {
        Console.CursorVisible = false;
        int selectedIndex = 0;
        int lastWidth = -1;
        int lastHeight = -1;

        string[] gameOverBanner =
        [
            " ██████╗  █████╗ ███╗   ███╗███████╗     ██████╗ ██╗   ██╗███████╗██████╗ ",
            "██╔════╝ ██╔══██╗████╗ ████║██╔════╝    ██╔═══██╗██║   ██║██╔════╝██╔══██╗",
            "██║  ███╗███████║██╔████╔██║█████╗      ██║   ██║██║   ██║█████╗  ██████╔╝",
            "██║   ██║██╔══██║██║╚██╔╝██║██╔══╝      ██║   ██║╚██╗ ██╔╝██╔══╝  ██╔══██╗",
            "╚██████╔╝██║  ██║██║ ╚═╝ ██║███████╗    ╚██████╔╝ ╚████╔╝ ███████╗██║  ██║",
            " ╚═════╝ ╚═╝  ╚═╝╚═╝     ╚═╝╚══════╝     ╚═════╝   ╚═══╝  ╚══════╝╚═╝  ╚═╝"
        ];

        while (true)
        {
            int winWidth = Math.Max(46, Console.WindowWidth);
            int winHeight = Math.Max(22, Console.WindowHeight);

            if (winWidth != lastWidth || winHeight != lastHeight)
            {
                TermColor.ClearScreen();
                lastWidth = winWidth;
                lastHeight = winHeight;
            }

            var rows = Loc.BuildGameOverRows(player, stats);
            string[] options =
            [
                Loc.GameOverOptionNewRun,
                Loc.GameOverOptionMainMenu,
                Loc.GameOverOptionQuit
            ];

            bool useWideBanner = winWidth >= gameOverBanner[0].Length + 4;
            int bannerHeight = useWideBanner ? gameOverBanner.Length : 3;

            int maxLabelLen = rows.Max(r => r.Label.Length);
            int maxValLen = rows.Max(r => r.Value.Length);
            int minNeededInner = maxLabelLen + maxValLen + 4;
            int tableInnerWidth = Math.Min(winWidth - 6, Math.Max(52, minNeededInner));
            int tableTotalWidth = tableInnerWidth + 4;

            string topBorder = $"┌{new string('─', tableInnerWidth + 2)}┐";
            string midBorder = $"├{new string('─', tableInnerWidth + 2)}┤";
            string botBorder = $"└{new string('─', tableInnerWidth + 2)}┘";

            int totalHeight = bannerHeight + 2 + (rows.Length + 4) + 1 + options.Length + 2;
            int y = Math.Max(1, (winHeight - totalHeight) / 2);

            // 1. ASCII-art banner
            if (useWideBanner)
            {
                TermColor.SetPair(TermColor.Red, TermColor.Black);
                for (int i = 0; i < gameOverBanner.Length; i++)
                {
                    WriteCentered(y++, gameOverBanner[i], winWidth);
                }
            }
            else
            {
                TermColor.SetPair(TermColor.DarkRed, TermColor.Black);
                WriteCentered(y++, "==========================================", winWidth);
                TermColor.SetPair(TermColor.Red, TermColor.Black);
                WriteCentered(y++, CenterText(Loc.GameOverTitle, 42), winWidth);
                TermColor.SetPair(TermColor.DarkRed, TermColor.Black);
                WriteCentered(y++, "==========================================", winWidth);
            }

            TermColor.SetPair(TermColor.Gray, TermColor.Black);
            WriteCentered(y++, Loc.GameOverSubtitle, winWidth);
            y++;

            // 2. Run summary table
            TermColor.SetPair(TermColor.DarkGray, TermColor.Black);
            WriteCentered(y++, topBorder, winWidth);

            string sectionTitle = $" {Loc.GameOverStatsHeader} ";
            string headerLine = $"│{CenterText(sectionTitle, tableInnerWidth + 2)}│";
            TermColor.SetPair(TermColor.Cyan, TermColor.Black);
            WriteCentered(y++, headerLine, winWidth);

            TermColor.SetPair(TermColor.DarkGray, TermColor.Black);
            WriteCentered(y++, midBorder, winWidth);

            int labelColWidth = Math.Min(maxLabelLen, Math.Max(14, tableInnerWidth / 2));
            int valueColWidth = Math.Max(8, tableInnerWidth - labelColWidth - 2);
            int tableLeftX = Math.Max(0, (winWidth - tableTotalWidth) / 2);

            foreach (var (label, value) in rows)
            {
                string lClip = label.Length > labelColWidth ? label[..(labelColWidth - 1)] + "…" : label;
                string vClip = value.Length > valueColWidth ? value[..(valueColWidth - 1)] + "…" : value;

                if (y >= 0 && y < Console.WindowHeight)
                {
                    Console.SetCursorPosition(0, y);
                    TermColor.SetPair(TermColor.DarkGray, TermColor.Black);
                    Console.Write(new string(' ', winWidth));
                    Console.SetCursorPosition(tableLeftX, y);

                    Console.Write("│ ");
                    TermColor.SetFg(TermColor.Gray);
                    Console.Write(lClip.PadRight(labelColWidth));
                    Console.Write("  ");
                    TermColor.SetFg(TermColor.White);
                    Console.Write(vClip.PadLeft(valueColWidth));
                    TermColor.SetFg(TermColor.DarkGray);
                    Console.Write(" │");
                }
                y++;
            }

            TermColor.SetPair(TermColor.DarkGray, TermColor.Black);
            WriteCentered(y++, botBorder, winWidth);
            y++;

            // 3. Menu options
            int menuBoxWidth = Math.Min(36, Math.Max(26, winWidth - 6));
            int menuLeftX = Math.Max(0, (winWidth - menuBoxWidth) / 2);

            for (int i = 0; i < options.Length; i++)
            {
                bool isSelected = i == selectedIndex;
                string text = isSelected ? $"> {options[i]} <" : options[i];
                string centered = CenterText(text, menuBoxWidth);

                if (y >= 0 && y < Console.WindowHeight)
                {
                    Console.SetCursorPosition(0, y);
                    TermColor.SetPair(TermColor.Gray, TermColor.Black);
                    Console.Write(new string(' ', winWidth));
                    Console.SetCursorPosition(menuLeftX, y);

                    if (isSelected)
                    {
                        TermColor.SetPair(i == 0 ? TermColor.White : TermColor.Black, i == 0 ? TermColor.Red : TermColor.White);
                    }
                    else
                    {
                        TermColor.SetPair(i == 2 ? TermColor.DarkGray : TermColor.Gray, TermColor.Black);
                    }

                    Console.Write(centered);
                    TermColor.SetPair(TermColor.Gray, TermColor.Black);
                }
                y++;
            }

            // 4. Footer
            y++;
            TermColor.SetPair(TermColor.DarkGray, TermColor.Black);
            WriteCentered(y, Loc.GameOverControlsHint, winWidth);
            TermColor.ResetAll();

            // 5. Input
            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.UpArrow || key == ConsoleKey.W)
            {
                selectedIndex = (selectedIndex - 1 + options.Length) % options.Length;
            }
            else if (key == ConsoleKey.DownArrow || key == ConsoleKey.S)
            {
                selectedIndex = (selectedIndex + 1) % options.Length;
            }
            else if (key == ConsoleKey.L)
            {
                Loc.Toggle();
            }
            else if (key == ConsoleKey.R)
            {
                TermColor.ClearScreen();
                return GameOverAction.NewRun;
            }
            else if (key == ConsoleKey.M)
            {
                TermColor.ClearScreen();
                return GameOverAction.MainMenu;
            }
            else if (key == ConsoleKey.Escape)
            {
                TermColor.ResetAll();
                Console.ResetColor();
                Console.Clear();
                return GameOverAction.Exit;
            }
            else if (key == ConsoleKey.Enter)
            {
                if (selectedIndex == 2)
                {
                    TermColor.ResetAll();
                    Console.ResetColor();
                    Console.Clear();
                    return GameOverAction.Exit;
                }

                TermColor.ClearScreen();
                return selectedIndex == 0 ? GameOverAction.NewRun : GameOverAction.MainMenu;
            }
        }
    }

    private static void WriteCentered(int y, string text, int windowWidth)
    {
        if (y < 0 || y >= Console.WindowHeight) return;
        string clipped = text.Length > windowWidth ? text[..windowWidth] : text;
        int leftX = Math.Max(0, (windowWidth - clipped.Length) / 2);

        Console.SetCursorPosition(0, y);
        Console.Write(new string(' ', windowWidth));
        Console.SetCursorPosition(leftX, y);
        Console.Write(clipped);
    }

    private static string CenterText(string text, int width)
    {
        if (text.Length >= width) return text[..width];
        int leftPad = (width - text.Length) / 2;
        return text.PadLeft(leftPad + text.Length).PadRight(width);
    }
}