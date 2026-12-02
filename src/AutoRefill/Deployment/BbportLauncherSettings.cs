using System.Text.Json;

namespace AutoRefill.Deployment;

/// <summary>
/// What bbport's launcher saved (<c>%APPDATA%\bbport-launcher\settings.json</c>): the game it plays and its mods folder
/// (empty: <c>&lt;bbport&gt;\mods</c>). Read only; a missing or unreadable file means the launcher's defaults.
/// </summary>
internal sealed record BbportLauncherSettings(string? GameDir, string? ModsDir, bool ModsEnabled)
{
    public static string DefaultPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "bbport-launcher", "settings.json");

    public static BbportLauncherSettings Defaults { get; } = new(null, null, ModsEnabled: true);

    public static BbportLauncherSettings Load(string path)
    {
        if (!File.Exists(path))
        {
            return Defaults;
        }

        try
        {
            using var json = JsonDocument.Parse(File.ReadAllText(path));
            var root = json.RootElement;
            return new BbportLauncherSettings(
                Text(root, "game_dir"),
                Text(root, "mods_dir"),
                !root.TryGetProperty("mods_enabled", out var enabled) || enabled.ValueKind != JsonValueKind.False);
        }
        catch (JsonException)
        {
            return Defaults;
        }
    }

    /// <summary>The folder bbport loads mods from.</summary>
    public string ModsFolder(string bbportDir) => ModsDir ?? Path.Combine(bbportDir, "mods");

    private static string? Text(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String && value.GetString() is { Length: > 0 } text
            ? text
            : null;
}
