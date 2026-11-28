// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Cake", "True")]
public class CakeCliScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [SkippableFact]
    public void Run()
    {
        Skip.IfNot(HasExecutable("dotnet-cake"));

        // $visible=true
        // $tag=16 Cake CLI
        // $priority=01
        // $description=Running the Cake build script with the targets and the script arguments
        // {
        // ## using HostApi;

        // Writes the simplest build script, which prints the value passed by the script argument
        File.WriteAllText("build.cake", "var who = Argument(\"who\", \"world\");\nTask(\"Hello\").Does(() => Information($\"Hello, {who}\"));\nRunTarget(\"Hello\");\n");

        // Runs the script, selects the target task and passes the script arguments
        new Cake()
            .WithScript("build.cake")
            .WithTargets("Hello")
            .WithVerbosity("Minimal")
            .Run().EnsureSuccess();

        // The arguments that are not modelled explicitly follow all the other ones and reach the script
        (new Cake()
            .WithScript("build.cake")
            .WithTargets("Hello")
            + "--who=Cake").Run().EnsureSuccess();

        // Displays the dependency tree of the script without running the tasks
        new Cake()
            .WithScript("build.cake")
            .WithTree(true)
            .Run().EnsureSuccess();

        // Any Cake command that has no typed command line runs through CakeCustom
        var version = "";
        new CakeCustom("--version")
            .Run(o => version = o.Line.Trim())
            .EnsureSuccess();
        Info($"The Cake version is {version}");
        // }
    }
}
