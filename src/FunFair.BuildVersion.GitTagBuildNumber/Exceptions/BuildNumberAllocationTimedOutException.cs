using System;
using System.ComponentModel;

namespace FunFair.BuildVersion.GitTagBuildNumber.Exceptions;

[Description("Timed out allocating a build number")]
public sealed partial class BuildNumberAllocationTimedOutException : Exception;
