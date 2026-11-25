// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

using System.Runtime.InteropServices;
using HostApi;

internal class UnityEnvironment(
    IEnvironment environment,
    IFileExplorer fileExplorer) : ITraceSource, IUnityEnvironment
{
    public string Path
    {
        get
        {
            var executable = environment.OperatingSystemPlatform == OSPlatform.Windows ? "unity.exe" : "unity";
            try
            {
                return fileExplorer.FindFiles(executable, "UNITY_CLI_HOME").FirstOrDefault() ?? executable;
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
            yield return new Text($"UnityPath: {Path}");
            yield return Text.NewLine;
        }
    }
}
