namespace CSharpInteractive.Tests;

using System.Text.Json;

public class ReportWriterTests
{
    private readonly Mock<IFileSystem> _fileSystem = new();
    private string? _written;
    private string? _writtenFile;
    private string? _createdDirectory;

    public ReportWriterTests()
    {
        _fileSystem.Setup(i => i.CreateDirectory(It.IsAny<string>())).Callback<string>(dir => _createdDirectory = dir);
        _fileSystem.Setup(i => i.WriteAllText(It.IsAny<string>(), It.IsAny<string>()))
            .Callback<string, string>((file, text) =>
            {
                _writtenFile = file;
                _written = text;
            });
    }

    [Fact]
    public void ShouldWriteJsonToTheSpecifiedFile()
    {
        // Given
        var writer = CreateInstance();
        var report = CreateReport();
        var file = Path.Combine(Path.GetTempPath(), "Reports", "report.json");

        // When
        writer.Write(file, report);

        // Then
        _writtenFile.ShouldBe(Path.GetFullPath(file));
        _createdDirectory.ShouldBe(Path.GetDirectoryName(Path.GetFullPath(file)));

        using var document = JsonDocument.Parse(_written!);
        var root = document.RootElement;
        root.GetProperty("SchemaVersion").GetInt32().ShouldBe(ReportFactory.SchemaVersion);
        root.GetProperty("Tool").GetProperty("Name").GetString().ShouldBe("tool");
        root.GetProperty("Run").GetProperty("Success").GetBoolean().ShouldBeTrue();
        root.GetProperty("Run").GetProperty("ExitCode").GetInt32().ShouldBe(0);
        root.GetProperty("Counts").GetProperty("Tests").GetInt32().ShouldBe(2);
        var command = root.GetProperty("Commands")[0];
        command.GetProperty("ShortName").GetString().ShouldBe("build");
        command.GetProperty("Args").GetArrayLength().ShouldBe(1);
        command.GetProperty("Errors")[0].GetProperty("Code").GetString().ShouldBe("CS0001");
        command.GetProperty("Tests")[0].GetProperty("State").GetString().ShouldBe("Failed");
        root.GetProperty("Messages")[0].GetProperty("Text").GetString().ShouldBe("err");
    }

    private static ReportModel CreateReport() =>
        new(
            ReportFactory.SchemaVersion,
            new ReportTool("tool", "1.0.0", ".NET 11"),
            new ReportRun(true, 0, RunVerdicts.SucceededText, 1200),
            new ReportCounts(1, 1, 0, 2, 1, 0, 1),
            [
                new ReportCommand(
                    "build",
                    "dotnet.exe",
                    "work",
                    ["build"],
                    "Finished",
                    0,
                    1200,
                    [new ReportBuildMessage("BuildProblem", "err", "CS0001", "a.cs", 1, 2, 1, 3, "a.csproj", "CoreCompile")],
                    [],
                    [new ReportTest("Failed", "suite", "test", "suite.test", "test", 10, "a.cs", 3, "message", "details")])
            ],
            [new ReportMessage("Error", "err", true)]);

    private ReportWriter CreateInstance() => new(_fileSystem.Object);
}
