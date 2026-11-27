using Build.Core.Targets;
using Pure.DI;

namespace Build.Core;

internal sealed class BuildRootTarget(
    Commands commands,
    BuildSettings settings,
    [Tag(typeof(CheckTarget))] ITarget<int> check,
    [Tag(typeof(PackTarget))] ITarget<PackageInfo[]> pack,
    [Tag(typeof(TestTarget))] ITarget<int> test,
    [Tag(typeof(CompatibilityTarget))] ITarget<int> compatibility)
{
    public Task<int> RunAsync(string[] args, CancellationToken cancellationToken)
    {
        commands.SetDefault(check.RunAsync);
        commands.Register("check", "Build packages, run tests and check compatibility", check.RunAsync);
        commands.Register("pack", "Build NuGet packages", PackAsync);
        commands.Register("test", "Run unit and enabled integration tests", test.RunAsync);
        commands.Register("compatibility", "Check compatibility against the packages built by pack", compatibility.RunAsync);
        commands.Register("readme", "Refresh the README and example snippets", _ => ReadmeTarget.RunAsync(settings.SolutionDirectory));
        return commands.RunAsync(args, cancellationToken);
    }

    private async Task<int> PackAsync(CancellationToken cancellationToken)
    {
        await pack.RunAsync(cancellationToken);
        return 0;
    }
}
