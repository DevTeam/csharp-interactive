// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

using System.Runtime.InteropServices;
using HostApi;

internal class GitLabEnvironment(
    IEnvironment environment,
    IFileExplorer fileExplorer) : ITraceSource, IGitLabEnvironment
{
    public string Path
    {
        get
        {
            var executable = environment.OperatingSystemPlatform == OSPlatform.Windows ? "glab.exe" : "glab";
            try
            {
                return fileExplorer.FindFiles(executable, "GLAB_HOME").FirstOrDefault() ?? executable;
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
            yield return new Text($"GitLabPath: {Path}");
            yield return Text.NewLine;
        }
    }
}
