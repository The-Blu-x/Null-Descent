using System.Diagnostics;

namespace NullDescent;

internal static class Program
{
    private const int MapWidth = 64;
    private const int MapHeight = 26;
    private const int PlayerViewRadius = 7;
    private const int TargetFrameMs = 16; // ~60 FPS

    private const double PlayerMoveCooldown = 0.11;
    private const double PlayerAttackCooldown = 0.38;

    private static readonly Random Rnd = new();

    private static void Main()
    {
        Console.CursorVisible = false;

        var entityTemplates = DataLoader.LoadEntityTemplates("entities.csv");
        var itemTemplates = DataLoader.LoadItemTemplates("items.csv");
        var tileTemplates = DataLoader.LoadTileTemplates("tiles.csv");
        var renderer = new GameRenderer(MapWidth, MapHeight);

        while (true)
        {
            var menuAction = MainMenu.Show();
            if (menuAction == MainMenuAction.Exit)
            {
                TermColor.ResetAll();
                Console.ResetColor();
                Console.Clear();
                return;
            }

            bool keepPlaying = true;
            while (keepPlaying)
            {
                TermColor.ClearScreen();
                renderer.InvalidateBuffer();

                char facing = 'N';
                bool showFov = false;

                var gameMap = new Map(MapWidth, MapHeight);
                WorldActions.BuildDefaultLayout(gameMap);

                var player = new Entity(
                    1,
                    "Player",
                    '@',
                    30,
                    30,
                    4,
                    null,
                    2,
                    2,
                    false,
                    EntityBehavior.Friendly,
                    baseArmor: 10,
                    baseMagicResist: 0,
                    baseAgility: 10);

                WorldActions.SpawnRandomEntities(4, entityTemplates, gameMap, player, Rnd);

                var runStats = new RunStats
                {
                    ReachedLevel = player.Level
                };

                var messageLog = new Queue<string>();
                void AddLog(string msg)
                {
                    if (string.IsNullOrWhiteSpace(msg)) return;
                    messageLog.Enqueue($"[{DateTime.Now:mm:ss}] {msg}");
                    while (messageLog.Count > 4) messageLog.Dequeue();
                }

                AddLog(Loc.LogWelcome);

                double playerMoveTimer = 0.0;
                double playerAttackTimer = 0.0;
                double hudRefreshTimer = 0.0;

                int framesSinceLastSample = 0;
                double fpsSampleTimer = 0.0;
                double currentFps = 60.0;
                double lastFrameMs = 16.0;
                double sessionElapsedSeconds = 0.0;
                int killCount = 0;

                var stopwatch = Stopwatch.StartNew();
                long lastMs = stopwatch.ElapsedMilliseconds;
                bool returnToMainMenu = false;

                while (player.IsAlive && !returnToMainMenu)
                {
                    long nowMs = stopwatch.ElapsedMilliseconds;
                    double deltaTime = (nowMs - lastMs) / 1000.0;
                    lastMs = nowMs;

                    lastFrameMs = deltaTime * 1000.0;
                    sessionElapsedSeconds += deltaTime;
                    framesSinceLastSample++;
                    fpsSampleTimer += deltaTime;

                    if (fpsSampleTimer >= 0.25)
                    {
                        currentFps = framesSinceLastSample / fpsSampleTimer;
                        framesSinceLastSample = 0;
                        fpsSampleTimer = 0.0;
                    }

                    if (playerMoveTimer > 0) playerMoveTimer -= deltaTime;
                    if (playerAttackTimer > 0) playerAttackTimer -= deltaTime;
                    if (hudRefreshTimer > 0) hudRefreshTimer -= deltaTime;

                    int currentViewRadius = PlayerViewRadius + player.Attributes.FovRadiusBonus;
                    var visibleTiles = gameMap.ComputeFieldOfView(player.PositionX, player.PositionY, currentViewRadius);

                    // 1. Handle player input
                    while (Console.KeyAvailable)
                    {
                        var keyInfo = Console.ReadKey(true);

                        if (keyInfo.Key == ConsoleKey.Escape)
                        {
                            returnToMainMenu = true;
                            keepPlaying = false;
                            break;
                        }

                        if (keyInfo.KeyChar == '=')
                        {
                            DebugMenu.Open(gameMap, player, facing, MapWidth, renderer, entityTemplates, itemTemplates, tileTemplates, visibleTiles, showFov, Rnd);
                            renderer.InvalidateBuffer();
                            lastMs = stopwatch.ElapsedMilliseconds;
                            break;
                        }

                        if (keyInfo.Key == ConsoleKey.C)
                        {
                            CharacterMenu.Open(player, renderer);
                            renderer.InvalidateBuffer();
                            lastMs = stopwatch.ElapsedMilliseconds;
                            break;
                        }

                        if (keyInfo.Key == ConsoleKey.L)
                        {
                            Loc.Toggle();
                            AddLog(Loc.LogLangChanged);
                            continue;
                        }

                        if (keyInfo.Key == ConsoleKey.P)
                        {
                            showFov = !showFov;
                            AddLog(Loc.LogFovToggled(showFov));
                            continue;
                        }

                        if (keyInfo.Key == ConsoleKey.H)
                        {
                            int healed = player.Heal(15);
                            if (healed > 0)
                            {
                                runStats.HealingDone += healed;
                                AddLog(Loc.LogHealed(healed));
                            }
                            continue;
                        }

                        if (keyInfo.Key == ConsoleKey.UpArrow) { facing = 'N'; continue; }
                        if (keyInfo.Key == ConsoleKey.DownArrow) { facing = 'S'; continue; }
                        if (keyInfo.Key == ConsoleKey.LeftArrow) { facing = 'W'; continue; }
                        if (keyInfo.Key == ConsoleKey.RightArrow) { facing = 'E'; continue; }

                        if (keyInfo.Key == ConsoleKey.E)
                        {
                            string? interactMsg = WorldActions.Interact(gameMap, facing, player.PositionX, player.PositionY);
                            if (interactMsg != null) AddLog(interactMsg);
                            continue;
                        }

                        int dx = 0, dy = 0;
                        switch (keyInfo.Key)
                        {
                            case ConsoleKey.W: dy = -1; facing = 'N'; break;
                            case ConsoleKey.S: dy = 1; facing = 'S'; break;
                            case ConsoleKey.A: dx = -1; facing = 'W'; break;
                            case ConsoleKey.D: dx = 1; facing = 'E'; break;
                            default: continue;
                        }

                        int nextX = player.PositionX + dx;
                        int nextY = player.PositionY + dy;

                        var bumpedEntity = gameMap.GetEntityAt(nextX, nextY);
                        if (bumpedEntity != null)
                        {
                            if (bumpedEntity.Behavior == EntityBehavior.Friendly)
                            {
                                if (playerMoveTimer <= 0)
                                {
                                    playerMoveTimer = PlayerMoveCooldown;
                                    AddLog(Loc.LogFriendlyGreeting(bumpedEntity.DisplayName));
                                }
                            }
                            else if (playerAttackTimer <= 0)
                            {
                                playerAttackTimer = PlayerAttackCooldown;
                                var combatLog = player.DealDamage(bumpedEntity, AttackType.Melee, Rnd);

                                if (combatLog.IsDodged)
                                {
                                    AddLog(Loc.LogEnemyDodged(bumpedEntity.DisplayName));
                                }
                                else
                                {
                                    runStats.HitsLanded++;
                                    runStats.DamageDealt += combatLog.FinalDamage;
                                    if (combatLog.IsCritical)
                                        runStats.CritsLanded++;

                                    string critInfo = combatLog.IsCritical ? Loc.LogCritTag : "";
                                    if (bumpedEntity.IsAlive)
                                    {
                                        AddLog(Loc.LogPlayerHit(bumpedEntity.DisplayName, combatLog.FinalDamage, critInfo, combatLog.DiceRoll));
                                    }
                                    else
                                    {
                                        killCount++;
                                        runStats.Kills++;
                                        runStats.TotalXpEarned += bumpedEntity.XpReward;

                                        int levelsGained = player.AddExperience(bumpedEntity.XpReward);
                                        if (player.Level > runStats.ReachedLevel)
                                            runStats.ReachedLevel = player.Level;

                                        AddLog(Loc.LogEnemyKilled(bumpedEntity.DisplayName, bumpedEntity.XpReward, levelsGained, player.Level));
                                        gameMap.RemoveEntity(bumpedEntity);
                                    }
                                }
                            }
                        }
                        else if (playerMoveTimer <= 0 && WorldActions.IsWithinBounds(gameMap, nextX, nextY) && gameMap.GetTile(nextX, nextY).IsWalkable)
                        {
                            player.PositionX = nextX;
                            player.PositionY = nextY;
                            playerMoveTimer = PlayerMoveCooldown;
                        }
                    }

                    if (returnToMainMenu) break;

                    // 2. Update entities in real-time
                    foreach (var entity in gameMap.Entities.ToList())
                    {
                        if (!entity.IsAlive) continue;

                        int hpBefore = player.CurrentHealth;
                        string? actionMsg = entity.UpdateRealTime(deltaTime, gameMap, player, Rnd, runStats);

                        if (player.CurrentHealth < hpBefore)
                        {
                            runStats.DamageTaken += hpBefore - player.CurrentHealth;
                            if (!player.IsAlive)
                            {
                                runStats.LastKillerName = entity.DisplayName;
                                runStats.LastKillerLevel = entity.Level;
                            }
                        }

                        if (!string.IsNullOrEmpty(actionMsg))
                        {
                            AddLog(actionMsg);
                        }

                        if (!player.IsAlive) break;
                    }

                    // 3. Render frame & HUD
                    if (renderer.IsWindowTooSmall())
                    {
                        renderer.RenderTooSmallWarning();
                        Thread.Sleep(50);
                        continue;
                    }

                    currentViewRadius = PlayerViewRadius + player.Attributes.FovRadiusBonus;
                    visibleTiles = gameMap.ComputeFieldOfView(player.PositionX, player.PositionY, currentViewRadius);
                    renderer.RenderMapBuffered(gameMap, player, facing, visibleTiles, showFov);

                    if (hudRefreshTimer <= 0)
                    {
                        hudRefreshTimer = 0.10;
                        renderer.DrawSideHud(
                            gameMap,
                            player,
                            facing,
                            visibleTiles,
                            playerAttackTimer,
                            PlayerAttackCooldown,
                            showFov,
                            currentFps,
                            lastFrameMs,
                            sessionElapsedSeconds,
                            killCount);
                        renderer.DrawCombatLog(messageLog);
                    }

                    Thread.Sleep(TargetFrameMs);
                }

                runStats.ElapsedSeconds = sessionElapsedSeconds;
                runStats.ReachedLevel = Math.Max(runStats.ReachedLevel, player.Level);

                if (!returnToMainMenu && !player.IsAlive)
                {
                    var gameOverAction = GameOverScreen.Show(player, runStats);
                    switch (gameOverAction)
                    {
                        case GameOverAction.NewRun:
                            keepPlaying = true;
                            break;

                        case GameOverAction.MainMenu:
                            keepPlaying = false;
                            break;

                        case GameOverAction.Exit:
                            TermColor.ResetAll();
                            Console.ResetColor();
                            Console.Clear();
                            return;
                    }
                }
            }
        }
    }
}