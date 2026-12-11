using System;
using FunFair.BuildVersion.Arguments;
using FunFair.Test.Common;
using Xunit;

namespace FunFair.BuildVersion.Tests.Arguments;

public sealed class OptionsParserTests : TestBase
{
    private static readonly string[] ExpectedMultipleErrors =
    [
        "Unrecognised argument: --Unknown",
        "Option --BuildNumber has an invalid value: abc",
        "Unrecognised argument: extra",
    ];

    [Fact]
    public void NoArgumentsGivesDefaults()
    {
        ParseResult result = OptionsParser.Parse([]);

        Assert.Equal(expected: new(), actual: result.Options);
        Assert.Empty(result.Errors);
        Assert.False(condition: result.HelpRequested, userMessage: "Help should not be requested");
        Assert.False(condition: result.VersionRequested, userMessage: "Version should not be requested");
    }

    [Theory]
    [InlineData("--BuildNumber 272")]
    [InlineData("--BuildNumber=272")]
    [InlineData("-b 272")]
    [InlineData("-b272")]
    public static void BuildNumberIsParsed(string commandLine)
    {
        Options options = ParseSuccessfully(commandLine);

        Assert.Equal(expected: new() { BuildNumber = 272 }, actual: options);
    }

    [Fact]
    public void NegativeBuildNumberIsParsed()
    {
        Options options = ParseSuccessfully("-b -5");

        Assert.Equal(expected: -5, actual: options.BuildNumber);
    }

    [Theory]
    [InlineData("--ReleaseSuffix product")]
    [InlineData("--ReleaseSuffix=product")]
    [InlineData("-s product")]
    [InlineData("-sproduct")]
    public static void ReleaseSuffixIsParsed(string commandLine)
    {
        Options options = ParseSuccessfully(commandLine);

        Assert.Equal(expected: new() { ReleaseSuffix = "product" }, actual: options);
    }

    [Theory]
    [InlineData("--Package pkg")]
    [InlineData("-p pkg")]
    public static void PackageIsParsed(string commandLine)
    {
        Options options = ParseSuccessfully(commandLine);

        Assert.Equal(expected: new() { Package = "pkg" }, actual: options);
    }

    [Theory]
    [InlineData("--GithubToken token")]
    [InlineData("-t token")]
    public static void GithubTokenIsParsed(string commandLine)
    {
        Options options = ParseSuccessfully(commandLine);

        Assert.Equal(expected: new() { GithubToken = "token" }, actual: options);
    }

    [Theory]
    [InlineData("--TagPrefix v")]
    [InlineData("-f v")]
    public static void TagPrefixIsParsed(string commandLine)
    {
        Options options = ParseSuccessfully(commandLine);

        Assert.Equal(expected: new() { GitTagPrefix = "v" }, actual: options);
    }

    [Theory]
    [InlineData("--WarningsAsErrors")]
    [InlineData("-x")]
    public static void WarningsAsErrorsIsParsed(string commandLine)
    {
        Options options = ParseSuccessfully(commandLine);

        Assert.Equal(expected: new() { WarningsAsErrors = true }, actual: options);
    }

    [Theory]
    [InlineData("--BuildNumberTimeout 30")]
    [InlineData("--BuildNumberTimeout=30")]
    public static void BuildNumberTimeoutIsParsed(string commandLine)
    {
        Options options = ParseSuccessfully(commandLine);

        Assert.Equal(expected: new() { BuildNumberTimeoutMinutes = 30 }, actual: options);
    }

    [Fact]
    public void BuildNumberTimeoutDefaultsToFifteenMinutes()
    {
        ParseResult result = OptionsParser.Parse([]);

        Assert.Equal(expected: 15, actual: result.Options.BuildNumberTimeoutMinutes);
    }

    [Fact]
    public void SelfTestIsParsed()
    {
        Options options = ParseSuccessfully("--self-test");

        Assert.Equal(expected: new() { SelfTest = true }, actual: options);
    }

    [Fact]
    public void EmptyValueIsAccepted()
    {
        ParseResult result = OptionsParser.Parse(["--ReleaseSuffix", ""]);

        Assert.Empty(result.Errors);
        Assert.Equal(expected: string.Empty, actual: result.Options.ReleaseSuffix);
    }

