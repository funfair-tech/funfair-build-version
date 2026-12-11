using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using FunFair.BuildVersion.GitTagBuildNumber.Exceptions;
using FunFair.BuildVersion.GitTagBuildNumber.Github;
using FunFair.Test.Common;
using FunFair.Test.Infrastructure.Mocks;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace FunFair.BuildVersion.GitTagBuildNumber.Tests.Github;

public sealed class BuildTagNumberTests : TestBase
{
    private const string NoTagsJson = "[]";

    private const string TagsUpToTenJson =
        "[{\"ref\":\"refs/tags/vbuild-number-5\",\"node_id\":\"node1\",\"url\":\"https://api.github.com/repos/org/repo/git/refs/tags/vbuild-number-5\",\"object\":{\"sha\":\"abc\",\"type\":\"commit\",\"url\":\"https://api.github.com/repos/org/repo/git/commits/abc\"}},{\"ref\":\"refs/tags/vbuild-number-10\",\"node_id\":\"node2\",\"url\":\"https://api.github.com/repos/org/repo/git/refs/tags/vbuild-number-10\",\"object\":{\"sha\":\"def\",\"type\":\"commit\",\"url\":\"https://api.github.com/repos/org/repo/git/commits/def\"}}]";

    private static readonly GitHubContext TestContext = new(
        Token: "test-token",
        Repository: "org/repo",
        Sha: "abc123sha",
        Prefix: "v"
    );

    // Sorted in order of the expected backoff sequence.
    private static readonly TimeSpan[] CappedBackoffDelays =
    [
        TimeSpan.FromSeconds(1),
        TimeSpan.FromSeconds(2),
        TimeSpan.FromSeconds(4),
        TimeSpan.FromSeconds(8),
        TimeSpan.FromSeconds(16),
        TimeSpan.FromSeconds(30),
        TimeSpan.FromSeconds(30),
    ];

    // Sorted in order of the expected backoff sequence, the last clamped to the time remaining.
    private static readonly TimeSpan[] DelaysClampedToTenSecondTimeout =
    [
        TimeSpan.FromSeconds(1),
        TimeSpan.FromSeconds(2),
        TimeSpan.FromSeconds(4),
        TimeSpan.FromSeconds(3),
    ];

    private readonly List<TimeSpan> _delays = [];

    [Theory]
    [InlineData(HttpStatusCode.NotFound, null)]
    [InlineData(HttpStatusCode.OK, "null")]
    [InlineData(HttpStatusCode.OK, NoTagsJson)]
    public async ValueTask WhenGetReturnsNoTagsShouldStartAtOneAsync(HttpStatusCode getStatusCode, string? getJson)
    {
        using TestHttpMessageHandler handler = new();

        if (getJson is null)
        {
            handler.EnqueueStatus(getStatusCode);
        }
        else
        {
            handler.EnqueueJsonResponse(getStatusCode, getJson);
        }

        handler.EnqueueStatus(HttpStatusCode.Created);

        int buildNumber = await this.GetNextBuildNumberAsync(handler: handler, timeout: TimeSpan.FromMinutes(15));

        Assert.Equal(expected: 1, actual: buildNumber);
        Assert.Empty(this._delays);
    }

    [Fact]
    public async ValueTask WhenTagsExistShouldReturnMaxPlusOneAsync()
    {
        using TestHttpMessageHandler handler = new();
        handler.EnqueueJsonResponse(HttpStatusCode.OK, json: TagsUpToTenJson);
        handler.EnqueueStatus(HttpStatusCode.Created);

        int buildNumber = await BuildTagNumber.GetNextBuildNumberAsync(
            context: TestContext,
            messageHandler: handler,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: 11, actual: buildNumber);
    }

