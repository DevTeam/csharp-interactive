namespace CSharpInteractive.Core;

using HostApi;

/// <summary>
/// Collects the output of a child process for the result of a command line.
/// </summary>
/// <remarks>
/// The standard streams of a child process are read on their own threads, so the methods are called concurrently.
/// Only the end of each stream is kept: a build that writes a hundred thousand lines must not keep them all alive,
/// while the lines that matter for a failure are the last ones. The number of the dropped lines is counted instead,
/// so the result never silently hides a cut.
/// </remarks>
internal class CommandOutputCollector
{
    private readonly object _lockObject = new();
    private readonly Queue<string> _stdOut = new();
    private readonly Queue<string> _stdErr = new();
    private int _droppedStdOutLines;
    private int _droppedStdErrLines;

    public void Add(Output output)
    {
        lock (_lockObject)
        {
            if (output.IsError)
            {
                Add(output.Line, _stdErr, ref _droppedStdErrLines);
            }
            else
            {
                Add(output.Line, _stdOut, ref _droppedStdOutLines);
            }
        }
    }

    public CommandOutput Collect()
    {
        lock (_lockObject)
        {
            return new CommandOutput(_stdOut.ToArray(), _stdErr.ToArray(), _droppedStdOutLines, _droppedStdErrLines);
        }
    }

    private static void Add(string line, Queue<string> lines, ref int droppedLines)
    {
        lines.Enqueue(line);
        if (lines.Count <= CommandOutput.MaxLinesPerStream)
        {
            return;
        }

        lines.Dequeue();
        droppedLines++;
    }
}
