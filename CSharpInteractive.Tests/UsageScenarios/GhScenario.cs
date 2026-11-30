// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Gh", "True")]
public class GhScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [SkippableFact]
    public void Run()
    {
        // The scenario queries the GitHub API on behalf of the user, so the CLI must be authenticated
        Skip.IfNot(HasExecutable("gh"));
        Skip.If(IsGhUnauthenticated());

        // $visible=true
        // $tag=09 GitHub CLI
        // $priority=01
        // $description=Checking the GitHub CLI state and requesting the API
        // {
        // ## using HostApi;

        // Prints the authentication state of every known GitHub host
        new GhAuthStatus()
            .Run().EnsureSuccess();

        // Requests any GitHub API endpoint and selects a value with jq
        var repository = "";
        new GhApi("repos/cli/cli")
            .WithJq(".full_name")
            .Run(o => repository = o.Line.Trim())
            .EnsureSuccess();
        Info($"The repository is {repository}");

        // Shows the status of the issues of the current repository
        new GhStatus()
            .Run().EnsureSuccess();
        // }
    }

    private bool IsGhUnauthenticated() =>
        new GhAuthStatus()
            .Run()
            .ExitCode != 0;
}
