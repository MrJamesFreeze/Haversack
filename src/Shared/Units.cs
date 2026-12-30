namespace Haversack.Shared;

/// <summary>Formats the rules' imperial values and their metric equivalents.</summary>
public static class Units
{
    public const double MetersPerFoot = 0.3048;
    public const double KilometersPerMile = 1.609344;

    public static string Feet(double feet) => Format(feet, "ft");
    public static string Meters(double feet) => Format(feet * MetersPerFoot, "m");

    public static string Miles(double miles) => Format(miles, miles == 1 ? "mile" : "miles");
    public static string Kilometers(double miles) => Format(miles * KilometersPerMile, "km");

    public static string Pounds(double pounds) => Format(pounds, "lb");
    public static string Kilograms(double pounds) => Format(pounds * 0.45359237, "kg");

    public static string Gallons(double gallons) => Format(gallons, "gal");
    public static string Liters(double gallons) => Format(gallons * 3.785411784, "l");

    private static string Format(double value, string unit) =>
        $"{Math.Round(value, 1, MidpointRounding.AwayFromZero):#,0.#} {unit}";
}
