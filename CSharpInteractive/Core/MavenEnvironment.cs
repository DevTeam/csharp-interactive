// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

using System.Runtime.InteropServices;
using HostApi;

internal class MavenEnvironment(
    IEnvironment environment,
    IFileExplorer fileExplorer) : ITraceSource, IMavenEnvironment
{
    public string Path
    {
        get
        {
            // The mvn distribution on Windows is a batch file, so the executable name differs by platform.
            var executable = environment.OperatingSystemPlatform == OSPlatform.Windows ? "mvn.cmd" : "mvn";
            try
            {
                return fileExplorer.FindFiles(executable, "MAVEN_HOME").FirstOrDefault() ?? executable;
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
            yield return new Text($"MavenPath: {Path}");
            yield return Text.NewLine;
        }
    }
}
