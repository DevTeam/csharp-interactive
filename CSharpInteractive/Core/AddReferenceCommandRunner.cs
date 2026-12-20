// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;

internal class AddReferenceCommandRunner(
    ILog<AddReferenceCommandRunner> log,
    IProjectReferenceResolver projectReferenceResolver,
    IReferenceRegistry referenceRegistry,
    IFileSystem fileSystem,
    IEnvironment environment) : ICommandRunner
{
    public CommandResult TryRun(ICommand command)
    {
        if (command is not AddReferenceCommand referenceCommand)
        {
            return new CommandResult(command, null);
        }

        var path = referenceCommand.Path;
        if (!TryResolvePath(path, out var resolvedPath))
        {
            log.Error(ErrorId.Reference, $"Cannot find the reference \"{path}\".");
            return new CommandResult(command, false);
        }

        var assemblyPath = resolvedPath;
        if (resolvedPath.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase))
        {
            if (!projectReferenceResolver.TryResolve(resolvedPath, out assemblyPath))
            {
                return new CommandResult(command, false);
            }
        }

        if (!referenceRegistry.TryRegisterAssembly(assemblyPath, out var description))
        {
            log.Error(ErrorId.Reference, $"Cannot add the reference \"{path}\": {description}");
            return new CommandResult(command, false);
        }

        referenceRegistry.TrackReference(path, description);
        log.Info(Text.Tab, new Text(description, Color.Highlighted));
        return new CommandResult(command, true);
    }

    private bool TryResolvePath(string path, out string fullPath)
    {
        if (fileSystem.IsPathRooted(path))
        {
            fullPath = path;
            return fileSystem.IsFileExist(fullPath);
        }

        foreach (var directory in new[]
                 {
                     environment.GetPath(SpecialFolder.Working),
                     environment.GetPath(SpecialFolder.Script)
                 }.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var candidate = Path.Combine(directory, path);
            if (fileSystem.IsFileExist(candidate))
            {
                fullPath = candidate;
                return true;
            }
        }

        fullPath = string.Empty;
        return false;
    }
}
