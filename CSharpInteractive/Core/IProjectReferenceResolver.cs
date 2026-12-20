namespace CSharpInteractive.Core;

internal interface IProjectReferenceResolver
{
    bool TryResolve(string projectPath, out string assemblyPath);
}
