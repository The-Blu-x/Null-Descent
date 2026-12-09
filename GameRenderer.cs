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

    public void DrawSideHud(
        Map gameMap,
        Entity player,
        char facing,
        HashSet<(int X, int Y)> visibleTiles,
        double attackCooldownRemaining,
        double fps,
        double frameMs,
        double elapsedSeconds,
        int killCount)
    {
        int hudX = mapWidth + 3;
        int hudWidth = 64;

        // 1. Real-time performance & session telemetry header
        string timeFormatted = TimeSpan.FromSeconds(elapsedSeconds).ToString(@"mm\:ss");
        int aliveEnemies = gameMap.Entities.Count(e => e.IsAlive && e.Behavior == EntityBehavior.Hostile);

        Console.SetCursorPosition(hudX, 0);
        Console.ForegroundColor = fps >= 50 ? ConsoleColor.Green : (fps >= 30 ? ConsoleColor.Yellow : ConsoleColor.Red);
        Console.Write($"FPS: {fps:F0} ({frameMs:F1}ms) | CZAS: {timeFormatted} | KILLS: {killCount} | WROGOWIE: {aliveEnemies}".PadRight(hudWidth));

        // 2. Player health, position, facing & attack readiness
        string atkStatus = attackCooldownRemaining > 0 ? $"CD {attackCooldownRemaining:F1}s" : "GOTOWY";
        Console.SetCursorPosition(hudX, 2);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write($"GRACZ: HP {player.CurrentHealth}/{player.MaxHealth} | POS: ({player.PositionX},{player.PositionY}) [{facing}] | ATAK: {atkStatus}".PadRight(hudWidth));

        // 3. Player combat stats
        Console.SetCursorPosition(hudX, 3);
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write($"ATK: {player.TotalAttackPower} | ARM: {player.TotalArmor}% | MR: {player.TotalMagicResist}% | AGI: {player.TotalAgility}".PadRight(hudWidth));

        // 4. Entities in Field of View
        Console.SetCursorPosition(hudX, 5);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("W POLU WIDZENIA:".PadRight(hudWidth));

        var visibleEntities = gameMap.Entities
            .Where(e => e.IsAlive && visibleTiles.Contains((e.PositionX, e.PositionY)))
            .ToList();

        for (int i = 0; i < 6; i++)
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
                string cdInfo = e.AttackTimer > 0 ? $"CD:{e.AttackTimer:F1}s" : "RDY";
                string line = $"[{e.Symbol}] {e.Name}: HP {e.CurrentHealth}/{e.MaxHealth} | ARM:{e.TotalArmor}% AGI:{e.TotalAgility} ({cdInfo})";
                Console.Write(line.PadRight(hudWidth));
            }
            else if (i == 0 && visibleEntities.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("(brak istot w zasiegu wzroku)".PadRight(hudWidth));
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
            Console.ForegroundColor = i == lines.Length - 1 ? ConsoleColor.White : ConsoleColor.DarkGray;
            string text = i < lines.Length ? lines[i] : string.Empty;
            Console.Write(text.PadRight(75));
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