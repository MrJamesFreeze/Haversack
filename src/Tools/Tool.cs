namespace Haversack.Tools;

/// <summary>An entry in the tool switcher. Path is relative to the app's base address.</summary>
public record Tool(string Path, string Name)
{
    public static readonly IReadOnlyList<Tool> All =
    [
        new("", "Calculator"),
        new("average-value", "Average Value"),
        new("travel", "Travel"),
        new("concentration", "Concentration"),
        new("food-and-water", "Food & Water"),
        new("encounters", "Encounters")
    ];
}
