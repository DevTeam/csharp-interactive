// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

using System.Runtime.InteropServices;
using HostApi;

internal class GitEnvironment(
    IEnvironment environment,
    IFileExplorer fileExplorer) : ITraceSource, IGitEnvironment
{
    public string Path
    {
        get
        {
            var executable = environment.OperatingSystemPlatform == OSPlatform.Windows ? "git.exe" : "git";
            try
            {
                return fileExplorer.FindFiles(executable, "GIT_HOME").FirstOrDefault() ?? executable;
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
            yield return new Text($"GitPath: {Path}");
            yield return Text.NewLine;
        }
    }
}
