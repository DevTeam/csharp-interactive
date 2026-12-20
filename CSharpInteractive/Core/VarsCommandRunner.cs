// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;

internal class VarsCommandRunner(
    IScriptStateHolder scriptStateHolder,
    IProperties properties,
    IStdOut stdOut) : ICommandRunner
{
    public CommandResult TryRun(ICommand command)
    {
        if (command is not VarsCommand)
        {
            return new CommandResult(command, null);
        }

        var variables = scriptStateHolder.State?.Variables
            .GroupBy(i => i.Name)
            .Select(i => i.Last())
            .ToList();

        if (variables is {Count: > 0})
        {
            stdOut.WriteLine(new Text("Variables:", Color.Header));
            foreach (var variable in variables)
            {
                stdOut.WriteLine(new Text($"{Text.Tab.Value}{VariableFormatter.Format(variable)}"));
            }
        }
        else
        {
            stdOut.WriteLine(new Text("No variables defined."));
        }

        var props = properties.ToList();
        if (props.Count > 0)
        {
            stdOut.WriteLine(new Text("Properties:", Color.Header));
            foreach (var (key, value) in props)
            {
                stdOut.WriteLine(new Text($"{Text.Tab.Value}Props[\"{key}\"] = \"{value}\""));
            }
        }

        return new CommandResult(command, true);
    }
}
