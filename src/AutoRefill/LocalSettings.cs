using System.Text.Json;

namespace AutoRefill;

/// <summary>Machine-specific folders (<c>local.settings.json</c>, not versioned); every one can be overridden on the command line.</summary>
/// <param name="GameDir">Dumped game folder (holds <c>dvdroot_ps4</c>) that bbport plays.</param>
/// <param name="BbportDir">bbport's folder (holds <c>Bloodborne.exe</c> and <c>mods</c>).</param>
/// <param name="Shadps4GameDir">Game folder shadPS4 plays, when it is not <paramref name="GameDir"/>.</param>
internal sealed record LocalSettings(string? GameDir, string? BbportDir, string? Shadps4GameDir)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    public static LocalSettings Load(string path)
    {
        if (!File.Exists(path))
        {
            return new LocalSettings(null, null, null);
        }

        try
        {
            return JsonSerializer.Deserialize<LocalSettings>(File.ReadAllText(path), Options) ?? new LocalSettings(null, null, null);
        }
        catch (JsonException error)
        {
            throw new ModException($"{path} illisible : {error.Message}", error);
        }
    }
}
