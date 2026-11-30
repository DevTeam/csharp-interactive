// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("GitLab", "True")]
public class GitLabCliScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [SkippableFact]
    public void Run()
    {
        Skip.IfNot(HasExecutable("glab"));

        // $visible=true
        // $tag=21 GitLab CLI
        // $priority=01
        // $description=Checking the GitLab CLI state and requesting the GitLab API
        // {
        // ## using HostApi;

        // Prints the installed and the latest version of the GitLab CLI
        new GitLabVersion()
            .Run().EnsureSuccess();

        // Requests a GitLab API endpoint and prints the response as JSON
        var project = "";
        new GitLabApi("projects/gitlab-org%2Fcli")
            .WithOutput("json")
            .Run(o => project = o.Line.Trim())
            .EnsureSuccess();
        Info(project);

        // Any glab command that has no typed command line runs through GitLabCustom
        new GitLabCustom("config", "get", "host")
            .Run().EnsureSuccess();
        // }
    }
}
