// ReSharper disable InconsistentNaming

namespace HostApi.Internal.Jdk;

internal interface IJdkSettings
{
    string JavaExecutablePath { get; }

    string JavacExecutablePath { get; }

    string JarExecutablePath { get; }

    string JavadocExecutablePath { get; }

    string JshellExecutablePath { get; }
}
