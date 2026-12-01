namespace CSharpInteractive.Core;

/// <summary>
/// Decides whether the host may colorize its output.
/// </summary>
internal interface IColorPolicy
{
    /// <summary>
    /// Indicates whether the terminal color may be changed for the stream.
    /// </summary>
    /// <param name="stream">The stream to write to.</param>
    /// <returns><see langword="true"/> when the color may be changed.</returns>
    bool SupportsConsoleColor(StandardStream stream);

    /// <summary>
    /// Indicates whether ANSI escape sequences may be written to the stream.
    /// </summary>
    /// <param name="stream">The stream to write to.</param>
    /// <returns><see langword="true"/> when escape sequences may be written.</returns>
    bool SupportsAnsiColor(StandardStream stream);
}
