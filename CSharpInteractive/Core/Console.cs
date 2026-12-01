namespace CSharpInteractive.Core;

using HostApi;

// ReSharper disable once ClassNeverInstantiated.Global
internal class Console(
    IColorTheme colorTheme,
    IOutputDevice device,
    IOutputGate outputGate,
    IColorPolicy colorPolicy) : IConsole, IConsoleHandler
{
    private readonly ConsoleColor _errorColor = colorTheme.GetConsoleColor(Color.Error);

    public event EventHandler<string>? OutputHandler;
    public event EventHandler<string>? ErrorHandler;

    public void WriteToOut(params (ConsoleColor? color, string output)[] text)
    {
        var outputHandler = OutputHandler;
        Write(device.Out, StandardStream.Out, null, text, outputHandler);
    }

    public void WriteToErr(params (ConsoleColor? color, string output)[] text)
    {
        var errorHandler = ErrorHandler;
        Write(device.Error, StandardStream.Error, _errorColor, text, errorHandler);
    }

    private void Write(
        TextWriter writer,
        StandardStream stream,
        ConsoleColor? defaultColor,
        (ConsoleColor? color, string output)[] text,
        EventHandler<string>? handler)
    {
        List<string>? written = null;
        outputGate.Write(() =>
        {
            // A redirected stream is not a terminal: reading or setting a color would throw.
            var supportsColor = colorPolicy.SupportsConsoleColor(stream);
            var restore = false;
            var foregroundColor = default(ConsoleColor);
            if (supportsColor)
            {
                restore = device.TryGetForegroundColor(out foregroundColor);
            }

            try
            {
                foreach (var (color, output) in text)
                {
                    if (supportsColor)
                    {
                        var colorValue = color ?? defaultColor;
                        if (colorValue.HasValue)
                        {
                            device.TrySetForegroundColor(colorValue.Value);
                        }
                    }

                    writer.Write(output);
                    if (handler != null)
                    {
                        (written ??= new List<string>(text.Length)).Add(output);
                    }
                }
            }
            finally
            {
                if (restore)
                {
                    device.TrySetForegroundColor(foregroundColor);
                }
            }
        });

        // Handlers are invoked outside the gate: a handler is free to write to the console itself.
        if (written != null)
        {
            foreach (var output in written)
            {
                handler!(this, output);
            }
        }
    }
}
