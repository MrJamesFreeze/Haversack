using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Components;

namespace Haversack.Shared;

/// <summary>Base for tool pages whose inputs are remembered between visits.</summary>
public abstract class ToolPage<TState> : ComponentBase where TState : class, new()
{
    [Inject] private BrowserStorage Storage { get; set; } = default!;
    [Inject] private RuleSetState RuleSets { get; set; } = default!;

    protected TState State { get; private set; } = new();

    /// <summary>True for 5.5e, false for 5e.</summary>
    protected bool IsRevised => RuleSets.IsRevised;

    protected abstract string StorageKey { get; }
    protected abstract JsonTypeInfo<TState> StateType { get; }

    protected override void OnInitialized() => State = Storage.Load(StorageKey, StateType);

    protected void Update(Action change)
    {
        change();
        Storage.Save(StorageKey, State, StateType);
    }
}
