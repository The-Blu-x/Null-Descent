namespace NullDescent;
using System.Text;

public static class CombatTester
{
    // Creates a fresh copy of an entity template so simulations don't overwrite original stats
    private static Entity CloneEntity(Entity template)
    {
        var clone = new Entity(
            template.Id,
            template.Name,
            template.Symbol,
            template.DefaultHealth,
            template.DefaultHealth,
            template.BaseDMG,
            null,
            0, 0,
            template.IsWalkable,
            template.Behavior,
            template.CanMove,
            template.BaseArmor,
            template.BaseMagicResist,
            template.BaseAgility,
            template.Level,
            template.ChallengeTier,
            template.XpReward,
            template.MinFloor,
            template.MaxFloor
        );

        clone.Attributes = template.Attributes.Clone();
        clone.BonusMaxHealth = template.BonusMaxHealth;
        clone.CurrentHealth = clone.MaxHealth;
        clone.InvWeapon = template.InvWeapon;
        clone.InvHead = template.InvHead;
        clone.InvTorso = template.InvTorso;
        clone.InvLegs = template.InvLegs;
        clone.InvFeet = template.InvFeet;
        return clone;
    }

    // Showcases basic entity combat methods: HP check, healing, physical vs magic armor mitigation
    public static string RunUnitShowcase(Random rnd)
    {
        StringBuilder sb = new();
        sb.AppendLine("=== TEST JEDNOSTKOWY MECHANIK ISTOTY ===");

        Entity hero = new(1, "Wojownik", '@', 30, 30, 5, null, baseArmor: 20);
        hero.InvWeapon = new Item(10, "Krotki Miecz", '/', 0, 0, true, "Weapon") { Stats = "DMG:3" };

        // Armored knight with 50 physical armor (10% base magic resist) + runic chestplate (+25% magic resist)
        Entity knight = new(2, "Runiczny Rycerz", 'K', 40, 40, 6, null, baseArmor: 50, level: 5, challengeTier: 4, xpReward: 180);
        knight.InvTorso = new Item(11, "Zbroja z Runami", '[', 0, 0, true, "Armor") { Stats = "ARM:10;MR:25" };

        sb.AppendLine($"1. {hero.Name} [Lv.{hero.Level}]: HP={hero.GetCurrentHealth()}/{hero.MaxHealth}, ATK={hero.TotalAttackPower:F1}, ARM={hero.TotalArmor}%, MR={hero.TotalMagicResist:F0}%, CRIT={hero.TotalCritChance * 100:F0}%");
        sb.AppendLine($"   {knight.Name} [Lv.{knight.Level} | {knight.TierLabel}]: HP={knight.GetCurrentHealth()}/{knight.MaxHealth}, ATK={knight.TotalAttackPower:F1}, ARM={knight.TotalArmor}%, MR={knight.TotalMagicResist:F0}%");

        // Physical attack test
        var physLog = hero.DealDamage(knight, AttackType.Melee, rnd, DamageType.Physical);
        sb.AppendLine($"2. Atak FIZYCZNY: Surowe={physLog.RawDamage}, Redukcja={physLog.MitigationPercent}%, Zadano={physLog.FinalDamage} -> HP celu: {knight.GetCurrentHealth()}");

        // Magic attack test
        var magLog = hero.DealDamage(knight, AttackType.Ranged, rnd, DamageType.Magic);
        sb.AppendLine($"3. Atak MAGICZNY: Surowe={magLog.RawDamage}, Redukcja={magLog.MitigationPercent}%, Zadano={magLog.FinalDamage} -> HP celu: {knight.GetCurrentHealth()}");

        // Direct damage and healing test
        int dmgTaken = hero.TakeRawDamage(12);
        sb.AppendLine($"4. Ranienie (pulapka 12): {hero.Name} stracil {dmgTaken} HP -> HP: {hero.GetCurrentHealth()}/{hero.MaxHealth}");

        int healed = hero.Heal(8);
        sb.AppendLine($"5. Leczenie (mikstura +8): {hero.Name} uleczyl {healed} HP -> HP: {hero.GetCurrentHealth()}/{hero.MaxHealth}");

        return sb.ToString();
    }

