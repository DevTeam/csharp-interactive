namespace CSharpInteractive.Core;

/// <summary>
/// The device the host prints to: an interactive terminal or whatever the standard streams are redirected to.
/// </summary>
/// <remarks>
/// The abstraction exists so that <see cref="Console"/> and <see cref="AnsiInOut"/> do not depend on
/// <see cref="System.Console"/> directly. A test substitutes a device over a <see cref="StringWriter"/> and
/// checks the written text, the colors and the escaping without touching the real terminal.
/// </remarks>
internal interface IOutputDevice
{
    /// <summary>
    /// The standard output stream.
    /// </summary>
    TextWriter Out { get; }

    /// <summary>
    /// The standard error stream.
    /// </summary>
    TextWriter Error { get; }

    /// <summary>
    /// Indicates that the standard output is redirected to a file or a pipe.
    /// </summary>
    bool IsOutRedirected { get; }

    /// <summary>
    /// Indicates that the standard error is redirected to a file or a pipe.
    /// </summary>
    bool IsErrorRedirected { get; }

    /// <summary>
    /// The background color of the terminal, or <see langword="null"/> when the terminal is unavailable
    /// and the color cannot be determined.
    /// </summary>
    ConsoleColor? BackgroundColor { get; }

    /// <summary>
    /// Reads the current foreground color of the terminal.
    /// </summary>
    /// <param name="color">The foreground color.</param>
    /// <returns><see langword="true"/> when the color was read; otherwise <see langword="false"/>.</returns>
    bool TryGetForegroundColor(out ConsoleColor color);

    /// <summary>
    /// Sets the foreground color of the terminal.
    /// </summary>
    /// <param name="color">The foreground color.</param>
    /// <returns><see langword="true"/> when the color was set; otherwise <see langword="false"/>.</returns>
    bool TrySetForegroundColor(ConsoleColor color);
}
