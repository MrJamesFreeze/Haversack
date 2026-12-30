using System.Text.Json.Serialization;

namespace Haversack.Tools.AverageValue;

/// <summary>Average Value inputs. Null means the field is empty.</summary>
public class AverageValueState
{
    public int? DiceCount { get; set; }
    public int DieSize { get; set; } = 6;
    public int? Modifier { get; set; }
}

[JsonSerializable(typeof(AverageValueState))]
internal partial class AverageValueJsonContext : JsonSerializerContext;
