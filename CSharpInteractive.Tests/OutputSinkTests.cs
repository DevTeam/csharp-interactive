namespace CSharpInteractive.Tests;

using JetBrains.TeamCity.ServiceMessages.Write.Special;

public class OutputSinkTests
{
    private readonly Mock<IStdOut> _stdOut = new();
    private readonly Mock<IStdErr> _stdErr = new();
    private readonly Mock<IConsole> _console = new();
    private readonly Mock<ITeamCityWriter> _teamCityWriter = new();
    private readonly Mock<ITeamCityLineFormatter> _lineFormatter = new();

    public OutputSinkTests()
    {
        _lineFormatter.Setup(i => i.Format(It.IsAny<Text[]>())).Returns<Text[]>(i => "F_" + i.ToSimpleString());
    }

    [Fact]
    public void ShouldReportConsoleSinkShowsImmediately()
    {
        // Given
        var sink = new ConsoleOutputSink(_stdOut.Object, _stdErr.Object);

        // When
        var actual = sink.ShowsImmediately;

        // Then
        actual.ShouldBeTrue();
    }

    [Fact]
    public void ShouldRouteErrorToStdErr()
    {
        // Given
        var sink = new ConsoleOutputSink(_stdOut.Object, _stdErr.Object);

        // When
        sink.Write(OutputMessage.Error(new ErrorId("id"), OutputCategory.Host, [new Text("err")]));

        // Then
        _stdErr.Verify(i => i.WriteLine(new Text("err")));
        _stdOut.Verify(i => i.WriteLine(It.IsAny<Text[]>()), Times.Never);
    }

    [Fact]
    public void ShouldRouteInfoToStdOut()
    {
        // Given
        var sink = new ConsoleOutputSink(_stdOut.Object, _stdErr.Object);

        // When
        sink.Write(OutputMessage.Info(OutputCategory.Process, [new Text("out")], StandardStream.Out));

        // Then
        _stdOut.Verify(i => i.WriteLine(new Text("out")));
    }

    [Fact]
    public void ShouldReportTeamCitySinkDoesNotShowImmediately()
    {
        // Given
        var sink = new TeamCityOutputSink(_teamCityWriter.Object, _lineFormatter.Object);

        // When
        var actual = sink.ShowsImmediately;

        // Then
        actual.ShouldBeFalse();
    }

    [Fact]
    public void ShouldWriteTeamCityBuildProblem()
    {
        // Given
        var sink = new TeamCityOutputSink(_teamCityWriter.Object, _lineFormatter.Object);

        // When
        sink.Write(OutputMessage.Error(new ErrorId("id"), OutputCategory.Host, [new Text("line1"), new Text("line2")]));

        // Then
        _teamCityWriter.Verify(i => i.WriteBuildProblem("id", "line1line2"));
    }

    [Fact]
    public void ShouldWriteTeamCityWarning()
    {
        // Given
        var sink = new TeamCityOutputSink(_teamCityWriter.Object, _lineFormatter.Object);

        // When
        sink.Write(OutputMessage.Warning(OutputCategory.Host, [new Text("warn")]));

        // Then
        _teamCityWriter.Verify(i => i.WriteWarning("warn"));
    }

    [Fact]
    public void ShouldWriteTeamCityMessageThroughTheLineFormatter()
    {
        // Given
        var sink = new TeamCityOutputSink(_teamCityWriter.Object, _lineFormatter.Object);

        // When
        sink.Write(OutputMessage.Info(OutputCategory.Host, [new Text("info")], StandardStream.Out));

        // Then
        _teamCityWriter.Verify(i => i.WriteMessage("F_info"));
    }

    [Fact]
    public void ShouldWriteProcessLineAsTwoConsoleWrites()
    {
        // Given
        var sink = new ConsoleStreamSink(_console.Object);

        // When
        sink.Write(OutputMessage.Info(OutputCategory.Process, [new Text("Out")], StandardStream.Out));

        // Then
        _console.Verify(i => i.WriteToOut(
            It.Is<(ConsoleColor? color, string output)[]>(items =>
                items.Length == 2
                && items[0].output == "Out"
                && items[1].output == System.Environment.NewLine)));
    }

    [Fact]
    public void ShouldWriteProcessErrorLineToErr()
    {
        // Given
        var sink = new ConsoleStreamSink(_console.Object);

        // When
        sink.Write(OutputMessage.Info(OutputCategory.Process, [new Text("Err")], StandardStream.Error));

        // Then
        _console.Verify(i => i.WriteToErr(
            It.Is<(ConsoleColor? color, string output)[]>(items =>
                items.Length == 2
                && items[0].output == "Err"
                && items[1].output == System.Environment.NewLine)));
    }
}
