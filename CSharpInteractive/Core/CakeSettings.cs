// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi.Internal.Cake;

internal class CakeSettings(ICakeEnvironment cakeEnvironment) : ICakeSettings
{
    public string CakeExecutablePath => cakeEnvironment.Path;
}
