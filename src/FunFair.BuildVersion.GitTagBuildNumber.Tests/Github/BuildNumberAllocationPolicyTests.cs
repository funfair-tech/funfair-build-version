using System;
using System.Threading;
using System.Threading.Tasks;
using FunFair.BuildVersion.GitTagBuildNumber.Github;
using FunFair.Test.Common;
using Xunit;

namespace FunFair.BuildVersion.GitTagBuildNumber.Tests.Github;

public sealed class BuildNumberAllocationPolicyTests : TestBase
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public static void CreateRejectsNonPositiveTimeout(int seconds)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BuildNumberAllocationPolicy.Create(TimeSpan.FromSeconds(seconds))
        );
    }

    [Fact]
    public void DefaultJitterKeepsFirstDelayBetweenHalfAndFullInitialDelay()
    {
        BuildNumberAllocationPolicy policy = BuildNumberAllocationPolicy.Create(
            BuildNumberAllocationPolicy.DefaultTimeout
        );

        TimeSpan delay = policy.NextDelay(1);

        Assert.InRange(actual: delay, low: TimeSpan.FromMilliseconds(500), high: TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void DefaultDelayCapsAtThirtySeconds()
    {
        BuildNumberAllocationPolicy policy = BuildNumberAllocationPolicy.Create(
            BuildNumberAllocationPolicy.DefaultTimeout
        );

        TimeSpan delay = policy.NextDelay(int.MaxValue);

        Assert.InRange(actual: delay, low: TimeSpan.FromSeconds(15), high: TimeSpan.FromSeconds(30));
    }

    [Fact]
    public async ValueTask DefaultDelayHonoursCancellationAsync()
    {
        BuildNumberAllocationPolicy policy = BuildNumberAllocationPolicy.Create(
            BuildNumberAllocationPolicy.DefaultTimeout
        );

        using CancellationTokenSource cts = new();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            policy.Delay(arg1: TimeSpan.FromMinutes(1), arg2: cts.Token).AsTask()
        );
    }
}
