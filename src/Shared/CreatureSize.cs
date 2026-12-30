using System.Text.Json.Serialization;

namespace Haversack.Shared;

[JsonConverter(typeof(JsonStringEnumConverter<CreatureSize>))]
public enum CreatureSize
{
    Tiny,
    Small,
    Medium,
    Large,
    Huge,
    Gargantuan
}
