using System;
using System.Collections.Generic;
using FunFair.Test.Common;
using Xunit;

namespace FunFair.BuildVersion.Tests;

public sealed class ProgramResolveGithubTokenTests : TestBase
{
    private const string BUILDVERSION_GITHUB_TOKEN = "BUILDVERSION_GITHUB_TOKEN";
    private const string GITHUB_TOKEN = "GITHUB_TOKEN";

    [Fact]
    public static void CommandLineTokenWinsOverEnvironmentVariables()
    {
        string? token = Resolve(
            commandLineToken: "cli-token",
            buildVersionToken: "buildversion-token",
            githubToken: "github-token"
        );

        Assert.Equal(expected: "cli-token", actual: token);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public static void BlankCommandLineTokenFallsBackToBuildVersionEnvironmentVariable(string? commandLineToken)
    {
        string? token = Resolve(
            commandLineToken: commandLineToken,
            buildVersionToken: "buildversion-token",
            githubToken: "github-token"
        );

        Assert.Equal(expected: "buildversion-token", actual: token);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public static void BlankBuildVersionEnvironmentVariableFallsBackToGithubToken(string? buildVersionToken)
    {
        string? token = Resolve(
            commandLineToken: "",
            buildVersionToken: buildVersionToken,
            githubToken: "github-token"
        );

        Assert.Equal(expected: "github-token", actual: token);
    }

    [Theory]
    [InlineData(null, null, null)]
    [InlineData("", "", "")]
    [InlineData("   ", "\t", " ")]
    public static void NoTokenAnywhereReturnsNull(
        string? commandLineToken,
        string? buildVersionToken,
        string? githubToken
    )
    {
        string? token = Resolve(
            commandLineToken: commandLineToken,
            buildVersionToken: buildVersionToken,
            githubToken: githubToken
        );

        Assert.Null(token);
    }

    private static string? Resolve(string? commandLineToken, string? buildVersionToken, string? githubToken)
    {
        Dictionary<string, string?> environment = new(StringComparer.Ordinal)
        {
            [BUILDVERSION_GITHUB_TOKEN] = buildVersionToken,
            [GITHUB_TOKEN] = githubToken,
        };

        Options options = new() { GithubToken = commandLineToken };

        return FunFair.BuildVersion.Program.ResolveGithubToken(options: options, getEnvironmentVariable: name =>
            environment.GetValueOrDefault(name)
        );
    }
}
