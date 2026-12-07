// ReSharper disable InconsistentNaming

namespace CSharpInteractive.Tests.Integration;

/// <summary>
/// Checks how the host reports problems under GitHub Actions and Azure DevOps, where a located error and warning
/// become an annotation of the build log.
/// </summary>
[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
public class CIGitHubActionsScriptRunTests
{
    private const int InitialLinesCount = 3;

    // A test starts from the variables that turn every service off and turns on the one it checks, because
    // a runner of another service would otherwise decide the type first and the test would check nothing.
    private static readonly (string, string)[] GitHubActionsVars = [..TestTool.DefaultVars, ("GITHUB_ACTIONS", "true")];
    private static readonly (string, string)[] AzureDevOpsVars = [..TestTool.DefaultVars, ("TF_BUILD", "True")];

    [Fact]
    public void ShouldAnnotateCompilationErrorInGitHubActions()
    {
        // When
        var result = TestTool.Run([], [], GitHubActionsVars, "i = 10;");

        // Then
        result.ExitCode.ShouldBe(1, result.ToString());
        // The file is the path of the script that the host knows, so the annotation names it in full.
        var annotations = result.StdOut.Where(i => i.StartsWith("::error file=", StringComparison.Ordinal)).ToList();
        annotations.Count.ShouldBe(1, result.ToString());
        var annotation = annotations[0];
        annotation.Contains("script.csx", StringComparison.Ordinal).ShouldBeTrue(result.ToString());
        annotation.Contains("line=1", StringComparison.Ordinal).ShouldBeTrue(result.ToString());
        annotation.Contains("title=CS0103", StringComparison.Ordinal).ShouldBeTrue(result.ToString());
    }

    [Fact]
    public void ShouldAnnotateCompilationErrorInAzureDevOps()
    {
        // When
        var result = TestTool.Run([], [], AzureDevOpsVars, "i = 10;");

        // Then
        result.ExitCode.ShouldBe(1, result.ToString());
        result.StdOut.Count(i => i.StartsWith("##vso[task.logissue type=error;sourcepath=", StringComparison.Ordinal)).ShouldBe(1, result.ToString());
        result.StdOut.ShouldContain(i => i.Contains("linenumber=1", StringComparison.Ordinal), result.ToString());
        result.StdOut.ShouldContain(i => i.Contains("code=CS0103", StringComparison.Ordinal), result.ToString());
    }

    [Fact]
    public void ShouldNotAnnotateAnErrorOfTheHostWithoutALocation()
    {
        // When
        var result = TestTool.Run([], [], GitHubActionsVars, """Error("My error", "errId");""");

        // Then
        result.ExitCode.ShouldBe(1, result.ToString());
        result.StdOut.Any(i => i.StartsWith("::error", StringComparison.Ordinal)).ShouldBeFalse(result.ToString());
        result.StdErr.ShouldContain(i => i.Contains("My error", StringComparison.Ordinal), result.ToString());
    }

    [Fact]
    public void ShouldKeepTheUsualOutputInGitHubActions()
    {
        // When
        var result = TestTool.Run([], [], GitHubActionsVars, """Console.WriteLine("Hello");""");

        // Then
        result.ExitCode.ShouldBe(0, result.ToString());
        result.StdErr.ShouldBeEmpty(result.ToString());
        result.StdOut.Count.ShouldBe(InitialLinesCount + 1, result.ToString());
        result.StdOut.Contains("Hello").ShouldBeTrue(result.ToString());
    }
}
