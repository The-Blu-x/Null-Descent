namespace NullDescent;

public static class DebugMenu
{
    public static void Open(
        Map gameMap,
        Entity player,
        char facing,
        int mapWidth,
        GameRenderer renderer,
        List<Entity> entityTemplates,
        List<Item> itemTemplates,
        List<Tile> tileTemplates,
        HashSet<(int X, int Y)> visibleTiles,
        bool showFov,
        Random rnd)
    {
        int menuX = renderer.RightPanelInnerX;
        int menuWidth = renderer.RightPanelInnerWidth;
        int startY = 10;
        int maxRows = Math.Max(10, (Console.WindowHeight - 1) - startY);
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

        int RunMenu(string title, string[] options)
        {
            int selectedIndex = 0;
            while (true)
            {
                ClearRightPanel();
                Console.SetCursorPosition(menuX, startY);
                TermColor.SetPair(TermColor.Cyan, TermColor.Black);
                string header = $"{title} [PAUSED]";
                if (header.Length > menuWidth) header = header[..menuWidth];
                Console.Write(header.PadRight(menuWidth));

                int visibleCount = Math.Min(options.Length, maxRows - 2);
                int scrollOffset = selectedIndex >= visibleCount ? selectedIndex - visibleCount + 1 : 0;

                for (int i = 0; i < visibleCount; i++)
                {
                    int optIdx = i + scrollOffset;
                    Console.SetCursorPosition(menuX, startY + 2 + i);
                    if (optIdx == selectedIndex)
                    {
                        TermColor.SetPair(TermColor.Black, TermColor.White);
                    }
                    else
                    {
                        TermColor.SetPair(TermColor.Gray, TermColor.Black);
                    }

                    string text = options[optIdx];
                    if (text.Length > menuWidth) text = text[..menuWidth];
                    Console.Write(text.PadRight(menuWidth));
                }
                TermColor.ResetAll();

                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.UpArrow || key == ConsoleKey.W)
                {
                    selectedIndex = (selectedIndex - 1 + options.Length) % options.Length;
                }
                else if (key == ConsoleKey.DownArrow || key == ConsoleKey.S)
                {
                    selectedIndex = (selectedIndex + 1) % options.Length;
                }
                else if (key == ConsoleKey.Enter)
                {
                    ClearRightPanel();
                    return selectedIndex;
                }
                else if (key == ConsoleKey.Escape)
                {
                    ClearRightPanel();
                    return -1;
                }
            }
        }

