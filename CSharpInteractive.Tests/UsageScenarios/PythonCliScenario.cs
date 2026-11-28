// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Python", "True")]
public class PythonCliScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [Fact(Skip = "")]
    public void Run()
    {
        // $visible=true
        // $tag=13 Python CLI
        // $priority=01
        // $description=Running the Python interpreter and managing the Python packages with pip
        // {
        // ## using HostApi;

        // Prints the installed Python version
        new Python()
            .WithVersion(true)
            .Run().EnsureSuccess();

        // Prints the installed pip version
        new Pip()
            .WithShowVersion(true)
            .Run().EnsureSuccess();

        // Lists the installed packages in the JSON format
        new PipList()
            .WithFormat("json")
            .Run().EnsureSuccess();

        // Any Python interpreter command that has no typed command line runs through PythonCustom,
        // for example the code passed as a string
        var greeting = "";
        new PythonCustom("-c", "print('Hello from Python')")
            .Run(o => greeting = o.Line.Trim())
            .EnsureSuccess();
        Info(greeting);
        // }
    }
}
