using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FunFair.BuildVersion.Arguments;
using FunFair.BuildVersion.Detection;
using FunFair.BuildVersion.GitTagBuildNumber.Exceptions;
using FunFair.BuildVersion.GitTagBuildNumber.Github;
using FunFair.BuildVersion.Interfaces;
using FunFair.BuildVersion.Publishers;
using FunFair.BuildVersion.Services;
using LibGit2Sharp;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NuGet.Versioning;

namespace FunFair.BuildVersion;

public static class Program
{
    private const int SUCCESS = 0;
    private const int ERROR = 1;
    private const int ALLOCATION_TIMED_OUT = 3;
    private const int ALLOCATION_PERMANENT_FAILURE = 4;

    // Sort order: precedence, highest first (first non-blank value wins)
    private static readonly IReadOnlyList<string> GithubTokenEnvironmentVariables =
    [
        "BUILDVERSION_GITHUB_TOKEN",
        "GITHUB_TOKEN",
    ];

    private static async ValueTask<int> RunAsync(ParseResult parsed)
    {
        if (parsed.Errors.Count != 0)
        {
            return NotParsed(parsed.Errors);
        }

        if (parsed.HelpRequested)
        {
            Console.WriteLine(OptionsParser.BuildHelpText());

            return SUCCESS;
        }

        if (parsed.VersionRequested)
        {
            return SUCCESS;
        }

        return await ParsedOkAsync(parsed.Options);
    }

    private static int NotParsed(IReadOnlyList<string> errors)
    {
        Console.WriteLine("Errors:");

        foreach (string error in errors)
        {
            Console.WriteLine($" * {error}");
        }

        Console.WriteLine();
        Console.WriteLine(OptionsParser.BuildHelpText());

        return ERROR;
    }

    private static async Task<int> ParsedOkAsync(Options options)
    {
        if (options.SelfTest)
        {
            return RunSelfTest(options: options, serviceProviderFactory: Setup);
        }

        string workDir = Environment.CurrentDirectory;

        using (Repository repository = OpenRepository(workDir))
        {
            int buildNumber = await GetBuildNumberAsync(
                repository: repository,
                options: options,
                cancellationToken: CancellationToken.None
            );

            IServiceProvider serviceProvider = Setup(options: options);

            IDiagnosticLogger logging = serviceProvider.GetRequiredService<IDiagnosticLogger>();
            IVersionDetector versionDetector = serviceProvider.GetRequiredService<IVersionDetector>();

            NuGetVersion version = versionDetector.FindVersion(repository: repository, buildNumber: buildNumber);

            ApplyVersion(version: version, serviceProvider: serviceProvider);

            if (logging.IsErrored)
            {
                Console.WriteLine();
                Console.WriteLine(
                    logging.Errors > 1 ? $"Found {logging.Errors} Errors" : $"Found {logging.Errors} Error"
                );

                return ERROR;
            }

            return SUCCESS;
        }
    }

    private static async ValueTask<int> GetBuildNumberAsync(
        Repository repository,
        Options options,
        CancellationToken cancellationToken
    )
    {
        string? githubToken = ResolveGithubToken(
            options: options,
            getEnvironmentVariable: Environment.GetEnvironmentVariable
        );

        if (!string.IsNullOrWhiteSpace(githubToken))
        {
            Remote? remote = repository.Network.Remotes["origin"];

            if (remote is not null)
            {
                if (
                    RepoUrlParser.TryParse(path: remote.Url, out _, out string? host, out string? repo)
                    && StringComparer.OrdinalIgnoreCase.Equals(x: host, y: "github.com")
                )
                {
                    string prefix = string.IsNullOrWhiteSpace(options.GitTagPrefix)
                        ? ""
                        : options.GitTagPrefix.Trim().TrimEnd('-') + "-";
                    GitHubContext context = new(
                        Token: githubToken,
                        Repository: repo,
                        Sha: repository.Head.Tip.Sha,
                        Prefix: prefix
                    );

                    int buildNumber = await BuildTagNumber.GetNextBuildNumberAsync(
                        context: context,
                        allocationTimeout: TimeSpan.FromMinutes(options.BuildNumberTimeoutMinutes),
                        cancellationToken: cancellationToken
                    );

                    return buildNumber;
                }
            }
        }

        return FindBuildNumber(options.BuildNumber);
    }

