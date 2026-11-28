// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Paket", "True")]
public class PaketCliScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [SkippableFact]
    public void Run()
    {
        Skip.IfNot(HasExecutable("paket"));

        // $visible=true
        // $tag=17 Paket CLI
        // $priority=01
        // $description=Creating the dependency file and checking the installed Paket version
        // {
        // ## using HostApi;

        // Creates an empty paket.dependencies file in the current directory
        new PaketInit()
            .WithVerbose(true)
            .Run().EnsureSuccess();

        // Any Paket command that has no typed command line runs through PaketCustom,
        // for example the version of the installed Paket
        var version = "";
        new PaketCustom("--version")
            .Run(o => version = o.Line.Trim())
            .EnsureSuccess();
        Info($"The Paket version is {version}");
        // }
    }
}
