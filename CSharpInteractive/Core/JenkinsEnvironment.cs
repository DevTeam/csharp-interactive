// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

using System.Runtime.InteropServices;
using HostApi;

internal class JenkinsEnvironment(
    IEnvironment environment,
    IFileExplorer fileExplorer) : ITraceSource, IJenkinsEnvironment
{
    public string Path
    {
        get
        {
            var executable = environment.OperatingSystemPlatform == OSPlatform.Windows ? "jenkins-cli.jar" : "jenkins-cli";
            try
            {
                return fileExplorer.FindFiles(executable, "JENKINS_HOME").FirstOrDefault() ?? executable;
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
            yield return new Text($"JenkinsPath: {Path}");
            yield return Text.NewLine;
        }
    }
}
