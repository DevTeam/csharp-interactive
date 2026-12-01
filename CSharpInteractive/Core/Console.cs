namespace CSharpInteractive.Core;

using HostApi;

// ReSharper disable once ClassNeverInstantiated.Global
[ExcludeFromCodeCoverage]
internal class Console(IColorTheme colorTheme) : IConsole, IConsoleHandler
{
#if NET9_0_OR_GREATER
    private readonly Lock _lockObject = new();
#else
    private readonly object _lockObject = new();
#endif
    private readonly ConsoleColor _errorColor = colorTheme.GetConsoleColor(Color.Error);

    public event EventHandler<string>? OutputHandler;
    public event EventHandler<string>? ErrorHandler;

    public void WriteToOut(params (ConsoleColor? color, string output)[] text)
    {
        var outputHandler = OutputHandler;
        List<string>? written = null;
        lock (_lockObject)
        {
            var foregroundColor = System.Console.ForegroundColor;
            try
            {
                foreach (var (color, output) in text)
                {
                    if (color.HasValue)
                    {
                        System.Console.ForegroundColor = color.Value;
                    }

                    System.Console.Out.Write(output);
                    if (outputHandler != null)
                    {
                        (written ??= new List<string>(text.Length)).Add(output);
                    }
                }
            }
            finally
            {
                System.Console.ForegroundColor = foregroundColor;
            }
        }

        // Handlers are invoked outside the lock: a handler is free to write to the console itself.
        if (written != null)
        {
            foreach (var output in written)
            {
                outputHandler!(this, output);
            }
        }
    }

    public void WriteToErr(params (ConsoleColor? color, string output)[] text)
    {
        var errorHandler = ErrorHandler;
        List<string>? written = null;
        lock (_lockObject)
        {
            var foregroundColor = System.Console.ForegroundColor;
            try
            {
                foreach (var (color, error) in text)
                {
                    System.Console.ForegroundColor = _errorColor;
                    if (color.HasValue)
                    {
                        System.Console.ForegroundColor = color.Value;
                    }

                    System.Console.Error.Write(error);
                    if (errorHandler != null)
                    {
                        (written ??= new List<string>(text.Length)).Add(error);
                    }
                }
            }
            finally
            {
                System.Console.ForegroundColor = foregroundColor;
            }
        }

        // Handlers are invoked outside the lock: a handler is free to write to the console itself.
        if (written != null)
        {
            foreach (var error in written)
            {
                errorHandler!(this, error);
            }
        }
    }
}