        int PromptNumber(string title, int defaultValue)
        {
            ClearRightPanel();
            Console.SetCursorPosition(menuX, startY);
            TermColor.SetPair(TermColor.Cyan, TermColor.Black);
            Console.Write(title.PadRight(menuWidth));

            Console.SetCursorPosition(menuX, startY + 2);
            TermColor.SetFg(TermColor.Gray);
            string promptHint = $"Count (Enter={defaultValue}, ESC=cancel):";
            if (promptHint.Length > menuWidth) promptHint = promptHint[..menuWidth];
            Console.Write(promptHint.PadRight(menuWidth));

            Console.SetCursorPosition(menuX, startY + 4);
            TermColor.SetFg(TermColor.White);
            Console.Write("> ");

            string input = "";
            Console.CursorVisible = true;

            while (true)
            {
                var keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.Escape)
                {
                    Console.CursorVisible = false;
                    TermColor.ResetAll();
                    ClearRightPanel();
                    return -1;
                }
                else if (keyInfo.Key == ConsoleKey.Enter)
                {
                    Console.CursorVisible = false;
                    TermColor.ResetAll();
                    ClearRightPanel();
                    if (string.IsNullOrWhiteSpace(input)) return defaultValue;
                    return int.TryParse(input, out int val) && val > 0 ? val : defaultValue;
                }
                else if (keyInfo.Key == ConsoleKey.Backspace && input.Length > 0)
                {
                    input = input[..^1];
                    Console.SetCursorPosition(menuX + 2, startY + 4);
                    TermColor.SetPair(TermColor.White, TermColor.Black);
                    Console.Write(input + " ");
                    Console.SetCursorPosition(menuX + 2 + input.Length, startY + 4);
                }
                else if (char.IsDigit(keyInfo.KeyChar) && input.Length < 9)
                {
                    input += keyInfo.KeyChar;
                    Console.SetCursorPosition(menuX + 2, startY + 4);
                    TermColor.SetPair(TermColor.White, TermColor.Black);
                    Console.Write(input);
                }
            }
        }

        bool RunTargeting(out int targetX, out int targetY)
        {
            int cursorX = player.PositionX;
            int cursorY = player.PositionY;

            ClearRightPanel();
            Console.SetCursorPosition(menuX, startY);
            TermColor.SetPair(TermColor.Yellow, TermColor.Black);
            Console.Write("TARGETING MODE".PadRight(menuWidth));
            Console.SetCursorPosition(menuX, startY + 2);
            TermColor.SetFg(TermColor.White);
            Console.Write("Use Arrows/WASD to move cursor.".PadRight(menuWidth));
            Console.SetCursorPosition(menuX, startY + 3);
            Console.Write("Press ENTER to place.".PadRight(menuWidth));
            Console.SetCursorPosition(menuX, startY + 4);
            Console.Write("Press ESC to cancel.".PadRight(menuWidth));
            TermColor.ResetAll();

            while (true)
            {
                renderer.InvalidateBuffer();
                renderer.RenderMapBuffered(gameMap, player, facing, visibleTiles, showFov);

                if (renderer.TryMapToScreen(player, cursorX, cursorY, out int screenX, out int screenY))
                {
                    Console.SetCursorPosition(screenX, screenY);
                    TermColor.SetPair(TermColor.Black, TermColor.White);
                    Console.Write('X');
                    TermColor.ResetAll();
                }

                var key = Console.ReadKey(true).Key;
                int nextX = cursorX;
                int nextY = cursorY;

                if (key == ConsoleKey.UpArrow || key == ConsoleKey.W) nextY--;
                else if (key == ConsoleKey.DownArrow || key == ConsoleKey.S) nextY++;
                else if (key == ConsoleKey.LeftArrow || key == ConsoleKey.A) nextX--;
                else if (key == ConsoleKey.RightArrow || key == ConsoleKey.D) nextX++;
                else if (key == ConsoleKey.Enter)
                {
                    targetX = cursorX;
                    targetY = cursorY;
                    ClearRightPanel();
                    return true;
                }
                else if (key == ConsoleKey.Escape)
                {
                    targetX = -1;
                    targetY = -1;
                    ClearRightPanel();
                    return false;
                }

                if (WorldActions.IsWithinBounds(gameMap, nextX, nextY))
                {
                    cursorX = nextX;
                    cursorY = nextY;
                }
            }
        }

        string[] mainOptions = ["Place Entity", "Place Item", "Place Tile", "Delete Object", "View Report", "Simulate Combat", "Cancel"];
        int mainChoice = RunMenu("DEBUG MENU", mainOptions);

        if (mainChoice == 0)
        {
            if (entityTemplates.Count == 0) return;
            string[] opts = new string[entityTemplates.Count];
            for (int i = 0; i < entityTemplates.Count; i++)
            {
                var t = entityTemplates[i];
                opts[i] = $"[Lv.{t.Level} {t.TierLabel}] {t.DisplayName} ({t.Symbol})";
            }

            int selected = RunMenu("SELECT ENTITY", opts);
            if (selected != -1 && RunTargeting(out int tx, out int ty))
            {
                if (gameMap.CanPlaceEntity(tx, ty) && !(tx == player.PositionX && ty == player.PositionY))
                {
                    var t = entityTemplates[selected];
                    gameMap.PlaceEntity(
                        new Entity(t.Id, t.Name, t.Symbol, t.DefaultHealth, t.CurrentHealth, t.BaseDMG, null, tx, ty, t.IsWalkable, t.Behavior, t.CanMove, t.BaseArmor, t.BaseMagicResist, t.BaseAgility, t.Level, t.ChallengeTier, t.XpReward, t.MinFloor, t.MaxFloor, t.NameEn),
                        tx,
                        ty);
                }
            }
        }
        else if (mainChoice == 1)
        {
            if (itemTemplates.Count == 0) return;
            string[] opts = new string[itemTemplates.Count];
            for (int i = 0; i < itemTemplates.Count; i++) opts[i] = $"{itemTemplates[i].Name} ({itemTemplates[i].Symbol})";

            int selected = RunMenu("SELECT ITEM", opts);
            if (selected != -1 && RunTargeting(out int tx, out int ty))
            {
                if (gameMap.CanPlaceItem(tx, ty))
                {
                    var t = itemTemplates[selected];
                    gameMap.PlaceItem(new Item(t.Id, t.Name, t.Symbol, tx, ty, t.Equippable, t.Type) { Description = t.Description, Stats = t.Stats }, tx, ty);
                }
            }
        }
        else if (mainChoice == 2)
        {
            if (tileTemplates.Count == 0) return;
            string[] opts = new string[tileTemplates.Count];
            for (int i = 0; i < tileTemplates.Count; i++) opts[i] = $"{tileTemplates[i].Name} ({tileTemplates[i].Symbol})";

            int selected = RunMenu("SELECT TILE", opts);
            if (selected != -1 && RunTargeting(out int tx, out int ty))
            {
                var t = tileTemplates[selected];
                if (t.IsWalkable || (!(tx == player.PositionX && ty == player.PositionY) && gameMap.GetEntityAt(tx, ty) == null))
                {
                    gameMap.SetTile(tx, ty, new Tile(t.Name, t.Symbol, t.Color, t.IsOcupied, t.IsWalkable, t.Interactable, t.BlocksVision));
                }
            }
        }
        else if (mainChoice == 3)
        {
            if (RunTargeting(out int tx, out int ty))
            {
                var entityToDelete = gameMap.GetEntityAt(tx, ty);
                var itemToDelete = gameMap.GetItemAt(tx, ty);
                var currentTile = gameMap.GetTile(tx, ty);

                if (entityToDelete != null) gameMap.RemoveEntity(entityToDelete);
                else if (itemToDelete != null) gameMap.RemoveItem(itemToDelete);
                else if (currentTile.Name != "Floor")
                    gameMap.SetTile(tx, ty, new Tile("Floor", '.', ConsoleColor.DarkGray, false, true, false));
            }
        }
        else if (mainChoice == 4)
        {
            TermColor.ClearScreen();
            TermColor.SetPair(TermColor.Gray, TermColor.Black);
            Console.WriteLine(gameMap.GenerateReport());
            TermColor.SetFg(TermColor.DarkGray);
            Console.WriteLine("\nPress any key to return...");
            TermColor.ResetAll();
            Console.ReadKey(true);
            renderer.InvalidateBuffer();
        }
        else if (mainChoice == 5)
        {
            var fighters = new List<Entity> { player };
            fighters.AddRange(entityTemplates);
            fighters.Add(new Entity(901, "Test: Zwinny Goblin", 'g', 18, 18, 3, null, baseArmor: 5, baseAgility: 16, level: 2, challengeTier: 2, xpReward: 35));
            fighters.Add(new Entity(902, "Test: Powolny Ork", 'O', 35, 35, 6, null, baseArmor: 15, baseAgility: 2, level: 3, challengeTier: 3, xpReward: 80));
            fighters.Add(new Entity(903, "Test: Runiczny Rycerz", 'K', 40, 40, 6, null, baseArmor: 45, baseMagicResist: 15, baseAgility: 7, level: 5, challengeTier: 4, xpReward: 180));

            string[] simModes =
            [
                "1. Unit mechanics showcase (HP/Heal/Attack)",
                "2. Single duel report (turn by turn)",
                "3. Batch battle simulation (custom count)"
            ];
            int mode = RunMenu("COMBAT TESTER", simModes);

            if (mode == 0)
            {
                TermColor.ClearScreen();
                TermColor.SetPair(TermColor.Gray, TermColor.Black);
                Console.WriteLine(CombatTester.RunUnitShowcase(rnd));
                TermColor.SetFg(TermColor.DarkGray);
                Console.WriteLine("Press any key to return...");
                TermColor.ResetAll();
                Console.ReadKey(true);
                renderer.InvalidateBuffer();
            }
            else if (mode == 1 || mode == 2)
            {
                string[] fighterOpts = fighters
                    .Select(f => $"[{f.TierLabel} | Lv.{f.Level}] {f.DisplayName} (HP:{f.MaxHealth} ATK:{f.TotalAttackPower:F1} ARM:{f.TotalArmor}% AGI:{f.TotalAgility})")
                    .ToArray();

                int idxA = RunMenu("SELECT FIGHTER 1", fighterOpts);
                if (idxA != -1)
                {
                    int idxB = RunMenu("SELECT FIGHTER 2", fighterOpts);
                    if (idxB != -1)
                    {
                        int iterations = 1;
                        if (mode == 2)
                        {
                            iterations = PromptNumber("NUMBER OF BATTLES", 10000);
                            if (iterations == -1) return;
                        }

                        TermColor.ClearScreen();
                        TermColor.SetPair(TermColor.Gray, TermColor.Black);
                        string report = mode == 1
                            ? CombatTester.SimulateSingleDuelReport(fighters[idxA], fighters[idxB], rnd)
                            : CombatTester.SimulateBatchBattles(fighters[idxA], fighters[idxB], iterations, rnd);

                        Console.WriteLine(report);
                        TermColor.SetFg(TermColor.DarkGray);
                        Console.WriteLine("\nPress any key to return...");
                        TermColor.ResetAll();
                        Console.ReadKey(true);
                        renderer.InvalidateBuffer();
                    }
                }
            }
        }
    }
}