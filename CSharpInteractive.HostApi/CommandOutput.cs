namespace HostApi;

/// <summary>
/// The output of a process: the lines it has written to the standard streams.
/// </summary>
/// <param name="StdOut">The lines of the standard output stream.</param>
/// <param name="StdErr">The lines of the standard error stream.</param>
/// <param name="DroppedStdOutLines">The number of the standard output lines that did not fit into the output.</param>
/// <param name="DroppedStdErrLines">The number of the standard error lines that did not fit into the output.</param>
/// <remarks>
/// The output keeps the end of each stream, at most <see cref="MaxLinesPerStream"/> lines, so a command that writes
/// a hundred thousand lines does not keep them all in memory. The dropped counters distinguish a command that has
/// written nothing from a command whose output has been cut, and the old lines are the ones that are dropped.
/// A line reaches the output before the handler of <see cref="ICommandLineRunner.Run"/> sees it, so the result holds
/// the line even when the handler marks it as handled and the line is not shown.
/// The output is not a part of the report of <c>--report</c>: a child process can print a token or a password.
/// </remarks>
/// <seealso cref="ICommandLineResult.Output"/>
public sealed record CommandOutput(
    IReadOnlyList<string> StdOut,
    IReadOnlyList<string> StdErr,
    int DroppedStdOutLines = 0,
    int DroppedStdErrLines = 0)
{
    /// <summary>
    /// The maximum number of lines the output keeps for each of the standard streams.
    /// </summary>
    public const int MaxLinesPerStream = 1000;

    /// <summary>
    /// An output without a line.
    /// </summary>
    public static CommandOutput Empty { get; } = new(Array.Empty<string>(), Array.Empty<string>());

    /// <inheritdoc/>
    public override string ToString()
    {
        var droppedStdOutLines = DroppedStdOutLines > 0 ? $", {DroppedStdOutLines} dropped" : string.Empty;
        var droppedStdErrLines = DroppedStdErrLines > 0 ? $", {DroppedStdErrLines} dropped" : string.Empty;
        return $"{StdOut.Count} out line(s){droppedStdOutLines} and {StdErr.Count} error line(s){droppedStdErrLines}";
    }
}
