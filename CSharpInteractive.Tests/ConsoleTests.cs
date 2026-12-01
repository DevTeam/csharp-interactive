namespace CSharpInteractive.Tests;

public class ConsoleTests
{
    private readonly Mock<IColorTheme> _colorTheme = new();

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

    private Core.Console CreateInstance() =>
        new(_colorTheme.Object);
}
