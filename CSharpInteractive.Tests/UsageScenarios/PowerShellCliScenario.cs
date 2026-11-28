// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("PowerShell", "True")]
public class PowerShellCliScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [SkippableFact]
    public void Run()
    {
        Skip.IfNot(HasExecutable("pwsh"));

        // $visible=true
        // $tag=15 PowerShell CLI
        // $priority=01
        // $description=Running the PowerShell script, the command text and the custom commands
        // {
        // ## using HostApi;

        // Runs the command text and passes the parameters to it, which are available in the automatic $args variable
        new PowerShell()
            .WithCommand("Write-Output \"Hello from PowerShell\"")
            .Run().EnsureSuccess();

        // Writes the script file and runs it with the arguments that follow the script path
        File.WriteAllText("hello.ps1", "param($Name) Write-Output \"Hello, $Name\"");
        new PowerShell()
            .WithFilePath("hello.ps1")
            .WithFileArguments("-Name", "Cake")
            .Run().EnsureSuccess();

        // The mode option must be the last one, so the script arguments follow it
        var text = "";
        new PowerShell()
            .WithNoProfile(true)
            .WithNonInteractive(true)
            .WithCommand("[Console]::Out.Write('42')")
            .Run(o => text = o.Line.Trim())
            .EnsureSuccess();
        Info($"The command printed {text}");

        // Any pwsh command that has no typed command line runs through PowerShellCustom
        new PowerShellCustom("-NoProfile", "-Command", "Get-Date -Format 'yyyy-MM-dd'")
            .Run().EnsureSuccess();
        // }
    }
}
