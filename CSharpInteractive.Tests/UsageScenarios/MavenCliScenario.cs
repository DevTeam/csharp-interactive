// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Maven", "True")]
public class MavenCliScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [Fact(Skip = "")]
    public void Run()
    {
        // $visible=true
        // $tag=12 Maven CLI
        // $priority=01
        // $description=Running a Maven build
        // {
        // ## using HostApi;

        // Prints the installed Maven version
        new Maven()
            .WithVersion(true)
            .Run().EnsureSuccess();

        // Creates the minimal project to build
        File.WriteAllText(
            "pom.xml",
            """
            <project xmlns="http://maven.apache.org/POM/4.0.0">
              <modelVersion>4.0.0</modelVersion>
              <groupId>com.example</groupId>
              <artifactId>example</artifactId>
              <version>1.0.0</version>
            </project>
            """);

        // Runs the lifecycle phase in the batch mode and without the transfer progress,
        // the goals are passed positionally
        new Maven()
            .WithBatchMode(true)
            .WithNoTransferProgress(true)
            .WithGoals("validate")
            .Run().EnsureSuccess();

        // Any Maven command that has no typed command line runs through MavenCustom,
        // for example the same phase with the options passed by hand
        new MavenCustom("--batch-mode", "--no-transfer-progress", "validate")
            .Run().EnsureSuccess();
        // }
    }
}
