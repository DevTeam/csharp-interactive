// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi.Internal.Jenkins;

internal class JenkinsSettings(IJenkinsEnvironment jenkinsEnvironment) : IJenkinsSettings
{
    public string JenkinsExecutablePath => jenkinsEnvironment.Path;
}
