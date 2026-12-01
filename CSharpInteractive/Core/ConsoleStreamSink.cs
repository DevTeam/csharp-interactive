// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;

/// <summary>
/// Shows raw lines on the standard streams through <see cref="IConsole"/>.
/// </summary>
/// <remarks>
/// The console keeps the line and the line break as two writes, so a colored line does not paint the next one
/// and a handler of the console sees the very pieces that were written.
/// </remarks>
internal class ConsoleStreamSink(IConsole console) : IOutputSink
{
    public bool ShowsImmediately => true;

    public void Write(OutputMessage message)
    {
        var text = message.Text.ToSimpleString();
        if (message.Stream == StandardStream.Error)
        {
            console.WriteToErr((color: null, text), (color: null, System.Environment.NewLine));
            return;
        }

        console.WriteToOut((color: null, text), (color: null, System.Environment.NewLine));
    }
}
