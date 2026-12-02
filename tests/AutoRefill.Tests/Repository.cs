namespace AutoRefill.Tests;

/// <summary>Files of this repository, found above the test binaries.</summary>
internal static class Repository
{
    private static readonly Lazy<string> Root = new(() =>
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "BloodborneAutoRefill.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("BloodborneAutoRefill.slnx introuvable au-dessus des binaires de test.");
    });

    public static string PathOf(params string[] parts) => Path.Combine([Root.Value, .. parts]);
}
