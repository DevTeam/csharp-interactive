// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Jenkins", "True")]
public class JenkinsCliScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [SkippableFact]
    public void Run()
    {
        // The Jenkins CLI client always needs a controller, so the scenario runs only when its URL is known
        var url = System.Environment.GetEnvironmentVariable("JENKINS_URL");
        Skip.IfNot(!string.IsNullOrWhiteSpace(url));

        // $visible=true
        // $tag=22 Jenkins CLI
        // $priority=01
        // $description=Running the Jenkins built-in CLI commands
        // {
        // ## using HostApi;

        // Prints the version of the controller
        new JenkinsVersion()
            .Run().EnsureSuccess();

        // Lists the built-in commands of the controller
        new JenkinsHelp()
            .Run().EnsureSuccess();

        // Describes the build command
        new JenkinsHelp("build")
            .Run().EnsureSuccess();

        // Any command and any global option that has no typed command line runs through JenkinsCustom,
        // for example the server URL, which precedes the command name
        new JenkinsCustom("-s", url!, "who-am-i")
            .Run().EnsureSuccess();
        // }
    }
}
