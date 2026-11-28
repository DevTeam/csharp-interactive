// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

using System.Runtime.InteropServices;
using HostApi;

internal class PowerShellEnvironment(
    IEnvironment environment,
    IFileExplorer fileExplorer) : ITraceSource, IPowerShellEnvironment
{
    public string Path
    {
        get
        {
            var executable = environment.OperatingSystemPlatform == OSPlatform.Windows ? "pwsh.exe" : "pwsh";
            try
            {
                return fileExplorer.FindFiles(executable, "POWERSHELL_HOME").FirstOrDefault() ?? executable;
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
            yield return new Text($"PowerShellPath: {Path}");
            yield return Text.NewLine;
        }
    }
}
