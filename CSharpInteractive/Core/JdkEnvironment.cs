// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

using System.Runtime.InteropServices;
using HostApi;

internal class JdkEnvironment(
    IEnvironment environment,
    IFileExplorer fileExplorer) : ITraceSource, IJdkEnvironment
{
    public string JavaPath => FindPath("java");

    public string JavacPath => FindPath("javac");

    public string JarPath => FindPath("jar");

    public string JavadocPath => FindPath("javadoc");

    public string JshellPath => FindPath("jshell");

    [ExcludeFromCodeCoverage]
    public IEnumerable<Text> Trace
    {
        get
        {
            yield return new Text($"JavaPath: {JavaPath}");
            yield return Text.NewLine;
            yield return new Text($"JavacPath: {JavacPath}");
            yield return Text.NewLine;
            yield return new Text($"JarPath: {JarPath}");
            yield return Text.NewLine;
            yield return new Text($"JavadocPath: {JavadocPath}");
            yield return Text.NewLine;
            yield return new Text($"JshellPath: {JshellPath}");
            yield return Text.NewLine;
        }
    }

    private string FindPath(string name)
    {
        var executable = environment.OperatingSystemPlatform == OSPlatform.Windows ? name + ".exe" : name;
        try
        {
            return fileExplorer.FindFiles(executable, "JAVA_HOME").FirstOrDefault() ?? executable;
        }
        catch
        {
            // ignored
        }

        return executable;
    }
}
