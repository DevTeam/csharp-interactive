namespace CSharpInteractive.Tests;

public class ConsoleTests
{
    private readonly Mock<IColorTheme> _colorTheme = new();
    private readonly FakeOutputDevice _device = new();

    public ConsoleTests()
    {
        _colorTheme.Setup(i => i.GetConsoleColor(It.IsAny<Color>())).Returns<Color>(_ => ConsoleColor.Gray);
    }

    [Fact]
    public void ShouldRaiseOutputHandlerOutsideOfTheWriteLock()
    {
        // Given
        var instance = CreateInstance();
        var lockedDuringHandler = false;
        var probeStarted = 0;
        using var entered = new ManualResetEventSlim();
        instance.OutputHandler += (_, _) =>
        {
            if (Interlocked.Exchange(ref probeStarted, 1) == 1)
            {
                // A write made by the handler itself must not be probed again.
                return;
            }

            // A concurrent writer must be able to complete while the handler runs.
            var writer = Task.Run(() => instance.WriteToOut((null, "concurrent")));
            lockedDuringHandler = !writer.Wait(TimeSpan.FromSeconds(5));
            entered.Set();
        };

        // When
        instance.WriteToOut((null, "first"));

        // Then
        entered.Wait(TimeSpan.FromSeconds(5)).ShouldBeTrue();
        lockedDuringHandler.ShouldBeFalse();
    }

    [Fact]
    public void ShouldRaiseErrorHandlerOutsideOfTheWriteLock()
    {
        // Given
        var instance = CreateInstance();
        var lockedDuringHandler = false;
        var probeStarted = 0;
        using var entered = new ManualResetEventSlim();
        instance.ErrorHandler += (_, _) =>
        {
            if (Interlocked.Exchange(ref probeStarted, 1) == 1)
            {
                return;
            }

            var writer = Task.Run(() => instance.WriteToErr((null, "concurrent")));
            lockedDuringHandler = !writer.Wait(TimeSpan.FromSeconds(5));
            entered.Set();
        };

        // When
        instance.WriteToErr((null, "first"));

        // Then
        entered.Wait(TimeSpan.FromSeconds(5)).ShouldBeTrue();
        lockedDuringHandler.ShouldBeFalse();
    }

    [Fact]
    public void ShouldRaiseHandlerWithWrittenText()
    {
        // Given
        var instance = CreateInstance();
        var received = new List<string?>();
        instance.OutputHandler += (_, text) => received.Add(text);

        // When
        instance.WriteToOut((null, "a"), (null, "b"));

        // Then
        received.ShouldBe(["a", "b"]);
    }

    [Fact]
    public void ShouldWriteToTheOutputStream()
    {
        // Given
        var instance = CreateInstance();

        // When
        instance.WriteToOut((null, "out"));

        // Then
        _device.OutText.ShouldBe("out");
        _device.ErrorText.ShouldBeEmpty();
    }

    [Fact]
    public void ShouldApplyErrorColorToErrWithDefaultColor()
    {
        // Given
        _colorTheme.Setup(i => i.GetConsoleColor(Color.Error)).Returns(ConsoleColor.Red);
        var instance = CreateInstance();

        // When
        instance.WriteToErr((null, "err"));

        // Then
        _device.ErrorText.ShouldBe("err");
        _device.Colors.ShouldContain((string.Empty, ConsoleColor.Red));
    }

    [Fact]
    public void ShouldRestoreForegroundColor()
    {
        // Given
        _colorTheme.Setup(i => i.GetConsoleColor(Color.Error)).Returns(ConsoleColor.Red);
        _device.ForegroundColor = ConsoleColor.Blue;
        var instance = CreateInstance();

        // When
        instance.WriteToErr((null, "err"));

        // Then
        _device.ForegroundColor.ShouldBe(ConsoleColor.Blue);
    }

    [Fact]
    public void ShouldNotTouchColorOfRedirectedStream()
    {
        // Given
        _device.WithRedirectedStreams();
        var instance = CreateInstance();

        // When
        instance.WriteToOut((ConsoleColor.Red, "out"));

        // Then
        _device.OutText.ShouldBe("out");
        _device.Colors.ShouldBeEmpty();
        _device.ForegroundColor.ShouldBe(ConsoleColor.Gray);
    }

    [Fact]
    public void ShouldNotTouchColorWhenColorIsDisabled()
    {
        // Given
        _device.WithNoColorSupport();
        var instance = CreateInstance();

        // When
        instance.WriteToOut((ConsoleColor.Red, "out"));

        // Then
        _device.OutText.ShouldBe("out");
        _device.Colors.ShouldBeEmpty();
    }

    private Core.Console CreateInstance()
    {
        // The real policy is used: the redirection of the device decides whether the color is touched.
        var hostEnvironment = new Mock<IHostEnvironment>();
        hostEnvironment.Setup(i => i.GetEnvironmentVariable(It.IsAny<string>())).Returns((string?)null);
        return new Core.Console(_colorTheme.Object, _device, new OutputGate(), new ColorPolicy(hostEnvironment.Object, _device));
    }
}
