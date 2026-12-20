namespace CSharpInteractive.Core;

internal interface IFileSystem
{
    void DeleteDirectory(string path, bool recursive);

    bool IsPathRooted(string path);

    bool IsFileExist(string file);

    bool IsDirectoryExist(string path);

    IEnumerable<string> EnumerateFileSystemEntries(string path, string searchPattern, SearchOption searchOption);

    IEnumerable<string> ReadAllLines(string file);

    void WriteAllLines(string file, IEnumerable<string> lines);

    void WriteAllText(string file, string text);

    void CreateDirectory(string path);

    IStreamReader OpenReader(string file);

    TextWriter OpenWriter(string file);
}