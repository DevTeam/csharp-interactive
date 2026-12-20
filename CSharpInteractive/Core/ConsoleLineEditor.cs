// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

/// <summary>
/// Reads a line from an interactive terminal with the history of the previous submissions.
/// </summary>
/// <remarks>
/// The editor reproduces the keys the REPL help lists: Enter evaluates a complete submission or inserts a new line,
/// Escape clears the current submission, and the up and down arrows walk through the history.
/// </remarks>
[ExcludeFromCodeCoverage]
internal class ConsoleLineEditor : IConsoleInput
{
    public bool IsInteractive => !System.Console.IsInputRedirected && !System.Console.IsOutputRedirected;

    public string? ReadLine(IReadOnlyList<string> history, CancellationToken cancellationToken)
    {
        var buffer = new List<char>();
        var cursor = 0;
        var historyIndex = history.Count;

        while (!cancellationToken.IsCancellationRequested)
        {
            if (!System.Console.KeyAvailable)
            {
                Thread.Sleep(10);
                continue;
            }

            var key = System.Console.ReadKey(intercept: true);
            // ReSharper disable once SwitchStatementHandlesSomeKnownEnumValuesWithDefault
            switch (key.Key)
            {
                case ConsoleKey.Enter:
                    System.Console.WriteLine();
                    return new string(buffer.ToArray());

                case ConsoleKey.Backspace:
                    if (cursor > 0)
                    {
                        buffer.RemoveAt(cursor - 1);
                        cursor--;
                        Redraw(buffer, cursor);
                    }

                    break;

                case ConsoleKey.Delete:
                    if (cursor < buffer.Count)
                    {
                        buffer.RemoveAt(cursor);
                        Redraw(buffer, cursor);
                    }

                    break;

                case ConsoleKey.LeftArrow:
                    if (cursor > 0)
                    {
                        cursor--;
                        Redraw(buffer, cursor);
                    }

                    break;

                case ConsoleKey.RightArrow:
                    if (cursor < buffer.Count)
                    {
                        cursor++;
                        Redraw(buffer, cursor);
                    }

                    break;

                case ConsoleKey.Home:
                    cursor = 0;
                    Redraw(buffer, cursor);
                    break;

                case ConsoleKey.End:
                    cursor = buffer.Count;
                    Redraw(buffer, cursor);
                    break;

                case ConsoleKey.Escape:
                    buffer.Clear();
                    cursor = 0;
                    Redraw(buffer, cursor);
                    break;

                case ConsoleKey.UpArrow:
                    if (history.Count > 0 && historyIndex > 0)
                    {
                        historyIndex--;
                        buffer.Clear();
                        buffer.AddRange(history[historyIndex]);
                        cursor = buffer.Count;
                        Redraw(buffer, cursor);
                    }

                    break;

                case ConsoleKey.DownArrow:
                    if (historyIndex < history.Count - 1)
                    {
                        historyIndex++;
                        buffer.Clear();
                        buffer.AddRange(history[historyIndex]);
                        cursor = buffer.Count;
                        Redraw(buffer, cursor);
                    }
                    else if (historyIndex == history.Count - 1)
                    {
                        historyIndex = history.Count;
                        buffer.Clear();
                        cursor = 0;
                        Redraw(buffer, cursor);
                    }

                    break;

                default:
                    if (!char.IsControl(key.KeyChar))
                    {
                        buffer.Insert(cursor, key.KeyChar);
                        cursor++;
                        Redraw(buffer, cursor);
                    }

                    break;
            }
        }

        return null;
    }

    private static void Redraw(IReadOnlyList<char> buffer, int cursor)
    {
        System.Console.Write("\r> " + new string(buffer.ToArray()));
        System.Console.Write(" ");
        var current = System.Console.CursorLeft;
        System.Console.Write("\r");
        if (current > 2)
        {
            System.Console.CursorLeft = Math.Min(2 + cursor, System.Console.BufferWidth - 1);
        }
    }
}
