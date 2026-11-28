// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi.Internal.Mvn;

internal class MavenSettings(IMavenEnvironment mavenEnvironment) : IMavenSettings
{
    public string MavenExecutablePath => mavenEnvironment.Path;
}
