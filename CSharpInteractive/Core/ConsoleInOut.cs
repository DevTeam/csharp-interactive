namespace CSharpInteractive.Core;

using HostApi;

// ReSharper disable once ClassNeverInstantiated.Global
[ExcludeFromCodeCoverage]
internal class ConsoleInOut(
    IConsole console,
    ITextToColorStrings textToColorStrings,
    IColorTheme colorTheme) : IStdOut, IStdErr
{
    void IStdErr.WriteLine(params Text[] line) => WriteStdErr(line + Text.NewLine);

    public void Write(params Text[] text) => console.WriteToOut(text.SelectMany(i => textToColorStrings.Convert(i.Value, colorTheme.GetConsoleColor(i.Color))).ToArray());

    void IStdOut.WriteLine(params Text[] line) => Write(line + Text.NewLine);

    private void WriteStdErr(params Text[] text) => console.WriteToErr(text.SelectMany(i => textToColorStrings.Convert(i.Value, GetStdErrColor(i.Color))).ToArray());

    // A text with the default color has no color of its own: the error stream passes null
    // so that IConsole applies its own error color instead of a color taken from the theme.
    private ConsoleColor? GetStdErrColor(Color color) =>
        color == Color.Default ? null : colorTheme.GetConsoleColor(color);
}