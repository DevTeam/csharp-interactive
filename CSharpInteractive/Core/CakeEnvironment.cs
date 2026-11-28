// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

using System.Runtime.InteropServices;
using HostApi;

internal class CakeEnvironment(
    IEnvironment environment,
    IFileExplorer fileExplorer) : ITraceSource, ICakeEnvironment
{
    public string Path
    {
        get
        {
            // The Cake CLI is installed as the dotnet-cake global tool, so the tool name differs from
            // the "cake" command of the Cake bootstrapper scripts.
            var executable = environment.OperatingSystemPlatform == OSPlatform.Windows ? "dotnet-cake.exe" : "dotnet-cake";
            try
            {
                return fileExplorer.FindFiles(executable, "CAKE_HOME").FirstOrDefault() ?? executable;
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
            yield return new Text($"CakePath: {Path}");
            yield return Text.NewLine;
        }
    }
}
