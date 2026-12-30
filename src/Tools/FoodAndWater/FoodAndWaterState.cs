using System.Text.Json.Serialization;
using Haversack.Shared;

namespace Haversack.Tools.FoodAndWater;

/// <summary>Food &amp; Water inputs. Null means the field is empty.</summary>
public class FoodAndWaterState
{
    public int? Creatures { get; set; }
    public int? Days { get; set; }

    /// <summary>5.5e only.</summary>
    public CreatureSize Size { get; set; } = CreatureSize.Medium;

    /// <summary>5e only.</summary>
    public int? Constitution { get; set; }

    /// <summary>5e only.</summary>
    public bool HotWeather { get; set; }
}

[JsonSerializable(typeof(FoodAndWaterState))]
internal partial class FoodAndWaterJsonContext : JsonSerializerContext;
