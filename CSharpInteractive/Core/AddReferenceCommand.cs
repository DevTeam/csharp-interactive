namespace CSharpInteractive.Core;

[ExcludeFromCodeCoverage]
internal class AddReferenceCommand(string path) : ICommand
{
    public readonly string Path = path;

    public string Name => $"Reference {Path}";

    public bool Internal => false;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        var other = (AddReferenceCommand)obj;
        return string.Equals(Path, other.Path, StringComparison.OrdinalIgnoreCase);
    }

    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Path);
}
