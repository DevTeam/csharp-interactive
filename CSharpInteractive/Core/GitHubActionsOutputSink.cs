// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;

/// <summary>
/// Shows an error and a warning that belong to a source file as an annotation of the GitHub Actions build log.
/// </summary>
/// <remarks>
/// A workflow command is a line of the standard output, so an annotation is written through <see cref="IStdOut"/>:
/// <c>::error file=a.cs,line=1,col=2,title=CS0103::text</c>. GitHub shows it in the log and in the list of problems
/// of the pull request, which saves a person from searching the log.
/// A message without a location, and any other message, goes to the wrapped sink unchanged: only a located problem
/// can be annotated, and the rest of the output must keep its route and its colors.
/// A workflow command escapes its value itself, because a message with a line break or a comma would otherwise
/// break the line and stop the annotation from being read.
/// </remarks>
internal class GitHubActionsOutputSink(
    IStdOut stdOut,
    IOutputSink outputSink) : IOutputSink
{
    /// <summary>
    /// The escape the workflow commands of GitHub Actions use for a percent sign.
    /// </summary>
    internal const string EscapePrefix = "%25";

    /// <summary>
    /// The escape the workflow commands of GitHub Actions use for a line break.
    /// </summary>
    internal const string EscapeLineBreak = "%0A";

    public bool ShowsImmediately => outputSink.ShowsImmediately;

    public void Write(OutputMessage message)
    {
        // ReSharper disable once InvertIf
        if (message.Level is OutputLevel.Error or OutputLevel.Warning && !message.Location.IsEmpty)
        {
            stdOut.WriteLine(new Text(Format(message)));
            return;
        }

        outputSink.Write(message);
    }

    internal static string Format(OutputMessage message)
    {
        var location = message.Location;
        var properties = new List<string>
        {
            "file=" + EscapeProperty(location.File)
        };

        if (location.Line is { } line)
        {
            properties.Add("line=" + line);
        }

        if (location.EndLine is { } endLine)
        {
            properties.Add("endLine=" + endLine);
        }

        if (location.Column is { } column)
        {
            properties.Add("col=" + column);
        }

        if (location.EndColumn is { } endColumn)
        {
            properties.Add("endColumn=" + endColumn);
        }

        if (!string.IsNullOrWhiteSpace(location.Code))
        {
            properties.Add("title=" + EscapeProperty(location.Code));
        }

        var command = message.Level == OutputLevel.Error ? "error" : "warning";
        return $"::{command} {string.Join(',', properties)}::{EscapeText(message.Text.ToSimpleString())}";
    }

    /// <summary>
    /// Escapes the text of a workflow command.
    /// </summary>
    /// <param name="text">The text to escape.</param>
    /// <returns>The text a workflow command reads back as it was.</returns>
    private static string EscapeText(string text) =>
        text
            .Replace("%", EscapePrefix, StringComparison.Ordinal)
            .Replace("\r", "%0D", StringComparison.Ordinal)
            .Replace("\n", EscapeLineBreak, StringComparison.Ordinal);

    /// <summary>
    /// Escapes the value of a property of a workflow command.
    /// </summary>
    /// <param name="value">The value to escape.</param>
    /// <returns>The value a workflow command reads back as it was.</returns>
    /// <remarks>
    /// The colon and the comma separate the properties of a command, so they are escaped as well.
    /// </remarks>
    private static string EscapeProperty(string value) =>
        EscapeText(value)
            .Replace(":", "%3A", StringComparison.Ordinal)
            .Replace(",", "%2C", StringComparison.Ordinal);
}