    // Simulates a single 1v1 turn-based duel and logs every exchange
    public static string SimulateSingleDuelReport(Entity templateA, Entity templateB, Random rnd)
    {
        Entity a = CloneEntity(templateA);
        Entity b = CloneEntity(templateB);

        StringBuilder sb = new();
        sb.AppendLine($"=== RAPORT POJEDYNCZEJ WALKI: {a.Name} [Lv.{a.Level}] vs {b.Name} [Lv.{b.Level} | {b.TierLabel}] ===");
        sb.AppendLine($"{a.Name}: HP {a.MaxHealth}, ATK {a.TotalAttackPower:F1}, ARM {a.TotalArmor}%, AGI {a.TotalAgility}, CRIT {a.TotalCritChance * 100:F0}% (Trafienie: {a.CalculateHitChance(b) * 100:F0}%)");
        sb.AppendLine($"{b.Name}: HP {b.MaxHealth}, ATK {b.TotalAttackPower:F1}, ARM {b.TotalArmor}%, AGI {b.TotalAgility}, CRIT {b.TotalCritChance * 100:F0}% (Trafienie: {b.CalculateHitChance(a) * 100:F0}%)");
        sb.AppendLine("--------------------------------------------------");

        int turn = 0;
        while (a.IsAlive && b.IsAlive && turn < 500)
        {
            turn++;
            var logA = a.DealDamage(b, AttackType.Melee, rnd, DamageType.Physical);
            if (logA.IsDodged)
                sb.AppendLine($"Tura {turn} [A]: {a.Name} pudluje! {b.Name} wykonuje UNIK.");
            else
                sb.AppendLine($"Tura {turn} [A]: {a.Name} (k6={logA.DiceRoll}{(logA.IsCritical ? " CRIT" : "")}) zadaje {logA.FinalDamage} obr. (red. {logA.MitigationPercent}%) -> {b.Name} HP: {b.CurrentHealth}/{b.MaxHealth}");

            if (!b.IsAlive) break;

            var logB = b.DealDamage(a, AttackType.Melee, rnd, DamageType.Physical);
            if (logB.IsDodged)
                sb.AppendLine($"Tura {turn} [B]: {b.Name} pudluje! {a.Name} wykonuje UNIK.");
            else
                sb.AppendLine($"Tura {turn} [B]: {b.Name} (k6={logB.DiceRoll}{(logB.IsCritical ? " CRIT" : "")}) zadaje {logB.FinalDamage} obr. (red. {logB.MitigationPercent}%) -> {a.Name} HP: {a.CurrentHealth}/{a.MaxHealth}");
        }

        string winner = a.IsAlive ? a.Name : (b.IsAlive ? b.Name : "Remis (limit tur)");
        sb.AppendLine("--------------------------------------------------");
        sb.AppendLine($"ZWYCIEZCA: {winner} | Liczba tur: {turn}");
        return sb.ToString();
    }

    // Repeats a battle N times and summarizes wins, losses and turn counts
    public static string SimulateBatchBattles(Entity templateA, Entity templateB, int iterations, Random rnd)
    {
        int winsA = 0;
        int winsB = 0;
        int draws = 0;
        long totalTurns = 0;
        int minTurns = int.MaxValue;
        int maxTurns = 0;

        for (int i = 0; i < iterations; i++)
        {
            Entity a = CloneEntity(templateA);
            Entity b = CloneEntity(templateB);
            int turns = 0;

            while (a.IsAlive && b.IsAlive && turns < 1000)
            {
                turns++;
                a.DealDamage(b, AttackType.Melee, rnd, DamageType.Physical);
                if (!b.IsAlive) break;
                b.DealDamage(a, AttackType.Melee, rnd, DamageType.Physical);
            }

            totalTurns += turns;
            if (turns < minTurns) minTurns = turns;
            if (turns > maxTurns) maxTurns = turns;

            if (a.IsAlive && !b.IsAlive) winsA++;
            else if (b.IsAlive && !a.IsAlive) winsB++;
            else draws++;
        }

        double winRateA = (double)winsA / iterations * 100.0;
        double winRateB = (double)winsB / iterations * 100.0;
        double avgTurns = (double)totalTurns / iterations;

        StringBuilder sb = new();
        sb.AppendLine($"=== SYMULACJA {iterations} WALK ===");
        sb.AppendLine($"Walczacy 1: {templateA.Name} [Lv.{templateA.Level}] (HP: {templateA.MaxHealth}, ATK: {templateA.TotalAttackPower:F1}, ARM: {templateA.TotalArmor}%, AGI: {templateA.TotalAgility}, CRIT: {templateA.TotalCritChance * 100:F0}%)");
        sb.AppendLine($"Walczacy 2: {templateB.Name} [Lv.{templateB.Level} | {templateB.TierLabel}] (HP: {templateB.MaxHealth}, ATK: {templateB.TotalAttackPower:F1}, ARM: {templateB.TotalArmor}%, AGI: {templateB.TotalAgility}, CRIT: {templateB.TotalCritChance * 100:F0}%)");
        sb.AppendLine("------------------------------------------");
        sb.AppendLine($"{templateA.Name}:");
        sb.AppendLine($"  Wygrane:   {winsA} ({winRateA:F2}%)");
        sb.AppendLine($"  Przegrane: {winsB + draws}");
        sb.AppendLine($"{templateB.Name}:");
        sb.AppendLine($"  Wygrane:   {winsB} ({winRateB:F2}%)");
        sb.AppendLine($"  Przegrane: {winsA + draws}");
        if (draws > 0) sb.AppendLine($"Remisy (limit tur): {draws}");
        sb.AppendLine("------------------------------------------");
        sb.AppendLine($"Laczna liczba tur:  {totalTurns}");
        sb.AppendLine($"Srednia liczba tur: {avgTurns:F2} (Min: {minTurns}, Max: {maxTurns})");
        sb.AppendLine("==========================================");

        return sb.ToString();
    }
}