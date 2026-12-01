// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;

/// <summary>
/// Shows messages on the standard streams through <see cref="IStdOut"/> and <see cref="IStdErr"/>.
/// </summary>
internal class ConsoleOutputSink(
    IStdOut stdOut,
    IStdErr stdErr) : IOutputSink
{
    public bool ShowsImmediately => true;

    public void Write(OutputMessage message)
    {
        if (message.Stream == StandardStream.Error)
        {
            stdErr.WriteLine(message.Text);
            return;
        }

        stdOut.WriteLine(message.Text);
    }
}
