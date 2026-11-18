using System;
using System.Threading.Tasks;
using FunFair.Test.Common;
using FunFair.Test.Infrastructure.Helpers;
using Xunit;

namespace FunFair.BuildVersion.Tests;

[Collection("ProgramMainTests")]
public sealed class ProgramArgumentTests : TestBase
{
    private static readonly string[] HelpArgs = ["--help"];
    private static readonly string[] VersionArgs = ["--version"];
    private static readonly string[] InvalidBuildNumberArgs = ["--BuildNumber", "abc"];

    [Fact]
    public async ValueTask MainWithHelp_ReturnsSuccessAndDoesNotRun()
    {
        using ConsoleCapture capture = new();

        int result = await FunFair.BuildVersion.Program.Main(HelpArgs);

        Assert.Equal(expected: 0, actual: result);
        Assert.Contains(
            expectedSubstring: "--BuildNumber",
            actualString: capture.StdOut,
            comparisonType: StringComparison.Ordinal
        );
        Assert.DoesNotContain(
            expectedSubstring: "Version:",
            actualString: capture.StdOut,
            comparisonType: StringComparison.Ordinal
        );
    }

    [Fact]
    public async ValueTask MainWithVersion_ReturnsSuccessAndDoesNotRun()
    {
        using ConsoleCapture capture = new();

        int result = await FunFair.BuildVersion.Program.Main(VersionArgs);

        Assert.Equal(expected: 0, actual: result);
        Assert.DoesNotContain(
            expectedSubstring: "--BuildNumber",
            actualString: capture.StdOut,
            comparisonType: StringComparison.Ordinal
        );
        Assert.DoesNotContain(
            expectedSubstring: "Version:",
            actualString: capture.StdOut,
            comparisonType: StringComparison.Ordinal
        );
    }

    [Fact]
    public async ValueTask MainWithInvalidValue_ReturnsErrorAndListsTheProblem()
    {
        using ConsoleCapture capture = new();

        int result = await FunFair.BuildVersion.Program.Main(InvalidBuildNumberArgs);

        Assert.Equal(expected: 1, actual: result);
        Assert.Contains(
            expectedSubstring: " * Option --BuildNumber has an invalid value: abc",
            actualString: capture.StdOut,
            comparisonType: StringComparison.Ordinal
        );
    }
}
