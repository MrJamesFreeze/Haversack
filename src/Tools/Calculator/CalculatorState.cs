using System.Text.Json.Serialization;
using Haversack.Shared;

namespace Haversack.Tools.Calculator;

/// <summary>Calculator inputs. Null means the field is empty.</summary>
public class CalculatorState
{
    public int? Strength { get; set; }
    public int? Constitution { get; set; }
    public int? HeightFeet { get; set; }
    public int? HeightInches { get; set; }
    public int? HeightCentimeters { get; set; }
    public int? FallFeet { get; set; }
    public int? FallMeters { get; set; }
    public CreatureSize Size { get; set; } = CreatureSize.Medium;

    /// <summary>5e only: show the thresholds of the encumbrance variant.</summary>
    public bool Encumbrance { get; set; }
}

[JsonSerializable(typeof(CalculatorState))]
internal partial class CalculatorJsonContext : JsonSerializerContext;
