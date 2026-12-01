namespace CSharpInteractive.Tests;

/// <summary>
/// An <see cref="IOutputDevice"/> over the in-memory writers: the tests check the text, the colors and the
/// escape sequences instead of writing to the real terminal.
/// </summary>
internal class FakeOutputDevice : IOutputDevice
{
    private readonly List<(string stream, ConsoleColor color)> _colors = [];

    public StringWriter OutWriter { get; } = new();

    public StringWriter ErrorWriter { get; } = new();

    public TextWriter Out => OutWriter;

    public TextWriter Error => ErrorWriter;

    public bool IsOutRedirected { get; set; }

    public bool IsErrorRedirected { get; set; }

    public ConsoleColor? BackgroundColor { get; set; }

    public ConsoleColor ForegroundColor { get; set; } = ConsoleColor.Gray;

    public bool SupportsColor { get; set; } = true;

    public IReadOnlyList<(string stream, ConsoleColor color)> Colors => _colors;

    public string OutText => OutWriter.ToString();

    public string ErrorText => ErrorWriter.ToString();

    public bool TryGetForegroundColor(out ConsoleColor color)
    {
        color = ForegroundColor;
        return SupportsColor;
    }

    public bool TrySetForegroundColor(ConsoleColor color)
    {
        if (!SupportsColor)
        {
            return false;
        }

        _colors.Add((string.Empty, color));
        ForegroundColor = color;
        return true;
    }

    public FakeOutputDevice WithNoColorSupport()
    {
        SupportsColor = false;
        return this;
    }

    public FakeOutputDevice WithRedirectedStreams()
    {
        IsOutRedirected = true;
        IsErrorRedirected = true;
        return this;
    }
}
