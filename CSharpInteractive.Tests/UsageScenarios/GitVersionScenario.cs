// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Git", "True")]
public class GitVersionScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [SkippableFact]
    public void Run()
    {
        Skip.IfNot(HasExecutable("git"));

        // The scenario reads the current branch, so it needs a repository with a commit,
        // because the scenario runs in an empty temporary directory
        new GitInit()
            .WithInitialBranch("main")
            .Run().EnsureSuccess();

        new GitConfig()
            .WithName("user.name")
            .WithValue("John Doe")
            .Run().EnsureSuccess();

        new GitConfig()
            .WithName("user.email")
            .WithValue("john.doe@example.com")
            .Run().EnsureSuccess();

        File.WriteAllText("README.md", "# Sample");
        new GitAdd()
            .WithAll(true)
            .Run().EnsureSuccess();

        new GitCommit()
            .WithMessages("Initial commit")
            .Run().EnsureSuccess();

        // $visible=true
        // $tag=08 Git CLI
        // $priority=02
        // $description=Getting the version and running a custom command
        // {
        // ## using HostApi;

        // Prints the installed git version
        new GitVersion()
            .Run().EnsureSuccess();

        // Any git command that has no typed command line runs through GitCustom,
        // for example the current branch name
        var branch = "";
        new GitCustom("rev-parse", "--abbrev-ref", "HEAD")
            .Run(o => branch = o.Line.Trim())
            .EnsureSuccess();
        Info($"The current branch is {branch}");
        // }
    }
}
