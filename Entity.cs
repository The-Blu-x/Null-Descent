namespace NullDescent;

public enum EntityBehavior
{
    Friendly,          // NPCs (e.g., Merchants, Townsfolk)
    Neutral,           // Animals (e.g., Deer, stray dogs)
    Hostile,           // Enemies (e.g., Orcs, Goblins)
    PassiveAggressive  // Neutral until attacked (e.g., Wolves, guards)
}

public enum AttackType
{
    Melee,        // Close combat (multiplier 1.0)
    Ranged,       // Ranged attack (multiplier 0.85)
    AreaOfEffect  // Area attack (multiplier 0.70)
}

public enum DamageType
{
    Physical,     // Mitigated by 100% of Armor
    Magic         // Mitigated by 20% of Armor + direct Magic Resist (runes/enchantments)
}

public record CombatLog(
    string AttackerName,
    string DefenderName,
    AttackType Type,
    DamageType DmgType,
    int DiceRoll,
    double RawDamage,
    double MitigationPercent,
    int FinalDamage,
    int DefenderRemainingHp,
    bool IsCritical,
    bool IsKilled,
    bool IsDodged = false
);

public class Entity(
    int id,
    string name,
    char symbol,
    int defaulthealth,
    int currenthealth,
    double basedmg,
    Item[][]? inventory,
    int positionX = 0,
    int positionY = 0,
    bool iswalkable = false,
    EntityBehavior behavior = EntityBehavior.Neutral,
    bool canMove = true,
    int baseArmor = 0,
    int baseMagicResist = 0,
    int baseAgility = 10)
{
    public int Id { get; set; } = id;
    public string Name { get; set; } = name;
    public char Symbol { get; set; } = symbol;

    // Base health doesn't change unless modified later by artifacts or temporary potions
    public int DefaultHealth { get; set; } = defaulthealth;
    public int BonusMaxHealth { get; set; } = 0;
    public int MaxHealth => DefaultHealth + BonusMaxHealth;
    public int CurrentHealth { get; set; } = currenthealth;

    // Unarmed base damage + equipped weapon slot
    public double BaseDMG { get; set; } = basedmg;
    public Item? InvWeapon { get; set; } = null;

    // Base armor, magic resist, agility + equipped armor pieces
    public int BaseArmor { get; set; } = baseArmor;
    public int BaseMagicResist { get; set; } = baseMagicResist;
    public int BaseAgility { get; set; } = baseAgility;
    public Item[][]? Inventory { get; set; } = inventory;
    public Item? InvHead { get; set; } = null;
    public Item? InvTorso { get; set; } = null;
    public Item? InvLegs { get; set; } = null;
    public Item? InvFeet { get; set; } = null;

    public int PositionX { get; set; } = positionX;
    public int PositionY { get; set; } = positionY;
    public bool IsWalkable { get; set; } = iswalkable;
    public EntityBehavior Behavior { get; set; } = behavior;
    public bool CanMove { get; set; } = canMove;

    // --- REAL-TIME TIMERS & COOLDOWNS ---
    public double MoveTimer { get; set; } = 0.0;
    public double AttackTimer { get; set; } = 0.0;

    // Higher agility shortens cooldowns (base: 0.55s move, 1.10s attack at 10 AGI)
    public double MoveCooldown => Math.Clamp(0.55 - (TotalAgility - 10) * 0.025, 0.22, 1.10);
    public double AttackCooldown => Math.Clamp(1.10 - (TotalAgility - 10) * 0.035, 0.45, 2.00);

    // --- COMBAT STATS & HELPERS ---

    public bool IsAlive => CurrentHealth > 0;
    public int GetCurrentHealth() => CurrentHealth;

    public double TotalAttackPower => BaseDMG + (InvWeapon?.DamageBonus ?? 0);

    // Physical armor capped at 100 (100 = 100% physical damage reduction)
    public int TotalArmor => Math.Clamp(
        BaseArmor
        + (InvHead?.ArmorBonus ?? 0)
        + (InvTorso?.ArmorBonus ?? 0)
        + (InvLegs?.ArmorBonus ?? 0)
        + (InvFeet?.ArmorBonus ?? 0),
        0, 100);

    // Direct magic resist from runes, enchantments or innate traits
    public int BonusMagicResist => BaseMagicResist
        + (InvHead?.MagicResistBonus ?? 0)
        + (InvTorso?.MagicResistBonus ?? 0)
        + (InvLegs?.MagicResistBonus ?? 0)
        + (InvFeet?.MagicResistBonus ?? 0)
        + (InvWeapon?.MagicResistBonus ?? 0);

    // Magic mitigation is 20% of physical armor + direct magic resist, capped at 100%
    public double TotalMagicResist => Math.Clamp((TotalArmor * 0.20) + BonusMagicResist, 0.0, 100.0);

    // Total agility affecting hit chance, dodge chance and real-time speed
    public int TotalAgility => Math.Max(0,
        BaseAgility
        + (InvHead?.AgilityBonus ?? 0)
        + (InvTorso?.AgilityBonus ?? 0)
        + (InvLegs?.AgilityBonus ?? 0)
        + (InvFeet?.AgilityBonus ?? 0)
        + (InvWeapon?.AgilityBonus ?? 0));

    // Base 75% hit chance, +/- 4% per agility difference, clamped between 25% and 95%
    public double CalculateHitChance(Entity target)
    {
        double chance = 0.75 + (TotalAgility - target.TotalAgility) * 0.04;
        return Math.Clamp(chance, 0.25, 0.95);
    }

    public static double GetAttackMultiplier(AttackType type) => type switch
    {
        AttackType.Melee => 1.0,
        AttackType.Ranged => 0.85,
        AttackType.AreaOfEffect => 0.70,
        _ => 1.0
    };

    // --- HEALING & TAKING DAMAGE ---

    public int Heal(int amount)
    {
        if (!IsAlive || amount <= 0) return 0;
        int before = CurrentHealth;
        CurrentHealth = Math.Min(MaxHealth, CurrentHealth + amount);
        return CurrentHealth - before;
    }

    public int TakeRawDamage(int amount)
    {
        if (!IsAlive || amount <= 0) return 0;
        int actualDamage = Math.Min(CurrentHealth, amount);
        CurrentHealth -= actualDamage;
        return actualDamage;
    }

    // --- UNIVERSAL DAMAGE & ATTACK LOGIC ---

    public CombatLog DealDamage(
        Entity target,
        AttackType attackType,
        Random rnd,
        DamageType damageType = DamageType.Physical,
        double customMultiplier = 1.0)
    {
        // Aggro PassiveAggressive entities even if they dodge the blow
        if (target.Behavior == EntityBehavior.PassiveAggressive)
            target.Behavior = EntityBehavior.Hostile;

        // Agility hit/dodge roll (AreaOfEffect attacks cannot be dodged)
        if (attackType != AttackType.AreaOfEffect && rnd.NextDouble() > CalculateHitChance(target))
        {
            return new CombatLog(
                AttackerName: Name,
                DefenderName: target.Name,
                Type: attackType,
                DmgType: damageType,
                DiceRoll: 0,
                RawDamage: 0,
                MitigationPercent: 0,
                FinalDamage: 0,
                DefenderRemainingHp: target.CurrentHealth,
                IsCritical: false,
                IsKilled: false,
                IsDodged: true
            );
        }

        // 1d6 roll: 1 = fumble (x0.75), 2-5 = normal (x1.0), 6 = crit (x1.5)
        int roll = rnd.Next(1, 7);
        double diceMultiplier = roll switch
        {
            1 => 0.75,
            6 => 1.5,
            _ => 1.0
        };

        double typeMultiplier = GetAttackMultiplier(attackType);
        double rawDamage = TotalAttackPower * typeMultiplier * diceMultiplier * customMultiplier;

        // Percentage mitigation: 100% of Armor for Physical, 20% of Armor (+ runes/enchants) for Magic
        double mitigationPercent = damageType == DamageType.Physical
            ? target.TotalArmor
            : target.TotalMagicResist;

        double remainingFactor = 1.0 - (mitigationPercent / 100.0);
        int mitigatedDamage = (int)Math.Floor(rawDamage * remainingFactor);

        // Ensure at least 1 damage unless target has 100% immunity
        if (mitigationPercent < 100.0 && rawDamage > 0 && mitigatedDamage < 1)
            mitigatedDamage = 1;

        int appliedDamage = target.TakeRawDamage(mitigatedDamage);

        return new CombatLog(
            AttackerName: Name,
            DefenderName: target.Name,
            Type: attackType,
            DmgType: damageType,
            DiceRoll: roll,
            RawDamage: Math.Round(rawDamage, 2),
            MitigationPercent: Math.Round(mitigationPercent, 1),
            FinalDamage: appliedDamage,
            DefenderRemainingHp: target.CurrentHealth,
            IsCritical: roll == 6,
            IsKilled: !target.IsAlive,
            IsDodged: false
        );
    }

    public CombatLog? RangedAttack(Entity target, Map map, int maxRange, Random rnd, DamageType damageType = DamageType.Physical)
    {
        int dist = Math.Abs(target.PositionX - PositionX) + Math.Abs(target.PositionY - PositionY);
        if (dist > maxRange) return null;

        var fov = map.ComputeFieldOfView(PositionX, PositionY, maxRange);
        if (!fov.Contains((target.PositionX, target.PositionY))) return null;

        return DealDamage(target, AttackType.Ranged, rnd, damageType);
    }

    public List<CombatLog> AreaAttack(Map map, int centerX, int centerY, int radius, Random rnd, DamageType damageType = DamageType.Magic, bool includeSelf = false)
    {
        var logs = new List<CombatLog>();
        foreach (var entity in map.Entities.ToList())
        {
            if (!entity.IsAlive) continue;
            if (!includeSelf && entity == this) continue;

            int dx = entity.PositionX - centerX;
            int dy = entity.PositionY - centerY;
            if (dx * dx + dy * dy <= radius * radius)
            {
                logs.Add(DealDamage(entity, AttackType.AreaOfEffect, rnd, damageType));
            }
        }
        return logs;
    }

    // --- MOVEMENT & REAL-TIME AI UPDATE ---

    public bool TryMove(int dx, int dy, Map map, Entity player)
    {
        int targetX = PositionX + dx;
        int targetY = PositionY + dy;

        if (targetX == player.PositionX && targetY == player.PositionY)
            return false;

        if (!map.CanPlaceEntity(targetX, targetY))
            return false;

        PositionX = targetX;
        PositionY = targetY;
        return true;
    }

    // Real-time update called every frame with elapsed deltaTime in seconds
    public string? UpdateRealTime(double deltaTime, Map map, Entity player, Random rnd)
    {
        if (!CanMove || !IsAlive) return null;

        if (MoveTimer > 0) MoveTimer -= deltaTime;
        if (AttackTimer > 0) AttackTimer -= deltaTime;

        int distX = player.PositionX - PositionX;
        int distY = player.PositionY - PositionY;
        int manhattanDist = Math.Abs(distX) + Math.Abs(distY);

        switch (Behavior)
        {
            case EntityBehavior.Hostile:
                // Attack player in melee range when AttackTimer reaches 0
                if (manhattanDist == 1)
                {
                    if (AttackTimer <= 0)
                    {
                        AttackTimer = AttackCooldown;
                        // Small move delay after attacking so enemy doesn't teleport immediately if player steps back
                        MoveTimer = Math.Max(MoveTimer, MoveCooldown * 0.5);

                        var log = DealDamage(player, AttackType.Melee, rnd, DamageType.Physical);
                        if (log.IsDodged)
                            return $"{Name} atakuje, ale robisz UNIK!";

                        string critText = log.IsCritical ? " [KRYTYK!]" : "";
                        return $"{Name} zadaje Ci {log.FinalDamage} obr.{critText} (k6:{log.DiceRoll})";
                    }
                    return null;
                }

                // Chase player when MoveTimer reaches 0
                if (MoveTimer <= 0)
                {
                    MoveTimer = MoveCooldown;

                    if (manhattanDist <= 6)
                    {
                        int stepX = Math.Sign(distX);
                        int stepY = Math.Sign(distY);

                        if (Math.Abs(distX) >= Math.Abs(distY))
                        {
                            if (stepX != 0 && TryMove(stepX, 0, map, player)) return null;
                            if (stepY != 0 && TryMove(0, stepY, map, player)) return null;
                        }
                        else
                        {
                            if (stepY != 0 && TryMove(0, stepY, map, player)) return null;
                            if (stepX != 0 && TryMove(stepX, 0, map, player)) return null;
                        }
                    }
                    else if (rnd.NextDouble() < 0.5)
                    {
                        WanderRandomly(map, player, rnd);
                    }
                }
                break;

            case EntityBehavior.Neutral:
            case EntityBehavior.PassiveAggressive:
                if (MoveTimer <= 0)
                {
                    MoveTimer = MoveCooldown * 1.4;
                    if (rnd.NextDouble() < 0.4)
                        WanderRandomly(map, player, rnd);
                }
                break;

            case EntityBehavior.Friendly:
                if (MoveTimer <= 0)
                {
                    MoveTimer = MoveCooldown * 1.8;
                    if (rnd.NextDouble() < 0.25)
                        WanderRandomly(map, player, rnd);
                }
                break;
        }

        return null;
    }

    private void WanderRandomly(Map map, Entity player, Random rnd)
    {
        int[] dx = [0, 0, -1, 1];
        int[] dy = [-1, 1, 0, 0];
        int dir = rnd.Next(4);
        TryMove(dx[dir], dy[dir], map, player);
    }
}