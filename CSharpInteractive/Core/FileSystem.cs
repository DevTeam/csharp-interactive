// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

[ExcludeFromCodeCoverage]
internal class FileSystem : IFileSystem
{
    public void DeleteDirectory(string path, bool recursive) => Directory.Delete(path, recursive);

    public bool IsPathRooted(string path) => Path.IsPathRooted(path);

    public bool IsFileExist(string file) => File.Exists(file);

    public bool IsDirectoryExist(string path) => Directory.Exists(path);

    public IEnumerable<string> EnumerateFileSystemEntries(string path, string searchPattern, SearchOption searchOption) => Directory.EnumerateFileSystemEntries(path, searchPattern, searchOption);

    public IEnumerable<string> ReadAllLines(string file) => File.ReadAllLines(file);

    public void WriteAllLines(string file, IEnumerable<string> lines) => File.WriteAllLines(file, lines);

    public void WriteAllText(string file, string text) => File.WriteAllText(file, text);

    public void CreateDirectory(string path) => Directory.CreateDirectory(path);

    public IStreamReader OpenReader(string file) => new StreamReader(File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));

    public TextWriter OpenWriter(string file) =>
        new StreamWriter(File.Open(file, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
        {
            AutoFlush = true
        };
}