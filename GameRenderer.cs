namespace NullDescent;

public sealed class GameRenderer(int mapWidth, int mapHeight)
{
    private readonly record struct RenderCell(char Symbol, Rgb Fg, Rgb Bg);

    private RenderCell[,]? _prevBuffer;
    private int _lastWinWidth = -1;
    private int _lastWinHeight = -1;
    private bool _wasTooSmall;

    public const int MinWindowWidth = 86;
    public const int MinWindowHeight = 22;
    public const int LogBoxHeight = 6; // górna ramka + 4 linie + dolna ramka

    // Szerokość prawego panelu dopasowuje się do szerokości terminala (36..52 kolumn)
    public int RightPanelWidth => Math.Clamp(Console.WindowWidth / 3, 36, 52);
    public int RightPanelX => Math.Max(24, Console.WindowWidth - RightPanelWidth);
    public int RightPanelInnerX => RightPanelX + 2;
    public int RightPanelInnerWidth => Math.Max(10, RightPanelWidth - 4);
    public int LogTopY => Math.Max(12, Console.WindowHeight - LogBoxHeight);

    // Widoczny rozmiar wnętrza ramki mapy (cała mapa lub okno kamery, gdy terminal jest węższy)
    private int ViewInnerW => Math.Clamp(RightPanelX - 3, 18, mapWidth);
    private int ViewInnerH => Math.Clamp(LogTopY - 2, 10, mapHeight);

    private (int OffsetX, int OffsetY) GetMapOffset()
    {
        int availW = RightPanelX;
        int availH = LogTopY;
        int boxW = ViewInnerW + 2;
        int boxH = ViewInnerH + 2;

        int offsetX = Math.Max(0, (availW - boxW) / 2);
        int offsetY = Math.Max(0, (availH - boxH) / 2);
        return (offsetX, offsetY);
    }

    private (int CamX, int CamY) GetCameraOrigin(Entity player)
    {
        int camX = Math.Clamp(player.PositionX - ViewInnerW / 2, 0, Math.Max(0, mapWidth - ViewInnerW));
        int camY = Math.Clamp(player.PositionY - ViewInnerH / 2, 0, Math.Max(0, mapHeight - ViewInnerH));
        return (camX, camY);
    }

    public bool IsWindowTooSmall() =>
        Console.WindowWidth < MinWindowWidth || Console.WindowHeight < MinWindowHeight;

    public void RenderTooSmallWarning()
    {
        int w = Console.WindowWidth;
        int h = Console.WindowHeight;

        if (!_wasTooSmall || w != _lastWinWidth || h != _lastWinHeight)
        {
            TermColor.ClearScreen();
            _wasTooSmall = true;
            _lastWinWidth = w;
            _lastWinHeight = h;
            _prevBuffer = null;
        }

        string title = Loc.Code == "PL" ? "OKNO TERMINALA JEST ZBYT MAŁE" : "TERMINAL WINDOW TOO SMALL";
        string current = Loc.Code == "PL"
            ? $"Aktualny rozmiar: {w}x{h} (Minimum: {MinWindowWidth}x{MinWindowHeight})"
            : $"Current size: {w}x{h} (Minimum: {MinWindowWidth}x{MinWindowHeight})";
        string hint = Loc.Code == "PL"
            ? "Powiększ okno terminala, aby kontynuować..."
            : "Resize the terminal window to continue...";

        int midY = Math.Max(1, h / 2 - 1);
        WriteCenteredSafe(midY, title, TermColor.Red, w, h);
        WriteCenteredSafe(midY + 1, current, TermColor.Yellow, w, h);
        WriteCenteredSafe(midY + 2, hint, TermColor.Gray, w, h);
        TermColor.ResetAll();
    }

    private static void WriteCenteredSafe(int y, string text, Rgb fg, int winW, int winH)
    {
        if (y < 0 || y >= winH || winW <= 2) return;
        string clipped = text.Length > winW - 2 ? text[..(winW - 2)] : text;
        int x = Math.Max(0, (winW - clipped.Length) / 2);
        Console.SetCursorPosition(x, y);
        TermColor.SetPair(fg, TermColor.Black);
        Console.Write(clipped);
    }

