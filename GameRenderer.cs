namespace NullDescent;

public sealed class GameRenderer(int mapWidth, int mapHeight)
{
    private readonly record struct RenderCell(char Symbol, ConsoleColor Fg, ConsoleColor Bg, bool IsFacingHighlight);

    private RenderCell[,]? _prevBuffer;

    public void InvalidateBuffer() => _prevBuffer = null;

    public void RenderMapBuffered(Map gameMap, Entity player, char facing, HashSet<(int X, int Y)> visibleTiles, bool showFov)
    {
        var currentBuffer = new RenderCell[gameMap.Width, gameMap.Height];
        var (faceX, faceY) = WorldActions.GetFacingTile(player, facing);

        // 1. Base tiles
        for (int y = 0; y < gameMap.Height; y++)
        {
            for (int x = 0; x < gameMap.Width; x++)
            {
                var tile = gameMap.GetTile(x, y);
                ConsoleColor bg = (showFov && visibleTiles.Contains((x, y))) ? ConsoleColor.DarkBlue : ConsoleColor.Black;
                currentBuffer[x, y] = new RenderCell(tile.Symbol, tile.Color, bg, false);
            }
        }

        // 2. Items
        foreach (var item in gameMap.Items)
        {
            if (!WorldActions.IsWithinBounds(gameMap, item.PositionX, item.PositionY)) continue;
            ConsoleColor bg = (showFov && visibleTiles.Contains((item.PositionX, item.PositionY))) ? ConsoleColor.DarkBlue : ConsoleColor.Black;
            currentBuffer[item.PositionX, item.PositionY] = new RenderCell(item.Symbol, ConsoleColor.Green, bg, false);
        }

        // 3. Living entities
        foreach (var entity in gameMap.Entities)
        {
            if (!entity.IsAlive || !WorldActions.IsWithinBounds(gameMap, entity.PositionX, entity.PositionY)) continue;
            ConsoleColor bg = (showFov && visibleTiles.Contains((entity.PositionX, entity.PositionY))) ? ConsoleColor.DarkBlue : ConsoleColor.Black;
            ConsoleColor fg = entity.Behavior switch
            {
                EntityBehavior.Friendly => ConsoleColor.Blue,
                EntityBehavior.Neutral => ConsoleColor.Yellow,
                EntityBehavior.PassiveAggressive => ConsoleColor.Magenta,
                _ => ConsoleColor.Red
            };
            currentBuffer[entity.PositionX, entity.PositionY] = new RenderCell(entity.Symbol, fg, bg, false);
        }

        // 4. Subtle charcoal highlight on the tile in front of the player
        if (WorldActions.IsWithinBounds(gameMap, faceX, faceY))
        {
            var prev = currentBuffer[faceX, faceY];
            currentBuffer[faceX, faceY] = prev with { IsFacingHighlight = true };
        }

        // 5. Player
        if (WorldActions.IsWithinBounds(gameMap, player.PositionX, player.PositionY))
        {
            ConsoleColor bg = showFov ? ConsoleColor.DarkBlue : ConsoleColor.Black;
            currentBuffer[player.PositionX, player.PositionY] = new RenderCell(player.Symbol, ConsoleColor.Cyan, bg, false);
        }

        // 6. Write only changed cells to console
        for (int y = 0; y < gameMap.Height; y++)
        {
            for (int x = 0; x < gameMap.Width; x++)
            {
                var cell = currentBuffer[x, y];
                if (_prevBuffer != null && _prevBuffer[x, y] == cell)
                    continue;

                Console.SetCursorPosition(x, y);
                Console.ForegroundColor = cell.Fg;

                if (cell.IsFacingHighlight)
                {
                    Console.Write($"\x1b[48;2;32;32;38m{cell.Symbol}\x1b[0m");
                }
                else
                {
                    Console.BackgroundColor = cell.Bg;
                    Console.Write(cell.Symbol);
                }
            }
        }

        Console.ResetColor();
        _prevBuffer = currentBuffer;
    }

    private static string BuildBar(double current, double max, int width = 10)
    {
        if (max <= 0) return new string('░', width);
        double ratio = Math.Clamp(current / max, 0.0, 1.0);
        int filled = (int)Math.Round(ratio * width);
        return new string('█', filled) + new string('░', width - filled);
    }

