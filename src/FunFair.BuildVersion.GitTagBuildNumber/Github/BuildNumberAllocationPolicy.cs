using System;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace FunFair.BuildVersion.GitTagBuildNumber.Github;

[DebuggerDisplay("Timeout: {Timeout}, InitialDelay: {InitialDelay}, MaxDelay: {MaxDelay}")]
public sealed record BuildNumberAllocationPolicy(
    TimeSpan Timeout,
    TimeSpan InitialDelay,
    TimeSpan MaxDelay,
    TimeProvider TimeProvider,
    Func<TimeSpan, CancellationToken, ValueTask> Delay,
    Func<double> NextJitter
)
{
    private const int MAX_BACKOFF_EXPONENT = 30;
    private const int JITTER_STEPS = 1000;

    public static TimeSpan DefaultTimeout { get; } = TimeSpan.FromMinutes(15);

    public static BuildNumberAllocationPolicy Create(in TimeSpan timeout)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(value: timeout, other: TimeSpan.Zero);

        return new(
            Timeout: timeout,
            InitialDelay: TimeSpan.FromSeconds(1),
            MaxDelay: TimeSpan.FromSeconds(30),
            TimeProvider: TimeProvider.System,
            Delay: static (delay, cancellationToken) =>
                new(Task.Delay(delay: delay, cancellationToken: cancellationToken)),
            NextJitter: static () =>
                RandomNumberGenerator.GetInt32(fromInclusive: 0, toExclusive: JITTER_STEPS + 1) / (double)JITTER_STEPS
        );
    }

    public TimeSpan NextDelay(int attempt)
    {
        int exponent = Math.Clamp(value: attempt - 1, min: 0, max: MAX_BACKOFF_EXPONENT);
        double backoffTicks = Math.Min(
            val1: this.MaxDelay.Ticks,
            val2: this.InitialDelay.Ticks * Math.Pow(x: 2, y: exponent)
        );
        double halfTicks = backoffTicks / 2;
        double jitter = Math.Clamp(value: this.NextJitter(), min: 0, max: 1);

        return TimeSpan.FromTicks((long)(halfTicks + halfTicks * jitter));
    }
}
