// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

using System.Runtime.InteropServices;
using HostApi;

internal class PaketEnvironment(
    IEnvironment environment,
    IFileExplorer fileExplorer) : ITraceSource, IPaketEnvironment
{
    public string Path
    {
        get
        {
            // Paket 12 is distributed as the dotnet tool only; the same executable name is used by
            // the paket.exe of the older versions and by the bootstrapper.
            var executable = environment.OperatingSystemPlatform == OSPlatform.Windows ? "paket.exe" : "paket";
            try
            {
                return fileExplorer.FindFiles(executable, "PAKET_HOME").FirstOrDefault() ?? executable;
            }
            catch
            {
                // ignored
            }

            return executable;
        }
    }

    [ExcludeFromCodeCoverage]
    public IEnumerable<Text> Trace
    {
        get
        {
            yield return new Text($"PaketPath: {Path}");
            yield return Text.NewLine;
        }
    }
}
