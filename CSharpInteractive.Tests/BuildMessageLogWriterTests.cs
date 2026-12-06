namespace CSharpInteractive.Tests;

public class BuildMessageLogWriterTests
{
    private static readonly ProcessInfo ProcessInfo = new(Mock.Of<IStartInfo>(), Mock.Of<IProcessMonitor>(), 1);
    private static readonly Output Output = new(Mock.Of<IStartInfo>(), false, "", 99);
    private readonly Mock<ILog<BuildMessageLogWriter>> _log = new();
    private readonly Mock<IStdOut> _stdOut = new();
    private readonly Mock<IStdErr> _stdErr = new();

    [Fact]
    public void ShouldWriteInfo()
    {
        // Given
        var writer = CreateInstance();

        // When
        writer.Write(ProcessInfo, new BuildMessage(Output, BuildMessageState.StdOut, null, "Abc"));

        // Then
        _stdOut.Verify(i => i.WriteLine(It.Is<Text[]>(text => text.AsEnumerable().SequenceEqual(new[] {new Text("Abc")}))));
    }

    [Fact]
    public void ShouldWriteStdErr()
    {
        // Given
        var writer = CreateInstance();

        // When
        writer.Write(ProcessInfo, new BuildMessage(Output, BuildMessageState.StdError, null, "Abc"));

        // Then
        _stdErr.Verify(i => i.WriteLine(It.Is<Text[]>(text => text.AsEnumerable().SequenceEqual(new[] {new Text("Abc")}))));
    }

    [Fact]
    public void ShouldWriteWarning()
    {
        // Given
        var writer = CreateInstance();

        // When
        writer.Write(ProcessInfo, new BuildMessage(Output, BuildMessageState.Warning, null, "Abc"));

        // Then
        _log.Verify(i => i.Warning(It.IsAny<SourceLocation>(), It.IsAny<Text[]>()));
    }

    [Theory]
    [InlineData(BuildMessageState.Failure)]
    [InlineData(BuildMessageState.BuildProblem)]
    public void ShouldWriteError(BuildMessageState state)
    {
        // Given
        var writer = CreateInstance();

        // When
        writer.Write(ProcessInfo, new BuildMessage(Output, state, null, "Abc"));

        // Then
        _log.Verify(i => i.Error(ErrorId.Build, It.IsAny<SourceLocation>(), It.IsAny<Text[]>()));
    }

    [Fact]
    public void ShouldPassTheLocationOfTheMessage()
    {
        // Given
        var writer = CreateInstance();
        var message = new BuildMessage(
            Output,
            BuildMessageState.Warning,
            null,
            "Abc",
            File: "a.cs",
            Code: "CS0103",
            ColumnNumber: 2,
            EndColumnNumber: 3,
            LineNumber: 4,
            EndLineNumber: 5);

        // When
        writer.Write(ProcessInfo, message);

        // Then
        _log.Verify(i => i.Warning(
            new SourceLocation("a.cs", 4, 2, 5, 3, "CS0103"),
            It.IsAny<Text[]>()));
    }

    [Fact]
    public void ShouldWriteErrorWithoutLocationWhenTheMessageHasNoFile()
    {
        // Given
        var writer = CreateInstance();

        // When
        writer.Write(ProcessInfo, new BuildMessage(Output, BuildMessageState.BuildProblem, null, "Abc"));

        // Then
        _log.Verify(i => i.Error(ErrorId.Build, SourceLocation.None, It.IsAny<Text[]>()));
    }

    private BuildMessageLogWriter CreateInstance() =>
        new(_log.Object,
            _stdOut.Object,
            _stdErr.Object,
            new OutputSinkFactory(Mock.Of<ICISettings>()));
}
