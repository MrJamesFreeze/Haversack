using System.Text.Json.Serialization;

namespace Haversack.Shared;

[JsonConverter(typeof(JsonStringEnumConverter<RuleSet>))]
public enum RuleSet
{
    /// <summary>5.5e, SRD 5.2.1.</summary>
    Revised,

    /// <summary>5e, SRD 5.1.</summary>
    Original
}

/// <summary>The rule set picked by the user. Shared by all tools.</summary>
public class RuleSetState(BrowserStorage storage)
{
    private const string StorageKey = "haversack.rule-set";

    private readonly RuleSetChoice _choice = storage.Load(StorageKey, RuleSetJsonContext.Default.RuleSetChoice);

    public bool IsRevised => Current == RuleSet.Revised;

    public RuleSet Current
    {
        get => _choice.RuleSet;
        set
        {
            _choice.RuleSet = value;
            storage.Save(StorageKey, _choice, RuleSetJsonContext.Default.RuleSetChoice);
        }
    }
}

internal class RuleSetChoice
{
    public RuleSet RuleSet { get; set; }
}

[JsonSerializable(typeof(RuleSetChoice))]
internal partial class RuleSetJsonContext : JsonSerializerContext;
