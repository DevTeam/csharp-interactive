// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Scripting;

internal class ReferencesScriptOptionsFactory(
    ILog<ReferencesScriptOptionsFactory> log,
    IRuntimeExplorer runtimeExplorer) : IScriptOptionsFactory, IReferenceRegistry
{
    private readonly HashSet<PortableExecutableReference> _references = [];
    private readonly List<string> _referenceDescriptions = [];

    public IReadOnlyCollection<string> References => _referenceDescriptions;

    public void TrackReference(string reference)
    {
        TrackReference(reference, reference);
    }

    public void TrackReference(string reference, string resolvedReference)
    {
        if (string.IsNullOrWhiteSpace(reference))
        {
            return;
        }

        var entry = string.Equals(reference, resolvedReference, StringComparison.OrdinalIgnoreCase)
            ? reference
            : $"{reference} -> {resolvedReference}";
        if (!_referenceDescriptions.Contains(entry, StringComparer.OrdinalIgnoreCase))
        {
            _referenceDescriptions.Add(entry);
        }
    }

    public ScriptOptions Create(ScriptOptions baseOptions) => baseOptions.AddReferences(_references);

    public bool TryRegisterAssembly(string assemblyPath, out string description)
    {
        try
        {
            assemblyPath = Path.GetFullPath(assemblyPath);
            if (runtimeExplorer.TryFindRuntimeAssembly(assemblyPath, out var runtimeAssemblyPath))
            {
                AddRef(runtimeAssemblyPath, out description);
            }

            AddRef(assemblyPath, out description);
            return true;
        }
        catch (Exception ex)
        {
            description = ex.Message;
        }

        return false;
    }

    private void AddRef(string fileName, out string description)
    {
        log.Trace(() => [new Text($"Try register the assembly \"{fileName}\".")]);
        var reference = MetadataReference.CreateFromFile(fileName);
        description = reference.Display ?? string.Empty;
        _references.Add(reference);

        log.Trace(() => [new Text($"New metadata reference added \"{reference.Display}\".")]);
    }
}