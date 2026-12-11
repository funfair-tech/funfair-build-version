using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Text;

namespace FunFair.BuildVersion.Arguments;

public static class OptionsParser
{
    private const string LONG_PREFIX = "--";
    private const char SHORT_PREFIX = '-';
    private const char VALUE_SEPARATOR = '=';
    private const string HELP_OPTION = "--help";
    private const string VERSION_OPTION = "--version";
    private const int HELP_LABEL_PADDING = 4;

    // Sorted in help display order.
    private static readonly IReadOnlyList<OptionDefinition> Definitions =
    [
        new(
            ShortName: 'x',
            LongName: "WarningsAsErrors",
            HelpText: "Whether warnings should be errors",
            TakesValue: false,
            Apply: static (options, _) => options with { WarningsAsErrors = true }
        ),
        new(
            ShortName: 'b',
            LongName: "BuildNumber",
            HelpText: "The build number",
            TakesValue: true,
            Apply: static (options, value) =>
                TryParseInteger(value: value, out int buildNumber) ? options with { BuildNumber = buildNumber } : null
        ),
        new(
            ShortName: 's',
            LongName: "ReleaseSuffix",
            HelpText: "The release suffix",
            TakesValue: true,
            Apply: static (options, value) => options with { ReleaseSuffix = value }
        ),
        new(
            ShortName: 'p',
            LongName: "Package",
            HelpText: "The package being released",
            TakesValue: true,
            Apply: static (options, value) => options with { Package = value }
        ),
        new(
            ShortName: 't',
            LongName: "GithubToken",
            HelpText: "Github access token (default: BUILDVERSION_GITHUB_TOKEN, then GITHUB_TOKEN environment variable)",
            TakesValue: true,
            Apply: static (options, value) => options with { GithubToken = value }
        ),
        new(
            ShortName: 'f',
            LongName: "TagPrefix",
            HelpText: "Git tag prefix",
            TakesValue: true,
            Apply: static (options, value) => options with { GitTagPrefix = value }
        ),
        new(
            ShortName: null,
            LongName: "BuildNumberTimeout",
            HelpText: "Minutes to keep retrying Github build number allocation (default: 15)",
            TakesValue: true,
            Apply: static (options, value) =>
                TryParseInteger(value: value, out int minutes) && minutes > 0
                    ? options with
                    {
                        BuildNumberTimeoutMinutes = minutes,
                    }
                    : null
        ),
        new(
            ShortName: null,
            LongName: "self-test",
            HelpText: "Check the tool can start, without touching the repository, and exit",
            TakesValue: false,
            Apply: static (options, _) => options with { SelfTest = true }
        ),
    ];

    public static ParseResult Parse(IReadOnlyList<string> args)
    {
        ParseResult result = new(Options: new(), HelpRequested: false, VersionRequested: false, Errors: []);
        HashSet<string> seen = [with(StringComparer.Ordinal)];
        int index = 0;

        while (index < args.Count)
        {
            result = ParseArgument(args: args, index: ref index, seen: seen, result: result);
        }

        return result;
    }

    public static string BuildHelpText()
    {
        IReadOnlyList<(string Label, string Text)> lines =
        [
            .. Definitions.Select(definition => (definition.HelpLabel, definition.HelpText)),
            (HELP_OPTION, "Display this help screen"),
            (VERSION_OPTION, "Display version information"),
        ];

        int width = lines.Max(line => line.Label.Length) + HELP_LABEL_PADDING;

        StringBuilder builder = new();

        foreach ((string label, string text) in lines)
        {
            builder.Append("  ").Append(label.PadRight(width)).AppendLine(text);
        }

        return builder.ToString();
    }

    private static ParseResult ParseArgument(
        IReadOnlyList<string> args,
        ref int index,
        HashSet<string> seen,
        ParseResult result
    )
    {
        string argument = args[index];
        ++index;

        if (StringComparer.Ordinal.Equals(x: argument, y: HELP_OPTION))
        {
            return result with { HelpRequested = true };
        }

        if (StringComparer.Ordinal.Equals(x: argument, y: VERSION_OPTION))
        {
            return result with { VersionRequested = true };
        }

        if (!TryFindOption(argument: argument, out OptionDefinition? definition, out string? inlineValue))
        {
            return WithError(result: result, error: $"Unrecognised argument: {argument}");
        }

        if (!definition.TakesValue)
        {
            return inlineValue is null
                ? ApplyOnce(result: result, seen: seen, definition: definition, value: string.Empty)
                : WithError(result: result, error: $"Option {definition.DisplayName} does not take a value");
        }

        string? value = inlineValue ?? TakeNextValue(args: args, index: ref index);

        return value is null
            ? WithError(result: result, error: $"Option {definition.DisplayName} requires a value")
            : ApplyOnce(result: result, seen: seen, definition: definition, value: value);
    }

    private static ParseResult ApplyOnce(
        ParseResult result,
        HashSet<string> seen,
        OptionDefinition definition,
        string value
    )
    {
        if (!seen.Add(definition.LongName))
        {
            return WithError(result: result, error: $"Option {definition.DisplayName} is specified more than once");
        }

        Options? updated = definition.Apply(arg1: result.Options, arg2: value);

        return updated is null
            ? WithError(result: result, error: $"Option {definition.DisplayName} has an invalid value: {value}")
            : result with
            {
                Options = updated,
            };
    }

    private static ParseResult WithError(ParseResult result, string error)
    {
        return result with { Errors = [.. result.Errors, error] };
    }

    private static string? TakeNextValue(IReadOnlyList<string> args, ref int index)
    {
        if (index >= args.Count || IsOptionName(args[index]))
        {
            return null;
        }

        string value = args[index];
        ++index;

        return value;
    }

    private static bool TryFindOption(
        string argument,
        [NotNullWhen(true)] out OptionDefinition? definition,
        out string? inlineValue
    )
    {
        if (argument.StartsWith(value: LONG_PREFIX, comparisonType: StringComparison.Ordinal))
        {
            string body = argument[LONG_PREFIX.Length..];
            int separator = body.IndexOf(VALUE_SEPARATOR, StringComparison.Ordinal);
            string name = separator < 0 ? body : body[..separator];

            inlineValue = separator < 0 ? null : body[(separator + 1)..];
            definition = FindLongOption(name);

            return definition is not null;
        }

        if (IsShortOptionName(argument))
        {
            inlineValue = argument.Length > 2 ? argument[2..] : null;
            definition = FindShortOption(argument[1]);

            return definition is not null;
        }

        inlineValue = null;
        definition = null;

        return false;
    }

    private static bool IsOptionName(string argument)
    {
        return argument.StartsWith(value: LONG_PREFIX, comparisonType: StringComparison.Ordinal)
            || IsShortOptionName(argument) && FindShortOption(argument[1]) is not null;
    }

    private static bool IsShortOptionName(string argument)
    {
        return argument.Length >= 2 && argument[0] == SHORT_PREFIX;
    }

    private static OptionDefinition? FindLongOption(string name)
    {
        return Definitions.FirstOrDefault(definition => StringComparer.Ordinal.Equals(x: definition.LongName, y: name));
    }

    private static OptionDefinition? FindShortOption(char name)
    {
        return Definitions.FirstOrDefault(definition => definition.ShortName == name);
    }

    private static bool TryParseInteger(string value, out int result)
    {
        return int.TryParse(s: value, style: NumberStyles.Integer, provider: CultureInfo.InvariantCulture, out result);
    }
}
