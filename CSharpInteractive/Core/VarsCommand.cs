namespace CSharpInteractive.Core;

[ExcludeFromCodeCoverage]
internal class VarsCommand : ICommand
{
    public static readonly ICommand Shared = new VarsCommand();

    private VarsCommand()
    { }

    public string Name => "Vars";

    public bool Internal => false;

    public override string ToString() => Name;
}
