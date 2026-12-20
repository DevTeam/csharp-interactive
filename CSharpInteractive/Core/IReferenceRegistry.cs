namespace CSharpInteractive.Core;

internal interface IReferenceRegistry
{
    IReadOnlyCollection<string> References { get; }

    void TrackReference(string reference);

    void TrackReference(string reference, string resolvedReference);

    bool TryRegisterAssembly(string assemblyPath, out string description);
}