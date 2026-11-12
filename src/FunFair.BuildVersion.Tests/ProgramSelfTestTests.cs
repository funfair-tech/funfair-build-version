using System;
using System.IO;
using System.Threading.Tasks;
using FunFair.Test.Common;
using FunFair.Test.Infrastructure.Helpers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace FunFair.BuildVersion.Tests;

[Collection("ProgramMainTests")]
public sealed class ProgramSelfTestTests : TestBase
{
    private static readonly string[] SelfTestArgs = ["--self-test"];
    private static readonly string[] HelpArgs = ["--help"];

    [Fact]
    public async ValueTask MainWithSelfTest_ReturnsSuccessAndWritesNothingToStdErr()
    {
        using ConsoleCapture capture = new();

        int result = await FunFair.BuildVersion.Program.Main(SelfTestArgs);

        Assert.Equal(expected: 0, actual: result);
        Assert.Empty(capture.StdErr);
        Assert.Contains(
            expectedSubstring: "Self-test passed",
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
    public async ValueTask MainWithSelfTest_OutsideGitRepo_ReturnsSuccess()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);

        try
        {
            string originalDirectory = Environment.CurrentDirectory;

            try
            {
                Environment.CurrentDirectory = tempDir;

                using ConsoleCapture capture = new();

                int result = await FunFair.BuildVersion.Program.Main(SelfTestArgs);

                Assert.Equal(expected: 0, actual: result);
                Assert.Empty(capture.StdErr);
            }
            finally
            {
                Environment.CurrentDirectory = originalDirectory;
            }
        }
        finally
        {
            Directory.Delete(path: tempDir, recursive: true);
        }
    }

    [Fact]
    public void RunSelfTestWithThrowingFactory_ReturnsErrorWithSingleLineReason()
    {
        using ConsoleCapture capture = new();

        int result = FunFair.BuildVersion.Program.RunSelfTest(
            options: new() { SelfTest = true },
            serviceProviderFactory: _ =>
                throw new InvalidOperationException("first line" + Environment.NewLine + "second line")
        );

        Assert.Equal(expected: 1, actual: result);

        string stdErr = capture.StdErr.TrimEnd();
        Assert.Equal(expected: "Self-test failed: InvalidOperationException: first line second line", actual: stdErr);
        Assert.DoesNotContain(
            expectedSubstring: "Self-test passed",
            actualString: capture.StdOut,
            comparisonType: StringComparison.Ordinal
        );
    }

    [Fact]
    public void RunSelfTestWithUnresolvableDependency_ReturnsError()
    {
        using ConsoleCapture capture = new();

        int result = FunFair.BuildVersion.Program.RunSelfTest(
            options: new() { SelfTest = true },
            serviceProviderFactory: _ => new ServiceCollection().BuildServiceProvider()
        );

        Assert.Equal(expected: 1, actual: result);

        string stdErr = capture.StdErr.TrimEnd();
        Assert.StartsWith(
            expectedStartString: "Self-test failed: ",
            actualString: stdErr,
            comparisonType: StringComparison.Ordinal
        );
        Assert.DoesNotContain(expectedSubstring: "\n", actualString: stdErr, comparisonType: StringComparison.Ordinal);
    }

    [Fact]
    public async ValueTask MainWithHelp_ListsSelfTestOption()
    {
        using ConsoleCapture capture = new();

        _ = await FunFair.BuildVersion.Program.Main(HelpArgs);

        Assert.Contains(
            expectedSubstring: "--self-test",
            actualString: capture.StdOut,
            comparisonType: StringComparison.Ordinal
        );
    }
}
