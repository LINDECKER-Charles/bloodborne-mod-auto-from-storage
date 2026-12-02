using System.Text.Json;

namespace AutoRefill;

/// <summary>An item to refill from storage. <paramref name="Name"/> is the game's English name, checked against the game's texts.</summary>
internal sealed record RefillItem(int Id, string? Name);

/// <summary>
/// The mod's configuration (<c>config/auto-refill-items.json</c>): the allowlist of items. The file shipped with the
/// tool is also built into it: without the file, or when the file leaves the key out, the tool uses it.
/// </summary>
/// <param name="SourceFile">The file read; null for the built-in defaults.</param>
internal sealed record RefillItemList(IReadOnlyList<RefillItem> Items, string? SourceFile)
{
    /// <summary>Logical name of the embedded copy of <c>config/auto-refill-items.json</c> (see AutoRefill.csproj).</summary>
    internal const string ResourceName = "auto-refill-items.json";

    private const string ItemsKey = "items";

    private static readonly string[] RootKeys = [ItemsKey];
    private static readonly string[] ItemKeys = ["id", "name"];

    private static readonly JsonDocumentOptions DocumentOptions = new()
    {
        CommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    /// <summary>Deserializing a <see cref="JsonDocument"/> reads its raw text again: same comment and comma rules.</summary>
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private static readonly Lazy<RefillItemList> BuiltIn = new(LoadBuiltIn);

    /// <summary>The list shipped as <c>config/auto-refill-items.json</c>, built into the tool.</summary>
    public static RefillItemList Default => BuiltIn.Value;

    /// <summary><paramref name="path"/> if it exists, else <see cref="Default"/>. A file that exists but is invalid is an error.</summary>
    public static RefillItemList LoadOrDefault(string path) => File.Exists(path) ? Load(path) : Default;

    public static RefillItemList Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new ModException($"Liste d'objets introuvable : {path}");
        }

        return Parse(File.ReadAllText(path), path, Default);
    }

    private static RefillItemList LoadBuiltIn()
    {
        using var stream = typeof(RefillItemList).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Ressource {ResourceName} absente de l'outil.");
        using var reader = new StreamReader(stream);
        return Parse(reader.ReadToEnd(), null, null);
    }

    /// <param name="defaults">Values for the keys the file leaves out; null when parsing the defaults themselves.</param>
    private static RefillItemList Parse(string json, string? path, RefillItemList? defaults)
    {
        var where = path ?? "liste par défaut";
        ConfigFile file;
        try
        {
            using var document = JsonDocument.Parse(json, DocumentOptions);
            CheckKeys(document.RootElement, where);
            file = document.Deserialize<ConfigFile>(SerializerOptions)!;
        }
        catch (JsonException error)
        {
            throw new ModException($"{where} illisible : {error.Message}", error);
        }

        var items = file.Items ?? defaults?.Items ?? throw new ModException($"{where} : clé \"{ItemsKey}\" absente.");
        if (items.Count == 0)
        {
            throw new ModException($"{where} : la liste \"{ItemsKey}\" est vide.");
        }

        var duplicates = items.GroupBy(i => i.Id).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        if (duplicates.Count > 0)
        {
            throw new ModException($"{where} : IDs en double : {string.Join(", ", duplicates)}.");
        }

        return new RefillItemList(items, path);
    }

    /// <summary>A misspelt <c>items</c> would otherwise be ignored, and the default list installed.</summary>
    private static void CheckKeys(JsonElement root, string where)
    {
        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new ModException($"{where} : un objet JSON {{ ... }} est attendu.");
        }

        CheckKeys(root, RootKeys, where, string.Empty);
        var nullKey = root.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Null).Select(p => p.Name).FirstOrDefault();
        if (nullKey is not null)
        {
            // A null would read as "key left out" and silently take the default.
            throw new ModException($"{where} : \"{nullKey}\" vaut null ; retire la clé pour prendre la valeur par défaut.");
        }

        if (!root.TryGetProperty(ItemsKey, out var items))
        {
            return;
        }

        if (items.ValueKind != JsonValueKind.Array)
        {
            throw new ModException($"{where} : \"{ItemsKey}\" doit être une liste [ ... ].");
        }

        foreach (var item in items.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object || !item.EnumerateObject().Any(p => string.Equals(p.Name, "id", StringComparison.OrdinalIgnoreCase)))
            {
                throw new ModException($"{where} : chaque entrée de \"{ItemsKey}\" doit être de la forme {{ \"id\": 1300, \"name\": \"Fire Paper\" }}.");
            }

            CheckKeys(item, ItemKeys, where, $" dans \"{ItemsKey}\"");
        }
    }

    private static void CheckKeys(JsonElement element, string[] allowed, string where, string scope)
    {
        foreach (var property in element.EnumerateObject())
        {
            if (!allowed.Contains(property.Name, StringComparer.OrdinalIgnoreCase))
            {
                throw new ModException(
                    $"{where} : clé inconnue \"{property.Name}\"{scope} (attendu : {string.Join(", ", allowed.Select(k => $"\"{k}\""))}).");
            }
        }
    }

    private sealed record ConfigFile(List<RefillItem>? Items);
}
