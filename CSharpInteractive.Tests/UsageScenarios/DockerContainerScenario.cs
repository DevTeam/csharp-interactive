// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Docker", "True")]
public class DockerContainerScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [Fact(Skip = "")]
    public void Run()
    {
        // $visible=true
        // $tag=06 Docker CLI
        // $priority=03
        // $description=Managing a container
        // {
        // ## using HostApi;

        // Creates and starts a container
        new DockerRun("mcr.microsoft.com/dotnet/sdk")
            .WithName("my-container")
            .WithAutoRemove(true)
            .AddArgs("sleep", "30")
            .Run().EnsureSuccess();

        // Runs a command inside the running container
        new DockerExec()
            .WithContainer("my-container")
            .WithCommandLine(new CommandLine("dotnet", "--version"))
            .Run().EnsureSuccess();

        // Lists the running containers by the name filter
        new DockerPs()
            .WithFilters("name=my-container")
            .WithFormat("{{.Names}}")
            .Run().EnsureSuccess();

        // Stops the container
        new DockerStop()
            .WithContainers("my-container")
            .WithTimeout(5)
            .Run().EnsureSuccess();
        // }
    }
}
