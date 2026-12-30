using System.Text.Json.Serialization;

namespace Haversack.Tools.Travel;

/// <summary>Travel inputs. Null means the field is empty.</summary>
public class TravelState
{
    public int? Hours { get; set; }
    public int? Miles { get; set; }
    public int? Kilometers { get; set; }

    /// <summary>5.5e only.</summary>
    public Terrain Terrain { get; set; } = Terrain.Grassland;

    /// <summary>5.5e only.</summary>
    public bool GoodRoad { get; set; }

    /// <summary>5e only.</summary>
    public bool DifficultTerrain { get; set; }
}

[JsonSerializable(typeof(TravelState))]
internal partial class TravelJsonContext : JsonSerializerContext;
