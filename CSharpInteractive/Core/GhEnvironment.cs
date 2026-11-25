// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

using System.Runtime.InteropServices;
using HostApi;

internal class GhEnvironment(
    IEnvironment environment,
    IFileExplorer fileExplorer) : ITraceSource, IGhEnvironment
{
    public string Path
    {
        get
        {
            var executable = environment.OperatingSystemPlatform == OSPlatform.Windows ? "gh.exe" : "gh";
            try
            {
                return fileExplorer.FindFiles(executable, "GH_HOME").FirstOrDefault() ?? executable;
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
            yield return new Text($"GhPath: {Path}");
            yield return Text.NewLine;
        }
    }
}
