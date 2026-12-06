// ReSharper disable StringLiteralTypo
// ReSharper disable SuggestVarOrType_BuiltInTypes

namespace CSharpInteractive.Tests.UsageScenarios;

using System;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
public class CommandLineResultOutputScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SkippableFact]
    public void Run()
    {
        Skip.IfNot(Environment.OSVersion.Platform == PlatformID.Win32NT);
        Skip.IfNot(string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("TEAMCITY_VERSION")));

        // $visible=true
        // $tag=05 Command Line
        // $priority=05
        // $description=Reading the output of a command line from its result
        // {
        // ## using HostApi;

        // The result keeps the end of both streams, so no handler is needed to read them.
        var result = new CommandLine("cmd", "/c", "echo Hello")
            .Run().EnsureSuccess();

        result.Output.StdOut.ShouldContain("Hello");
        result.Output.StdErr.ShouldBeEmpty();

        // A result that has dropped the oldest lines counts them, so a cut output is never
        // mistaken for a short one.
        result.Output.DroppedStdOutLines.ShouldBe(0);
        // }

        result.ExitCode.HasValue.ShouldBeTrue(result.ToString());
    }
}
