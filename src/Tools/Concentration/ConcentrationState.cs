using System.Text.Json.Serialization;

namespace Haversack.Tools.Concentration;

/// <summary>Concentration inputs. Null means the field is empty.</summary>
public class ConcentrationState
{
    public int? Damage { get; set; }
    public int? SaveBonus { get; set; }
}

[JsonSerializable(typeof(ConcentrationState))]
internal partial class ConcentrationJsonContext : JsonSerializerContext;
