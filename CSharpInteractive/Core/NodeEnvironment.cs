// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

using System.Runtime.InteropServices;
using HostApi;

internal class NodeEnvironment(
    IEnvironment environment,
    IFileExplorer fileExplorer) : ITraceSource, INodeEnvironment
{
    public string NodePath => FindExecutable("node", "node.exe");

    // npm is distributed as a command script on Windows, so the executable is npm.cmd rather than npm.exe.
    public string NpmPath => FindExecutable("npm", "npm.cmd");

    [ExcludeFromCodeCoverage]
    public IEnumerable<Text> Trace
    {
        get
        {
            yield return new Text($"NodePath: {NodePath}");
            yield return Text.NewLine;
            yield return new Text($"NpmPath: {NpmPath}");
            yield return Text.NewLine;
        }
    }

    private string FindExecutable(string name, string windowsName)
    {
        var executable = environment.OperatingSystemPlatform == OSPlatform.Windows ? windowsName : name;
        try
        {
            return fileExplorer.FindFiles(executable, "NODE_HOME").FirstOrDefault() ?? executable;
        }
        catch
        {
            // ignored
        }

        return executable;
    }
}