    public void InvalidateBuffer()
    {
        _prevBuffer = null;
        _lastWinWidth = -1;
        _lastWinHeight = -1;
        _wasTooSmall = false;
    }

    public void EnsureFullBlackBackground()
    {
        int w = Console.WindowWidth;
        int h = Console.WindowHeight;
        if (!_wasTooSmall && w == _lastWinWidth && h == _lastWinHeight) return;

        _wasTooSmall = false;
        _lastWinWidth = w;
        _lastWinHeight = h;
        _prevBuffer = null;

        TermColor.ClearScreen();
        DrawStaticFrames();
    }

    public void DrawStaticFrames()
    {
        int winW = Console.WindowWidth;
        int winH = Console.WindowHeight;

        int panelX = RightPanelX;
        int panelW = Math.Max(10, winW - panelX);
        int logTop = LogTopY;
        int logBoxW = Math.Max(16, panelX - 1);
        int logInnerW = logBoxW - 2;

        int viewW = ViewInnerW;
        int viewH = ViewInnerH;
        var (mapBoxX, mapBoxY) = GetMapOffset();

        TermColor.SetPair(TermColor.DarkGray, TermColor.Black);

        // 1. Ramka mapy (dopasowana do ViewInnerW x ViewInnerH)
        Console.SetCursorPosition(mapBoxX, mapBoxY);
        Console.Write($"┌{new string('─', viewW)}┐");
        for (int y = 1; y <= viewH; y++)
        {
            Console.SetCursorPosition(mapBoxX, mapBoxY + y);
            Console.Write('│');
            Console.SetCursorPosition(mapBoxX + viewW + 1, mapBoxY + y);
            Console.Write('│');
        }
        Console.SetCursorPosition(mapBoxX, mapBoxY + viewH + 1);
        Console.Write($"└{new string('─', viewW)}┘");

        // 2. Dolne okno logu walki (przyklejone do dolnej krawędzi, nigdy nie przekracza panelX)
        if (logTop + LogBoxHeight <= winH)
        {
            Console.SetCursorPosition(0, logTop);
            Console.Write($"┌{new string('─', logInnerW)}┐");
            for (int i = 1; i <= 4; i++)
            {
                Console.SetCursorPosition(0, logTop + i);
                Console.Write($"│{new string(' ', logInnerW)}│");
            }
            Console.SetCursorPosition(0, logTop + 5);
            Console.Write($"└{new string('─', logInnerW)}┘");
        }

        // 3. Prawy panel boczny (dokładnie do prawej krawędzi winW - 1, zero zawijania linii)
        int dividerY = 9;
        int panelInnerW = panelW - 2;
        int bottomY = winH - 1;

        Console.SetCursorPosition(panelX, 0);
        Console.Write($"┌{new string('─', panelInnerW)}┐");

        for (int y = 1; y < bottomY; y++)
        {
            Console.SetCursorPosition(panelX, y);
            if (y == dividerY)
            {
                Console.Write($"├{new string('─', panelInnerW)}┤");
            }
            else
            {
                Console.Write($"│{new string(' ', panelInnerW)}│");
            }
        }

        Console.SetCursorPosition(panelX, bottomY);
        Console.Write($"└{new string('─', panelInnerW)}┘");

        TermColor.ResetAll();
    }