    public void DrawSideHud(
        Map gameMap,
        Entity player,
        char facing,
        HashSet<(int X, int Y)> visibleTiles,
        double attackCooldownRemaining,
        double maxAttackCooldown,
        bool showFov,
        double fps,
        double frameMs,
        double elapsedSeconds,
        int killCount)
    {
        int hudX = mapWidth + 3;
        int hudWidth = 64;

        string timeFormatted = TimeSpan.FromSeconds(elapsedSeconds).ToString(@"mm\:ss");
        int aliveEnemies = gameMap.Entities.Count(e => e.IsAlive && e.Behavior == EntityBehavior.Hostile);

        // Linia 0: Tytuł + telemetria
        Console.SetCursorPosition(hudX, 0);
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("NULL DESCENT ");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("[v0.4]  ");
        Console.ForegroundColor = fps >= 50 ? ConsoleColor.Green : (fps >= 30 ? ConsoleColor.Yellow : ConsoleColor.Red);
        string telemetry = $"FPS:{fps:F0} ({frameMs:F0}ms) | {timeFormatted} | KILLS:{killCount} | FOES:{aliveEnemies}";
        Console.Write(telemetry.PadRight(hudWidth - 21));

        // Linia 1: Pasek HP
        Console.SetCursorPosition(hudX, 1);
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write("HP: ");
        double hpRatio = player.MaxHealth > 0 ? (double)player.CurrentHealth / player.MaxHealth : 0;
        Console.ForegroundColor = hpRatio > 0.6 ? ConsoleColor.Red : (hpRatio > 0.3 ? ConsoleColor.DarkYellow : ConsoleColor.DarkRed);
        Console.Write(BuildBar(player.CurrentHealth, player.MaxHealth, 10));
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($" {player.CurrentHealth}/{player.MaxHealth}".PadRight(hudWidth - 14));

        // Linia 2: Pasek gotowości ataku (AT / Cooldown)
        Console.SetCursorPosition(hudX, 2);
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write("AT: ");
        double readyValue = Math.Max(0.0, maxAttackCooldown - attackCooldownRemaining);
        bool isReady = attackCooldownRemaining <= 0.001;
        Console.ForegroundColor = isReady ? ConsoleColor.Magenta : ConsoleColor.DarkMagenta;
        Console.Write(BuildBar(readyValue, maxAttackCooldown, 10));
        Console.ForegroundColor = isReady ? ConsoleColor.Green : ConsoleColor.Yellow;
        string atkLabel = isReady ? " READY" : $" CD {attackCooldownRemaining:F1}s";
        Console.Write(atkLabel.PadRight(hudWidth - 14));

        // Linia 3: Status FOV, trybu i pozycji
        Console.SetCursorPosition(hudX, 3);
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write("FOV: ");
        Console.ForegroundColor = showFov ? ConsoleColor.Green : ConsoleColor.DarkGray;
        Console.Write(showFov ? "ACTIVE" : "HIDDEN");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write(" · ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("REAL-TIME");
        Console.ForegroundColor = ConsoleColor.Gray;
        string posInfo = $" · POS:({player.PositionX},{player.PositionY}) [{facing}]";
        Console.Write(posInfo.PadRight(hudWidth - 23));

        // Linia 4: Statystyki bojowe gracza
        Console.SetCursorPosition(hudX, 4);
        Console.ForegroundColor = ConsoleColor.DarkGray;
        string statsLine = $"ATK:{player.TotalAttackPower} | ARM:{player.TotalArmor}% | MR:{player.TotalMagicResist:F0}% | AGI:{player.TotalAgility}";
        Console.Write(statsLine.PadRight(hudWidth));

        // Linie 6..10: W polu widzenia w stylu mikro-terminala
        var visibleEntities = gameMap.Entities
            .Where(e => e.IsAlive && visibleTiles.Contains((e.PositionX, e.PositionY)))
            .ToList();

        for (int i = 0; i < 5; i++)
        {
            Console.SetCursorPosition(hudX, 6 + i);
            if (i < visibleEntities.Count)
            {
                var e = visibleEntities[i];
                Console.ForegroundColor = e.Behavior switch
                {
                    EntityBehavior.Friendly => ConsoleColor.Blue,
                    EntityBehavior.Neutral => ConsoleColor.Yellow,
                    EntityBehavior.PassiveAggressive => ConsoleColor.Magenta,
                    _ => ConsoleColor.Red
                };
                string line = $"> Wykryto: {e.Name} ({e.Symbol}) | HP {e.CurrentHealth}/{e.MaxHealth} | ARM:{e.TotalArmor}% AGI:{e.TotalAgility}";
                if (line.Length > hudWidth) line = line[..hudWidth];
                Console.Write(line.PadRight(hudWidth));
            }
            else if (i == 0 && visibleEntities.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("> Brak istot w polu widzenia...".PadRight(hudWidth));
            }
            else
            {
                Console.Write(new string(' ', hudWidth));
            }
        }

        Console.ResetColor();
    }

    public void DrawCombatLog(Queue<string> messageLog)
    {
        int startY = mapHeight + 1;
        var lines = messageLog.ToArray();

        for (int i = 0; i < 3; i++)
        {
            Console.SetCursorPosition(0, startY + i);
            bool isLatest = i == lines.Length - 1;
            Console.ForegroundColor = isLatest ? ConsoleColor.White : ConsoleColor.DarkGray;
            string text = i < lines.Length ? $"> {lines[i]}" : string.Empty;
            if (text.Length > 86) text = text[..86];
            Console.Write(text.PadRight(86));
        }
        Console.ResetColor();
    }

    public static bool ShowGameOverScreen()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("==========================================");
        Console.WriteLine("                GAME OVER                 ");
        Console.WriteLine("==========================================");
        Console.ResetColor();
        Console.WriteLine("\nTwoje HP spadlo do 0. Zginales w Sektorze Null.");
        Console.WriteLine("\n[R] / [ENTER] - Zacznij od nowa");
        Console.WriteLine("[ESC]         - Wyjdz z gry");

        while (true)
        {
            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.R || key == ConsoleKey.Enter)
                return true;

            if (key == ConsoleKey.Escape)
                return false;
        }
    }
}