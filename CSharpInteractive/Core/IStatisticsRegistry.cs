namespace CSharpInteractive.Core;

using HostApi;

internal interface IStatisticsRegistry
{
    IDisposable Start();

    /// <summary>
    /// Registers a message that is not shown to the user yet: the summary repeats its text.
    /// </summary>
    /// <param name="type">The kind of the message.</param>
    /// <param name="message">The text of the message.</param>
    void Register(StatisticsType type, Text[] message);

    /// <summary>
    /// Registers a message and remembers whether it was already shown to the user.
    /// </summary>
    /// <param name="type">The kind of the message.</param>
    /// <param name="message">The text of the message.</param>
    /// <param name="isShown">
    /// <see langword="true"/> when the message is shown right away, so the summary counts it but does not repeat
    /// its text; <see langword="false"/> when the summary is the only place the user sees it.
    /// </param>
    void Register(StatisticsType type, Text[] message, bool isShown);
}
