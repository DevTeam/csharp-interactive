// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi.Internal.Rust;

internal class RustSettings(IRustEnvironment rustEnvironment) : IRustSettings
{
    public string CargoExecutablePath => rustEnvironment.CargoPath;

    public string RustcExecutablePath => rustEnvironment.RustcPath;
}
