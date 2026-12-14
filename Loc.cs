namespace NullDescent;

public enum GameLanguage
{
    PL,
    EN
}

public static class Loc
{
    public static GameLanguage Current { get; set; } = GameLanguage.PL;

    public static bool IsEnglish => Current == GameLanguage.EN;

    public static void Toggle()
    {
        Current = IsEnglish ? GameLanguage.PL : GameLanguage.EN;
    }

    public static string Code => IsEnglish ? "EN" : "PL";

    // Startup language selection screen
    // --- MAIN MENU ---
    public static string MenuSubtitle => IsEnglish
        ? "· Sector Null ·"
        : "· Sektor Null ·";

    public static string MenuNewGame => IsEnglish ? "New Game" : "Nowa gra";

    public static string MenuContinue => IsEnglish ? "Continue [No Save]" : "Kontynuuj [Brak zapisu]";

    public static string MenuLanguage => IsEnglish ? "Language: English (EN)" : "Jezyk: Polski (PL)";

    public static string MenuExit => IsEnglish ? "Exit Game" : "Zamknij gre";

    public static string MenuContinueUnavailable => IsEnglish
        ? "Save system not implemented yet."
        : "System zapisu gry nie jest jeszcze dostepny.";

    public static string MenuControlsHint => IsEnglish
        ? "[W/S / Arrows] Navigate  |  [ENTER] Select  |  [L] Language"
        : "[W/S / Strzalki] Nawigacja  |  [ENTER] Wybierz  |  [L] Jezyk";

    // --- CHALLENGE TIERS (M05) ---
    public static string TierLabel(int tier) => (tier, IsEnglish) switch
    {
        (1, false) => "T1·Słaby",
        (2, false) => "T2·Zwykły",
        (3, false) => "T3·Równy",
        (4, false) => "T4·Elita",
        (5, false) => "T5·Boss",
        (1, true)  => "T1·Weak",
        (2, true)  => "T2·Normal",
        (3, true)  => "T3·Even",
        (4, true)  => "T4·Elite",
        (5, true)  => "T5·Boss",
        _          => $"T{tier}"
    };

    // --- HUD & MICRO-TERMINAL ---
    public static string HudSkillsHint => IsEnglish ? "[C] Stats [L] Lang" : "[C] Cechy [L] Jezyk";
    public static string HudPointsBadge(int pts) => IsEnglish ? $" [+{pts} PTS -> C]" : $" [+{pts} PKT -> C]";
    public static string HudNoEntities => IsEnglish ? "> No entities in field of view..." : "> Brak istot w polu widzenia...";
    public static string HudDetected(string name, char symbol, int level, string tier, int hp, int maxHp, int arm) =>
        IsEnglish
            ? $"> {name} ({symbol}) [Lv.{level} {tier}] | HP {hp}/{maxHp} | ARM:{arm}%"
            : $"> {name} ({symbol}) [Lv.{level} {tier}] | HP {hp}/{maxHp} | ARM:{arm}%";

    // --- GAME LOGS & INTERACTIONS ---
    public static string LogWelcome => IsEnglish
        ? "REAL-TIME active! Move: WASD, turn: Arrows, interact: E, stats: C, lang: L."
        : "Tryb REAL-TIME aktywny! Ruch: WASD, obrot: strzalki, interakcja: E, cechy: C, jezyk: L.";

    public static string LogLangChanged => IsEnglish
        ? "Language switched to English (EN)."
        : "Zmieniono jezyk na Polski (PL).";

    public static string LogFovToggled(bool active) => IsEnglish
        ? $"Field of view (FOV): {(active ? "ENABLED" : "DISABLED")}"
        : $"Pole widzenia (FOV): {(active ? "WLACZONE" : "WYLACZONE")}";

    public static string LogHealed(int amount) => IsEnglish
        ? $"Healed +{amount} HP."
        : $"Uleczono +{amount} HP.";

    public static string LogFriendlyGreeting(string name) => IsEnglish
        ? $"{name}: \"Greetings, traveler!\""
        : $"{name}: \"Witaj wedrowcze!\"";

