namespace Haversack.Tools.Calculator;

/// <summary>Pure rule formulas, kept free of any UI.</summary>
public static class Rules
{
    private const double MetersPerFoot = 0.3048;

    /// <summary>10 rounds per minute, so a creature takes 10 turns per minute.</summary>
    private const int TurnsPerMinute = 10;

    public static int Modifier(int score) => (int)Math.Floor((score - 10) / 2.0);

    public static double HighJumpFeet(int strength) => Math.Max(0, 3 + Modifier(strength));

    public static double LongJumpFeet(int strength) => Math.Max(0, strength);

    public static double Meters(double feet) =>
        Math.Round(feet * MetersPerFoot, 1, MidpointRounding.AwayFromZero);

    /// <summary>How long a creature can hold its breath: 1 + CON modifier minutes, at least 30 seconds.</summary>
    public static (string Time, int Turns) HoldBreath(int constitution)
    {
        var minutes = 1 + Modifier(constitution);
        return minutes < 1
            ? ("30 seconds", 5)
            : (minutes == 1 ? "1 minute" : $"{minutes} minutes", minutes * TurnsPerMinute);
    }

    public static (int Min, int Average, int Max) Roll(int count, int die, int modifier) =>
    (
        count + modifier,
        (int)Math.Round(count * (1 + die) / 2.0 + modifier, MidpointRounding.AwayFromZero),
        count * die + modifier
    );
}
