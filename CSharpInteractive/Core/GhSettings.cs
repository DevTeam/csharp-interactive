// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi.Internal.Gh;

internal class GhSettings(IGhEnvironment ghEnvironment) : IGhSettings
{
    public string GhExecutablePath => ghEnvironment.Path;
}
