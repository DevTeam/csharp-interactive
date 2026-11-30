namespace HostApi.Internal.Rust;

internal interface IRustSettings
{
    string CargoExecutablePath { get; }

    string RustcExecutablePath { get; }
}
