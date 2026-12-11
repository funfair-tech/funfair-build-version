using System;
using System.ComponentModel;

namespace FunFair.BuildVersion.GitTagBuildNumber.Exceptions;

[Description("Build number allocation failed with an error that cannot be retried")]
public sealed partial class BuildNumberAllocationPermanentFailureException : Exception;
