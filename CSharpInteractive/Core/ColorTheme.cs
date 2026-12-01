namespace CSharpInteractive.Core;

using HostApi;

// ReSharper disable once ClassNeverInstantiated.Global
internal class ColorTheme(IOutputDevice device) : IColorTheme
{
    public ConsoleColor GetConsoleColor(Color color)
    {
        // An unknown background means a terminal that cannot report it: the dark background palette is used,
        // because the light one would make the default text invisible on a dark terminal.
        if (device.BackgroundColor != ConsoleColor.White)
        {
            return color switch
            {
                Color.Default => ConsoleColor.Gray,
                Color.Header => ConsoleColor.White,
                Color.Trace => ConsoleColor.DarkGray,
                Color.Success => ConsoleColor.Green,
                Color.Warning => ConsoleColor.Yellow,
                Color.Error => ConsoleColor.Red,
                Color.Details => ConsoleColor.DarkBlue,
                Color.Highlighted => ConsoleColor.DarkCyan,
                _ => ConsoleColor.Gray
            };
        }

        return color switch
        {
            Color.Default or Color.Header => ConsoleColor.Black,
            Color.Trace => ConsoleColor.DarkGray,
            Color.Success => ConsoleColor.Green,
            Color.Warning => ConsoleColor.Yellow,
            Color.Error => ConsoleColor.Red,
            Color.Details => ConsoleColor.DarkBlue,
            Color.Highlighted => ConsoleColor.DarkCyan,
            _ => ConsoleColor.Black
        };
    }

    public string GetAnsiColor(Color color) =>
        color switch
        {
            Color.Default => "39",
            Color.Header => "39;1",
            Color.Trace => "90",
            Color.Success => "32;1",
            Color.Warning => "33",
            Color.Error => "31",
            Color.Details => "34;1",
            Color.Highlighted => "36",
            _ => "39"
        };
}
