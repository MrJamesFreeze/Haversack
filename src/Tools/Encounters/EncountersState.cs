using System.Text.Json.Serialization;

namespace Haversack.Tools.Encounters;

/// <summary>Encounter inputs. Null means the field is empty.</summary>
public class EncountersState
{
    public int? Characters { get; set; }
    public int? Level { get; set; }
    public List<MonsterGroup> Monsters { get; set; } = [new()];
}

/// <summary>Monsters that share a challenge rating.</summary>
public class MonsterGroup
{
    public int? Count { get; set; }
    public string ChallengeRating { get; set; } = "1";
}

[JsonSerializable(typeof(EncountersState))]
internal partial class EncountersJsonContext : JsonSerializerContext;
