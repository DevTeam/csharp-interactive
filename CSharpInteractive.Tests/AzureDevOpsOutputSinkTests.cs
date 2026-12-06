namespace CSharpInteractive.Tests;

public class AzureDevOpsOutputSinkTests
{
    private readonly Mock<IStdOut> _stdOut = new();
    private readonly Mock<IOutputSink> _consoleSink = new();

    [Fact]
    public void ShouldWriteErrorAsLoggingCommand()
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
        _stdOut.Verify(i => i.WriteLine(new Text("##vso[task.logissue type=error;sourcepath=a.cs;linenumber=3;endlinenumber=3;columnnumber=7;endcolumnnumber=12;code=CS0103;]Unexpected symbol")));
        _consoleSink.Verify(i => i.Write(It.IsAny<OutputMessage>()), Times.Never);
    }

    [Fact]
    public void ShouldWriteWarningAsLoggingCommand()
    {
        // Given
        var sink = CreateInstance();

        // When
        sink.Write(OutputMessage.Warning(
            OutputCategory.Build,
            [new Text("Unused variable")],
            new SourceLocation("a.cs", 1, 1, Code: "CS0219")));

        // Then
        _stdOut.Verify(i => i.WriteLine(new Text("##vso[task.logissue type=warning;sourcepath=a.cs;linenumber=1;columnnumber=1;code=CS0219;]Unused variable")));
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
    public void ShouldEscapeTheTextAndTheProperties()
    {
        // Given
        var sink = CreateInstance();

        // When
        sink.Write(OutputMessage.Error(
            new ErrorId("id"),
            OutputCategory.Build,
            [new Text("a;b]c%")],
            new SourceLocation("a;b].cs", 1, Code: "CS1;2")));

        // Then
        _stdOut.Verify(i => i.WriteLine(new Text("##vso[task.logissue type=error;sourcepath=a%3Bb%5D.cs;linenumber=1;code=CS1%3B2;]a;b]c%25")));
    }

    [Fact]
    public void ShouldShowImmediatelyLikeTheWrappedSink()
    {
        // Given
        var sink = CreateInstance();

        // When
        var actual = sink.ShowsImmediately;

        // Then
        actual.ShouldBeFalse();
    }

    private AzureDevOpsOutputSink CreateInstance()
    {
        _consoleSink.SetupGet(i => i.ShowsImmediately).Returns(false);
        return new AzureDevOpsOutputSink(_stdOut.Object, _consoleSink.Object);
    }
}
