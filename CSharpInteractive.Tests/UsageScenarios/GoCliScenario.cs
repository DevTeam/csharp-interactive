// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Go", "True")]
public class GoCliScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [SkippableFact]
    public void Run()
    {
        Skip.IfNot(HasExecutable("go"));

        // $visible=true
        // $tag=19 Go CLI
        // $priority=01
        // $description=Printing the Go version, the build environment and the module information
        // {
        // ## using HostApi;

        // Prints the installed Go version
        new GoVersion()
            .Run().EnsureSuccess();

        // Prints the Go build environment
        new GoEnv()
            .WithJson(true)
            .Run().EnsureSuccess();

        // Lists the modules of the current module and of the module cache
        new GoList()
            .WithModules(true)
            .Run().EnsureSuccess();

        // Any Go command that has no typed command line runs through GoCustom,
        // for example the environment variable query
        new GoCustom("env", "GOROOT")
            .Run().EnsureSuccess();
        // }
    }
}
