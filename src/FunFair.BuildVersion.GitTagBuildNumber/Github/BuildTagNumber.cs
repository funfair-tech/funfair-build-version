using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using FunFair.BuildVersion.GitTagBuildNumber.Exceptions;
using FunFair.BuildVersion.GitTagBuildNumber.Github.Models;
using FunFair.BuildVersion.GitTagBuildNumber.Helpers;

namespace FunFair.BuildVersion.GitTagBuildNumber.Github;

public static class BuildTagNumber
{
    private const string MIME_TYPE = "application/vnd.github+json";

    public static ValueTask<int> GetNextBuildNumberAsync(in GitHubContext context, CancellationToken cancellationToken)
    {
        return GetNextBuildNumberAsync(
            context: context,
            allocationTimeout: BuildNumberAllocationPolicy.DefaultTimeout,
            cancellationToken: cancellationToken
        );
    }

    public static async ValueTask<int> GetNextBuildNumberAsync(
        GitHubContext context,
        TimeSpan allocationTimeout,
        CancellationToken cancellationToken
    )
    {
        using SocketsHttpHandler messageHandler = new();

        return await GetNextBuildNumberAsync(
            context: context,
            messageHandler: messageHandler,
            policy: BuildNumberAllocationPolicy.Create(allocationTimeout),
            cancellationToken: cancellationToken
        );
    }

    public static ValueTask<int> GetNextBuildNumberAsync(
        in GitHubContext context,
        HttpMessageHandler messageHandler,
        CancellationToken cancellationToken
    )
    {
        return GetNextBuildNumberAsync(
            context: context,
            messageHandler: messageHandler,
            policy: BuildNumberAllocationPolicy.Create(BuildNumberAllocationPolicy.DefaultTimeout),
            cancellationToken: cancellationToken
        );
    }

    public static async ValueTask<int> GetNextBuildNumberAsync(
        GitHubContext context,
        HttpMessageHandler messageHandler,
        BuildNumberAllocationPolicy policy,
        CancellationToken cancellationToken
    )
    {
        using HttpClient httpClient = CreateClient(context: context, messageHandler: messageHandler);

        LatestBuildNumber latest = await ReadLatestBuildNumberAsync(
            context: context,
            httpClient: httpClient,
            cancellationToken: cancellationToken
        );

        if (!latest.Success)
        {
            return CouldNotRetrieveExistingBuildTags(latest.StatusCode);
        }

        return await AllocateAsync(
            context: context,
            nextBuildNumber: latest.BuildNumber + 1,
            httpClient: httpClient,
            policy: policy,
            cancellationToken: cancellationToken
        );
    }

    private static async ValueTask<LatestBuildNumber> ReadLatestBuildNumberAsync(
        GitHubContext context,
        HttpClient httpClient,
        CancellationToken cancellationToken
    )
    {
        Uri uri = new($"https://api.github.com/repos/{context.Repository}/git/refs/tags/{context.Prefix}build-number-");

        using (
            HttpResponseMessage result = await httpClient.GetAsync(
                requestUri: uri,
                cancellationToken: cancellationToken
            )
        )
        {
            if (result.StatusCode == HttpStatusCode.NotFound)
            {
                Console.WriteLine("No build number found - starting at 0.");

                return new(Success: true, StatusCode: result.StatusCode, BuildNumber: 0);
            }

            if (IsPermanentFailure(result.StatusCode))
            {
                return CouldNotRetrieveExistingBuildTagsPermanently(result.StatusCode);
            }

            if (!result.IsSuccessStatusCode)
            {
                return new(Success: false, StatusCode: result.StatusCode, BuildNumber: 0);
            }

            IReadOnlyList<GithubTagReference>? items = await result.Content.ReadFromJsonAsync(
                jsonTypeInfo: GithubApiJsonSerializerContext.Default.IReadOnlyListGithubTagReference,
                cancellationToken: cancellationToken
            );

            return new(
                Success: true,
                StatusCode: result.StatusCode,
                BuildNumber: items is null ? 0 : ExtractVersionFromTags(items)
            );
        }
    }

    private static bool IsPermanentFailure(HttpStatusCode statusCode)
    {
        return statusCode
            is HttpStatusCode.BadRequest
                or HttpStatusCode.Unauthorized
                or HttpStatusCode.Forbidden
                or HttpStatusCode.NotFound;
    }

    private static bool IsBuildNumberTaken(HttpStatusCode statusCode)
    {
        return statusCode is HttpStatusCode.Conflict or HttpStatusCode.UnprocessableContent;
    }

    [DoesNotReturn]
    private static int CouldNotRetrieveExistingBuildTags(HttpStatusCode statusCode)
    {
        throw new BuildTagNumberException($"Failed to get build tags - invalid http code: {(int)statusCode}");
    }

    [DoesNotReturn]
    private static LatestBuildNumber CouldNotRetrieveExistingBuildTagsPermanently(HttpStatusCode statusCode)
    {
        throw new BuildNumberAllocationPermanentFailureException(
            $"Failed to get build tags - http error: {(int)statusCode} cannot be retried."
        );
    }

    private static int ExtractVersionFromTags(IReadOnlyList<GithubTagReference> items)
    {
        if (items is [])
        {
            return 0;
        }

        return items
            .Select(item => GitUrlProtocolRegex.BuildNumbersFromTag().Match(item.Reference))
            .Where(match => match.Success)
            .Select(match => match.Groups["BuildNumber"].Value)
            .Max(versionText =>
                int.TryParse(
                    s: versionText,
                    style: NumberStyles.Integer,
                    provider: CultureInfo.InvariantCulture,
                    out int version
                )
                    ? version
                    : 0
            );
    }

