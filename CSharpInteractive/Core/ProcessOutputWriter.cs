// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;

/// <summary>
/// Shows the output of a child process.
/// </summary>
/// <remarks>
/// The writer used to call the console directly and bypassed both the statistics and the sink of the host.
/// A line of a child process is a message of the sink now, with its own category, so a CI sink or a filter can
/// route it. The line and the line break stay two writes, so the console handler sees the same pieces as before.
/// </remarks>
internal class ProcessOutputWriter(IConsole console) : IProcessOutputWriter
{
    private readonly IOutputSink _outputSink = new ConsoleStreamSink(console);

    public void Write(Output output) =>
        _outputSink.Write(new OutputMessage(
            OutputLevel.Info,
            OutputCategory.Process,
            [new Text(output.Line)],
            output.IsError ? StandardStream.Error : StandardStream.Out));
}
