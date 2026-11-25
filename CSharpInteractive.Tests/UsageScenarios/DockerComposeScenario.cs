// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Docker", "True")]
public class DockerComposeScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [Fact(Skip = "")]
    public void Run()
    {
        // $visible=true
        // $tag=06 Docker CLI
        // $priority=04
        // $description=Running a compose project
        // {
        // ## using HostApi;

        // Creates a compose file with a single service
        File.WriteAllText("compose.yaml", "services:\n  app:\n    image: mcr.microsoft.com/dotnet/sdk\n    command: [\"sleep\", \"60\"]\n");

        // Creates and starts the services and waits until they are healthy
        new DockerComposeUp()
            .WithProjectFiles("compose.yaml")
            .WithProjectName("my-project")
            .WithWait(true)
            .WithWaitTimeout(120)
            .Run().EnsureSuccess();

        // Runs a command inside the running service container
        new DockerComposeExec()
            .WithProjectFiles("compose.yaml")
            .WithProjectName("my-project")
            .WithService("app")
            .WithCommandLine(new CommandLine("dotnet", "--version"))
            .Run().EnsureSuccess();

        // Shows the last lines of the service logs
        new DockerComposeLogs()
            .WithProjectFiles("compose.yaml")
            .WithProjectName("my-project")
            .WithTail("20")
            .Run().EnsureSuccess();

        // Stops the services and removes the containers and the networks
        new DockerComposeDown()
            .WithProjectFiles("compose.yaml")
            .WithProjectName("my-project")
            .WithVolumes(true)
            .Run().EnsureSuccess();
        // }
    }
}
