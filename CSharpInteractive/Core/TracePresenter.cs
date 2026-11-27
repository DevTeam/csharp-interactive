// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;

internal class TracePresenter(ILog<TracePresenter> log) : IPresenter<IEnumerable<ITraceSource>>
{
    public void Show(IEnumerable<ITraceSource> data) =>
        log.Trace(() => [Text.NewLine, ..
            from source in data
            from text in source.Trace
            select text], "Trace:");
}