using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.JSInterop;

namespace Haversack.Shared;

/// <summary>Remembers a tool's inputs in the browser's local storage.</summary>
public class BrowserStorage(IJSRuntime js)
{
    // Blazor WebAssembly always runs in-process, so storage can be read before the first render.
    private readonly IJSInProcessRuntime _js = (IJSInProcessRuntime)js;

    public T Load<T>(string key, JsonTypeInfo<T> type) where T : class, new()
    {
        try
        {
            var json = _js.Invoke<string?>("localStorage.getItem", key);
            return json is null ? new() : JsonSerializer.Deserialize(json, type) ?? new();
        }
        catch (Exception e) when (e is JsonException or JSException)
        {
            // Corrupted or blocked storage: start with empty inputs.
            return new();
        }
    }

    public void Save<T>(string key, T value, JsonTypeInfo<T> type) where T : class
    {
        try
        {
            _js.InvokeVoid("localStorage.setItem", key, JsonSerializer.Serialize(value, type));
        }
        catch (JSException)
        {
            // Storage is blocked or full; the tool still works, it just won't remember.
        }
    }
}