    [Fact]
    public void AllOptionsCanBeCombined()
    {
        Options options = ParseSuccessfully(
            "-x -b 42 -s rc -p mypkg -t ghtoken -f v --BuildNumberTimeout 5 --self-test"
        );

        Assert.Equal(
            expected: new()
            {
                WarningsAsErrors = true,
                BuildNumber = 42,
                ReleaseSuffix = "rc",
                Package = "mypkg",
                GithubToken = "ghtoken",
                GitTagPrefix = "v",
                BuildNumberTimeoutMinutes = 5,
                SelfTest = true,
            },
            actual: options
        );
    }

    [Fact]
    public void HelpIsRequested()
    {
        ParseResult result = OptionsParser.Parse(["--help"]);

        Assert.True(condition: result.HelpRequested, userMessage: "Help should be requested");
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void VersionIsRequested()
    {
        ParseResult result = OptionsParser.Parse(["--version"]);

        Assert.True(condition: result.VersionRequested, userMessage: "Version should be requested");
        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData("Unrecognised argument: --NotAnOption", "--NotAnOption")]
    [InlineData("Unrecognised argument: -q", "-q")]
    [InlineData("Unrecognised argument: positional", "positional")]
    [InlineData("Unrecognised argument: -", "-")]
    [InlineData("Unrecognised argument: --buildnumber", "--buildnumber")]
    [InlineData("Option --BuildNumber requires a value", "--BuildNumber")]
    [InlineData("Option --BuildNumber requires a value", "-b --Package pkg")]
    [InlineData("Option --ReleaseSuffix requires a value", "-s -p pkg")]
    [InlineData("Option --BuildNumber has an invalid value: abc", "--BuildNumber abc")]
    [InlineData("Option --BuildNumber has an invalid value: ", "--BuildNumber=")]
    [InlineData("Option --BuildNumber is specified more than once", "-b 1 --BuildNumber 2")]
    [InlineData("Option --WarningsAsErrors is specified more than once", "-x -x")]
    [InlineData("Option --WarningsAsErrors does not take a value", "--WarningsAsErrors=true")]
    [InlineData("Option --WarningsAsErrors does not take a value", "-xtrue")]
    [InlineData("Option --self-test does not take a value", "--self-test=yes")]
    [InlineData("Option --BuildNumberTimeout has an invalid value: 0", "--BuildNumberTimeout 0")]
    [InlineData("Option --BuildNumberTimeout has an invalid value: -5", "--BuildNumberTimeout=-5")]
    [InlineData("Option --BuildNumberTimeout has an invalid value: ten", "--BuildNumberTimeout ten")]
    public static void InvalidArgumentsGiveSingleError(string expectedError, string commandLine)
    {
        ParseResult result = OptionsParser.Parse(SplitArguments(commandLine));

        string error = Assert.Single(result.Errors);
        Assert.Equal(expected: expectedError, actual: error);
    }

    [Fact]
    public void AllErrorsAreReported()
    {
        ParseResult result = OptionsParser.Parse(SplitArguments("--Unknown -b abc extra"));

        Assert.Equal(expected: ExpectedMultipleErrors, actual: result.Errors);
    }

    [Theory]
    [InlineData("-x, --WarningsAsErrors")]
    [InlineData("-b, --BuildNumber")]
    [InlineData("-s, --ReleaseSuffix")]
    [InlineData("-p, --Package")]
    [InlineData("-t, --GithubToken")]
    [InlineData("-f, --TagPrefix")]
    [InlineData("--BuildNumberTimeout")]
    [InlineData("--self-test")]
    [InlineData("--help")]
    [InlineData("--version")]
    public static void HelpTextListsOption(string label)
    {
        string helpText = OptionsParser.BuildHelpText();

        Assert.Contains(expectedSubstring: label, actualString: helpText, comparisonType: StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("BUILDVERSION_GITHUB_TOKEN")]
    [InlineData("GITHUB_TOKEN environment variable")]
    public static void HelpTextMentionsGithubTokenEnvironmentVariable(string environmentVariable)
    {
        string helpText = OptionsParser.BuildHelpText();

        Assert.Contains(
            expectedSubstring: environmentVariable,
            actualString: helpText,
            comparisonType: StringComparison.Ordinal
        );
    }

    private static string[] SplitArguments(string commandLine)
    {
        return commandLine.Split(' ');
    }

    private static Options ParseSuccessfully(string commandLine)
    {
        ParseResult result = OptionsParser.Parse(SplitArguments(commandLine));

        Assert.Empty(result.Errors);

        return result.Options;
    }
}
