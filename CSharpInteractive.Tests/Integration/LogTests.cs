// ReSharper disable StringLiteralTypo

namespace CSharpInteractive.Tests.Integration;

using System.Diagnostics.CodeAnalysis;
using Core;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments")]
public class LogTests
{
    [Fact]
    public void ShouldWriteFullLog()
    {
        // Given
        var workingDirectory = DotNetScript.GetWorkingDirectory();
        var logFile = Path.Combine(workingDirectory, "build.log");
        var cmd = DotNetScript.CreateForScript(
            "script.csx",
            workingDirectory,
            ["--log", logFile],
            "WriteLine(\"Hello\");",
            "Console.Error.WriteLine(\"Oops\");");

        // When
        var result = TestTool.Run(cmd);

        // Then
        result.ExitCode.ShouldBe(0, result.ToString());
        File.Exists(logFile).ShouldBeTrue(result.ToString());
        var log = File.ReadAllText(logFile);
        log.ShouldContain("Hello");
        log.ShouldContain("Oops");
        log.ShouldNotContain("\e[");
    }

    [Fact]
    public void ShouldWriteTraceToFullLogWhenQuiet()
    {
        // Given
        var workingDirectory = DotNetScript.GetWorkingDirectory();
        var logFile = Path.Combine(workingDirectory, "build.log");
        var cmd = DotNetScript.CreateForScript(
            "script.csx",
            workingDirectory,
            ["--verbosity", "Quiet", "--log", logFile],
            "Trace(\"My trace\");");

        // When
        var result = TestTool.Run(cmd);

        // Then
        result.ExitCode.ShouldBe(0, result.ToString());
        File.Exists(logFile).ShouldBeTrue(result.ToString());
        var log = File.ReadAllText(logFile);
        log.ShouldContain("My trace");
        result.StdOut.ShouldNotContain("My trace");
    }

    [Fact]
    public void ShouldNotWriteLogWhenLogIsNotRequested()
    {
        // Given
        var workingDirectory = DotNetScript.GetWorkingDirectory();
        var cmd = DotNetScript.CreateForScript("script.csx", workingDirectory, [], "WriteLine(\"Hello\");");

        // When
        var result = TestTool.Run(cmd);

        // Then
        result.ExitCode.ShouldBe(0, result.ToString());
        Directory.EnumerateFiles(workingDirectory, "*.log").ShouldBeEmpty(result.ToString());
    }
}
