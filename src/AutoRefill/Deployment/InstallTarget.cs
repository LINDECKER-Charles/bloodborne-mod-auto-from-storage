namespace AutoRefill.Deployment;

internal enum InstallTarget
{
    /// <summary>bbport (native PC port): <c>&lt;bbport&gt;/mods/AutoRefillFromStorage</c>.</summary>
    Bbport,

    /// <summary>shadPS4: the <c>&lt;game&gt;-mods</c> overlay, looked up before <c>-UPDATE</c> and the base game.</summary>
    Shadps4,
}

/// <param name="Location">Where the mod went (or was removed from).</param>
/// <param name="Warnings">Things that can keep the mod from taking effect.</param>
internal sealed record DeploymentResult(string Location, IReadOnlyList<string> Warnings);
