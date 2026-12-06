namespace CSharpInteractive.Tests;

public class GitHubActionsOutputSinkTests
{
    private readonly Mock<IStdOut> _stdOut = new();
    private readonly Mock<IOutputSink> _consoleSink = new();

    [Fact]
    public void ShouldWriteErrorAsWorkflowCommand()
    {
        // Given
        var sink = CreateInstance();

        // When
        sink.Write(OutputMessage.Error(
            new ErrorId("id"),
            OutputCategory.Build,
            [new Text("Unexpected symbol")],
            new SourceLocation("a.cs", 3, 7, 3, 12, "CS0103")));

        // Then
        _stdOut.Verify(i => i.WriteLine(new Text("::error file=a.cs,line=3,endLine=3,col=7,endColumn=12,title=CS0103::Unexpected symbol")));
        _consoleSink.Verify(i => i.Write(It.IsAny<OutputMessage>()), Times.Never);
    }

    [Fact]
    public void ShouldWriteWarningAsWorkflowCommand()
    {
        // Given
        var sink = CreateInstance();

        // When
        sink.Write(OutputMessage.Warning(
            OutputCategory.Build,
            [new Text("Unused variable")],
            new SourceLocation("a.cs", 1, 1, Code: "CS0219")));

        // Then
        _stdOut.Verify(i => i.WriteLine(new Text("::warning file=a.cs,line=1,col=1,title=CS0219::Unused variable")));
    }

    [Fact]
    public void ShouldPassAMessageWithoutLocationToTheWrappedSink()
    {
        // Given
        var sink = CreateInstance();
        var message = OutputMessage.Error(new ErrorId("id"), OutputCategory.Host, [new Text("err")]);

        // When
        sink.Write(message);

        // Then
        _consoleSink.Verify(i => i.Write(message));
        _stdOut.Verify(i => i.WriteLine(It.IsAny<Text[]>()), Times.Never);
    }

    [Fact]
    public void ShouldPassAnInfoOfAFileToTheWrappedSink()
    {
        // Given
        var sink = CreateInstance();
        var message = OutputMessage.Info(OutputCategory.Build, [new Text("out")], StandardStream.Out) with
        {
            Location = new SourceLocation("a.cs", 1)
        };

        // When
        sink.Write(message);

        // Then
        _consoleSink.Verify(i => i.Write(message));
        _stdOut.Verify(i => i.WriteLine(It.IsAny<Text[]>()), Times.Never);
    }

    [Fact]
    public void ShouldEscapeTheTextAndTheProperties()
    {
        // Given
        var sink = CreateInstance();

        // When
        sink.Write(OutputMessage.Error(
            new ErrorId("id"),
            OutputCategory.Build,
            [new Text("100%: failed,\r\nagain")],
            new SourceLocation("a:1,2.cs", 1, Code: "CS1:2")));

        // Then
        _stdOut.Verify(i => i.WriteLine(new Text("::error file=a%3A1%2C2.cs,line=1,title=CS1%3A2::100%25: failed,%0D%0Aagain")));
    }

    [Fact]
    public void ShouldShowImmediatelyLikeTheWrappedSink()
    {
        // Given
        var sink = CreateInstance();

        // When
        var actual = sink.ShowsImmediately;

        // Then
        actual.ShouldBeTrue();
    }

    private GitHubActionsOutputSink CreateInstance()
    {
        _consoleSink.SetupGet(i => i.ShowsImmediately).Returns(true);
        return new GitHubActionsOutputSink(_stdOut.Object, _consoleSink.Object);
    }
}
