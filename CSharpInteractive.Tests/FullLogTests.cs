namespace CSharpInteractive.Tests;

public class FullLogTests
{
    private readonly Mock<ISettings> _settings = new();
    private readonly Mock<IFileSystem> _fileSystem = new();
    private readonly OutputGate _outputGate = new();
    private readonly StringWriter _file = new();

    public FullLogTests()
    {
        _fileSystem.Setup(i => i.OpenWriter(It.IsAny<string>())).Returns(_file);
    }

    [Fact]
    public void ShouldNotWriteWhenLogIsNotRequested()
    {
        // Given
        _settings.SetupGet(i => i.LogPath).Returns(string.Empty);
        var log = CreateInstance();

        // When
        log.WriteText("line");

        // Then
        log.IsEnabled.ShouldBeFalse();
        _fileSystem.Verify(i => i.OpenWriter(It.IsAny<string>()), Times.Never);
        _file.ToString().ShouldBeEmpty();
    }

    [Fact]
    public void ShouldWritePlainTextAndCreateDirectory()
    {
        // Given
        var path = Path.Combine(Path.GetTempPath(), "Logs", "build.log");
        _settings.SetupGet(i => i.LogPath).Returns(path);
        var log = CreateInstance();

        // When
        log.Write(OutputMessage.Info(OutputCategory.Host, [new Text("line", Color.Warning)], StandardStream.Out));
        log.WriteText("\u001b[31merror\u001b[39m");

        // Then
        _fileSystem.Verify(i => i.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!));
        _fileSystem.Verify(i => i.OpenWriter(Path.GetFullPath(path)));
        _file.ToString().ShouldBe($"line{System.Environment.NewLine}error");
    }

    [Fact]
    public void ShouldForwardConsoleWritesAndRestoreWriters()
    {
        // Given
        _settings.SetupGet(i => i.LogPath).Returns("build.log");
        var log = CreateInstance();
        var originalOut = System.Console.Out;
        var originalError = System.Console.Error;

        // When
        using (log.Activate())
        {
            System.Console.Out.Write("out-from-full-log-test");
            System.Console.Error.Write("err-from-full-log-test");
        }

        // Then
        System.Console.Out.ShouldBeSameAs(originalOut);
        System.Console.Error.ShouldBeSameAs(originalError);
        _file.ToString().ShouldContain("out-from-full-log-test");
        _file.ToString().ShouldContain("err-from-full-log-test");
    }

    [Fact]
    public void ShouldNotStopWhenTheFileCannotBeOpened()
    {
        // Given
        _settings.SetupGet(i => i.LogPath).Returns("build.log");
        _fileSystem.Setup(i => i.OpenWriter(It.IsAny<string>())).Throws(new IOException("Denied"));
        var log = CreateInstance();

        // When
        Should.NotThrow(() =>
        {
            log.WriteText("line");
            log.WriteText("more");
        });

        // Then
        _fileSystem.Verify(i => i.OpenWriter(It.IsAny<string>()), Times.Once);
    }

    private FullLog CreateInstance() => new(_settings.Object, _fileSystem.Object, _outputGate);
}
