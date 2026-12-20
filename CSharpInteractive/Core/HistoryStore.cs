// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

/// <summary>
/// Keeps the history of the REPL between sessions.
/// </summary>
/// <remarks>
/// The file is written after every submitted line, so a session interrupted by Ctrl-C still leaves its history.
/// A failure to read or write the file never stops the REPL: the history is a convenience, not a part of a run.
/// The store has no log: <see cref="Settings"/> creates the console source that reads the history, so a log which
/// reaches the settings would close a cycle of the composition.
/// </remarks>
internal class HistoryStore : IHistoryStore
{
    /// <summary>
    /// The maximum number of lines the history keeps.
    /// </summary>
    internal const int MaxLines = 1000;

    private readonly IFileSystem _fileSystem;
    private readonly string _file;
    private readonly List<string> _lines = [];
    private bool _isLoaded;

    public HistoryStore(IFileSystem fileSystem)
        : this(fileSystem, GetDefaultPath())
    {
    }

    internal HistoryStore(IFileSystem fileSystem, string file)
    {
        _fileSystem = fileSystem;
        _file = file;
    }

    public IReadOnlyList<string> Lines
    {
        get
        {
            EnsureLoaded();
            return _lines;
        }
    }

    public void Add(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return;
        }

        EnsureLoaded();
        if (_lines.Count > 0 && string.Equals(_lines[^1], line, StringComparison.Ordinal))
        {
            return;
        }

        _lines.Add(line);
        if (_lines.Count > MaxLines)
        {
            _lines.RemoveRange(0, _lines.Count - MaxLines);
        }

        Save();
    }

    private void EnsureLoaded()
    {
        if (_isLoaded)
        {
            return;
        }

        _isLoaded = true;
        try
        {
            if (_fileSystem.IsFileExist(_file))
            {
                _lines.AddRange(_fileSystem.ReadAllLines(_file).Where(i => !string.IsNullOrWhiteSpace(i)));
                if (_lines.Count > MaxLines)
                {
                    _lines.RemoveRange(0, _lines.Count - MaxLines);
                }
            }
        }
        catch
        {
            // A history that cannot be read must not stop the REPL.
        }
    }

    private void Save()
    {
        try
        {
            var directory = Path.GetDirectoryName(_file);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                _fileSystem.CreateDirectory(directory);
            }

            _fileSystem.WriteAllLines(_file, _lines);
        }
        catch
        {
            // A history that cannot be written must not stop the REPL.
        }
    }

    private static string GetDefaultPath()
    {
        var directory = System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(directory))
        {
            directory = Path.GetTempPath();
        }

        return Path.Combine(directory, "dotnet-csi", "history.txt");
    }
}
