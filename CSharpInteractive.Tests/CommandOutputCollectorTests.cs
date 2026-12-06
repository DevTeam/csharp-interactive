namespace CSharpInteractive.Tests;

public class CommandOutputCollectorTests
{
    private static readonly IStartInfo StartInfo = Mock.Of<IStartInfo>();

    [Fact]
    public void ShouldBeEmptyWhenNothingWasWritten()
    {
        // Given
        var collector = new CommandOutputCollector();

        // When
        var output = collector.Collect();

        // Then
        output.StdOut.ShouldBeEmpty();
        output.StdErr.ShouldBeEmpty();
        output.DroppedStdOutLines.ShouldBe(0);
        output.DroppedStdErrLines.ShouldBe(0);
    }

    [Fact]
    public void ShouldCollectBothStreamsSeparately()
    {
        // Given
        var collector = new CommandOutputCollector();

        // When
        collector.Add(new Output(StartInfo, false, "Out1", 11));
        collector.Add(new Output(StartInfo, true, "Err1", 11));
        collector.Add(new Output(StartInfo, false, "Out2", 11));

        // Then
        var output = collector.Collect();
        output.StdOut.ShouldBe(["Out1", "Out2"]);
        output.StdErr.ShouldBe(["Err1"]);
        output.DroppedStdOutLines.ShouldBe(0);
        output.DroppedStdErrLines.ShouldBe(0);
    }

    [Fact]
    public void ShouldCollectOutputWhoseHandlerIsHandled()
    {
        // Given
        // A handled line is not shown and not counted by the summary, but the result must still hold it.
        var collector = new CommandOutputCollector();

        // When
        collector.Add(new Output(StartInfo, false, "Hidden", 11) {Handled = true});

        // Then
        collector.Collect().StdOut.ShouldBe(["Hidden"]);
    }

    [Fact]
    public void ShouldKeepLastLinesAndCountDroppedOnes()
    {
        // Given
        var collector = new CommandOutputCollector();

        // When
        for (var i = 0; i < CommandOutput.MaxLinesPerStream + 3; i++)
        {
            collector.Add(new Output(StartInfo, false, $"Line{i}", 11));
            collector.Add(new Output(StartInfo, true, $"Error{i}", 11));
        }

        // Then
        var output = collector.Collect();
        output.StdOut.Count.ShouldBe(CommandOutput.MaxLinesPerStream);
        output.StdErr.Count.ShouldBe(CommandOutput.MaxLinesPerStream);
        output.DroppedStdOutLines.ShouldBe(3);
        output.DroppedStdErrLines.ShouldBe(3);
        // The end of the stream is the part that explains a failure.
        output.StdOut[^1].ShouldBe($"Line{CommandOutput.MaxLinesPerStream + 2}");
        output.StdOut[0].ShouldBe("Line3");
    }

    [Fact]
    public void ShouldNotCutOutputWithinLimit()
    {
        // Given
        var collector = new CommandOutputCollector();

        // When
        for (var i = 0; i < CommandOutput.MaxLinesPerStream; i++)
        {
            collector.Add(new Output(StartInfo, false, $"Line{i}", 11));
        }

        // Then
        var output = collector.Collect();
        output.StdOut.Count.ShouldBe(CommandOutput.MaxLinesPerStream);
        output.DroppedStdOutLines.ShouldBe(0);
    }

    [Fact]
    public void ShouldCollectFromConcurrentWriters()
    {
        // Given
        // The standard streams are read on their own threads, so every line arrives on a different thread.
        var collector = new CommandOutputCollector();
        const int count = 10_000;

        // When
        Parallel.For(0, count, i => collector.Add(new Output(StartInfo, i % 2 == 0, $"Line{i}", 11)));

        // Then
        var output = collector.Collect();
        (output.StdOut.Count + output.DroppedStdOutLines + output.StdErr.Count + output.DroppedStdErrLines)
            .ShouldBe(count);
        (output.StdOut.Count + output.DroppedStdOutLines).ShouldBe(count / 2);
        output.StdOut.Count.ShouldBeLessThanOrEqualTo(CommandOutput.MaxLinesPerStream);
    }
}
