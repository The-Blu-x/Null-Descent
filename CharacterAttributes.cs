namespace NullDescent;

public sealed class CharacterAttributes
{
    public int Vitality { get; set; } = 10;      // -> +4 MaxHealth per point above 10
    public int Intelligence { get; set; } = 10;  // -> +1 FOV radius per 4 points above 10, Mana pool
    public int Endurance { get; set; } = 10;     // -> +1% BaseArmor per 2 points above 10, Stamina
    public int Strength { get; set; } = 10;      // -> +0.5 BaseDMG per point above 10
    public int Dexterity { get; set; } = 10;     // -> Agility (hit/dodge chance, real-time cooldowns)
    public int Magic { get; set; } = 10;         // -> +1.0 MagicPower per point above 10
    public int Faith { get; set; } = 10;         // -> +2% MagicResist per point above 10 + healing potency
    public int Luck { get; set; } = 10;          // -> +2% critical hit chance (1d6) per point above 10

    public int HealthBonus => (Vitality - 10) * 4;
    public int ArmorBonus => Math.Max(0, (Endurance - 10) / 2);
    public double PhysicalDamageBonus => (Strength - 10) * 0.5;
    public int AgilityBonus => Dexterity - 10;
    public int FovRadiusBonus => Math.Max(0, (Intelligence - 10) / 4);
    public double MagicDamageBonus => (Magic - 10) * 1.0;
    public int MagicResistBonus => Math.Max(0, (Faith - 10) * 2);
    public double HealingMultiplier => 1.0 + Math.Max(0, (Faith - 10) * 0.08);
    public double CritChanceBonus => Math.Clamp((Luck - 10) * 0.02, -0.10, 0.35);

    public CharacterAttributes Clone() => new()
    {
        Vitality = Vitality,
        Intelligence = Intelligence,
        Endurance = Endurance,
        Strength = Strength,
        Dexterity = Dexterity,
        Magic = Magic,
        Faith = Faith,
        Luck = Luck
    };
}