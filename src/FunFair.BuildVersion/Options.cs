using System.Diagnostics;

namespace FunFair.BuildVersion;

[DebuggerDisplay("Build {BuildNumber}, Release: {ReleaseSuffix} Package: {Package}")]
public sealed record Options
{
    public bool WarningsAsErrors { get; init; }

    public int BuildNumber { get; init; } = -1;

    public string? ReleaseSuffix { get; init; } = string.Empty;

    public string? Package { get; init; } = string.Empty;

    public string? GithubToken { get; init; } = string.Empty;

    public string? GitTagPrefix { get; init; } = string.Empty;

    public bool SelfTest { get; init; }
}
