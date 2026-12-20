namespace CSharpInteractive.Tests;

public class HistoryStoreTests
{
    [Fact]
    public void ShouldSaveAndLoadLines()
    {
        // Given
        var fileSystem = new InMemoryFileSystem();
        var store = new HistoryStore(fileSystem, "history.txt");

        // When
        store.Add("first");
        store.Add("second");

        // Then
        var loaded = new HistoryStore(fileSystem, "history.txt");
        loaded.Lines.ShouldBe(["first", "second"]);
    }

    [Fact]
    public void ShouldSkipEmptyLinesAndDuplicates()
    {
        // Given
        var fileSystem = new InMemoryFileSystem();
        var store = new HistoryStore(fileSystem, "history.txt");

        // When
        store.Add("first");
        store.Add("first");
        store.Add("   ");
        store.Add("second");

        // Then
        store.Lines.ShouldBe(["first", "second"]);
    }

    [Fact]
    public void ShouldKeepOnlyLastLines()
    {
        // Given
        var fileSystem = new InMemoryFileSystem();
        var store = new HistoryStore(fileSystem, "history.txt");

        // When
        for (var i = 0; i < HistoryStore.MaxLines + 10; i++)
        {
            store.Add($"line{i}");
        }

        // Then
        store.Lines.Count.ShouldBe(HistoryStore.MaxLines);
        store.Lines[0].ShouldBe("line10");
    }

    [Fact]
    public void ShouldIgnoreReadAndWriteErrors()
    {
        // Given
        var store = new HistoryStore(new ThrowingFileSystem(), "history.txt");

        // When
        store.Add("first");

        // Then
        store.Lines.ShouldBe(["first"]);
    }

    private class InMemoryFileSystem : IFileSystem
    {
        private readonly Dictionary<string, string> _files = [];

        public void DeleteDirectory(string path, bool recursive)
        { }

        public bool IsPathRooted(string path) => true;

        public bool IsFileExist(string file) => _files.ContainsKey(file);

        public bool IsDirectoryExist(string path) => true;

        public IEnumerable<string> EnumerateFileSystemEntries(string path, string searchPattern, SearchOption searchOption) => [];

        public IEnumerable<string> ReadAllLines(string file) =>
            _files.TryGetValue(file, out var text) ? text.Split('\n') : [];

        public void WriteAllLines(string file, IEnumerable<string> lines) =>
            _files[file] = string.Join('\n', lines);

        public void WriteAllText(string file, string text) =>
            _files[file] = text;

        public void CreateDirectory(string path)
        { }

        public IStreamReader OpenReader(string file) => throw new NotSupportedException();

        public TextWriter OpenWriter(string file) => throw new NotSupportedException();
    }

    private class ThrowingFileSystem : IFileSystem
    {
        public void DeleteDirectory(string path, bool recursive) => throw new IOException();

        public bool IsPathRooted(string path) => true;

        public bool IsFileExist(string file) => throw new IOException();

        public bool IsDirectoryExist(string path) => true;

        public IEnumerable<string> EnumerateFileSystemEntries(string path, string searchPattern, SearchOption searchOption) => throw new IOException();

        public IEnumerable<string> ReadAllLines(string file) => throw new IOException();

        public void WriteAllLines(string file, IEnumerable<string> lines) => throw new IOException();

        public void WriteAllText(string file, string text) => throw new IOException();

        public void CreateDirectory(string path) => throw new IOException();

        public IStreamReader OpenReader(string file) => throw new IOException();

        public TextWriter OpenWriter(string file) => throw new IOException();
    }
}
