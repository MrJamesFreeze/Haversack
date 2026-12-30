namespace Haversack.Tools.Encounters;

/// <summary>5.5e encounter building tables. The 5e SRD has no counterpart.</summary>
public static class EncounterRules
{
    /// <summary>XP budget per character for a party of the given level (index 0 is level 1).</summary>
    private static readonly (int Low, int Moderate, int High)[] Budgets =
    [
        (50, 75, 100),
        (100, 150, 200),
        (150, 225, 400),
        (250, 375, 500),
        (500, 750, 1_100),
        (600, 1_000, 1_400),
        (750, 1_300, 1_700),
        (1_000, 1_700, 2_100),
        (1_300, 2_000, 2_600),
        (1_600, 2_300, 3_100),
        (1_900, 2_900, 4_100),
        (2_200, 3_700, 4_700),
        (2_600, 4_200, 5_400),
        (2_900, 4_900, 6_200),
        (3_300, 5_400, 7_800),
        (3_800, 6_100, 9_800),
        (4_500, 7_200, 11_700),
        (5_000, 8_700, 14_200),
        (5_500, 10_700, 17_200),
        (6_400, 13_200, 22_000)
    ];

    private static readonly (string Name, double Value, int Xp)[] Ratings =
    [
        ("0", 0, 10), ("1/8", 0.125, 25), ("1/4", 0.25, 50), ("1/2", 0.5, 100),
        ("1", 1, 200), ("2", 2, 450), ("3", 3, 700), ("4", 4, 1_100), ("5", 5, 1_800),
        ("6", 6, 2_300), ("7", 7, 2_900), ("8", 8, 3_900), ("9", 9, 5_000), ("10", 10, 5_900),
        ("11", 11, 7_200), ("12", 12, 8_400), ("13", 13, 10_000), ("14", 14, 11_500), ("15", 15, 13_000),
        ("16", 16, 15_000), ("17", 17, 18_000), ("18", 18, 20_000), ("19", 19, 22_000), ("20", 20, 25_000),
        ("21", 21, 33_000), ("22", 22, 41_000), ("23", 23, 50_000), ("24", 24, 62_000), ("25", 25, 75_000),
        ("26", 26, 90_000), ("27", 27, 105_000), ("28", 28, 120_000), ("29", 29, 135_000), ("30", 30, 155_000)
    ];

    public static int MaxLevel => Budgets.Length;

    /// <summary>All challenge ratings, from 0 to 30.</summary>
    public static IReadOnlyList<string> ChallengeRatings { get; } = [.. Ratings.Select(r => r.Name)];

    public static int Xp(string challengeRating) => Find(challengeRating).Xp;

    public static double RatingValue(string challengeRating) => Find(challengeRating).Value;

    public static (int Low, int Moderate, int High) PartyBudget(int characters, int level)
    {
        var (low, moderate, high) = Budgets[level - 1];
        return (low * characters, moderate * characters, high * characters);
    }

    private static (string Name, double Value, int Xp) Find(string challengeRating) =>
        Ratings.FirstOrDefault(r => r.Name == challengeRating, Ratings[0]);
}
