// ReSharper disable InconsistentNaming

namespace CSharpInteractive.Core;

internal enum CIType
{
    Unknown,
    TeamCity,
    GitLab,
    AzureDevOps,

    /// <summary>
    /// GitHub Actions, whose build log accepts workflow commands such as <c>::error file=a.cs,line=1::text</c>.
    /// </summary>
    GitHubActions
}