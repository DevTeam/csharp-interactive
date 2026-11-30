// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

using System.Runtime.InteropServices;
using HostApi;

internal class RustEnvironment(
    IEnvironment environment,
    IFileExplorer fileExplorer) : ITraceSource, IRustEnvironment
{
    public string CargoPath => FindExecutable("cargo");

    public string RustcPath => FindExecutable("rustc");

    [ExcludeFromCodeCoverage]
    public IEnumerable<Text> Trace
    {
        get
        {
            yield return new Text($"CargoPath: {CargoPath}");
            yield return Text.NewLine;
            yield return new Text($"RustcPath: {RustcPath}");
            yield return Text.NewLine;
        }
    }

    private string FindExecutable(string name)
    {
        var executable = environment.OperatingSystemPlatform == OSPlatform.Windows ? $"{name}.exe" : name;
        try
        {
            return fileExplorer.FindFiles(executable, "RUSTUP_HOME", "CARGO_HOME").FirstOrDefault() ?? executable;
        }
        catch
        {
            // ignored
        }

        return executable;
    }
}