    [Fact]
    public async ValueTask WhenGetReturnsTransientErrorShouldThrowAsync()
    {
        using TestHttpMessageHandler handler = new();
        handler.EnqueueStatus(HttpStatusCode.InternalServerError);

        BuildTagNumberException exception = await Assert.ThrowsAsync<BuildTagNumberException>(() =>
            this.GetNextBuildNumberAsync(handler: handler, timeout: TimeSpan.FromMinutes(15)).AsTask()
        );

        Assert.Equal(expected: "Failed to get build tags - invalid http code: 500", actual: exception.Message);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.Forbidden)]
    public async ValueTask WhenGetReturnsPermanentErrorShouldFailImmediatelyAsync(HttpStatusCode statusCode)
    {
        using TestHttpMessageHandler handler = new();
        handler.EnqueueStatus(statusCode);

        BuildNumberAllocationPermanentFailureException exception =
            await Assert.ThrowsAsync<BuildNumberAllocationPermanentFailureException>(() =>
                this.GetNextBuildNumberAsync(handler: handler, timeout: TimeSpan.FromMinutes(15)).AsTask()
            );

        Assert.Equal(
            expected: $"Failed to get build tags - http error: {(int)statusCode} cannot be retried.",
            actual: exception.Message
        );
        Assert.Empty(this._delays);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.NotFound)]
    public async ValueTask WhenPostReturnsPermanentErrorShouldFailImmediatelyAsync(HttpStatusCode statusCode)
    {
        using TestHttpMessageHandler handler = new();
        handler.EnqueueJsonResponse(HttpStatusCode.OK, json: NoTagsJson);
        handler.EnqueueStatus(statusCode);

        BuildNumberAllocationPermanentFailureException exception =
            await Assert.ThrowsAsync<BuildNumberAllocationPermanentFailureException>(() =>
                this.GetNextBuildNumberAsync(handler: handler, timeout: TimeSpan.FromMinutes(15)).AsTask()
            );

        Assert.Equal(
            expected: $"Failed to update build number 1 - http error: {(int)statusCode} cannot be retried.",
            actual: exception.Message
        );
        Assert.Empty(this._delays);
    }

    [Theory]
    [InlineData(HttpStatusCode.Conflict)]
    [InlineData(HttpStatusCode.UnprocessableContent)]
    public async ValueTask WhenBuildNumberTakenAndRereadIsStaleShouldTryRejectedPlusOneAsync(HttpStatusCode statusCode)
    {
        using TestHttpMessageHandler handler = new();
        handler.EnqueueJsonResponse(HttpStatusCode.OK, json: NoTagsJson);
        handler.EnqueueStatus(statusCode);
        handler.EnqueueJsonResponse(HttpStatusCode.OK, json: NoTagsJson);
        handler.EnqueueStatus(HttpStatusCode.Created);

        int buildNumber = await this.GetNextBuildNumberAsync(handler: handler, timeout: TimeSpan.FromMinutes(15));

        Assert.Equal(expected: 2, actual: buildNumber);
        Assert.Equal(expected: [TimeSpan.FromSeconds(1)], actual: this._delays);
    }

    [Theory]
    [InlineData(HttpStatusCode.Conflict)]
    [InlineData(HttpStatusCode.UnprocessableContent)]
    public async ValueTask WhenBuildNumberTakenAndRereadFindsNewerTagShouldUseLatestPlusOneAsync(
        HttpStatusCode statusCode
    )
    {
        using TestHttpMessageHandler handler = new();
        handler.EnqueueJsonResponse(HttpStatusCode.OK, json: NoTagsJson);
        handler.EnqueueStatus(statusCode);
        handler.EnqueueJsonResponse(HttpStatusCode.OK, json: TagsUpToTenJson);
        handler.EnqueueStatus(HttpStatusCode.Created);

        int buildNumber = await this.GetNextBuildNumberAsync(handler: handler, timeout: TimeSpan.FromMinutes(15));

        Assert.Equal(expected: 11, actual: buildNumber);
    }

    [Fact]
    public async ValueTask WhenRereadFailsTransientlyShouldTryRejectedPlusOneAsync()
    {
        using TestHttpMessageHandler handler = new();
        handler.EnqueueJsonResponse(HttpStatusCode.OK, json: NoTagsJson);
        handler.EnqueueStatus(HttpStatusCode.UnprocessableContent);
        handler.EnqueueStatus(HttpStatusCode.InternalServerError);
        handler.EnqueueStatus(HttpStatusCode.Created);

        int buildNumber = await this.GetNextBuildNumberAsync(handler: handler, timeout: TimeSpan.FromMinutes(15));

        Assert.Equal(expected: 2, actual: buildNumber);
    }

    [Fact]
    public async ValueTask WhenRereadFailsPermanentlyShouldFailImmediatelyAsync()
    {
        using TestHttpMessageHandler handler = new();
        handler.EnqueueJsonResponse(HttpStatusCode.OK, json: NoTagsJson);
        handler.EnqueueStatus(HttpStatusCode.Conflict);
        handler.EnqueueStatus(HttpStatusCode.Forbidden);

        await Assert.ThrowsAsync<BuildNumberAllocationPermanentFailureException>(() =>
            this.GetNextBuildNumberAsync(handler: handler, timeout: TimeSpan.FromMinutes(15)).AsTask()
        );
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    public async ValueTask WhenPostFailsTransientlyShouldRetrySameNumberAsync(HttpStatusCode statusCode)
    {
        using TestHttpMessageHandler handler = new();
        handler.EnqueueJsonResponse(HttpStatusCode.OK, json: TagsUpToTenJson);
        handler.EnqueueStatus(statusCode);
        handler.EnqueueStatus(HttpStatusCode.Created);

        int buildNumber = await this.GetNextBuildNumberAsync(handler: handler, timeout: TimeSpan.FromMinutes(15));

        Assert.Equal(expected: 11, actual: buildNumber);
        Assert.Equal(expected: [TimeSpan.FromSeconds(1)], actual: this._delays);
    }

    [Fact]
    public async ValueTask BackoffShouldDoubleUntilCappedAsync()
    {
        using TestHttpMessageHandler handler = new();
        handler.EnqueueJsonResponse(HttpStatusCode.OK, json: NoTagsJson);

        for (int attempt = 0; attempt < CappedBackoffDelays.Length; ++attempt)
        {
            handler.EnqueueStatus(HttpStatusCode.InternalServerError);
        }

        handler.EnqueueStatus(HttpStatusCode.Created);

        int buildNumber = await this.GetNextBuildNumberAsync(handler: handler, timeout: TimeSpan.FromMinutes(15));

        Assert.Equal(expected: 1, actual: buildNumber);
        Assert.Equal(expected: CappedBackoffDelays, actual: this._delays);
    }

    [Theory]
    [InlineData(-1.0, 500)]
    [InlineData(0.0, 500)]
    [InlineData(0.5, 750)]
    [InlineData(1.0, 1000)]
    [InlineData(2.0, 1000)]
    public async ValueTask BackoffShouldApplyJitterAsync(double jitter, int expectedMilliseconds)
    {
        using TestHttpMessageHandler handler = new();
        handler.EnqueueJsonResponse(HttpStatusCode.OK, json: NoTagsJson);
        handler.EnqueueStatus(HttpStatusCode.InternalServerError);
        handler.EnqueueStatus(HttpStatusCode.Created);

        int buildNumber = await this.GetNextBuildNumberAsync(
            handler: handler,
            timeout: TimeSpan.FromMinutes(15),
            jitter: jitter
        );

        Assert.Equal(expected: 1, actual: buildNumber);
        Assert.Equal(expected: [TimeSpan.FromMilliseconds(expectedMilliseconds)], actual: this._delays);
    }

    [Fact]
    public async ValueTask WhenRetriesExceedTimeoutShouldThrowTimedOutAsync()
    {
        using TestHttpMessageHandler handler = new();
        handler.EnqueueJsonResponse(HttpStatusCode.OK, json: NoTagsJson);

        for (int attempt = 0; attempt <= DelaysClampedToTenSecondTimeout.Length; ++attempt)
        {
            handler.EnqueueStatus(HttpStatusCode.InternalServerError);
        }

        BuildNumberAllocationTimedOutException exception =
            await Assert.ThrowsAsync<BuildNumberAllocationTimedOutException>(() =>
                this.GetNextBuildNumberAsync(handler: handler, timeout: TimeSpan.FromSeconds(10)).AsTask()
            );

        Assert.Equal(
            expected: "Failed to allocate build number 1 within 00:00:10 - 5 attempts, last http status: 500.",
            actual: exception.Message
        );
        Assert.Equal(expected: DelaysClampedToTenSecondTimeout, actual: this._delays);
    }

    [Fact]
    public async ValueTask WhenBuildNumberKeepsBeingTakenShouldThrowTimedOutAsync()
    {
        using TestHttpMessageHandler handler = new();
        handler.EnqueueJsonResponse(HttpStatusCode.OK, json: NoTagsJson);
        handler.EnqueueStatus(HttpStatusCode.Conflict);
        handler.EnqueueJsonResponse(HttpStatusCode.OK, json: NoTagsJson);
        handler.EnqueueStatus(HttpStatusCode.UnprocessableContent);

        BuildNumberAllocationTimedOutException exception =
            await Assert.ThrowsAsync<BuildNumberAllocationTimedOutException>(() =>
                this.GetNextBuildNumberAsync(handler: handler, timeout: TimeSpan.FromSeconds(1)).AsTask()
            );

        Assert.Equal(
            expected: "Failed to allocate build number 2 within 00:00:01 - 2 attempts, last http status: 422.",
            actual: exception.Message
        );
    }

    [Fact]
    public async ValueTask WhenCancellationTokenIsAlreadyCancelledShouldThrowOperationCancelledExceptionAsync()
    {
        using CancellationTokenSource cts = new();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            BuildTagNumber.GetNextBuildNumberAsync(context: TestContext, cancellationToken: cts.Token).AsTask()
        );
    }

    private ValueTask<int> GetNextBuildNumberAsync(
        TestHttpMessageHandler handler,
        in TimeSpan timeout,
        double jitter = 1.0
    )
    {
        FakeTimeProvider clock = MockDateTimeSources.Past;

        BuildNumberAllocationPolicy policy = BuildNumberAllocationPolicy.Create(timeout) with
        {
            TimeProvider = clock,
            Delay = (delay, _) =>
            {
                this._delays.Add(delay);
                clock.Advance(delay);

                return ValueTask.CompletedTask;
            },
            NextJitter = () => jitter,
        };

        return BuildTagNumber.GetNextBuildNumberAsync(
            context: TestContext,
            messageHandler: handler,
            policy: policy,
            cancellationToken: this.CancellationToken()
        );
    }
}
