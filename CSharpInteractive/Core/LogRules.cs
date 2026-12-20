// ReSharper disable UnusedTypeParameter

namespace CSharpInteractive.Core;

using HostApi;

/// <summary>
/// The rules every log follows, so a caller does not care which implementation is active.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item><see cref="Error(ISettings, IOutputSink, IStatisticsRegistry, ErrorId, Text[])"/>,
/// <see cref="Warning(IOutputSink, IStatisticsRegistry, Text[])"/> and
/// <see cref="Summary"/> ignore an empty text and
/// register the rest in the statistics;</item>
/// <item><see cref="Info"/> writes a line when the verbosity level is at least <see cref="VerbosityLevel.Normal"/>,
/// so a call without a text prints an empty line;</item>
/// <item><see cref="Trace"/> writes a line only at <see cref="VerbosityLevel.Diagnostic"/> and prefixes it
/// with the origin, which is the type name by default.</item>
/// </list>
/// A message goes to the single <see cref="IOutputSink"/>, which knows the level, the category and whether
/// the user sees the message at once.
/// The place of an error or a warning in a source file goes to the sink with the message, so a sink of a continuous
/// integration service turns it into an annotation instead of parsing the text of the message.
/// </remarks>
internal static class LogRules<T>
{
    public static void Error(
        ISettings settings,
        IOutputSink outputSink,
        IStatisticsRegistry statisticsRegistry,
        ErrorId id,
        Text[] error)
        => Error(settings, outputSink, statisticsRegistry, id, SourceLocation.None, error);

    public static void Error(
        ISettings settings,
        IOutputSink outputSink,
        IStatisticsRegistry statisticsRegistry,
        ErrorId id,
        SourceLocation location,
        Text[] error)
    {
        if (error.Length == 0)
        {
            return;
        }

        error = error.WithDefaultColor(Color.Error);
        Register(outputSink, statisticsRegistry, StatisticsType.Error, error);
        outputSink.Write(OutputMessage.Error(id, OutputCategory.Host, error, location));
    }

    public static void Warning(
        IOutputSink outputSink,
        IStatisticsRegistry statisticsRegistry,
        Text[] warning)
        => Warning(outputSink, statisticsRegistry, SourceLocation.None, warning);

    public static void Warning(
        IOutputSink outputSink,
        IStatisticsRegistry statisticsRegistry,
        SourceLocation location,
        Text[] warning)
    {
        if (warning.Length == 0)
        {
            return;
        }

        warning = warning.WithDefaultColor(Color.Warning);
        Register(outputSink, statisticsRegistry, StatisticsType.Warning, warning);
        outputSink.Write(OutputMessage.Warning(OutputCategory.Host, warning, location));
    }

    public static void Summary(
        IOutputSink outputSink,
        IStatisticsRegistry statisticsRegistry,
        Text[] summary)
    {
        if (summary.Length == 0)
        {
            return;
        }

        summary = summary.WithDefaultColor(Color.Highlighted);
        Register(outputSink, statisticsRegistry, StatisticsType.Summary, summary);
        outputSink.Write(new OutputMessage(OutputLevel.Summary, OutputCategory.Host, summary));
    }

    public static void Info(ISettings settings, IOutputSink outputSink, IFullLog fullLog, Text[] message)
    {
        var outputMessage = OutputMessage.Info(OutputCategory.Host, message.WithDefaultColor(Color.Default), StandardStream.Out);
        if (settings.VerbosityLevel < VerbosityLevel.Normal)
        {
            if (fullLog.IsEnabled)
            {
                fullLog.Write(outputMessage);
            }

            return;
        }

        outputSink.Write(outputMessage);
    }

    public static void Trace(ISettings settings, IOutputSink outputSink, IFullLog fullLog, Func<Text[]> traceMessagesFactory, string origin)
    {
        origin = string.IsNullOrWhiteSpace(origin) ? typeof(T).Name : origin.Trim();
        if (settings.VerbosityLevel < VerbosityLevel.Diagnostic)
        {
            if (fullLog.IsEnabled)
            {
                var trace = (new Text($"{origin,-40}") + traceMessagesFactory()).WithDefaultColor(Color.Trace);
                fullLog.Write(new OutputMessage(OutputLevel.Trace, OutputCategory.Host, trace));
            }

            return;
        }

        var text = (new Text($"{origin,-40}") + traceMessagesFactory()).WithDefaultColor(Color.Trace);
        outputSink.Write(new OutputMessage(OutputLevel.Trace, OutputCategory.Host, text));
    }

    private static void Register(IOutputSink outputSink, IStatisticsRegistry statisticsRegistry, StatisticsType type, Text[] text)
    {
        // A message the user already sees is counted but not repeated by the summary.
        // A message that only the build log shows keeps its text there, so the console summary does not repeat it.
        if (outputSink.ShowsImmediately)
        {
            statisticsRegistry.Register(type, text, true);
            return;
        }

        statisticsRegistry.Register(type, text);
    }
}
