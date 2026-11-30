// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Node", "True")]
public class NodeCliScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [SkippableFact]
    public void Run()
    {
        Skip.IfNot(HasExecutable("node"));

        // $visible=true
        // $tag=18 Node.js CLI
        // $priority=01
        // $description=Running the Node.js runtime and managing the packages with npm
        // {
        // ## using HostApi;

        // Prints the installed Node.js version
        new Node("--version")
            .Run().EnsureSuccess();

        // Prints the installed npm version
        new Npm("--version")
            .Run().EnsureSuccess();

        // Prints the configured npm registry: the subcommand and its arguments follow the options
        new NpmConfig("get", "registry")
            .Run().EnsureSuccess();

        // Any Node.js command that has no typed command line runs through NodeCustom,
        // for example the code passed as a string
        var greeting = "";
        new NodeCustom("-e", "console.log('Hello from Node.js')")
            .Run(o => greeting = o.Line.Trim())
            .EnsureSuccess();
        Info(greeting);
        // }
    }
}
