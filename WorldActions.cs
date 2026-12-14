namespace NullDescent;

public static class WorldActions
{
    public static bool IsWithinBounds(Map gameMap, int x, int y) =>
        x >= 0 && x < gameMap.Width && y >= 0 && y < gameMap.Height;

    public static (int X, int Y) GetFacingTile(Entity player, char facing) => facing switch
    {
        'N' => (player.PositionX, player.PositionY - 1),
        'S' => (player.PositionX, player.PositionY + 1),
        'W' => (player.PositionX - 1, player.PositionY),
        'E' => (player.PositionX + 1, player.PositionY),
        _ => (player.PositionX, player.PositionY)
    };

    public static void BuildDefaultLayout(Map gameMap)
    {
        for (int x = 0; x < gameMap.Width; x++)
        {
            for (int y = 0; y < gameMap.Height; y++)
            {
                if (x == 0 || x == gameMap.Width - 1 || y == 0 || y == gameMap.Height - 1)
                {
                    gameMap.SetTile(x, y, new Tile("Wall", '#', ConsoleColor.Gray, true, false, false));
                }
            }
        }

        int wallX = Math.Max(8, gameMap.Width / 3);
        int doorY = Math.Max(2, gameMap.Height / 2);

        for (int y = 1; y < gameMap.Height - 1; y++)
        {
            gameMap.SetTile(wallX, y, new Tile("Wall", '#', ConsoleColor.Gray, true, false, false));
        }

        gameMap.SetTile(wallX, doorY, new Tile("Closed Door", '+', ConsoleColor.DarkYellow, true, false, true));
    }

    public static void SpawnRandomEntities(int count, List<Entity> templates, Map gameMap, Entity player, Random rnd)
    {
        if (templates.Count == 0) return;

        for (int i = 0; i < count; i++)
        {
            Entity t = templates[rnd.Next(templates.Count)];
            int spawnX, spawnY;
            int attempts = 0;

            do
            {
                spawnX = rnd.Next(0, gameMap.Width);
                spawnY = rnd.Next(0, gameMap.Height);
                attempts++;
            }
            while ((!gameMap.CanPlaceEntity(spawnX, spawnY) || (spawnX == player.PositionX && spawnY == player.PositionY)) && attempts < 100);

            if (attempts < 100)
            {
                gameMap.PlaceEntity(
                    new Entity(
                        t.Id,
                        t.Name,
                        t.Symbol,
                        t.DefaultHealth,
                        t.CurrentHealth,
                        t.BaseDMG,
                        null,
                        spawnX,
                        spawnY,
                        t.IsWalkable,
                        t.Behavior,
                        t.CanMove,
                        t.BaseArmor,
                        t.BaseMagicResist,
                        t.BaseAgility,
                        t.Level,
                        t.ChallengeTier,
                        t.XpReward,
                        t.MinFloor,
                        t.MaxFloor,
                        t.NameEn),
                    spawnX,
                    spawnY);
            }
        }
    }

    public static string? Interact(Map gameMap, char facing, int x, int y)
    {
        int targetX = x;
        int targetY = y;

        switch (facing)
        {
            case 'N': targetY = y - 1; break;
            case 'S': targetY = y + 1; break;
            case 'W': targetX = x - 1; break;
            case 'E': targetX = x + 1; break;
        }

        if (IsWithinBounds(gameMap, targetX, targetY) && gameMap.GetTile(targetX, targetY).Interactable)
        {
            return ToggleDoor(gameMap, targetX, targetY);
        }

        return null;
    }

    private static string ToggleDoor(Map gameMap, int x, int y)
    {
        var tile = gameMap.GetTile(x, y);
        string nameLower = tile.Name.ToLower();

        if (nameLower.Contains("open") && nameLower.Contains("door"))
        {
            if (gameMap.GetEntityAt(x, y) != null)
                return Loc.DoorBlocked;

            tile.Name = "Closed Door";
            tile.Symbol = '+';
            tile.IsWalkable = false;
            tile.BlocksVision = true;
            return Loc.DoorClosed;
        }
        else if (nameLower.Contains("closed") && nameLower.Contains("door"))
        {
            tile.Name = "Opened Door";
            tile.Symbol = '-';
            tile.IsWalkable = true;
            tile.BlocksVision = false;
            return Loc.DoorOpened;
        }

        return string.Empty;
    }
}