    public static string? ResolveGithubToken(Options options, Func<string, string?> getEnvironmentVariable)
    {
        if (!string.IsNullOrWhiteSpace(options.GithubToken))
        {
            return options.GithubToken;
        }

        return GithubTokenEnvironmentVariables
            .Select(getEnvironmentVariable)
            .FirstOrDefault(static value => !string.IsNullOrWhiteSpace(value));
    }

    public static async Task<int> Main(params string[] args)
    {
        try
        {
            Console.WriteLine($"{VersionInformation.Product} {VersionInformation.Version}");

            return await RunAsync(OptionsParser.Parse(args));
        }
        catch (Exception exception)
        {
            WriteError(exception);

            Exception? inner = exception.InnerException;

            if (inner is not null)
            {
                WriteError(inner);
            }

            return ToExitCode(exception);
        }
    }

    public static int ToExitCode(Exception exception)
    {
        return exception switch
        {
            BuildNumberAllocationTimedOutException => ALLOCATION_TIMED_OUT,
            BuildNumberAllocationPermanentFailureException => ALLOCATION_PERMANENT_FAILURE,
            _ => ERROR,
        };
    }

    private static void WriteError(Exception exception)
    {
        Console.WriteLine($"ERROR: {exception.Message}");
        Console.WriteLine($"ERROR: {exception.GetType().FullName}");
        Console.WriteLine($"ERROR: {exception.StackTrace}");
    }

    public static int RunSelfTest(Options options, Func<Options, IServiceProvider> serviceProviderFactory)
    {
        try
        {
            IServiceProvider serviceProvider = serviceProviderFactory(options);

            _ = serviceProvider.GetRequiredService<IDiagnosticLogger>();
            _ = serviceProvider.GetRequiredService<IVersionDetector>();
            _ = serviceProvider.GetServices<IVersionPublisher>().ToArray();

            // Calling into libgit2 forces its native library to load without opening a repository.
            _ = GlobalSettings.Version.Features;

            Console.WriteLine("Self-test passed");

            return SUCCESS;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(
                $"Self-test failed: {exception.GetType().Name}: {exception.Message.ReplaceLineEndings(" ")}"
            );

            return ERROR;
        }
    }

    private static IServiceProvider Setup(Options options)
    {
        DiagnosticLogger logger = new(options.WarningsAsErrors);

        IBranchSettings branchSettings = new BranchSettings(
            releaseSuffix: options.ReleaseSuffix,
            package: options.Package
        );

        return new ServiceCollection()
            .AddSingleton<ILogger>(logger)
            .AddSingleton<IDiagnosticLogger>(logger)
            .AddSingleton(typeof(ILogger<>), typeof(LoggerProxy<>))
            .AddBuildVersionDetection(branchSettings: branchSettings)
            .AddSingleton<IVersionPublisher, GitHubActionsVersionPublisher>()
            .AddSingleton<IVersionPublisher, TeamCityVersionPublisher>()
            .BuildServiceProvider();
    }

    private static void ApplyVersion(NuGetVersion version, IServiceProvider serviceProvider)
    {
        Console.WriteLine($"Version: {version}");

        IEnumerable<IVersionPublisher> publishers = serviceProvider.GetServices<IVersionPublisher>();

        foreach (IVersionPublisher publisher in publishers)
        {
            publisher.Publish(version);
        }
    }

    private static Repository OpenRepository(string workDir)
    {
        string found = Repository.Discover(workDir);

        return new(found);
    }

    public static int FindBuildNumber(int buildNumberFromCommandLine)
    {
        if (buildNumberFromCommandLine > 0)
        {
            Console.WriteLine($"Build number from command line: {buildNumberFromCommandLine}");

            return buildNumberFromCommandLine;
        }

        string? buildNumber = Environment.GetEnvironmentVariable(variable: "BUILD_NUMBER");

        if (!string.IsNullOrWhiteSpace(buildNumber))
        {
            Console.WriteLine($"Build number from TeamCity: {buildNumber}");

            if (
                int.TryParse(
                    s: buildNumber,
                    style: NumberStyles.Integer,
                    provider: CultureInfo.InvariantCulture,
                    out int build
                )
                && build >= 0
            )
            {
                return build;
            }
        }

        return 0;
    }
}
