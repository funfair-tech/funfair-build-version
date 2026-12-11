using System.Diagnostics;

namespace FunFair.BuildVersion;

[DebuggerDisplay(
    "Build {BuildNumber}, Release: {ReleaseSuffix} Package: {Package} BuildNumberTimeout: {BuildNumberTimeoutMinutes}"
)]
public sealed record Options
{
    public const int DefaultBuildNumberTimeoutMinutes = 15;

    public bool WarningsAsErrors { get; init; }

    public int BuildNumber { get; init; } = -1;

    public string? ReleaseSuffix { get; init; } = string.Empty;

    public string? Package { get; init; } = string.Empty;

    public string? GithubToken { get; init; } = string.Empty;

    public string? GitTagPrefix { get; init; } = string.Empty;

    public bool SelfTest { get; init; }

    public int BuildNumberTimeoutMinutes { get; init; } = DefaultBuildNumberTimeoutMinutes;
}
