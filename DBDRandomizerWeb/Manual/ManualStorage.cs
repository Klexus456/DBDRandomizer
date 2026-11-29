using System.Text.Json;
using Microsoft.JSInterop;

namespace DBDRandomizerWeb.Manual;

// Guardado local del modo manual. Usa una clave distinta a la del
// randomizador principal, así los datos nunca se mezclan.
public class ManualStorage
{
    private const string Key = "dbd-manual-randomizer-config";

    private readonly IJSRuntime _js;

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public ManualStorage(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<ManualConfig> Load()
    {
        string? json = await _js.InvokeAsync<string?>("localStorageService.load", Key);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new ManualConfig();
        }

        try
        {
            return FromJson(json);
        }
        catch (JsonException)
        {
            return new ManualConfig();
        }
    }

    public async Task Save(ManualConfig config) =>
        await _js.InvokeVoidAsync("localStorageService.save", Key, ToJson(config));

    public static string ToJson(ManualConfig config) =>
        JsonSerializer.Serialize(config, Options);

    // Lanza JsonException si el texto no es una configuración válida.
    public static ManualConfig FromJson(string json)
    {
        using JsonDocument document = JsonDocument.Parse(json);

        if (document.RootElement.ValueKind != JsonValueKind.Object ||
            !document.RootElement.EnumerateObject().Any(p =>
                p.Name.Equals(nameof(ManualConfig.Survivor), StringComparison.OrdinalIgnoreCase)))
        {
            throw new JsonException("No es una configuración del modo manual.");
        }

        ManualConfig config = JsonSerializer.Deserialize<ManualConfig>(json, Options)!;
        config.Normalize();
        return config;
    }
}
