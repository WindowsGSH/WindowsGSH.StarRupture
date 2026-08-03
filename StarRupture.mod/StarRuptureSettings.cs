using System.Text.Json;
using System.Text.Json.Nodes;
using WindowsGSH.Core.Modules;
using WindowsGSH.Core.Servers;

namespace WindowsGSH.Modules.StarRupture;

internal static class StarRuptureSettings
{
    public static async Task<IReadOnlyDictionary<string, object?>> ReadAsync(string installPath, CancellationToken cancellationToken)
    {
        var path = Path.Combine(installPath, "DSSettings.txt");
        if (!File.Exists(path)) return new Dictionary<string, object?>();
        await using var stream = File.OpenRead(path);
        var root = await JsonNode.ParseAsync(stream, cancellationToken: cancellationToken) as JsonObject;
        if (root is null) return new Dictionary<string, object?>();
        var values = new Dictionary<string, object?>();
        Copy(root, "SessionName", values, "server.sessionName");
        Copy(root, "SaveGameName", values, "server.saveGameName");
        CopyBool(root, "LoadSavedGame", values, "server.loadSavedGame");
        CopyInt(root, "SaveGameInterval", values, "server.saveInterval");
        return values;
    }

    public static async Task WriteAsync(ServerInstance instance, CancellationToken cancellationToken)
    {
        var path = Path.Combine(instance.InstallPath, "DSSettings.txt");
        var root = await LoadAsync(path, cancellationToken);
        root["SessionName"] = Get(instance, "server.sessionName", "StarRuptureServer");
        root["SaveGameName"] = SafeFile(Get(instance, "server.saveGameName", "AutoSave0.sav"));
        var load = GetBool(instance, "server.loadSavedGame", true);
        root["LoadSavedGame"] = load.ToString().ToLowerInvariant();
        root["StartNewGame"] = (!load).ToString().ToLowerInvariant();
        root["SaveGameInterval"] = GetInt(instance, "server.saveInterval", 300, 30, 86400).ToString();
        await File.WriteAllTextAsync(path, root.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine, cancellationToken);
    }

    private static async Task<JsonObject> LoadAsync(string path, CancellationToken cancellationToken)
    { if (!File.Exists(path)) return new JsonObject(); await using var stream = File.OpenRead(path); return await JsonNode.ParseAsync(stream, cancellationToken: cancellationToken) as JsonObject ?? new JsonObject(); }
    private static void Copy(JsonObject source, string sourceKey, IDictionary<string, object?> target, string targetKey) { if (source[sourceKey] is JsonValue value && value.TryGetValue<string>(out var parsed)) target[targetKey] = parsed; }
    private static void CopyBool(JsonObject source, string sourceKey, IDictionary<string, object?> target, string targetKey) { if (source[sourceKey] is JsonValue value && value.TryGetValue<string>(out var parsed) && bool.TryParse(parsed, out var result)) target[targetKey] = result; }
    private static void CopyInt(JsonObject source, string sourceKey, IDictionary<string, object?> target, string targetKey) { if (source[sourceKey] is JsonValue value && value.TryGetValue<string>(out var parsed) && int.TryParse(parsed, out var result)) target[targetKey] = result; }
    private static string Get(ServerInstance instance, string key, string fallback) => instance.Settings.TryGetValue(key, out var value) && value is not null ? value.ToString()!.Trim() : fallback;
    private static bool GetBool(ServerInstance instance, string key, bool fallback) => bool.TryParse(Get(instance, key, fallback.ToString()), out var value) ? value : fallback;
    private static int GetInt(ServerInstance instance, string key, int fallback, int min, int max) => int.TryParse(Get(instance, key, fallback.ToString()), out var value) && value >= min && value <= max ? value : fallback;
    private static string SafeFile(string value) => Path.GetFileName(value) == value && !string.IsNullOrWhiteSpace(value) ? value : throw new InvalidDataException("Save file name is invalid.");
}
