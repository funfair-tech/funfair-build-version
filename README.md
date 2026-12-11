# Build Version

Simpler/faster git specific version builder

## Build Status

| Branch  | Status                                                                                                                                                                                                                                                  |
|---------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| main    | [![Build: Pre-Release](https://github.com/funfair-tech/funfair-build-version/actions/workflows/build-and-publish-pre-release.yml/badge.svg)](https://github.com/funfair-tech/funfair-build-version/actions/workflows/build-and-publish-pre-release.yml) |
| release | [![Build: Release](https://github.com/funfair-tech/funfair-build-version/actions/workflows/build-and-publish-release.yml/badge.svg)](https://github.com/funfair-tech/funfair-build-version/actions/workflows/build-and-publish-release.yml)             |

## Release Notes/Changelog

View [changelog](CHANGELOG.md)

## Installation

### Install as a global tool

```shell
dotnet tool install FunFair.BuildVersion
```

To update to latest released version

```shell
dotnet tool update FunFair.BuildVersion
```

### Install as a local tool

```shell
dotnet new tool-manifest
dotnet tool install FunFair.BuildVersion --local
```

To update to latest released version

```shell
dotnet tool update FunFair.BuildVersion --local
```

## Supported Branch formats

Supports release and hotfix branches in the following formats

* release/version
* release/package/version
* release-platform/package/version
* release-platform/version
* hotfix/version
* hotfix/package/version
* hotfix-platform/package/version
* hotfix-platform/version

``version`` can be in the following formats:

* 1
* 1.2
* 1.2.3

### Output Release Formats

* Release branches: 1.2.3.4;
  * where 4 is a build number passed to the tool
* Pre-Release branches 1.2.3.4-tag
  * where `4` is a build number passed to the tool
  * where ``tag`` is generated from the branch name (or matching branch for a pull request if it can be located)

Tag restrictions

* Maximum length before truncating after any processing: 15 characters
* Non alphanumeric characters are replaced with ``-``
* Multiple ``-`` consecutive characters are shrunk to a single one
* removes the top folder of the branch when using branches like ``feature/name`` so that tag is processed on ``name`` only
* For Pull requests, if a branch cannot be located by its SHA hash then the tag will become ``pr-id`` where ``id`` is the id of the pull request
* if no suitable tag can be generated the tag ``prerelease`` will be used.

### Command line arguments

```text
  -x, --WarningsAsErrors    Whether warnings should be errors
  -b, --BuildNumber         The build number
  -s, --ReleaseSuffix       The release suffix
  -p, --Package             The package being released
  -t, --GithubToken         Github access token (default: BUILDVERSION_GITHUB_TOKEN, then GITHUB_TOKEN environment variable)
  -f, --TagPrefix           Git tag prefix
  --BuildNumberTimeout      Minutes to keep retrying Github build number allocation (default: 15)
  --self-test               Check the tool can start, without touching the repository, and exit
  --help                    Display this help screen
  --version                 Display version information
```

Values can be given as the next argument (``--BuildNumber 272``, ``-b 272``), after ``=`` for long names (``--BuildNumber=272``) or attached to a short name (``-b272``). Option names are case-sensitive, and each option can be given only once.

When ``--BuildNumber`` is not given, the build number is read from the ``BUILD_NUMBER`` environment variable.

#### Github build number allocation

The Github token is taken from the first of these that is set and not blank, so it does not have to appear on the command line:

1. ``--GithubToken``
2. the ``BUILDVERSION_GITHUB_TOKEN`` environment variable
3. the ``GITHUB_TOKEN`` environment variable

Because ``GITHUB_TOKEN`` is used when nothing else is set, a job that exports it allocates the build number from Github tags even when ``--BuildNumber`` is given.

When a Github token is found and the ``origin`` remote is a github.com repository, the build number is allocated from Github tags: the tool reads the highest existing ``build-number-`` tag and creates the next one. If several builds race for the same number, it keeps retrying until it succeeds or the allocation timeout expires:

* ``--BuildNumberTimeout`` sets the timeout in minutes (a positive whole number). The default is 15 minutes.
* Retries wait with exponential backoff (starting at 1 second, doubling, capped at 30 seconds) with random jitter, and never wait past the timeout.
* When the number is already taken (HTTP 409 or 422), the latest tag is read again and the next attempt uses the higher of the latest build number plus one and the rejected number plus one.
* Other transient errors (for example HTTP 429 or 5xx) retry the same number.
* HTTP 400, 401, 403 and 404 when creating the tag, and HTTP 400, 401 and 403 when reading the tags, cannot be retried and fail immediately. (HTTP 404 when reading the tags means no build number tag exists yet, so numbering starts at 1.)

Exit codes:

* Exit code ``0``: the build version was produced.
* Exit code ``1``: any other failure.
* Exit code ``3``: a build number could not be allocated before the timeout expired.
* Exit code ``4``: build number allocation failed with an error that cannot be retried (HTTP 400, 401, 403 or 404).

### Supported platforms

The tool is published as a native AOT executable for ``linux-x64``, so it starts without the .NET runtime on that platform. Every other platform installs the framework-dependent package, which needs the .NET runtime.

#### Checking the tool can start

```shell
dotnet buildversion --self-test
```

Starts the tool far enough to load its runtime and native dependencies (including libgit2) and build its services, then exits. It does not open the repository, look up a build number, read or write files, or use the network.

* Exit code ``0``: the tool started successfully.
* Exit code ``1``: start-up failed; a one-line reason is written to stderr.

Use it after installing the tool (for example in a container image build) to catch a release that cannot start in that environment.

#### Running without arguments

This will attempt to retrieve the build number (counter) from an environment variable:

* BUILD_NUMBER   (Set by CI tools like TeamCity)

```shell
dotnet buildversion
```

#### Running with release branches in format /release/version

```shell
dotnet buildversion --BuildNumber 272
```

or

```shell
dotnet buildversion --b272
```

#### Running with release branches in format /release-product/version

```shell
dotnet buildversion --BuildNumber 272 --ReleaseSuffix "product"
```

or

```shell
dotnet buildversion -b272  -s"product"
```

#### Running with release branches in format /release-product/package/version

```shell
dotnet buildversion --BuildNumber 272 --ReleaseSuffix "product" --Package "package"
```

or

```shell
dotnet buildversion -b272  -s"product" -p"package"
```

#### Running with release branches in format /release/package/version

```shell
dotnet buildversion --BuildNumber 272 --Package "package"
```

or

```shell
dotnet buildversion -b272 -p"package"
```

## Integrations

### TeamCity

* Picks up the ``BUILD_NUMBER`` environment variable for the build number
* If ``TEAMCITY_VERSION`` environment variable is defined then the ``system.build.version`` and ``buildNumber`` variables will be set to match the build version that the tool produces

### GitHub Actions

* If ``GITHUB_ENV`` environment variable is defined then the ``BUILD_VERSION`` environment variable  will be set to match the build version that the tool produces.
