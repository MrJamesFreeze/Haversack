using Haversack.Shared;

namespace Haversack.Tools.Calculator;

/// <summary>Pure rule formulas, kept free of any UI.</summary>
public static class Rules
{
    /// <summary>10 rounds per minute, so a creature takes 10 turns per minute.</summary>
    private const int TurnsPerMinute = 10;

    private const int MaxFallDice = 20;

    public static int Modifier(int score) => (int)Math.Floor((score - 10) / 2.0);

    public static double HighJumpFeet(int strength) => Math.Max(0, 3 + Modifier(strength));

    /// <summary>How high a jumping creature reaches: the jump plus 1½ times its height.</summary>
    public static double ReachFeet(double jumpFeet, double heightFeet) => jumpFeet + 1.5 * heightFeet;

    public static double LongJumpFeet(int strength) => Math.Max(0, strength);

    /// <summary>How long a creature can hold its breath: 1 + CON modifier minutes, at least 30 seconds.</summary>
    public static (string Time, int Turns) HoldBreath(int constitution)
    {
        var minutes = 1 + Modifier(constitution);
        return minutes < 1
            ? ("30 seconds", 5)
            : (minutes == 1 ? "1 minute" : $"{minutes} minutes", minutes * TurnsPerMinute);
    }

    /// <summary>5e only: rounds a creature survives without breath before dropping to 0 hit points.</summary>
    public static int SurviveRounds(int constitution) => Math.Max(1, Modifier(constitution));

    /// <summary>1d6 for every 10 feet fallen, up to 20d6.</summary>
    public static DiceRoll FallDamage(int feet) => new(Math.Min(MaxFallDice, feet / 10), 6, 0);

    /// <summary>Weight in pounds a creature can carry. It can drag, lift, or push twice as much.</summary>
    public static double CarryPounds(int strength, CreatureSize size) => strength * 15 * size switch
    {
        CreatureSize.Tiny => 0.5,
        CreatureSize.Large => 2,
        CreatureSize.Huge => 4,
        CreatureSize.Gargantuan => 8,
        _ => 1
    };

    /// <summary>
    /// 5e variant: a creature is encumbered above 5 × Strength and heavily encumbered above 10 × Strength.
    /// The rule doesn't mention size, so the thresholds scale with carrying capacity (a third and two thirds of it).
    /// </summary>
    public static (double Encumbered, double Heavily) EncumbrancePounds(int strength, CreatureSize size)
    {
        var third = CarryPounds(strength, size) / 3;
        return (third, 2 * third);
    }
}
