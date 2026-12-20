// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;

internal class RefsCommandRunner(
    IReferenceRegistry referenceRegistry,
    IStdOut stdOut) : ICommandRunner
{
    public CommandResult TryRun(ICommand command)
    {
        if (command is not RefsCommand)
        {
            return new CommandResult(command, null);
        }

        var references = referenceRegistry.References
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(i => i, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (references.Count > 0)
        {
            stdOut.WriteLine(new Text("References:", Color.Header));
            foreach (var reference in references)
            {
                stdOut.WriteLine(new Text($"{Text.Tab.Value}{reference}"));
            }
        }
        else
        {
            stdOut.WriteLine(new Text("No references added."));
        }

        return new CommandResult(command, true);
    }
}
