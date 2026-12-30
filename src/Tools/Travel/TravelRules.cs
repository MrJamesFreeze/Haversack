using System.Text.Json.Serialization;

namespace Haversack.Tools.Travel;

public enum Pace
{
    Slow,
    Normal,
    Fast
}

[JsonConverter(typeof(JsonStringEnumConverter<Terrain>))]
public enum Terrain
{
    Arctic,
    Coastal,
    Desert,
    Forest,
    Grassland,
    Hill,
    Mountain,
    Swamp,
    Underdark,
    Urban
}

/// <summary>Travel pace formulas. The pace table is the same in both rule sets.</summary>
public static class TravelRules
{
    /// <summary>Travel beyond this many hours a day risks exhaustion.</summary>
    public const int HoursPerDay = 8;

    private static int MilesPerHour(Pace pace) => pace switch { Pace.Slow => 2, Pace.Normal => 3, _ => 4 };

    /// <summary>The table's daily distance, which isn't always 8 times the hourly one.</summary>
    public static int MilesPerDay(Pace pace) => pace switch { Pace.Slow => 18, Pace.Normal => 24, _ => 30 };

    /// <summary>Miles covered in one day of travel. Hours beyond the eighth count at the hourly rate.</summary>
    public static double Distance(Pace pace, int hours, bool halved)
    {
        var miles = hours < HoursPerDay
            ? Math.Min(hours * MilesPerHour(pace), MilesPerDay(pace))
            : MilesPerDay(pace) + (hours - HoursPerDay) * MilesPerHour(pace);
        return halved ? miles / 2.0 : miles;
    }

    /// <summary>Time to cover a distance: full 8-hour days, then the rest at the hourly rate.</summary>
    public static (int Days, TimeSpan Remainder) Time(Pace pace, int miles, bool halved)
    {
        // Half speed takes as long as covering twice the distance.
        var effective = halved ? miles * 2 : miles;
        var days = Math.DivRem(effective, MilesPerDay(pace), out var rest);
        return (days, TimeSpan.FromMinutes(Math.Min(rest * 60 / MilesPerHour(pace), HoursPerDay * 60)));
    }

    /// <summary>5.5e only: the fastest pace the terrain allows. A good road raises it by one step.</summary>
    public static Pace MaxPace(Terrain terrain, bool goodRoad)
    {
        var pace = terrain switch
        {
            Terrain.Arctic or Terrain.Grassland => Pace.Fast,
            Terrain.Mountain or Terrain.Swamp => Pace.Slow,
            _ => Pace.Normal
        };
        return goodRoad && pace < Pace.Fast ? pace + 1 : pace;
    }
}
