using System;
using FunFair.BuildVersion.GitTagBuildNumber.Exceptions;
using FunFair.Test.Common;
using Xunit;

namespace FunFair.BuildVersion.Tests;

public sealed class ProgramExitCodeTests : TestBase
{
    [Fact]
    public void AllocationTimeoutGivesExitCodeThree()
    {
        int exitCode = FunFair.BuildVersion.Program.ToExitCode(new BuildNumberAllocationTimedOutException());

        Assert.Equal(expected: 3, actual: exitCode);
    }

    [Fact]
    public void AllocationPermanentFailureGivesExitCodeFour()
    {
        int exitCode = FunFair.BuildVersion.Program.ToExitCode(new BuildNumberAllocationPermanentFailureException());

        Assert.Equal(expected: 4, actual: exitCode);
    }

    [Fact]
    public void OtherBuildTagFailureGivesExitCodeOne()
    {
        int exitCode = FunFair.BuildVersion.Program.ToExitCode(new BuildTagNumberException());

        Assert.Equal(expected: 1, actual: exitCode);
    }

    [Fact]
    public void UnexpectedExceptionGivesExitCodeOne()
    {
        int exitCode = FunFair.BuildVersion.Program.ToExitCode(new InvalidOperationException());

        Assert.Equal(expected: 1, actual: exitCode);
    }
}
