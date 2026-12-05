// ReSharper disable StringLiteralTypo

namespace CSharpInteractive.Tests.Integration;

using System.Text.Json;
using Core;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
public class ReportTests
{
    [Fact]
    public void ShouldWriteReportOfSuccessfulRun()
    {
        // Given
        var workingDirectory = DotNetScript.GetWorkingDirectory();
        var reportFile = Path.Combine(workingDirectory, "report.json");
        var cmd = DotNetScript.CreateForScript("script.csx", workingDirectory, ["--report", reportFile], "WriteLine(\"Hello\");");

        // When
        var result = TestTool.Run(cmd);

        // Then
        result.ExitCode.ShouldBe(0, result.ToString());
        File.Exists(reportFile).ShouldBeTrue(result.ToString());
        using var document = JsonDocument.Parse(File.ReadAllText(reportFile));
        var root = document.RootElement;
        root.GetProperty("SchemaVersion").GetInt32().ShouldBe(ReportFactory.SchemaVersion);
        root.GetProperty("Tool").GetProperty("Name").GetString().ShouldBe("dotnet-csi");
        root.GetProperty("Run").GetProperty("Success").GetBoolean().ShouldBeTrue();
        root.GetProperty("Run").GetProperty("ExitCode").GetInt32().ShouldBe(0);
        root.GetProperty("Run").GetProperty("Verdict").GetString().ShouldBe(RunVerdicts.SucceededText);
        root.GetProperty("Messages").GetArrayLength().ShouldBe(0);
    }

    [Fact]
    public void ShouldWriteReportOfFailedRun()
    {
        // Given
        var workingDirectory = DotNetScript.GetWorkingDirectory();
        var reportFile = Path.Combine(workingDirectory, "report.json");
        var cmd = DotNetScript.CreateForScript("script.csx", workingDirectory, ["--report", reportFile], "Error(\"Failed\");");

        // When
        var result = TestTool.Run(cmd);

        // Then
        result.ExitCode.ShouldBe(1, result.ToString());
        File.Exists(reportFile).ShouldBeTrue(result.ToString());
        using var document = JsonDocument.Parse(File.ReadAllText(reportFile));
        var root = document.RootElement;
        root.GetProperty("Run").GetProperty("Success").GetBoolean().ShouldBeFalse();
        root.GetProperty("Run").GetProperty("ExitCode").GetInt32().ShouldBe(1);
        root.GetProperty("Run").GetProperty("Verdict").GetString().ShouldBe(RunVerdicts.FailedText);
        root.GetProperty("Counts").GetProperty("Errors").GetInt32().ShouldBe(1);
        var message = root.GetProperty("Messages")[0];
        message.GetProperty("Type").GetString().ShouldBe(nameof(StatisticsType.Error));
        message.GetProperty("Text").GetString()?.ShouldContain("Failed");
        message.GetProperty("Shown").GetBoolean().ShouldBeTrue();
    }

    [Fact]
    public void ShouldWriteReportWhenProcessIsExitedFromScript()
    {
        // Given
        var workingDirectory = DotNetScript.GetWorkingDirectory();
        var reportFile = Path.Combine(workingDirectory, "report.json");
        var cmd = DotNetScript.CreateForScript("script.csx", workingDirectory, ["--report", reportFile], "Environment.Exit(33);");

        // When
        var result = TestTool.Run(cmd);

        // Then
        result.ExitCode.ShouldBe(33, result.ToString());
        File.Exists(reportFile).ShouldBeTrue(result.ToString());
        using var document = JsonDocument.Parse(File.ReadAllText(reportFile));

        // The summary of an interrupted run has no outcome, so the report has none either.
        document.RootElement.GetProperty("Run").GetProperty("Success").ValueKind.ShouldBe(JsonValueKind.Null);
        document.RootElement.GetProperty("Run").GetProperty("ExitCode").ValueKind.ShouldBe(JsonValueKind.Null);
    }

    [Fact]
    public void ShouldCreateReportDirectory()
    {
        // Given
        var workingDirectory = DotNetScript.GetWorkingDirectory();
        var reportFile = Path.Combine(workingDirectory, "Reports", "nested", "report.json");
        var cmd = DotNetScript.CreateForScript("script.csx", workingDirectory, ["--report", reportFile], "var i = 0;");

        // When
        var result = TestTool.Run(cmd);

        // Then
        result.ExitCode.ShouldBe(0, result.ToString());
        File.Exists(reportFile).ShouldBeTrue(result.ToString());
    }

    [Fact]
    public void ShouldNotWriteReportWhenReportIsNotRequested()
    {
        // Given
        var workingDirectory = DotNetScript.GetWorkingDirectory();
        var cmd = DotNetScript.CreateForScript("script.csx", workingDirectory, []);

        // When
        var result = TestTool.Run(cmd);

        // Then
        result.ExitCode.ShouldBe(0, result.ToString());
        Directory.EnumerateFiles(workingDirectory, "*.json").ShouldBeEmpty(result.ToString());
    }
}
