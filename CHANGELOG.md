# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

<!--
Please ADD ALL Changes to the UNRELEASED SECTION and not a specific release
-->

## [Unreleased]
### Security
### Added
- Added a --self-test command-line switch to buildversion that proves the tool can start (loads native dependencies and builds the service provider) without doing any real work, exiting 0 on success or 1 with a one-line reason on stderr (#426)
- buildversion is now published as a native AOT tool package for linux-x64, giving faster startup with no runtime install needed on linux runners
- A framework-dependent 'any' tool package is still published as a fallback for platforms other than linux-x64, since native AOT cannot be cross-compiled
### Fixed
- Fixed backslash path separators in ProjectReference paths to satisfy the msbuild-path-separator check
- Build number tag creation now re-reads the latest build-number tag and moves to the next free number when the number is already taken (HTTP 422), instead of retrying the same number, so concurrent builds no longer keep colliding on it (#408)
- Renamed the BuildNumberEnvVar test constant to BUILD_NUMBER_ENV_VAR to satisfy the IDE1006 naming rule (#405)
### Changed
- Switched test projects from xunit.v3.mtp-v2 to the Native AOT-compatible xunit.v3.aot.mtp-v2 and bumped FunFair.Test.Common/FunFair.Test.Source.Generator to 6.4.0.2617
- Dependencies - Updated CSharpIsNullAnalyzer to 0.2.19
- Restricted NuGet PackageReference asset flow (IncludeAssets) on non-analyzer packages to reduce build-time supply-chain risk, per meziantou.net guidance on limiting what NuGet packages can do
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.13
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 18.12.1
- Dependencies - Updated Roslynator.Analyzers to 5.0.1
- Dependencies - Updated Nullable.Extended.Analyzer to 1.19.0
- Dependencies - Updated FunFair.Test to 6.4.7.2960
- Dependencies - Updated FunFair.Test.Source.Generator to 6.4.7.2960
- Dependencies - Updated xunit.analyzers to 2.3.0
- Dependencies - Updated xunit.v3 to 4.0.3
- Updated to .NET 11 (net11.0, global.json SDK, runtime-async) - #421
- SDK - Updated DotNet SDK to 11.0.100
- Dependencies - Updated SonarAnalyzer.CSharp to 10.36.0.15337
- Dependencies - Updated Microsoft.Extensions to 11.0.0
- Dependencies - Updated NuGet to 8.0.0
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 2.2.0
- Dependencies - Updated Meziantou.Analyzer to 3.0.341
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.144.1853
- Dependencies - Updated Credfeto.Enumeration to 1.2.161.2590
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.30.2708
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.168.2245
- Publish buildversion as a native AOT, trimmed dotnet tool
- Removed the CommandLineParser dependency and replaced it with a trim-safe argument parser so the tool can be trimmed and published as native AOT; --help now exits 0
- The nuget-publish action now packs the native AOT linux-x64 tool package and the framework-dependent fallback package
- README updated to describe the native AOT linux-x64 package, the fallback package and the new command-line behaviour
### Deprecated
### Removed
### Deployment Changes

<!--
Releases that have at least been deployed to staging, BUT NOT necessarily released to live.  Changes should be moved from [Unreleased] into here as they are merged into the appropriate release branch
-->

## [6.2.19] - 2026-08-19
### Security
- Updated Microsoft.Extensions packages to 10.0.9 and dropped .NET 9 support to resolve CVE-2026-32175, CVE-2026-32178, and CVE-2026-42899
### Added
- Added unit tests for FunFair.BuildVersion to increase code coverage to 100%
- Added unit tests for FunFair.BuildVersion.GitTagBuildNumber to increase code coverage to 100%
- Added unit tests for FunFair.BuildVersion.Publishers to increase code coverage to 100%
- Increased code coverage for FunFair.BuildVersion.Detection to 100%
- Added FunFair.Test.Infrastructure 6.3.1.2342 to test projects using MockDateTimeSources
### Fixed
- Fixed CommandLine Parser not being disposed after argument parsing
### Changed
- Replace local EnvironmentVariableScope with shared version from FunFair.Test.Common
- Updated FunFair.Test.Common to 6.3.1.2342 in all test projects
- Updated FunFair.Test.Source.Generator to 6.3.1.2342 in all test projects
- Replace local ConsoleCapture test helpers with FunFair.Test.Infrastructure.Helpers.ConsoleCapture
- Dependencies - Updated AsyncFixer to 2.1.0
- Dependencies - Updated Credfeto.Enumeration to 1.2.151.2192
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.135.1491
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.5
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 18.7.23
- Dependencies - Updated Philips.CodeAnalysis.DuplicateCodeAnalyzer to 2.0.0
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 2.0.0
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.158.1892
- Removed InternalsVisibleTo usage from FunFair.BuildVersion and FunFair.BuildVersion.GitTagBuildNumber, widening the public surface of Program, GitUrlProtocolRegex and the BuildTagNumber HTTP test seam so tests no longer rely on cross-assembly internals access
- Dependencies - Updated LibGit2Sharp to 0.32.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.32.0.713
- Dependencies - Updated NSubstitute to 6.2.0
- SDK - Updated DotNet SDK to 10.0.400
- Dependencies - Updated Microsoft.Extensions to 10.0.11
- Dependencies - Updated NuGet to 7.9.0
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.12.2288
- Dependencies - Updated FunFair.Test to 6.3.8.2585
- Dependencies - Updated FunFair.Test.Source.Generator to 6.3.8.2585
- Dependencies - Updated xunit.analyzers to 2.0.0
- Dependencies - Updated xunit.v3 to 4.0.0
- Dependencies - Updated Roslynator.Analyzers to 4.16.1
- Dependencies - Updated Meziantou.Analyzer to 3.0.165

## [6.2.18] - 2026-03-11
### Changed
- Dependencies - Updated xunit.analyzers to 1.23.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.15.0.120848
- Dependencies - Updated Philips.CodeAnalysis.DuplicateCodeAnalyzer to 1.6.4
- Dependencies - Updated Roslynator.Analyzers to 4.14.0
- Dependencies - Updated Microsoft.Extensions to 9.0.8
- Dependencies - Updated Credfeto.Enumeration to 1.2.127.1366
- Dependencies - Updated FunFair.Test.Common to 6.1.285.1620
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.114.790
- Dependencies - Updated xunit.v3 to 3.0.1
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.136.1160
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.9.1
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.23.1420
- Dependencies - Updated Meziantou.Analyzer to 2.0.215
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.2
- Dotnet 10
- SDK - Updated DotNet SDK to 10.0.200

## [6.2.17] - 2025-06-02
### Fixed
- Tag version update where rate limited
### Changed
- Dependencies - Updated xunit.analyzers to 1.21.0
- Dependencies - Updated FunFair.Test.Common to 6.1.268.1269
- Dependencies - Updated CSharpier.MSBuild to 1.0.0
- Dependencies - Updated Nullable.Extended.Analyzer to 1.15.6581
- Dependencies - Updated Meziantou.Analyzer to 2.0.201
- Dependencies - Updated xunit.v3 to 2.0.2
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.0.1124
- Dependencies - Updated Microsoft.Extensions to 9.0.5
- Dependencies - Updated NuGet to 6.14.0
- SDK - Updated DotNet SDK to 9.0.300
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.14.15
- Dependencies - Updated Microsoft.Sbom.Targets to 4.0.3
- Dependencies - Updated SonarAnalyzer.CSharp to 10.10.0.116381
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.109.971
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.88.603
- Dependencies - Updated Credfeto.Enumeration to 1.2.101.1187

## [6.2.16] - 2025-04-10
### Added
- Ability to get and increment the next build number
### Changed
- Dependencies - Updated NSubstitute.Analyzers.CSharp to 1.0.17
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.40
- Dependencies - Updated coverlet to 6.0.2
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.1.5.315
- Dependencies - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.11
- Dependencies - Updated CSharpIsNullAnalyzer to 0.1.593
- Dependencies - Updated ThisAssembly.AssemblyInfo to 1.5.0
- SDK - Updated Dotnet to 9.0 RC1
- Dependencies - Updated NSubstitute to 5.3.0
- Dependencies - Updated LibGit2Sharp to 0.31.0
- Dependencies - Updated Nullable.Extended.Analyzer to 1.15.6495
- Dependencies - Updated xunit to 2.9.3
- Dependencies - Updated Microsoft.Sbom.Targets to 3.1.0
- Dependencies - Updated xunit.analyzers to 1.20.0
- Dependencies - Updated xunit.runner.visualstudio to 3.0.2
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.13.0
- Dependencies - Updated Roslynator.Analyzers to 4.13.1
- Dependencies - Updated SonarAnalyzer.CSharp to 10.7.0.110445
- Dependencies - Updated NuGet to 6.13.2
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.13.61
- Dependencies - Updated Microsoft.Extensions to 9.0.3
- Dependencies - Updated Credfeto.Enumeration to 1.2.71.984
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.57.416
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.74.984
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.80.786
- Dependencies - Updated Meziantou.Analyzer to 2.0.190
- Dependencies - Updated FunFair.Test.Common to 6.1.265.1215
- SDK - Updated DotNet SDK to 9.0.203

## [6.2.15] - 2023-12-24
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.127
- Dependencies - Updated SonarAnalyzer.CSharp to 9.16.0.82469
- Dependencies - Updated xunit.analyzers to 1.8.0
- Dependencies - Updated xunit to 2.6.4
- Dependencies - Updated xunit.runner.visualstudio to 2.5.6

## [6.2.14] - 2023-12-20
### Changed
- SDK - Updated DotNet SDK to 8.0.100
- Dependencies - Updated Microsoft.Extensions to 8.0.0
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.4.198
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.8.14
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.1.1.168
- Dependencies - Updated NuGet to 6.8.0
- Dependencies - Updated Roslynator.Analyzers to 4.7.0
- Dependencies - Updated LibGit2Sharp to 0.29.0
- Dependencies - Updated SonarAnalyzer.CSharp to 9.15.0.81779
- Dependencies - Updated xunit.analyzers to 1.7.0
- Dependencies - Updated xunit to 2.6.3
- Dependencies - Updated xunit.runner.visualstudio to 2.5.5
- Dependencies - Updated Nullable.Extended.Analyzer to 1.14.6129
- Dependencies - Updated FunFair.Test.Common to 6.1.23.276
- Dependencies - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.9
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.39
- Dependencies - Updated Meziantou.Analyzer to 2.0.125
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.5.0

## [6.2.13] - 2023-11-10
### Changed
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.8.0
- Dependencies - Updated Meziantou.Analyzer to 2.0.106
- Dependencies - Updated FunFair.Test.Common to 6.1.16.218

## [6.2.12] - 2023-11-05
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 9.12.0.78982
- Dependencies - Updated xunit.analyzers to 1.4.0
- Dependencies - Updated xunit.runner.visualstudio to 2.5.3
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.38
- Dependencies - Updated FunFair.Test.Common to 6.1.14.194
- Dependencies - Updated Roslynator.Analyzers to 4.6.1
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.3.1
- Dependencies - Updated Meziantou.Analyzer to 2.0.103
- Dependencies - Updated xunit to 2.6.1
- Dependencies - Updated LibGit2Sharp to 0.28.0

## [6.2.11] - 2023-10-12
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 9.11.0.78383
- Dependencies - Updated Meziantou.Analyzer to 2.0.93
- SDK - Updated DotNet SDK to 8.0.100-rc.2.23502.2
- Dependencies - Updated FunFair.Test.Common to 6.1.12.182

## [6.2.10] - 2023-09-21
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 9.10.0.77988
- Dependencies - Updated xunit.analyzers to 1.3.0
- Dependencies - Updated xunit to 2.5.1
- Dependencies - Updated xunit.runner.visualstudio to 2.5.1
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.12.90

## [6.2.9] - 2023-09-15
### Changed
- Dependencies - Updated FunFair.Test.Common to 6.1.10.156
- SDK - Updated DotNet SDK to 8.0.100-rc.1.23455.8
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.3.138

## [6.2.8] - 2023-09-14
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 9.9.0.77355
- Dependencies - Updated NSubstitute to 5.1.0
- SDK - Updated DotNet SDK to 7.0.401
- Dependencies - Updated Meziantou.Analyzer to 2.0.85
- Dependencies - Updated FunFair.Test.Common to 6.1.9.149
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.1.0.138

## [6.2.7] - 2023-08-30
### Changed
- Dependencies - Updated FunFair.Test.Common to 6.1.7.129
- Dependencies - Updated SonarAnalyzer.CSharp to 9.8.0.76515
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.37
- Dependencies - Updated Roslynator.Analyzers to 4.5.0
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.2.121
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.7.2
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.0.16.111

## [6.2.6] - 2023-08-18
### Changed
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.7.1
- Dependencies - Updated FunFair.Test.Common to 6.1.6.127

## [6.2.5] - 2023-08-10
### Added
- Packages on new NuGet feed
### Changed
- Dependencies - Updated xunit.analyzers to 1.2.0
- Dependencies - Updated xunit to 2.5.0
- Dependencies - Updated xunit.runner.visualstudio to 2.5.0
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.1.87
- SDK - Updated DotNet SDK to 7.0.400
- Dependencies - Updated Roslynator.Analyzers to 4.4.0
- Dependencies - Updated SonarAnalyzer.CSharp to 9.7.0.75501
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.7.0
- Dependencies - Updated FunFair.Test.Common to 6.1.5.120
- Dependencies - Updated NuGet to 6.7.0
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.7.30
- Dependencies - Updated Meziantou.Analyzer to 2.0.82
### Removed
- Packages on MyGet feed as MyGet has disappeared completely

## [6.2.4] - 2023-06-27
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.62
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.6.3

## [6.2.3] - 2023-06-21
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.61
- Dependencies - Updated SonarAnalyzer.CSharp to 9.4.0.72892
- Dependencies - Updated Microsoft.Extensions to 7.0.1
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.6.2
- Dependencies - Updated NuGet to 6.6.1

## [6.2.2] - 2023-06-20
### Changed
- Backed out .net 8 preview

## [6.2.1] - 2023-06-02
### Changed
- Dependencies - Updated xunit.analyzers to 1.1.0
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.2.32
- Dependencies - Updated NSubstitute.Analyzers.CSharp to 1.0.16
- Dependencies - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.8
- Dependencies - Updated NSubstitute to 5.0.0
- SDK - Updated DotNet SDK to 7.0.200
- SDK - Updated DotNet SDK to 7.0.203
- Dependencies - Updated LibGit2Sharp to 0.27.2
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.0.9.588
- Dependencies - Updated Roslynator.Analyzers to 4.3.0
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.0.18
- Dependencies - .NET 8 Preview 3
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.6.40
- Dependencies - Updated NuGet to 6.6.0
- Dependencies - Updated coverlet to 6.0.0
- Dependencies - Updated Meziantou.Analyzer to 2.0.56
- Dependencies - Updated SonarAnalyzer.CSharp to 9.2.0.71021
- Dependencies - Updated FunFair.Test.Common to 6.1.1.49
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.6.1

## [6.2.0] - 2022-11-08
### Changed
- FF-1429 - Updated NuGet to 6.3.1
  FF-1429 - Updated xunit to 2.4.2
- FF-1429 - Updated coverlet to 3.2.0
- FF-1429 - Updated AsyncFixer to 1.6.0
- FF-1429 - Updated FunFair.CodeAnalysis to 5.9.0.1493
- FF-1429 - Updated Meziantou.Analyzer to 1.0.745
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.3.48
- FF-1429 - Updated Philips.CodeAnalysis.DuplicateCodeAnalyzer to 1.1.7
- FF-1429 - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.2.29
- FF-1429 - Updated Roslynator.Analyzers to 4.1.2
- FF-1429 - Updated SecurityCodeScan.VS2019 to 5.6.7
- FF-1429 - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.7
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.47.0.55603
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 17.4.0
- FF-1429 - Updated FunFair.Test.Common to 6.0.7.2278
- FF-3881 - Updated DotNet SDK to 7.0.100
- FF-1429 - Updated Microsoft.Extensions to 7.0.0
- FF-1429 - Updated Credfeto.Enumeration.Source.Generation to 0.0.7.9

## [6.1.0] - 2022-09-20
### Changed
- FF-1429 - Updated FunFair.Test.Common to 6.0.0.1932
- FF-1429 - Updated NSubstitute to 4.4.0
- FF-3881 - Updated DotNet SDK to 6.0.302
- FF-1429 - Updated FunFair.Test.Common to 6.0.1.1951
- FF-1429 - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.7
- FF-1429 - Updated xunit.analyzers to 1.0.0
- FF-3881 - Updated DotNet SDK to 6.0.400
- FF-1429 - Updated NuGet to 6.3.0
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.3.44
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 17.3.1
- FF-1429 - Updated SecurityCodeScan.VS2019 to 5.6.7
- FF-1429 - Updated FunFair.CodeAnalysis to 5.9.0.1493
- FF-1429 - Updated Microsoft.Extensions to 6.0.2
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.45.0.54064
- FF-1429 - Updated Meziantou.Analyzer to 1.0.730

## [6.0.0] - 2022-07-05
### Added
- Enabled AOT Compilation
### Changed
- FF-1429 - Updated NSubstitute to 4.3.0
- FF-1429 - Updated coverlet to 3.1.2
- FF-3881 - Updated DotNet SDK to 6.0.102
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 17.1.0
- FF-1429 - Updated TeamCity.VSTest.TestAdapter to 1.0.35
- FF-3881 - Updated DotNet SDK to 6.0.202
- FF-1429 - Updated xunit.runner.visualstudio to 2.4.5
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.2.32
- FF-1429 - Updated AsyncFixer to 1.6.0
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 17.2.0
- FF-3881 - Updated DotNet SDK to 6.0.300
- FF-1429 - Updated FunFair.CodeAnalysis to 5.8.2.1317
- FF-1429 - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.5
- FF-1429 - Updated Roslynator.Analyzers to 4.1.1
- FF-1429 - Updated SecurityCodeScan.VS2019 to 5.6.3
- FF-1429 - Updated NuGet to 6.2.1
- FF-3881 - Updated DotNet SDK to 6.0.301
- FF-1429 - Updated FunFair.CodeAnalysis to 5.8.3.1353
- FF-1429 - Updated Meziantou.Analyzer to 1.0.704
- FF-1429 - Updated FunFair.Test.Common to 5.9.10.1914
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.41.0.50478
### Removed
- Support for Dotnet 5.0 builds

## [3.4.0] - 2021-12-10
### Changed
- FF-1429 - Updated Roslynator.Analyzers to 3.3.0
- FF-1429 - Updated FunFair.CodeAnalysis to 5.7.2.1044
- FF-1429 - Updated TeamCity.VSTest.TestAdapter to 1.0.29
- FF-1429 - Updated FunFair.CodeAnalysis to 5.7.3.1052
- FF-1429 - Updated FunFair.Test.Common to 5.7.0.1478
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.33.0.40503

## [3.3.0] - 2021-11-22
### Changed
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 17.0.0
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.0.64
- FF-1429 - Updated to Dotnet SDK 5.0.403
- FF-1429 - Updated FunFair.Test.Common to 5.6.4.1351
- FF-1429 - Updated FunFair.CodeAnalysis to 5.7.0.995
- FF-1429 - Updated NSubstitute.Analyzers.CSharp to 1.0.15
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.32.0.39516
- FF-3856 - Updated to DotNet 6.0 with DotNet 5.0 fallback
### Removed
- Unused dependencies

## [3.2.0] - 2021-08-17
### Fixed
- Pre-release tags that start with a number should strip all the leading digits so compatible with nuget.
### Changed
- FF-1429 - Updated Microsoft.Extensions to 5.0.2
- FF-1429 - Updated TeamCity.VSTest.TestAdapter to 1.0.26
- FF-1429 - Updated coverlet to 3.1.0
- FF-1429 - Updated FunFair.Test.Common to 5.5.0.1195
- FF-1429 - Updated FunFair.CodeAnalysis to 5.3.0.879
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.27.0.35380
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 16.11.0
- FF-1429 - Updated NuGet to 5.11.0
- FF-1429 - Updated Roslynator.Analyzers to 3.2.2

## [3.1.0] - 2021-06-03
### Fixed
- Support Ubuntu 20.04 with pre-release version of LibGit2Sharp
### Changed
- FF-1429 - Updated TeamCity.VSTest.TestAdapter to 1.0.25
- FF-1429 - Updated coverlet to 3.0.3
- FF-1429 - Updated FunFair.Test.Common to 5.3.0.920
- FF-1429 - Updated NuGet to 5.9.1
- FF-1429 - Updated FunFair.CodeAnalysis to 5.2.0.740
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.23.0.32424
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 16.10.0
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.10.56

## [3.0.0] - 2021-02-11
### Added
- FF-3332 - Support alternative branch based versioning strategies
### Changed
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.15.0.24505
- FF-1429 - Updated Microsoft.Extensions to 5.0.1
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.16.0.25740
- FF-1429 - Updated FunFair.CodeAnalysis to 5.0.0.619
- FF-1429 - Updated AsyncFixer to 1.4.0
- FF-1429 - Updated AsyncFixer to 1.4.1
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.17.0.26580
- FF-1429 - Updated AsyncFixer to 1.5.1
- FF-1429 - Updated Roslynator.Analyzers to 3.1.0
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.18.0.27296
- FF-1429 - Updated FunFair.CodeAnalysis to 5.1.0.658

## [2.0.0] - 2020-11-20
### Changed
- FF-1429 - Updated Microsoft.Extensions to 5.0.0
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.8.55
- FF-1429 - Updated FunFair.CodeAnalysis to 1.15.0.542
- FF-1429 - Updated Microsoft.CodeAnalysis.FxCopAnalyzers to 3.3.1
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.8.51
- Converted to .NET 5.0

## [1.16.0] - 2020-10-25
### Changed
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.8.50
- FF-1429 - Updated FunFair.CodeAnalysis to 1.15.0.518

## [1.15.0] - 2020-10-12
### Changed
- FF-2930 - Updated to .net core 3.1.403

## [1.14.0] - 2020-10-12
### Fixed
- PR's on a release or hotfix branch should not be labeled as a release.
### Changed
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.14.0.22654
- FF-1429 - Updated FunFair.CodeAnalysis to 1.14.0.468
- FF-1429 - Updated FunFair.CodeAnalysis to 1.13.0.452
- FF-1429 - Updated FunFair.CodeAnalysis to 1.12.0.445
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.13.1.21947
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.13.0.21683

## [1.13.0] - 2020-09-09
### Changed
- FF-2830 - Update all the .NET components to .NET Core 3.1.402
- FF-1429 - Updated FunFair.CodeAnalysis to 1.11.0.424
- FF-1429 - Updated Roslynator.Analyzers to 3.0.0
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.7.56
- FF-1429 - Updated FunFair.CodeAnalysis to 1.10.0.414
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.12.0.21095

## [1.12.0] - 2020-08-12
### Changed
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.11.0.20529
- FF-1429 - Updated Microsoft.CodeAnalysis.FxCopAnalyzers to 3.3.0
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.7.54
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.10.0.19839
- FF-2759 - Updated to .net core 3.1.401

## [1.11.0] - 2020-07-21
### Changed
- FF-1429 - Updated FunFair.CodeAnalysis to 1.8.0.375
- FF-1429 - Updated FunFair.CodeAnalysis to 1.7.2.364
- FF-1429 - Updated FunFair.CodeAnalysis to 1.7.1.352
- FF-1429 - Updated FunFair.CodeAnalysis to 1.7.0.347
- FF-1429 - Updated FunFair.CodeAnalysis to 1.6.0.343
- FF-1429 - Updated FunFair.CodeAnalysis to 1.6.0.339
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.9.0.19135
- FF-1429 - Updated FunFair.CodeAnalysis to 1.5.0.314
- FF-2652 - Update all the .NET components to .NET Core 3.1.302

## [1.10.0] - 2020-06-18
### Changed
- FF-2488 - Updated packages and global.json to net core 3.1.301
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.8.0.18411
- FF-1429 - Updated AsyncFixer to 1.3.0
- FF-1429 - Updated AsyncFixer to 1.1.8

## [1.9.2] - 2020-05-20
### Changed
- Removed '-feature' prefix from feature branches so can get more content in the name.

## [1.9.1] - 2020-05-19
### Changed
- FF-2386 - Update all the .NET components to .NET Core 3.1.202

## [1.9.0] - 2020-05-06
### Changed
- Replaced PR number in pre-release with Branch name where it can be found.

## [1.8.0] - 2020-04-26
### Changed
- Switched from being a nuget tool to being a dotnet tool

## [1.7.0] - 2020-03-30
### Changed
- FF-2127 - dotnet core upgraded to 3.1.201

## [1.6.0] - 2020-02-24
### Changed
- Switch to use LibGit2Sharp rather than shelling out to git.exe

## [1.5.0] - 2019-12-12
### Changed
- FF-1260 - Updated to .net core SDK 3.1.100

## [1.4.0] - 2019-09-18
### Changed
- FF-864 - Update to VS2019 and .net core SDK 2.2.6 SDK 2.2.301
- FF-950 - Updated to .net core 2.2.402

## [1.3.0] - 2019-07-12
### Changed
- FF-864 - Update to VS2019 and .net core SDK 2.2.6 SDK 2.2.301

## [1.2.0] - 2019-05-15
### Changed
- Updated to .net core 2.2.

## [1.1.0] - 2019-02-15
### Changed
- Updated to .net core 2.2.

## [1.0.0] - 2018-11-26
### Changed
- Updated FxCop version to 2.6.2
- Updated .net core 2.1 to latest LTS version