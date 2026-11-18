using System;
using System.Diagnostics;

namespace FunFair.BuildVersion.Arguments;

[DebuggerDisplay("{ShortName} {LongName} TakesValue: {TakesValue}")]
public sealed record OptionDefinition(
    char? ShortName,
    string LongName,
    string HelpText,
    bool TakesValue,
    Func<Options, string, Options?> Apply
)
{
    public string DisplayName => "--" + this.LongName;

    public string HelpLabel => this.ShortName is null ? this.DisplayName : $"-{this.ShortName}, {this.DisplayName}";
}
