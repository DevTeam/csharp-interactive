// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;

internal class AnsiInOut(
    IColorTheme colorTheme,
    IOutputDevice device,
    IOutputGate outputGate,
    IColorPolicy colorPolicy) : IStdOut, IStdErr
{
    private const char EscapeSymbol = '\e';

    public void Write(params Text[] text) =>
        Write(device.Out, StandardStream.Out, text, Color.Default, addNewLine: false);

    void IStdOut.WriteLine(params Text[] line) =>
        Write(device.Out, StandardStream.Out, line, Color.Default, addNewLine: true);

    public void WriteLine(params Text[] errorLine) =>
        Write(device.Error, StandardStream.Error, errorLine, Color.Error, addNewLine: true);

    private void Write(TextWriter writer, StandardStream stream, IEnumerable<Text> text, Color defaultColor, bool addNewLine)
    {
        outputGate.Write(() =>
        {
            // A redirected stream is not a terminal: an escape sequence would land in a file or a CI log as garbage.
            var supportsColor = colorPolicy.SupportsAnsiColor(stream);
            var activeColor = Color.Default;
            foreach (var item in text)
            {
                var color = item.Color == Color.Default ? defaultColor : item.Color;
                if (!supportsColor || color == Color.Default)
                {
                    if (activeColor != Color.Default)
                    {
                        // A fragment with the default color still needs the reset of the previous one.
                        WriteReset(writer);
                        activeColor = Color.Default;
                    }

                    writer.Write(item.Value);
                    continue;
                }

                // The color is written only once per run of equally colored fragments.
                if (color != activeColor)
                {
                    writer.Write($"{EscapeSymbol}[{colorTheme.GetAnsiColor(color)}m");
                    activeColor = color;
                }

                writer.Write(item.Value);
            }

            // Do not leave the last color active for the following output of the host or a child process.
            if (activeColor != Color.Default)
            {
                WriteReset(writer);
            }

            if (addNewLine)
            {
                // The line break is never colored, so a wrapped line does not paint the rest of the terminal.
                writer.Write(Text.NewLine.Value);
            }
        });
    }

    private void WriteReset(TextWriter writer) =>
        writer.Write($"{EscapeSymbol}[{colorTheme.GetAnsiColor(Color.Default)}m");
}