    public void RenderMapBuffered(Map gameMap, Entity player, char facing, HashSet<(int X, int Y)> visibleTiles, bool showFov)
    {
        EnsureFullBlackBackground();

        int viewW = ViewInnerW;
        int viewH = ViewInnerH;
        var (mapBoxX, mapBoxY) = GetMapOffset();
        var (camX, camY) = GetCameraOrigin(player);
        int innerStartX = mapBoxX + 1;
        int innerStartY = mapBoxY + 1;

        var fullBuffer = new RenderCell[gameMap.Width, gameMap.Height];
        var (faceX, faceY) = WorldActions.GetFacingTile(player, facing);

        // 1. Base tiles
        for (int y = 0; y < gameMap.Height; y++)
        {
            for (int x = 0; x < gameMap.Width; x++)
            {
                var tile = gameMap.GetTile(x, y);
                Rgb bg = (showFov && visibleTiles.Contains((x, y))) ? TermColor.DarkBlue : TermColor.Black;
                fullBuffer[x, y] = new RenderCell(tile.Symbol, TermColor.FromConsoleColor(tile.Color), bg);
            }
        }

        // 2. Items
        foreach (var item in gameMap.Items)
        {
            if (!WorldActions.IsWithinBounds(gameMap, item.PositionX, item.PositionY)) continue;
            Rgb bg = (showFov && visibleTiles.Contains((item.PositionX, item.PositionY))) ? TermColor.DarkBlue : TermColor.Black;
            fullBuffer[item.PositionX, item.PositionY] = new RenderCell(item.Symbol, TermColor.Green, bg);
        }

        // 3. Living entities
        foreach (var entity in gameMap.Entities)
        {
            if (!entity.IsAlive || !WorldActions.IsWithinBounds(gameMap, entity.PositionX, entity.PositionY)) continue;
            Rgb bg = (showFov && visibleTiles.Contains((entity.PositionX, entity.PositionY))) ? TermColor.DarkBlue : TermColor.Black;
            Rgb fg = entity.Behavior switch
            {
                EntityBehavior.Friendly => TermColor.Blue,
                EntityBehavior.Neutral => TermColor.Yellow,
                EntityBehavior.PassiveAggressive => TermColor.Magenta,
                _ => TermColor.Red
            };
            fullBuffer[entity.PositionX, entity.PositionY] = new RenderCell(entity.Symbol, fg, bg);
        }

        // 4. Facing tile highlight
        if (WorldActions.IsWithinBounds(gameMap, faceX, faceY))
        {
            var prev = fullBuffer[faceX, faceY];
            fullBuffer[faceX, faceY] = prev with { Bg = TermColor.FacingBg };
        }

        // 5. Player
        if (WorldActions.IsWithinBounds(gameMap, player.PositionX, player.PositionY))
        {
            Rgb bg = showFov ? TermColor.DarkBlue : TermColor.Black;
            fullBuffer[player.PositionX, player.PositionY] = new RenderCell(player.Symbol, TermColor.Cyan, bg);
        }

        // 6. Render visible viewport slice (camX..camX+viewW, camY..camY+viewH)
        var viewBuffer = new RenderCell[viewW, viewH];
        for (int vy = 0; vy < viewH; vy++)
        {
            for (int vx = 0; vx < viewW; vx++)
            {
                var cell = fullBuffer[camX + vx, camY + vy];
                viewBuffer[vx, vy] = cell;

                if (_prevBuffer != null &&
                    _prevBuffer.GetLength(0) == viewW &&
                    _prevBuffer.GetLength(1) == viewH &&
                    _prevBuffer[vx, vy] == cell)
                {
                    continue;
                }

                Console.SetCursorPosition(innerStartX + vx, innerStartY + vy);
                Console.Write($"{TermColor.Pair(cell.Fg, cell.Bg)}{cell.Symbol}");
            }
        }

        TermColor.ResetAll();
        _prevBuffer = viewBuffer;
    }

