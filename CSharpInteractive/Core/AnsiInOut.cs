// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;

[ExcludeFromCodeCoverage]
internal class AnsiInOut(IColorTheme colorTheme) : IStdOut, IStdErr
{
    private const char EscapeSymbol = '\e';
#if NET9_0_OR_GREATER
    private readonly Lock _lockObject = new();
#else
    private readonly object _lockObject = new();
#endif

    public void Write(params Text[] text) =>
        Write(System.Console.Out, text, Color.Default);

    void IStdOut.WriteLine(params Text[] line) =>
        Write(System.Console.Out, line + Text.NewLine, Color.Default);

    public void WriteLine(params Text[] errorLine) =>
        Write(System.Console.Error, errorLine + Text.NewLine, Color.Error);

    private void Write(TextWriter writer, IEnumerable<Text> text, Color defaultColor)
    {
        lock (_lockObject)
        {
            var hasColor = false;
            foreach (var item in text)
            {
                hasColor |= Write(writer, item, defaultColor);
            }

            // Do not leave the last color active for the following output of the host or a child process.
            if (hasColor)
            {
                writer.Write($"{EscapeSymbol}[{colorTheme.GetAnsiColor(Color.Default)}m");
            }
        }
    }

    private bool Write(TextWriter writer, Text text, Color defaultColor)
    {
        var color = text.Color == Color.Default ? defaultColor : text.Color;
        if (color == Color.Default)
        {
            writer.Write(text.Value);
            return false;
        }

        writer.Write($"{EscapeSymbol}[{colorTheme.GetAnsiColor(color)}m{text.Value}{EscapeSymbol}[{colorTheme.GetAnsiColor(Color.Default)}m");
        return true;
    }
}