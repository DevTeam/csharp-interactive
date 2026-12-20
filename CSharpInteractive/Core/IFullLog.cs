namespace CSharpInteractive.Core;

/// <summary>
/// Writes the full log of a run to a file, including the messages that the console hides.
/// </summary>
internal interface IFullLog
{
    /// <summary>
    /// Indicates whether a full log file is requested.
    /// </summary>
    bool IsEnabled { get; }

    /// <summary>
    /// Writes a message as a plain text line.
    /// </summary>
    /// <param name="message">The message.</param>
    void Write(OutputMessage message);

    /// <summary>
    /// Writes raw text, for example a fragment that the host or a script writes to the console.
    /// </summary>
    /// <param name="text">The text.</param>
    void WriteText(string text);

    /// <summary>
    /// Starts sending the console output to the full log.
    /// </summary>
    /// <returns>A token that stops the capture and restores the console output.</returns>
    IDisposable Activate();
}
