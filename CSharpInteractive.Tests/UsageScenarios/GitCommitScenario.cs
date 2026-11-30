// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Git", "True")]
public class GitCommitScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [SkippableFact]
    public void Run()
    {
        Skip.IfNot(HasExecutable("git"));

        // A commit requires at least one change, and the scenario runs in an empty temporary directory
        File.WriteAllText("README.md", "# Sample");

        // $visible=true
        // $tag=08 Git CLI
        // $priority=01
        // $description=Committing the changes
        // {
        // ## using HostApi;

        // Creates a repository in the current directory
        new GitInit()
            .WithInitialBranch("main")
            .Run().EnsureSuccess();

        // Sets the committer identity for this repository
        new GitConfig()
            .WithName("user.name")
            .WithValue("John Doe")
            .Run().EnsureSuccess();

        new GitConfig()
            .WithName("user.email")
            .WithValue("john.doe@example.com")
            .Run().EnsureSuccess();

        // Stages all the changes, including the new files
        new GitAdd()
            .WithAll(true)
            .Run().EnsureSuccess();

        // Commits the staged changes
        new GitCommit()
            .WithMessages("Initial commit")
            .Run().EnsureSuccess();

        // Shows the last commit in a compact form
        new GitLog()
            .WithOneline(true)
            .WithMaxCount(1)
            .Run().EnsureSuccess();
        // }
    }
}
