namespace NullDescent;

public enum MainMenuAction
{
    NewGame,
    Exit
}

public static class MainMenu
{
    public static MainMenuAction Show()
    {
        Console.CursorVisible = false;
        int selectedIndex = 0;
        string statusMessage = string.Empty;

        int lastWidth = -1;
        int lastHeight = -1;

        string[] titleBanner =
        [
            "███╗   ██╗██╗   ██╗██╗     ██╗         ██████╗ ███████╗███████╗ ██████╗███████╗███╗   ██╗████████╗",
            "████╗  ██║██║   ██║██║     ██║         ██╔══██╗██╔════╝██╔════╝██╔════╝██╔════╝████╗  ██║╚══██╔══╝",
            "██╔██╗ ██║██║   ██║██║     ██║         ██║  ██║█████╗  ███████╗██║     █████╗  ██╔██╗ ██║   ██║   ",
            "██║╚██╗██║██║   ██║██║     ██║         ██║  ██║██╔══╝  ╚════██║██║     ██╔══╝  ██║╚██╗██║   ██║   ",
            "██║ ╚████║╚██████╔╝███████╗███████╗    ██████╔╝███████╗███████║╚██████╗███████╗██║ ╚████║   ██║   ",
            "╚═╝  ╚═══╝ ╚═════╝ ╚══════╝╚══════╝    ╚═════╝ ╚══════╝╚══════╝ ╚═════╝╚══════╝╚═╝  ╚═══╝   ╚═╝   "
        ];

        while (true)
        {
            int winWidth = Math.Max(40, Console.WindowWidth);
            int winHeight = Math.Max(18, Console.WindowHeight);

            if (winWidth != lastWidth || winHeight != lastHeight)
            {
                Console.Clear();
                lastWidth = winWidth;
                lastHeight = winHeight;
            }

            string[] options =
            [
                Loc.MenuNewGame,
                Loc.MenuContinue,
                Loc.MenuLanguage,
                Loc.MenuExit
            ];

            bool useWideBanner = winWidth >= titleBanner[0].Length + 4;
            int bannerHeight = useWideBanner ? titleBanner.Length : 3;
            int totalContentHeight = bannerHeight + 2 + options.Length + 4;
            int startY = Math.Max(1, (winHeight - totalContentHeight) / 2);

            // 1. Render centered title banner
            Console.ForegroundColor = ConsoleColor.Cyan;
            if (useWideBanner)
            {
                for (int i = 0; i < titleBanner.Length; i++)
                {
                    WriteCentered(startY + i, titleBanner[i], winWidth);
                }
            }
            else
            {
                WriteCentered(startY, "==========================================", winWidth);
                WriteCentered(startY + 1, "               NULL DESCENT               ", winWidth);
                WriteCentered(startY + 2, "==========================================", winWidth);
            }

            // Subtitle
            Console.ForegroundColor = ConsoleColor.DarkGray;
            WriteCentered(startY + bannerHeight, Loc.MenuSubtitle, winWidth);

            // 2. Render centered menu options
            int menuStartY = startY + bannerHeight + 2;
            int boxWidth = 36;

            for (int i = 0; i < options.Length; i++)
            {
                int rowY = menuStartY + i;
                bool isSelected = i == selectedIndex;
                bool isPlaceholder = i == 1; // Continue option placeholder

                string label = isSelected ? $"> {options[i]} <" : options[i];
                string padded = CenterText(label, boxWidth);
                int leftX = Math.Max(0, (winWidth - boxWidth) / 2);

                Console.SetCursorPosition(leftX, rowY);

                if (isSelected)
                {
                    Console.BackgroundColor = isPlaceholder ? ConsoleColor.DarkGray : ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                else
                {
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.ForegroundColor = isPlaceholder ? ConsoleColor.DarkGray : ConsoleColor.Gray;
                }

                Console.Write(padded);
                Console.ResetColor();
            }

            // 3. Status message (e.g., when selecting Continue placeholder)
            int statusY = menuStartY + options.Length + 1;
            Console.ForegroundColor = ConsoleColor.Yellow;
            WriteCentered(statusY, statusMessage, winWidth);

            // 4. Controls hint footer
            Console.ForegroundColor = ConsoleColor.DarkGray;
            WriteCentered(statusY + 2, Loc.MenuControlsHint, winWidth);
            Console.ResetColor();

            // 5. Handle input
            var key = Console.ReadKey(true).Key;
            statusMessage = string.Empty;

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
            else if (selectedIndex == 2 && (key == ConsoleKey.LeftArrow || key == ConsoleKey.RightArrow || key == ConsoleKey.A || key == ConsoleKey.D))
            {
                Loc.Toggle();
            }
            else if (key == ConsoleKey.Enter)
            {
                switch (selectedIndex)
                {
                    case 0: // New Game
                        Console.Clear();
                        return MainMenuAction.NewGame;

                    case 1: // Continue (placeholder)
                        statusMessage = Loc.MenuContinueUnavailable;
                        break;

                    case 2: // Language switch
                        Loc.Toggle();
                        break;

                    case 3: // Exit
                        Console.Clear();
                        return MainMenuAction.Exit;
                }
            }
            else if (key == ConsoleKey.Escape)
            {
                Console.Clear();
                return MainMenuAction.Exit;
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