    private static async ValueTask<int> AllocateAsync(
        GitHubContext context,
        int nextBuildNumber,
        HttpClient httpClient,
        BuildNumberAllocationPolicy policy,
        CancellationToken cancellationToken
    )
    {
        DateTimeOffset deadline = policy.TimeProvider.GetUtcNow() + policy.Timeout;

        int attempt = 0;

        while (true)
        {
            ++attempt;

            HttpStatusCode statusCode = await TryCreateBuildNumberTagAsync(
                context: context,
                buildNumber: nextBuildNumber,
                httpClient: httpClient,
                cancellationToken: cancellationToken
            );

            if (statusCode == HttpStatusCode.Created)
            {
                return nextBuildNumber;
            }

            if (IsPermanentFailure(statusCode))
            {
                return CouldNotUpdateBuildNumberPermanently(nextBuildNumber: nextBuildNumber, statusCode: statusCode);
            }

            await WaitBeforeRetryAsync(
                policy: policy,
                deadline: deadline,
                attempt: attempt,
                buildNumber: nextBuildNumber,
                statusCode: statusCode,
                cancellationToken: cancellationToken
            );

            if (IsBuildNumberTaken(statusCode))
            {
                nextBuildNumber = await RereadNextBuildNumberAsync(
                    context: context,
                    rejectedBuildNumber: nextBuildNumber,
                    httpClient: httpClient,
                    cancellationToken: cancellationToken
                );
            }
        }
    }

    private static async ValueTask<HttpStatusCode> TryCreateBuildNumberTagAsync(
        GitHubContext context,
        int buildNumber,
        HttpClient httpClient,
        CancellationToken cancellationToken
    )
    {
        Uri uri = new($"https://api.github.com/repos/{context.Repository}/git/refs");

        using (JsonContent content = BuildAddTagModel(context: context, nextBuildNumber: buildNumber))
        {
            using (
                HttpResponseMessage result = await httpClient.PostAsync(
                    requestUri: uri,
                    content: content,
                    cancellationToken: cancellationToken
                )
            )
            {
                return result.StatusCode;
            }
        }
    }

    private static ValueTask WaitBeforeRetryAsync(
        BuildNumberAllocationPolicy policy,
        in DateTimeOffset deadline,
        int attempt,
        int buildNumber,
        HttpStatusCode statusCode,
        CancellationToken cancellationToken
    )
    {
        TimeSpan remaining = deadline - policy.TimeProvider.GetUtcNow();

        if (remaining <= TimeSpan.Zero)
        {
            CouldNotAllocateBuildNumberInTime(
                buildNumber: buildNumber,
                statusCode: statusCode,
                attempts: attempt,
                timeout: policy.Timeout
            );
        }

        TimeSpan backoff = policy.NextDelay(attempt);
        TimeSpan delay = backoff < remaining ? backoff : remaining;

        Console.WriteLine(
            $"Build number {buildNumber} not allocated (http {(int)statusCode}) - retrying in {delay} (attempt {attempt}, {remaining} remaining)."
        );

        return policy.Delay(arg1: delay, arg2: cancellationToken);
    }

    private static async ValueTask<int> RereadNextBuildNumberAsync(
        GitHubContext context,
        int rejectedBuildNumber,
        HttpClient httpClient,
        CancellationToken cancellationToken
    )
    {
        LatestBuildNumber latest = await ReadLatestBuildNumberAsync(
            context: context,
            httpClient: httpClient,
            cancellationToken: cancellationToken
        );

        if (!latest.Success)
        {
            Console.WriteLine(
                $"Could not re-read latest build number (http {(int)latest.StatusCode}) - trying the next number."
            );

            return rejectedBuildNumber + 1;
        }

        // The tag listing can lag behind ref creation, so never retry a number at or below the one just rejected.
        return Math.Max(val1: latest.BuildNumber + 1, val2: rejectedBuildNumber + 1);
    }

    private static JsonContent BuildAddTagModel(in GitHubContext context, int nextBuildNumber)
    {
        GithubNewTagRef newTagRef = new($"refs/tags/{context.Prefix}build-number-{nextBuildNumber}", sha: context.Sha);

        return JsonContent.Create(
            inputValue: newTagRef,
            jsonTypeInfo: GithubApiJsonSerializerContext.Default.GithubNewTagRef,
            mediaType: new MediaTypeHeaderValue(MIME_TYPE)
        );
    }

    [DoesNotReturn]
    private static void CouldNotAllocateBuildNumberInTime(
        int buildNumber,
        HttpStatusCode statusCode,
        int attempts,
        in TimeSpan timeout
    )
    {
        throw new BuildNumberAllocationTimedOutException(
            $"Failed to allocate build number {buildNumber} within {timeout} - {attempts} attempts, last http status: {(int)statusCode}."
        );
    }

    [DoesNotReturn]
    private static int CouldNotUpdateBuildNumberPermanently(int nextBuildNumber, HttpStatusCode statusCode)
    {
        throw new BuildNumberAllocationPermanentFailureException(
            $"Failed to update build number {nextBuildNumber} - http error: {(int)statusCode} cannot be retried."
        );
    }

    private static HttpClient CreateClient(in GitHubContext context, HttpMessageHandler messageHandler)
    {
        HttpClient client = new(messageHandler, disposeHandler: false)
        {
            BaseAddress = new("https://api.github.com/"),
            DefaultRequestVersion = new(major: 2, minor: 0),
            DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrHigher,
        };
        client.DefaultRequestHeaders.Authorization = new(scheme: "token", parameter: context.Token);
        client.DefaultRequestHeaders.UserAgent.Add(
            new(productName: VersionInformation.Product, productVersion: VersionInformation.Version)
        );
        client.DefaultRequestHeaders.Accept.Add(new(MIME_TYPE));
        client.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2022-11-28");

        return client;
    }
}
