// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

/// <summary>
/// Writes the full log of a run to the file requested by <c>--log</c>.
/// </summary>
/// <remarks>
/// The log is plain text without ANSI color sequences. It receives everything the console shows, including the output
/// of a script and its child processes, and the trace messages that the console hides because of the verbosity level.
/// The file is written as the run goes, so an interrupted or crashed run keeps the part of the log it has produced.
/// A failure to open or write the file never stops the run: the full log is a convenience, not a part of a run.
/// </remarks>
internal sealed class FullLog(ISettings settings, IFileSystem fileSystem, IOutputGate outputGate) : IFullLog, IDisposable
{
    private readonly Lazy<bool> _isEnabled = new(() => !string.IsNullOrWhiteSpace(settings.LogPath));
    private TextWriter? _writer;
    private bool _isActivated;
    private bool _isDisposed;
    private bool _isFailed;

    public bool IsEnabled => _isEnabled.Value;

    public void Write(OutputMessage message) =>
        WriteText(message.Text.ToSimpleString() + System.Environment.NewLine);

    public void WriteText(string text)
    {
        if (_isDisposed || !IsEnabled || string.IsNullOrEmpty(text))
        {
            return;
        }

        var plainText = StripColors(text);
        if (plainText.Length == 0)
        {
            return;
        }

        outputGate.Write(() =>
        {
            if (_isFailed)
            {
                return;
            }

            try
            {
                _writer ??= OpenWriter();
                if (_writer is null)
                {
                    _isFailed = true;
                    return;
                }

                _writer.Write(plainText);
            }
            catch
            {
                // A full log that cannot be written must not stop the run.
                _isFailed = true;
                try
                {
                    _writer?.Dispose();
                }
                catch
                {
                    // ignored
                }

                _writer = null;
            }
        });
    }

    public IDisposable Activate()
    {
        if (!IsEnabled)
        {
            return Disposable.Empty;
        }

        return outputGate.Write(() =>
        {
            if (_isActivated || _isDisposed)
            {
                return Disposable.Empty;
            }

            var stdOut = System.Console.Out;
            var stdErr = System.Console.Error;
            System.Console.SetOut(new FullLogTextWriter(stdOut, this));
            System.Console.SetError(new FullLogTextWriter(stdErr, this));
            _isActivated = true;
            return Disposable.Create(() =>
            {
                outputGate.Write(() =>
                {
                    if (!_isActivated)
                    {
                        return;
                    }

                    System.Console.SetOut(stdOut);
                    System.Console.SetError(stdErr);
                    _isActivated = false;
                });
            });
        });
    }

    public void Dispose()
    {
        outputGate.Write(() =>
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            try
            {
                _writer?.Dispose();
            }
            catch
            {
                // ignored
            }

            _writer = null;
        });
    }

    private TextWriter? OpenWriter()
    {
        var path = settings.LogPath;
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        var fullPath = Path.GetFullPath(path);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            fileSystem.CreateDirectory(directory);
        }

        return fileSystem.OpenWriter(fullPath);
    }

    private static string StripColors(string text)
    {
        if (!text.Contains('\e'))
        {
            return text;
        }

        return string.Concat(TextToColorStrings.Split(text).Select(i => i.text));
    }
}
