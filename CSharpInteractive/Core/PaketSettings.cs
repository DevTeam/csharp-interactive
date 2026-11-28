// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi.Internal.Paket;

internal class PaketSettings(IPaketEnvironment paketEnvironment) : IPaketSettings
{
    public string PaketExecutablePath => paketEnvironment.Path;
}
