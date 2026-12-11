using System.Diagnostics;
using System.Net;

namespace FunFair.BuildVersion.GitTagBuildNumber.Github;

[DebuggerDisplay("Success: {Success}, StatusCode: {StatusCode}, BuildNumber: {BuildNumber}")]
internal readonly record struct LatestBuildNumber(bool Success, HttpStatusCode StatusCode, int BuildNumber);
