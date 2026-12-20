namespace CSharpInteractive.Core;

internal interface IHistoryStore
{
    IReadOnlyList<string> Lines { get; }

    void Add(string line);
}
