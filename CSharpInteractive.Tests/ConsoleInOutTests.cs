namespace CSharpInteractive.Tests;

public class ConsoleInOutTests
{
    private readonly Mock<IConsole> _console = new();
    private readonly Mock<IColorTheme> _colorTheme = new();

    public ConsoleInOutTests()
    {
        _colorTheme.Setup(i => i.GetConsoleColor(It.IsAny<Color>())).Returns<Color>(color =>
            color == Color.Default ? ConsoleColor.Gray : ConsoleColor.Red);
    }

    [Fact]
    public void ShouldPassNullColorForStdErrToMakeErrorColorReachable()
    {
        // Given
        var stdErr = (IStdErr)CreateInstance();
        var newLine = Text.NewLine.Value;

        // When
        stdErr.WriteLine(new Text("x"));

        // Then
        _console.Verify(i => i.WriteToErr(It.Is<(ConsoleColor? color, string output)[]>(
            items => items.Length == 2
                     && items[0].color == null
                     && items[0].output == "x"
                     && items[1].color == null
                     && items[1].output == newLine)));
    }

    [Fact]
    public void ShouldKeepExplicitColorForStdErr()
    {
        // Given
        var stdErr = (IStdErr)CreateInstance();

        // When
        stdErr.WriteLine(new Text("x", Color.Warning));

        // Then
        _console.Verify(i => i.WriteToErr(It.Is<(ConsoleColor? color, string output)[]>(
            items => items.Length == 2 && items[0].color == ConsoleColor.Red && items[0].output == "x")));
    }

    [Fact]
    public void ShouldWriteStdOutWithDefaultColor()
    {
        // Given
        var instance = CreateInstance();

        // When
        instance.Write(new Text("y"));

        // Then
        _console.Verify(i => i.WriteToOut(It.Is<(ConsoleColor? color, string output)[]>(
            items => items.Length == 1 && items[0].color == ConsoleColor.Gray && items[0].output == "y")));
    }

    private ConsoleInOut CreateInstance() =>
        new(_console.Object, new TextToColorStrings(), _colorTheme.Object);
}
