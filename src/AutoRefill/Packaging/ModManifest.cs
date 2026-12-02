using System.Text.Json;

namespace AutoRefill.Packaging;

/// <summary>A game file the mod replaces.</summary>
/// <param name="GamePath">Its path under <c>dvdroot_ps4</c> (<see cref="Bloodborne.Formats.GamePaths"/>).</param>
/// <param name="Source">The file it was made from.</param>
internal sealed record ModFile(string GamePath, string Source, string SourceSha256, string OutputSha256);

/// <summary>
/// What a built or installed copy of the mod is: its files with their hashes and its items. Install and uninstall only
/// replace or delete a file whose hash matches its manifest. Properties of older manifests are ignored.
/// </summary>
internal sealed record ModManifest(string Mod, DateTimeOffset BuiltAt, IReadOnlyList<ModFile> Files, IReadOnlyList<int> Items)
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    /// <summary>The manifest, or null when absent or unreadable. One written before <see cref="Files"/> existed has none.</summary>
    public static ModManifest? TryLoad(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            var manifest = JsonSerializer.Deserialize<ModManifest>(File.ReadAllText(path), Options);
            return manifest is null ? null : manifest with { Files = manifest.Files ?? [], Items = manifest.Items ?? [] };
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public ModFile? FileFor(string gamePath) => Files.FirstOrDefault(f => string.Equals(f.GamePath, gamePath, StringComparison.Ordinal));

    public void Save(string path) => AtomicFile.WriteAllText(path, JsonSerializer.Serialize(this, Options));
}
