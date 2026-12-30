using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;

namespace Haversack.Tools.Calculator;

/// <summary>Calculator inputs, remembered in the browser. Null means the field is empty.</summary>
public class CalculatorState
{
    private const string StorageKey = "haversack.calculator";

    public int? Strength { get; set; }
    public int? Constitution { get; set; }
    public int? DiceCount { get; set; }
    public int DieSize { get; set; } = 6;
    public int? DiceModifier { get; set; }

    public static CalculatorState Load(IJSInProcessRuntime js)
    {
        try
        {
            var json = js.Invoke<string?>("localStorage.getItem", StorageKey);
            return json is null
                ? new()
                : JsonSerializer.Deserialize(json, CalculatorJsonContext.Default.CalculatorState) ?? new();
        }
        catch (Exception e) when (e is JsonException or JSException)
        {
            // Corrupted or blocked storage: start with empty inputs.
            return new();
        }
    }

    public void Save(IJSInProcessRuntime js)
    {
        try
        {
            js.InvokeVoid("localStorage.setItem", StorageKey,
                JsonSerializer.Serialize(this, CalculatorJsonContext.Default.CalculatorState));
        }
        catch (JSException)
        {
            // Storage is blocked or full; the calculator still works, it just won't remember.
        }
    }
}

[JsonSerializable(typeof(CalculatorState))]
internal partial class CalculatorJsonContext : JsonSerializerContext;
