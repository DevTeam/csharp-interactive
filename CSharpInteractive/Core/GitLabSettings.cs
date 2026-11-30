// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi.Internal.GitLab;

internal class GitLabSettings(IGitLabEnvironment gitLabEnvironment) : IGitLabSettings
{
    public string GitLabExecutablePath => gitLabEnvironment.Path;
}
