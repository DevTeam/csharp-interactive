namespace CSharpInteractive.Core;

/// <summary>
/// The single channel a message is shown through.
/// </summary>
/// <remarks>
/// The host used to show its text in three parallel channels: <see cref="IStdOut"/>/<see cref="IStdErr"/>,
/// <see cref="ILog{T}"/> and <see cref="IConsole"/>. The output of a child process went to <see cref="IConsole"/>
/// directly, so it bypassed the statistics and the filters, and a build message took another way depending on CI.
/// Every message is now described by <see cref="OutputMessage"/> and written to one sink, which knows the level
/// and the category and holds the lock of the standard streams.
/// </remarks>
internal interface IOutputSink
{
    /// <summary>
    /// Indicates whether a message written to this sink is shown to the user at once.
    /// </summary>
    /// <remarks>
    /// A console sink shows a message immediately, so the summary does not repeat its text.
    /// A CI sink sends it to the build log, which keeps its own list, so the summary still lists the message.
    /// </remarks>
    bool ShowsImmediately { get; }

    /// <summary>
    /// Shows the message.
    /// </summary>
    /// <param name="message">The message.</param>
    void Write(OutputMessage message);
}
