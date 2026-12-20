namespace CSharpInteractive.Core;

/// <summary>
/// Reads a line of the REPL from the standard input.
/// </summary>
/// <remarks>
/// The input is interactive only when both the input and the output are connected to a terminal: an editor that
/// repaints the line needs a terminal on the screen, and a pipeline or a test has to keep the plain text reading.
/// The abstraction exists so that the console source is tested without a real terminal.
/// </remarks>
internal interface IConsoleInput
{
    bool IsInteractive { get; }

    string? ReadLine(IReadOnlyList<string> history, CancellationToken cancellationToken);
}
