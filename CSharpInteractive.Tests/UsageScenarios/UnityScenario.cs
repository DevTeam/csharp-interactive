// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Unity", "True")]
public class UnityScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [SkippableFact]
    public void Run()
    {
        // The scenario builds and tests a real Unity project, so it needs the Unity CLI
        // on Windows with a machine-wide account; without one it cannot run at all
        Skip.IfNot(OperatingSystem.IsWindows());
        Skip.IfNot(HasExecutable("unity"));
        Skip.IfNot(Directory.Exists(Path.Combine("ProjectSettings")));

        // $visible=true
        // $tag=10 Unity CLI
        // $priority=01
        // $description=Building and testing a Unity project
        // {
        // ## using HostApi;

        // Prints the Unity CLI version and its diagnostics
        new UnityVersion().Run().EnsureSuccess();
        new UnityDoctor().Run().EnsureSuccess();

        // Installs the editor with the Android and WebGL modules
        new UnityInstall()
            .WithVersion("6000.3.8f1")
            .WithModule("android", "webgl")
            .Run().EnsureSuccess();

        Info("The editor is installed with the required modules");

        // Builds the project for the Windows standalone target
        new UnityBuild()
            .WithProject(".")
            .WithTarget("StandaloneWindows64")
            .WithOutput("build/MyApp.exe")
            .Run().EnsureSuccess();

        // Runs the EditMode tests and writes a JUnit report
        new UnityTest()
            .WithProject(".")
            .WithMode("EditMode")
            .WithOutput("build/tests.xml")
            .Run().EnsureSuccess();

        // Opens the project in the matching editor, shows the connected editors and closes it
        new UnityOpen()
            .WithProject(".")
            .WithWait(true)
            .Run().EnsureSuccess();
        new UnityStatus().Run().EnsureSuccess();
        new UnityClose()
            .WithProject(".")
            .Run().EnsureSuccess();
        // }
    }
}
