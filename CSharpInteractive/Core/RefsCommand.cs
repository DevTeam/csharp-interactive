namespace CSharpInteractive.Core;

[ExcludeFromCodeCoverage]
internal class RefsCommand : ICommand
{
    public static readonly ICommand Shared = new RefsCommand();

    private RefsCommand()
    { }

    public string Name => "Refs";

    public bool Internal => false;

    public override string ToString() => Name;
}
