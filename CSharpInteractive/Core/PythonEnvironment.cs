// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

using System.Runtime.InteropServices;
using HostApi;

internal class PythonEnvironment(
    IEnvironment environment,
    IFileExplorer fileExplorer) : ITraceSource, IPythonEnvironment
{
    public string PythonPath => FindExecutable("python");

    public string PipPath => FindExecutable("pip");

    [ExcludeFromCodeCoverage]
    public IEnumerable<Text> Trace
    {
        get
        {
            yield return new Text($"PythonPath: {PythonPath}");
            yield return Text.NewLine;
            yield return new Text($"PipPath: {PipPath}");
            yield return Text.NewLine;
        }
    }

    private string FindExecutable(string name)
    {
        var executable = environment.OperatingSystemPlatform == OSPlatform.Windows ? $"{name}.exe" : name;
        try
        {
            return fileExplorer.FindFiles(executable, "PYTHON_HOME").FirstOrDefault() ?? executable;
        }
        catch
        {
            // ignored
        }

        return executable;
    }
}
