using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components;

namespace Haversack.Shared;

/// <summary>Whether measures are typed in metric or imperial units. Shared by all fields and remembered.</summary>
public class InputUnits(BrowserStorage storage)
{
    private const string StorageKey = "haversack.input-units";

    private readonly InputUnitsChoice _choice = storage.Load(StorageKey, InputUnitsJsonContext.Default.InputUnitsChoice);

    public event Action? Changed;

    public bool IsMetric => _choice.Metric;

    public void Swap()
    {
        _choice.Metric = !_choice.Metric;
        storage.Save(StorageKey, _choice, InputUnitsJsonContext.Default.InputUnitsChoice);
        Changed?.Invoke();
    }
}

internal class InputUnitsChoice
{
    public bool Metric { get; set; }
}

[JsonSerializable(typeof(InputUnitsChoice))]
internal partial class InputUnitsJsonContext : JsonSerializerContext;

/// <summary>Base for fields that render again when the units are swapped in any of them.</summary>
public abstract class UnitAwareField : ComponentBase, IDisposable
{
    [Inject] protected InputUnits InputUnits { get; set; } = default!;

    protected override void OnInitialized() => InputUnits.Changed += StateHasChanged;

    public void Dispose()
    {
        InputUnits.Changed -= StateHasChanged;
        GC.SuppressFinalize(this);
    }
}