    public static string LogEnemyDodged(string name) => IsEnglish
        ? $"{name} DODGED your attack!"
        : $"{name} wykonal UNIK!";

    public static string LogPlayerDodged(string name) => IsEnglish
        ? $"{name} attacks, but you DODGE!"
        : $"{name} atakuje, ale robisz UNIK!";

    public static string LogCritTag => IsEnglish ? " [CRIT!]" : " [KRYTYK!]";

    public static string LogPlayerHit(string name, int dmg, string crit, int roll) => IsEnglish
        ? $"You hit {name} for {dmg} dmg{crit} (d6:{roll})"
        : $"Trafiasz {name} za {dmg} obr.{crit} (k6:{roll})";

    public static string LogEnemyHit(string name, int level, int dmg, string crit, int roll) => IsEnglish
        ? $"{name} [Lv.{level}] hits you for {dmg} dmg{crit} (d6:{roll})"
        : $"{name} [Lv.{level}] zadaje Ci {dmg} obr.{crit} (k6:{roll})";

    public static string LogEnemyKilled(string name, long xp, int levelsGained, int newLevel)
    {
        if (IsEnglish)
        {
            string lvl = levelsGained > 0 ? $" [LEVEL UP -> LVL {newLevel}! Press C]" : "";
            return $"You slew {name} (+{xp} XP){lvl}";
        }
        else
        {
            string lvl = levelsGained > 0 ? $" [AWANS NA LVL {newLevel}! Wcisnij C]" : "";
            return $"Zabiles {name} (+{xp} XP){lvl}";
        }
    }

    public static string DoorBlocked => IsEnglish
        ? "Cannot close the door, someone is blocking it!"
        : "Nie mozesz zamknac drzwi, ktos w nich stoi!";

    public static string DoorClosed => IsEnglish ? "Door closed." : "Drzwi zostaly zamkniete.";
    public static string DoorOpened => IsEnglish ? "Door opened." : "Drzwi zostaly otwarte.";

    // --- CHARACTER MENU [C] ---
    public static string CharHeader(int level) => IsEnglish ? $"CHARACTER ATTRIBUTES [LVL {level}]" : $"CECHY POSTACI [LVL {level}]";
    public static string CharUnspent(int pts) => IsEnglish ? $"UNSPENT POINTS: {pts}" : $"PUNKTY DO ROZDANIA: {pts}";
    public static string CharFooter(long xp, long nextXp) => IsEnglish
        ? $"XP: {xp}/{nextXp} | [W/S] Select | [ENTER] +1 pt | [L] Lang | [C/ESC] Back"
        : $"XP: {xp}/{nextXp} | [W/S] Wybierz | [ENTER] +1 pkt | [L] Jezyk | [C/ESC] Wróć";

    public static string[] StatNames => IsEnglish
        ? [
            "Vitality     (VIT)",
            "Intelligence (INT)",
            "Endurance    (END)",
            "Strength     (STR)",
            "Dexterity    (DEX)",
            "Magic        (MAG)",
            "Faith        (FTH)",
            "Luck         (LCK)"
        ]
        : [
            "Żywotność    (VIT)",
            "Inteligencja (INT)",
            "Wytrzymałość (END)",
            "Siła         (STR)",
            "Zręczność    (DEX)",
            "Magia        (MAG)",
            "Wiara        (FTH)",
            "Szczęście    (LCK)"
        ];

