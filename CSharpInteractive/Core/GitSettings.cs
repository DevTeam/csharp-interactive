// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi.Internal.Git;

internal class GitSettings(IGitEnvironment gitEnvironment) : IGitSettings
{
    public string GitExecutablePath => gitEnvironment.Path;
}
