// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using System.Collections;

/// <summary>
/// Reads the code of the REPL from the standard input.
/// </summary>
/// <remarks>
/// The end of the input is the end of the REPL: a closed input has no next line, so <see cref="MoveNext"/> returns
/// <see langword="false"/> instead of repeating an empty line, and the host finishes instead of writing endless
/// prompts.
/// </remarks>
[ExcludeFromCodeCoverage]
internal class ConsoleSource(CancellationToken cancellationToken) : ICodeSource, IEnumerator<string?>
{
    public string Name => "Console";

    public bool Internal => false;

    public IEnumerator<string?> GetEnumerator() => this;

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public string? Current { get; private set; } = string.Empty;

    object? IEnumerator.Current => Current;

    public bool MoveNext()
    {
        if (Current == null)
        {
            var line = ReadLine();
            if (line == null)
            {
                return false;
            }

            Current = line;
        }
        else
        {
            Current = null;
        }

        return true;
    }

    public void Reset()
    { }

    public void Dispose()
    { }

    private string? ReadLine()
    {
        try
        {
            // A read of a redirected stream does not observe a cancellation, so it is a separate task:
            // Ctrl-C cancels the wait and the host does not stay blocked on a keyboard that nobody presses.
            return Task.Run(() => System.Console.In.ReadLine(), cancellationToken).GetAwaiter().GetResult();
        }
        catch (Exception)
        {
            // A closed or broken input has no more lines.
            return null;
        }
    }
}
