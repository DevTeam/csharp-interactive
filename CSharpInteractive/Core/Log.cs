// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;

/// <summary>
/// The log of a host that writes to the standard streams.
/// </summary>
/// <typeparam name="T">The type the log belongs to; its name is the default trace origin.</typeparam>
internal class Log<T> : ILog<T>
{
    private readonly ISettings _settings;
    private readonly IOutputSink _outputSink;
    private readonly IStatisticsRegistry _statisticsRegistry;
    private readonly IFullLog _fullLog;

    public Log(
        ISettings settings,
        IStdOut stdOut,
        IStdErr stdErr,
        IStatisticsRegistry statisticsRegistry,
        IOutputSinkFactory outputSinkFactory,
        IFullLog fullLog)
    {
        _settings = settings;
        _outputSink = outputSinkFactory.Create(stdOut, stdErr);
        _statisticsRegistry = statisticsRegistry;
        _fullLog = fullLog;
    }

    public void Error(ErrorId id, params Text[] error) =>
        LogRules<T>.Error(_settings, _outputSink, _statisticsRegistry, id, error);

    public void Error(ErrorId id, SourceLocation location, params Text[] error) =>
        LogRules<T>.Error(_settings, _outputSink, _statisticsRegistry, id, location, error);

    public void Warning(params Text[] warning) =>
        LogRules<T>.Warning(_outputSink, _statisticsRegistry, warning);

    public void Warning(SourceLocation location, params Text[] warning) =>
        LogRules<T>.Warning(_outputSink, _statisticsRegistry, location, warning);

    public void Summary(params Text[] summary) =>
        LogRules<T>.Summary(_outputSink, _statisticsRegistry, summary);

    public void Info(params Text[] message) =>
        LogRules<T>.Info(_settings, _outputSink, _fullLog, message);

    public void Trace(Func<Text[]> traceMessagesFactory, string origin = "") =>
        LogRules<T>.Trace(_settings, _outputSink, _fullLog, traceMessagesFactory, origin);
}
