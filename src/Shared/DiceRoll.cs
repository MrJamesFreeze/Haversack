namespace Haversack.Shared;

/// <summary>A roll such as 2d6 + 3.</summary>
public readonly record struct DiceRoll(int Count, int Die, int Modifier)
{
    public int Min => Count + Modifier;

    public int Average => (int)Math.Round(Count * (1 + Die) / 2.0 + Modifier, MidpointRounding.AwayFromZero);

    public int Max => Count * Die + Modifier;
}
