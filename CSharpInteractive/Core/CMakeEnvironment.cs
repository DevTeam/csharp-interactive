// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

using System.Runtime.InteropServices;
using HostApi;

internal class CMakeEnvironment(
    IEnvironment environment,
    IFileExplorer fileExplorer) : ITraceSource, ICMakeEnvironment
{
    public string CMakePath => Find("cmake");

    public string CTestPath => Find("ctest");

    public string CPackPath => Find("cpack");

    [ExcludeFromCodeCoverage]
    public IEnumerable<Text> Trace
    {
        get
        {
            yield return new Text($"CMakePath: {CMakePath}");
            yield return Text.NewLine;
        }
    }

    private string Find(string tool)
    {
        var executable = environment.OperatingSystemPlatform == OSPlatform.Windows ? $"{tool}.exe" : tool;
        try
        {
            return fileExplorer.FindFiles(executable, "CMAKE_HOME").FirstOrDefault() ?? executable;
        }
        catch
        {
            // ignored
        }

        return executable;
    }
}
