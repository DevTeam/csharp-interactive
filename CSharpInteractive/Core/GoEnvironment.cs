// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

using System.Runtime.InteropServices;
using HostApi;

internal class GoEnvironment(
    IEnvironment environment,
    IFileExplorer fileExplorer) : ITraceSource, IGoEnvironment
{
    public string Path
    {
        get
        {
            var executable = environment.OperatingSystemPlatform == OSPlatform.Windows ? "go.exe" : "go";
            try
            {
                return fileExplorer.FindFiles(executable, "GO_HOME").FirstOrDefault() ?? executable;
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
            yield return new Text($"GoPath: {Path}");
            yield return Text.NewLine;
        }
    }
}
