namespace CSharpInteractive.Tests;

public class ColorThemeTests
{
    [Theory]
    [InlineData(Color.Default, ConsoleColor.Gray)]
    [InlineData(Color.Header, ConsoleColor.White)]
    [InlineData(Color.Trace, ConsoleColor.DarkGray)]
    [InlineData(Color.Success, ConsoleColor.Green)]
    [InlineData(Color.Warning, ConsoleColor.Yellow)]
    [InlineData(Color.Error, ConsoleColor.Red)]
    [InlineData(Color.Details, ConsoleColor.DarkBlue)]
    [InlineData(Color.Highlighted, ConsoleColor.DarkCyan)]
    public void ShouldMapColorOnDarkBackground(Color color, ConsoleColor expectedColor)
    {
        // Given
        var theme = CreateInstance(ConsoleColor.Black);

        // When
        var actual = theme.GetConsoleColor(color);

        // Then
        actual.ShouldBe(expectedColor);
    }

    [Theory]
    [InlineData(Color.Default, ConsoleColor.Black)]
    [InlineData(Color.Header, ConsoleColor.Black)]
    [InlineData(Color.Trace, ConsoleColor.DarkGray)]
    [InlineData(Color.Success, ConsoleColor.Green)]
    [InlineData(Color.Warning, ConsoleColor.Yellow)]
    [InlineData(Color.Error, ConsoleColor.Red)]
    [InlineData(Color.Details, ConsoleColor.DarkBlue)]
    [InlineData(Color.Highlighted, ConsoleColor.DarkCyan)]
    public void ShouldMapColorOnWhiteBackground(Color color, ConsoleColor expectedColor)
    {
        // Given
        var theme = CreateInstance(ConsoleColor.White);

        // When
        var actual = theme.GetConsoleColor(color);

        // Then
        actual.ShouldBe(expectedColor);
    }

    [Fact]
    public void ShouldUseDarkPaletteWhenBackgroundColorIsUnknown()
    {
        // Given
        var device = new FakeOutputDevice { BackgroundColor = null };
        var theme = new ColorTheme(device);

        // When
        var actual = theme.GetConsoleColor(Color.Default);

        // Then
        actual.ShouldBe(ConsoleColor.Gray);
    }

    [Theory]
    [InlineData(Color.Default, "39")]
    [InlineData(Color.Header, "39;1")]
    [InlineData(Color.Trace, "90")]
    [InlineData(Color.Success, "32;1")]
    [InlineData(Color.Warning, "33")]
    [InlineData(Color.Error, "31")]
    [InlineData(Color.Details, "34;1")]
    [InlineData(Color.Highlighted, "36")]
    public void ShouldMapAnsiColor(Color color, string expectedColor)
    {
        // Given
        var theme = CreateInstance(ConsoleColor.Black);

        // When
        var actual = theme.GetAnsiColor(color);

        // Then
        actual.ShouldBe(expectedColor);
    }

    private static ColorTheme CreateInstance(ConsoleColor? backgroundColor) =>
        new(new FakeOutputDevice { BackgroundColor = backgroundColor });
}