    public static string StatEffect(int index, Entity p) => (index, IsEnglish) switch
    {
        (0, false) => $"Max HP: {p.MaxHealth} (+4/pkt)",
        (1, false) => $"FOV: +{p.Attributes.FovRadiusBonus} kratki",
        (2, false) => $"Pancerz: {p.TotalArmor}% (+1%/2pkt)",
        (3, false) => $"Atak Fiz.: {p.TotalAttackPower:F1} (+0.5/pkt)",
        (4, false) => $"Zwinność: {p.TotalAgility} (Unik/CD)",
        (5, false) => $"Atak Mag.: {p.TotalMagicPower:F1} (+1.0/pkt)",
        (6, false) => $"Odp. Mag.: {p.TotalMagicResist:F0}% | Lecz. x{p.Attributes.HealingMultiplier:F2}",
        (7, false) => $"Krytyk (1k6): {p.TotalCritChance * 100:F0}%",

        (0, true)  => $"Max HP: {p.MaxHealth} (+4/pt)",
        (1, true)  => $"FOV: +{p.Attributes.FovRadiusBonus} tiles",
        (2, true)  => $"Armor: {p.TotalArmor}% (+1%/2pts)",
        (3, true)  => $"Phys. ATK: {p.TotalAttackPower:F1} (+0.5/pt)",
        (4, true)  => $"Agility: {p.TotalAgility} (Dodge/CD)",
        (5, true)  => $"Magic ATK: {p.TotalMagicPower:F1} (+1.0/pt)",
        (6, true)  => $"Magic Res.: {p.TotalMagicResist:F0}% | Heal x{p.Attributes.HealingMultiplier:F2}",
        (7, true)  => $"Crit (1d6): {p.TotalCritChance * 100:F0}%",
        _          => string.Empty
    };

    // --- GAME OVER SCREEN ---
    public static string GameOverTitle => IsEnglish
        ? "GAME OVER"
        : "KONIEC GRY";

    public static string GameOverSubtitle => IsEnglish
        ? "Your HP dropped to 0. You perished in the Null Sector."
        : "Twoje HP spadlo do 0. Zginales w Sektorze Null.";

    public static string GameOverStatsHeader => IsEnglish
        ? "RUN SUMMARY"
        : "PODSUMOWANIE RUNU";

    public static string GameOverOptionNewRun => IsEnglish
        ? "New Run [R]"
        : "Nowy run [R]";

    public static string GameOverOptionMainMenu => IsEnglish
        ? "Main Menu [M]"
        : "Menu glowne [M]";

    public static string GameOverOptionQuit => IsEnglish
        ? "Quit Game [ESC]"
        : "Wyjdz z gry [ESC]";

    public static string GameOverControlsHint => IsEnglish
        ? "[W/S / Arrows] Navigate  |  [ENTER] Select  |  [R] New Run  |  [M] Menu  |  [L] Lang"
        : "[W/S / Strzalki] Nawigacja  |  [ENTER] Wybierz  |  [R] Nowy run  |  [M] Menu  |  [L] Jezyk";

    public static string GameOverUnknownKiller => IsEnglish
        ? "Null Sector"
        : "Sektor Null";

    public static (string Label, string Value)[] BuildGameOverRows(Entity player, RunStats stats)
    {
        string timeText = TimeSpan.FromSeconds(Math.Max(0, stats.ElapsedSeconds)).ToString(@"mm\:ss");
        int finalLevel = Math.Max(player.Level, stats.ReachedLevel);
        string killerText = string.IsNullOrWhiteSpace(stats.LastKillerName)
            ? GameOverUnknownKiller
            : stats.LastKillerLevel.HasValue
                ? $"{stats.LastKillerName} [Lv.{stats.LastKillerLevel}]"
                : stats.LastKillerName;

        return IsEnglish
            ? [
                ("Reached Level", $"Lv.{finalLevel}"),
                ("Time Survived", timeText),
                ("Enemies Slain", stats.Kills.ToString()),
                ("XP Gained", stats.TotalXpEarned.ToString()),
                ("Damage Dealt", stats.DamageDealt.ToString()),
                ("Damage Taken", stats.DamageTaken.ToString()),
                ("Critical Hits", stats.CritsLanded.ToString()),
                ("Dodges", stats.DodgesPerformed.ToString()),
                ("Perished By", killerText)
            ]
            : [
                ("Osiagniety poziom", $"Lv.{finalLevel}"),
                ("Czas przezycia", timeText),
                ("Pokonani wrogowie", stats.Kills.ToString()),
                ("Zdobyte XP", stats.TotalXpEarned.ToString()),
                ("Zadane obrazenia", stats.DamageDealt.ToString()),
                ("Otrzymane obrazenia", stats.DamageTaken.ToString()),
                ("Ciosy krytyczne", stats.CritsLanded.ToString()),
                ("Uniki", stats.DodgesPerformed.ToString()),
                ("Przyczyna zgonu", killerText)
            ];
    }
}