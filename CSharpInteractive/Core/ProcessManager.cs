// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable RedundantExplicitParamsArrayCreation
namespace CSharpInteractive.Core;

using System.Diagnostics;
using HostApi;

[ExcludeFromCodeCoverage]
internal class ProcessManager : IProcessManager
{
    private static readonly Text StdOutPrefix = new("OUT: ");
    private static readonly Text StdErrPrefix = new("ERR: ", Color.Error);
    private readonly ILog<ProcessManager> _log;
    private readonly IProcessOutputWriter _processOutputWriter;
    private readonly IStartInfoFactory _startInfoFactory;
    private readonly IExitTracker _exitTracker;
    private readonly IStartInfoDescription _startInfoDescription;
    private readonly CommandOutputCollector _outputCollector = new();
    private readonly Process _process;
    private int _disposed;
    private volatile bool _stopRequested;
    private volatile bool _started;
    private IStartInfo? _startInfo;
    private string _description = "The";

    public ProcessManager(
        ILog<ProcessManager> log,
        IProcessOutputWriter processOutputWriter,
        IStartInfoFactory startInfoFactory,
        IExitTracker exitTracker,
        IStartInfoDescription startInfoDescription)
    {
        _log = log;
        _processOutputWriter = processOutputWriter;
        _startInfoFactory = startInfoFactory;
        _exitTracker = exitTracker;
        _startInfoDescription = startInfoDescription;
        _process = new Process {EnableRaisingEvents = true};
        _process.OutputDataReceived += ProcessOnOutputDataReceived;
        _process.ErrorDataReceived += ProcessOnErrorDataReceived;
        _process.Exited += ProcessOnExited;
    }

    public event Action<Output>? OnOutput;

    public event Action? OnExit;

    public int Id { get; private set; }

    public int ExitCode => _process.ExitCode;

    public bool Start(IStartInfo info, out Exception? error, string? input = null)
    {
        _startInfo = info;
        _process.StartInfo = _startInfoFactory.Create(info, input);
        try
        {
            if (!_process.Start())
            {
                error = null;
                return false;
            }
        }
        catch (Exception e)
        {
            error = e;
            return false;
        }

        try
        {
            Id = _process.Id;
        }
        catch
        {
            // ignored
        }

        _description = _startInfoDescription.GetDescription(_startInfo, Id);
        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();
        if (input != null)
        {
            WriteInput(input);
        }

        _started = true;
        error = null;
        return true;
    }

    public Task WaitForExitAsync(CancellationToken cancellationToken) =>
        _process.WaitForExitAsync(cancellationToken);

    public CommandOutput CollectOutput()
    {
        if (_started && !_stopRequested)
        {
            try
            {
                // The overload without a timeout waits for the event handlers of the redirected streams as well,
                // so every line a child process has written before it exited is in the result.
                // A process that has been stopped is skipped: its descendants can keep the streams open.
                _process.WaitForExit();
            }
            catch (Exception exception)
            {
                _log.Trace(() => [new Text($"Cannot wait for the output: {exception.Message}")], _description);
            }
        }

        return _outputCollector.Collect();
    }

    public bool WaitForExit(TimeSpan timeout)
    {
        if (timeout != TimeSpan.Zero)
        {
            return _process.WaitForExit(GetMilliseconds(timeout));
        }

        _process.WaitForExit();
        return true;
    }

    public bool Kill()
    {
        try
        {
            _log.Trace(() => [new Text($"{_description} is terminating.")], _description);
            _stopRequested = true;
            _process.Kill(entireProcessTree: true);
            if (!_process.WaitForExit(milliseconds: 5_000))
            {
                _log.Warning($"{_description} did not exit within 5 seconds after being forcibly stopped.");
                return false;
            }

            _log.Trace(() => [new Text($"{_description} was terminated.")], _description);
            if (_exitTracker.IsTerminating)
            {
                _log.Warning($"{_description} was forcibly stopped. Try to wait for completion or cancel this process on one's own to avoid this warning.");
            }
        }
        catch (Exception ex)
        {
            _log.Warning(new Text($"{_description} was not terminated properly with error \"{ex.Message}\".", Color.Warning));
            return false;
        }

        return true;
    }

    private void ProcessOnOutputDataReceived(object sender, DataReceivedEventArgs e) => ProcessOutput(e, false);

    private void ProcessOnErrorDataReceived(object sender, DataReceivedEventArgs e) => ProcessOutput(e, true);

    private void ProcessOnExited(object? sender, EventArgs e)
    {
        // Descendants can keep the redirected streams open during forced termination.
        if (!_stopRequested)
        {
            _process.WaitForExit();
        }

        OnExit?.Invoke();
    }

    /// <summary>
    /// Writes the input to the standard input of the started process and closes the stream.
    /// </summary>
    /// <remarks>
    /// A tool that does not read its input can close the stream before the text is written, and a broken pipe
    /// must not fail the command: the exit code of the tool is what the caller expects to see.
    /// </remarks>
    private void WriteInput(string input)
    {
        try
        {
            _process.StandardInput.Write(input);
            _process.StandardInput.Close();
        }
        catch (Exception exception)
        {
            _log.Trace(() => [new Text($"Cannot write the input: {exception.Message}")], _description);
        }
    }

    private void ProcessOutput(DataReceivedEventArgs e, bool isError)
    {
        var line = e.Data;
        if (line == null)
        {
            return;
        }

        var handler = OnOutput;
        var output = new Output(_startInfo!, isError, line, Id);
        _outputCollector.Add(output);
        if (handler != null)
        {
            _log.Trace(() => [isError ? StdErrPrefix : StdOutPrefix, new Text(line)], _description);
            handler(output);
        }

        if (!output.Handled)
        {
            _processOutputWriter.Write(output);
        }
    }

    /// <summary>
    /// Converts a timeout to the milliseconds for the <see cref="Process.WaitForExit(int)"/>.
    /// </summary>
    /// <remarks>
    /// A cast of a huge <see cref="TimeSpan.TotalMilliseconds"/> to <see cref="int"/> is negative, and
    /// <see cref="Process.WaitForExit(int)"/> rejects any negative value except -1. Such a timeout means
    /// "wait indefinitely", so it is saturated to <see cref="int.MaxValue"/>.
    /// </remarks>
    internal static int GetMilliseconds(TimeSpan timeout)
    {
        var milliseconds = timeout.TotalMilliseconds;
        if (milliseconds >= int.MaxValue)
        {
            return int.MaxValue;
        }

        // A negative timeout other than -1 means the same as -1: wait indefinitely.
        return milliseconds <= 0 ? Timeout.Infinite : (int)milliseconds;
    }

    public void Dispose()
    {
        try
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
            {
                return;
            }

            OnOutput = null;
            OnExit = null;
            _process.Exited -= ProcessOnExited;
            _process.OutputDataReceived -= ProcessOnOutputDataReceived;
            _process.ErrorDataReceived -= ProcessOnErrorDataReceived;
            _process.Dispose();
        }
        catch (Exception exception)
        {
            _log.Trace(() => [new Text($"Exception during disposing: {exception}.")]);
        }
    }
}
