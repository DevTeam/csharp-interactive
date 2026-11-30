// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi.Internal.Go;

internal class GoSettings(IGoEnvironment goEnvironment) : IGoSettings
{
    public string GoExecutablePath => goEnvironment.Path;
}
