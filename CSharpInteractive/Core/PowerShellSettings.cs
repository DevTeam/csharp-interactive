// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi.Internal.Pwsh;

internal class PowerShellSettings(IPowerShellEnvironment powerShellEnvironment) : IPowerShellSettings
{
    public string PowerShellExecutablePath => powerShellEnvironment.Path;
}
