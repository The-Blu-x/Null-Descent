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
                Console.Clear();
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
            
            // Dopasowanie szerokości tabeli do najdłuższej etykiety i wartości
            int maxLabelLen = rows.Max(r => r.Label.Length);
            int maxValLen = rows.Max(r => r.Value.Length);
            int minNeededInner = maxLabelLen + maxValLen + 4;
            int tableInnerWidth = Math.Min(winWidth - 6, Math.Max(52, minNeededInner));
            int tableTotalWidth = tableInnerWidth + 4; // "│ " + inner + " │"

            string topBorder = $"┌{new string('─', tableInnerWidth + 2)}┐";
            string midBorder = $"├{new string('─', tableInnerWidth + 2)}┤";
            string botBorder = $"└{new string('─', tableInnerWidth + 2)}┘";

            int totalHeight = bannerHeight + 2 + (rows.Length + 4) + 1 + options.Length + 2;
            int y = Math.Max(1, (winHeight - totalHeight) / 2);

            // 1. Duży baner ASCII-art jak w MainMenu
            Console.ForegroundColor = ConsoleColor.Red;
            if (useWideBanner)
            {
                for (int i = 0; i < gameOverBanner.Length; i++)
                {
                    WriteCentered(y++, gameOverBanner[i], winWidth);
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                WriteCentered(y++, "==========================================", winWidth);
                Console.ForegroundColor = ConsoleColor.Red;
                WriteCentered(y++, CenterText(Loc.GameOverTitle, 42), winWidth);
                Console.ForegroundColor = ConsoleColor.DarkRed;
                WriteCentered(y++, "==========================================", winWidth);
            }

            Console.ForegroundColor = ConsoleColor.Gray;
            WriteCentered(y++, Loc.GameOverSubtitle, winWidth);
            y++;

            // 2. Tabelka podsumowania runu (bez dublowania wartości)
            Console.ForegroundColor = ConsoleColor.DarkGray;
            WriteCentered(y++, topBorder, winWidth);

            string sectionTitle = $" {Loc.GameOverStatsHeader} ";
            string headerLine = $"│{CenterText(sectionTitle, tableInnerWidth + 2)}│";
            Console.ForegroundColor = ConsoleColor.Cyan;
            WriteCentered(y++, headerLine, winWidth);

            Console.ForegroundColor = ConsoleColor.DarkGray;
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
                    Console.Write(new string(' ', winWidth));
                    Console.SetCursorPosition(tableLeftX, y);

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write("│ ");

                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.Write(lClip.PadRight(labelColWidth));
                    Console.Write("  ");

                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(vClip.PadLeft(valueColWidth));

                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write(" │");
                }
                y++;
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            WriteCentered(y++, botBorder, winWidth);
            y++;

            // 3. Opcje menu (Nowy run / Menu główne / Wyjście)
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
                    Console.Write(new string(' ', winWidth));
                    Console.SetCursorPosition(menuLeftX, y);

                    if (isSelected)
                    {
                        Console.BackgroundColor = i == 0 ? ConsoleColor.Red : ConsoleColor.White;
                        Console.ForegroundColor = i == 0 ? ConsoleColor.White : ConsoleColor.Black;
                    }
                    else
                    {
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.ForegroundColor = i == 2 ? ConsoleColor.DarkGray : ConsoleColor.Gray;
                    }

                    Console.Write(centered);
                    Console.ResetColor();
                }
                y++;
            }

            // 4. Stopka sterowania
            y++;
            Console.ForegroundColor = ConsoleColor.DarkGray;
            WriteCentered(y, Loc.GameOverControlsHint, winWidth);
            Console.ResetColor();

            // 5. Obsługa klawiszy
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
                Console.Clear();
                return GameOverAction.NewRun;
            }
            else if (key == ConsoleKey.M)
            {
                Console.Clear();
                return GameOverAction.MainMenu;
            }
            else if (key == ConsoleKey.Escape)
            {
                Console.Clear();
                return GameOverAction.Exit;
            }
            else if (key == ConsoleKey.Enter)
            {
                Console.Clear();
                return selectedIndex switch
                {
                    0 => GameOverAction.NewRun,
                    1 => GameOverAction.MainMenu,
                    _ => GameOverAction.Exit
                };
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