    public bool TryMapToScreen(Entity player, int mapX, int mapY, out int screenX, out int screenY)
    {
        var (mapBoxX, mapBoxY) = GetMapOffset();
        var (camX, camY) = GetCameraOrigin(player);
        int relX = mapX - camX;
        int relY = mapY - camY;

        if (relX < 0 || relX >= ViewInnerW || relY < 0 || relY >= ViewInnerH)
        {
            screenX = -1;
            screenY = -1;
            return false;
        }

        screenX = mapBoxX + 1 + relX;
        screenY = mapBoxY + 1 + relY;
        return true;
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
        int innerX = RightPanelInnerX;
        int innerW = RightPanelInnerWidth;
        int barW = innerW >= 44 ? 12 : 8;

        string timeFormatted = TimeSpan.FromSeconds(elapsedSeconds).ToString(@"mm\:ss");
        int aliveEnemies = gameMap.Entities.Count(e => e.IsAlive && e.Behavior == EntityBehavior.Hostile);

        // Line 1: Title & language
        Console.SetCursorPosition(innerX, 1);
        TermColor.SetPair(TermColor.White, TermColor.Black);
        string titlePrefix = "NULL DESCENT ";
        string langTag = $"[{Loc.Code}]";
        string headerText = (titlePrefix + langTag);
        if (headerText.Length > innerW) headerText = headerText[..innerW];
        Console.Write(headerText.PadRight(innerW));

        // Line 2: Telemetry
        Console.SetCursorPosition(innerX, 2);
        TermColor.SetPair(fps >= 50 ? TermColor.Green : (fps >= 30 ? TermColor.Yellow : TermColor.Red), TermColor.Black);
        string telemetry = innerW >= 44
            ? $"FPS:{fps:F0} ({frameMs:F0}ms) | {timeFormatted} | KILLS:{killCount} | FOES:{aliveEnemies}"
            : $"FPS:{fps:F0} | {timeFormatted} | K:{killCount} | F:{aliveEnemies}";
        if (telemetry.Length > innerW) telemetry = telemetry[..innerW];
        Console.Write(telemetry.PadRight(innerW));

        // Line 4: HP bar
        Console.SetCursorPosition(innerX, 4);
        TermColor.SetPair(TermColor.Gray, TermColor.Black);
        Console.Write("HP: ");
        double hpRatio = player.MaxHealth > 0 ? (double)player.CurrentHealth / player.MaxHealth : 0;
        TermColor.SetFg(hpRatio > 0.6 ? TermColor.Red : (hpRatio > 0.3 ? TermColor.DarkYellow : TermColor.DarkRed));
        Console.Write(BuildBar(player.CurrentHealth, player.MaxHealth, barW));
        TermColor.SetFg(TermColor.White);
        string hpVal = $" {player.CurrentHealth}/{player.MaxHealth}";
        int remHp = Math.Max(0, innerW - 4 - barW);
        if (hpVal.Length > remHp) hpVal = hpVal[..remHp];
        Console.Write(hpVal.PadRight(remHp));

        // Line 5: Attack readiness bar
        Console.SetCursorPosition(innerX, 5);
        TermColor.SetPair(TermColor.Gray, TermColor.Black);
        Console.Write("AT: ");
        double readyValue = Math.Max(0.0, maxAttackCooldown - attackCooldownRemaining);
        bool isReady = attackCooldownRemaining <= 0.001;
        TermColor.SetFg(isReady ? TermColor.Magenta : TermColor.DarkMagenta);
        Console.Write(BuildBar(readyValue, maxAttackCooldown, barW));
        TermColor.SetFg(isReady ? TermColor.Green : TermColor.Yellow);
        string atkLabel = isReady ? " READY" : $" CD {attackCooldownRemaining:F1}s";
        int remAt = Math.Max(0, innerW - 4 - barW);
        if (atkLabel.Length > remAt) atkLabel = atkLabel[..remAt];
        Console.Write(atkLabel.PadRight(remAt));

        // Line 6: XP bar
        Console.SetCursorPosition(innerX, 6);
        TermColor.SetPair(TermColor.Gray, TermColor.Black);
        Console.Write("XP: ");
        TermColor.SetFg(TermColor.Cyan);
        Console.Write(BuildBar(player.CurrentXp, player.XpToNextLevel, barW));
        string ptsBadge = player.UnspentStatPoints > 0 ? Loc.HudPointsBadge(player.UnspentStatPoints) : "";
        string xpLabel = $" {player.CurrentXp}/{player.XpToNextLevel} [L{player.Level}]{ptsBadge}";
        int remXp = Math.Max(0, innerW - 4 - barW);
        if (xpLabel.Length > remXp) xpLabel = xpLabel[..remXp];
        TermColor.SetFg(player.UnspentStatPoints > 0 ? TermColor.Yellow : TermColor.White);
        Console.Write(xpLabel.PadRight(remXp));

        // Line 7: FOV, coordinates & shortcuts
        Console.SetCursorPosition(innerX, 7);
        TermColor.SetPair(TermColor.Gray, TermColor.Black);
        Console.Write("FOV: ");
        TermColor.SetFg(showFov ? TermColor.Green : TermColor.DarkGray);
        Console.Write(showFov ? "ON " : "OFF");
        TermColor.SetFg(TermColor.Gray);
        string posInfo = $" · ({player.PositionX},{player.PositionY}) [{facing}] · {Loc.HudSkillsHint}";
        int remPos = Math.Max(0, innerW - 8);
        if (posInfo.Length > remPos) posInfo = posInfo[..remPos];
        Console.Write(posInfo.PadRight(remPos));

        // Line 8: Combat stats summary
        Console.SetCursorPosition(innerX, 8);
        TermColor.SetPair(TermColor.DarkGray, TermColor.Black);
        string statsLine = innerW >= 44
            ? $"ATK:{player.TotalAttackPower:F1} | ARM:{player.TotalArmor}% | MR:{player.TotalMagicResist:F0}% | AGI:{player.TotalAgility} | CRIT:{player.TotalCritChance * 100:F0}%"
            : $"ATK:{player.TotalAttackPower:F1} ARM:{player.TotalArmor}% AGI:{player.TotalAgility} CR:{player.TotalCritChance * 100:F0}%";
        if (statsLine.Length > innerW) statsLine = statsLine[..innerW];
        Console.Write(statsLine.PadRight(innerW));

        // Lines 10..(Console.WindowHeight - 2): Radar for entities in field of view
        var visibleEntities = gameMap.Entities
            .Where(e => e.IsAlive && visibleTiles.Contains((e.PositionX, e.PositionY)))
            .ToList();

        int radarStartY = 10;
        int radarRows = Math.Max(4, (Console.WindowHeight - 1) - radarStartY);

        for (int i = 0; i < radarRows; i++)
        {
            Console.SetCursorPosition(innerX, radarStartY + i);
            TermColor.SetBg(TermColor.Black);
            if (i < visibleEntities.Count)
            {
                var e = visibleEntities[i];
                TermColor.SetFg(e.Behavior switch
                {
                    EntityBehavior.Friendly => TermColor.Blue,
                    EntityBehavior.Neutral => TermColor.Yellow,
                    EntityBehavior.PassiveAggressive => TermColor.Magenta,
                    _ => TermColor.Red
                });
                string line = Loc.HudDetected(e.DisplayName, e.Symbol, e.Level, e.TierLabel, e.CurrentHealth, e.MaxHealth, e.TotalArmor);
                if (line.Length > innerW) line = line[..innerW];
                Console.Write(line.PadRight(innerW));
            }
            else if (i == 0 && visibleEntities.Count == 0)
            {
                TermColor.SetFg(TermColor.DarkGray);
                string noEnt = Loc.HudNoEntities;
                if (noEnt.Length > innerW) noEnt = noEnt[..innerW];
                Console.Write(noEnt.PadRight(innerW));
            }
            else
            {
                Console.Write(new string(' ', innerW));
            }
        }

        TermColor.ResetAll();
    }

    public void DrawCombatLog(Queue<string> messageLog)
    {
        int startY = LogTopY + 1;
        int logBoxW = Math.Max(16, RightPanelX - 1);
        int innerW = Math.Max(1, logBoxW - 4);
        var lines = messageLog.ToArray();

        for (int i = 0; i < 4; i++)
        {
            Console.SetCursorPosition(2, startY + i);
            bool isLatest = i == lines.Length - 1;
            TermColor.SetPair(isLatest ? TermColor.White : TermColor.DarkGray, TermColor.Black);
            string text = i < lines.Length ? $"> {lines[i]}" : string.Empty;
            if (text.Length > innerW) text = text[..innerW];
            Console.Write(text.PadRight(innerW));
        }
        TermColor.ResetAll();
    }
}