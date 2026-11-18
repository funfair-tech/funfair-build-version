using System.Collections.Generic;
using System.Diagnostics;

namespace FunFair.BuildVersion.Arguments;

[DebuggerDisplay("Help: {HelpRequested} Version: {VersionRequested} Errors: {Errors.Count}")]
public sealed record ParseResult(
    Options Options,
    bool HelpRequested,
    bool VersionRequested,
    IReadOnlyList<string> Errors
);
