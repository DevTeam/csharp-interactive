using System.CommandLine;

namespace Build.Core;

internal sealed class Commands(RootCommand root)
{
    public void Register(string name, string description, Func<CancellationToken, Task<int>> run)
    {
        var command = new Command(name, description);
        command.SetAction((_, cancellationToken) => run(cancellationToken));
        root.Subcommands.Add(command);
    }

    public void SetDefault(Func<CancellationToken, Task<int>> run) =>
        root.SetAction((_, cancellationToken) => run(cancellationToken));

    public Task<int> RunAsync(string[] args, CancellationToken cancellationToken) =>
        root.Parse(args).InvokeAsync(cancellationToken: cancellationToken);
}
