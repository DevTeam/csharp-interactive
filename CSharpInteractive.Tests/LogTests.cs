namespace CSharpInteractive.Tests;

public class LogTests
{
    private readonly Mock<ISettings> _settings = new();
    private readonly Mock<IStdOut> _stdOut = new();
    private readonly Mock<IStdErr> _stdErr = new();
    private readonly Mock<IStatisticsRegistry> _statisticsRegistry = new();
    private readonly Mock<IFullLog> _fullLog = new();

    public LogTests()
    {
        _settings.SetupGet(i => i.VerbosityLevel).Returns(VerbosityLevel.Normal);
    }

    [Fact]
    public void ShouldWriteErrorToStdErr()
    {
        // Given
        var log = CreateInstance();

        // When
        log.Error(new ErrorId("id"), new Text("err"));

        // Then
        _stdErr.Verify(i => i.WriteLine(new Text("err", Color.Error)));
    }

    [Fact]
    public void ShouldRegisterErrorAsShown()
    {
        // Given
        var log = CreateInstance();

        // When
        log.Error(new ErrorId("id"), new Text("err"));

        // Then
        _statisticsRegistry.Verify(i => i.Register(StatisticsType.Error, It.IsAny<Text[]>(), true));
    }

    [Fact]
    public void ShouldNotRegisterErrorWithoutText()
    {
        // Given
        var log = CreateInstance();

        // When
        log.Error(new ErrorId("id"));

        // Then
        _statisticsRegistry.Verify(i => i.Register(It.IsAny<StatisticsType>(), It.IsAny<Text[]>(), It.IsAny<bool>()), Times.Never);
        _stdErr.Verify(i => i.WriteLine(It.IsAny<Text[]>()), Times.Never);
    }

    [Fact]
    public void ShouldWriteWarningToStdOut()
    {
        // Given
        var log = CreateInstance();

        // When
        log.Warning(new Text("warn"));

        // Then
        _stdOut.Verify(i => i.WriteLine(new Text("warn", Color.Warning)));
        _statisticsRegistry.Verify(i => i.Register(StatisticsType.Warning, It.IsAny<Text[]>(), true));
    }

    [Fact]
    public void ShouldWriteSummaryAsHighlighted()
    {
        // Given
        var log = CreateInstance();

        // When
        log.Summary(new Text("summary"));

        // Then
        _stdOut.Verify(i => i.WriteLine(new Text("summary", Color.Highlighted)));
        _statisticsRegistry.Verify(i => i.Register(StatisticsType.Summary, It.IsAny<Text[]>(), true));
    }

    [Fact]
    public void ShouldWriteInfoWithoutColor()
    {
        // Given
        var log = CreateInstance();

        // When
        log.Info(new Text("info"));

        // Then
        _stdOut.Verify(i => i.WriteLine(new Text("info", Color.Default)));
    }

    [Fact]
    public void ShouldSkipInfoAtQuietLevel()
    {
        // Given
        _settings.SetupGet(i => i.VerbosityLevel).Returns(VerbosityLevel.Quiet);
        var log = CreateInstance();

        // When
        log.Info(new Text("info"));

        // Then
        _stdOut.Verify(i => i.WriteLine(It.IsAny<Text[]>()), Times.Never);
    }

    [Fact]
    public void ShouldWriteSuppressedInfoToFullLog()
    {
        // Given
        _settings.SetupGet(i => i.VerbosityLevel).Returns(VerbosityLevel.Quiet);
        _fullLog.SetupGet(i => i.IsEnabled).Returns(true);
        var log = CreateInstance();

        // When
        log.Info(new Text("info"));

        // Then
        _stdOut.Verify(i => i.WriteLine(It.IsAny<Text[]>()), Times.Never);
        _fullLog.Verify(i => i.Write(It.Is<OutputMessage>(message =>
            message.Level == OutputLevel.Info
            && message.Text.ToSimpleString() == "info")));
    }

    [Fact]
    public void ShouldWriteSuppressedTraceToFullLog()
    {
        // Given
        _fullLog.SetupGet(i => i.IsEnabled).Returns(true);
        var log = CreateInstance();

        // When
        log.Trace(() => [new Text("trace")]);

        // Then
        _stdOut.Verify(i => i.WriteLine(It.IsAny<Text[]>()), Times.Never);
        _fullLog.Verify(i => i.Write(It.Is<OutputMessage>(message =>
            message.Level == OutputLevel.Trace
            && message.Text.ToSimpleString().Contains("trace", StringComparison.Ordinal))));
    }

    [Fact]
    public void ShouldWriteEmptyInfoLine()
    {
        // Given
        var log = CreateInstance();

        // When
        log.Info();

        // Then
        _stdOut.Verify(i => i.WriteLine(It.IsAny<Text[]>()));
    }

    [Fact]
    public void ShouldPrefixTraceWithTheTypeName()
    {
        // Given
        _settings.SetupGet(i => i.VerbosityLevel).Returns(VerbosityLevel.Diagnostic);
        var log = CreateInstance();

        // When
        log.Trace(() => [new Text("trace")]);

        // Then
        _stdOut.Verify(i => i.WriteLine(It.Is<Text[]>(text =>
            text.ToSimpleString().StartsWith(typeof(LogTests).Name, StringComparison.Ordinal)
            && text.ToSimpleString().Contains("trace", StringComparison.Ordinal))));
    }

    [Fact]
    public void ShouldSkipTraceAtNormalLevel()
    {
        // Given
        var log = CreateInstance();

        // When
        log.Trace(() => [new Text("trace")]);

        // Then
        _stdOut.Verify(i => i.WriteLine(It.IsAny<Text[]>()), Times.Never);
    }

    private Log<LogTests> CreateInstance() =>
        new(_settings.Object, _stdOut.Object, _stdErr.Object, _statisticsRegistry.Object, new OutputSinkFactory(Mock.Of<ICISettings>()), _fullLog.Object);
}
