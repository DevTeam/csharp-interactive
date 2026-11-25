using Build.Core;
using Pure.DI;

namespace Build.Release;

internal sealed class ReleaseRootTarget(
    Commands commands,
    [Tag(typeof(ResolveReleaseTarget))] ITarget<int> resolve,
    [Tag(typeof(StagePackagesTarget))] ITarget<int> stage,
    [Tag(typeof(ValidatePackagesTarget))] ITarget<int> validate,
    [Tag(typeof(PublishPackagesTarget))] ITarget<int> publish)
{
    public Task<int> RunAsync(string[] args, CancellationToken cancellationToken)
    {
        commands.Register("resolve-release", "Resolve and validate the release version and commit", resolve.RunAsync);
        commands.Register("stage-packages", "Collect the three NuGet packages for upload", stage.RunAsync);
        commands.Register("validate-packages", "Verify package identities and report checksums", validate.RunAsync);
        commands.Register("publish-packages", "Publish the validated NuGet packages", publish.RunAsync);
        return commands.RunAsync(args, cancellationToken);
    }
}
