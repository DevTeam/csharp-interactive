// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;

/// <summary>
/// Shows an error and a warning that belong to a source file as a log issue of Azure Pipelines.
/// </summary>
/// <remarks>
/// The command <c>##vso[task.logissue type=error;sourcepath=a.cs;linenumber=1;columnnumber=2;code=CS0103;]text</c>
/// turns the message into an issue of the build, which Azure DevOps shows in the log and in the summary of the run.
/// The service reads the properties up to the first <c>]</c>, and the text after it, so every property is escaped
/// separately from the text.
/// A message without a location, and any other message, goes to the wrapped sink unchanged.
/// </remarks>
internal class AzureDevOpsOutputSink(
    IStdOut stdOut,
    IOutputSink outputSink) : IOutputSink
{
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
        var type = message.Level == OutputLevel.Error ? "error" : "warning";
        var properties = new List<string>
        {
            "type=" + type,
            "sourcepath=" + EscapeProperty(location.File)
        };

        if (location.Line is { } line)
        {
            properties.Add("linenumber=" + line);
        }

        if (location.EndLine is { } endLine)
        {
            properties.Add("endlinenumber=" + endLine);
        }

        if (location.Column is { } column)
        {
            properties.Add("columnnumber=" + column);
        }

        if (location.EndColumn is { } endColumn)
        {
            properties.Add("endcolumnnumber=" + endColumn);
        }

        if (!string.IsNullOrWhiteSpace(location.Code))
        {
            properties.Add("code=" + EscapeProperty(location.Code));
        }

        return $"##vso[task.logissue {string.Join(';', properties)};]{EscapeText(message.Text.ToSimpleString())}";
    }

    /// <summary>
    /// Escapes the text of a logging command.
    /// </summary>
    /// <param name="text">The text to escape.</param>
    /// <returns>The text the service reads back as it was.</returns>
    private static string EscapeText(string text) =>
        text
            .Replace("%", "%25", StringComparison.Ordinal)
            .Replace("\r", "%0D", StringComparison.Ordinal)
            .Replace("\n", "%0A", StringComparison.Ordinal);

    /// <summary>
    /// Escapes the value of a property of a logging command.
    /// </summary>
    /// <param name="value">The value to escape.</param>
    /// <returns>The value the service reads back as it was.</returns>
    /// <remarks>
    /// The semicolon separates the properties, and the closing bracket ends them, so both are escaped.
    /// </remarks>
    private static string EscapeProperty(string value) =>
        EscapeText(value)
            .Replace(";", "%3B", StringComparison.Ordinal)
            .Replace("]", "%5D", StringComparison.Ordinal);
}
