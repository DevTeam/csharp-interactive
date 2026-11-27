using Build.Core;

namespace Build.Release;

internal sealed class ResolveReleaseTarget(ReleaseEnvironment environment, ReleaseProcess process) : ITarget<int>
{
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var version = environment.RequireVersion(environment.Get("RELEASE_TAG"));
        var publish = string.Equals(environment.Get("PUBLISH_PACKAGES"), "true", StringComparison.OrdinalIgnoreCase);
        var tag = $"refs/tags/{version}";
        var commitRef = $"{tag}^{{commit}}";
        var result = await process.RunAsync("git", ["rev-parse", "--verify", "--quiet", commitRef], cancellationToken, captureOutput: true);
        var commit = result.Output;
        var source = $"tag {version}";
        if (result.ExitCode != 0)
        {
            var remote = await process.RunAsync("git", ["ls-remote", "--exit-code", "--tags", "origin", tag], cancellationToken, captureOutput: true);
            switch (remote.ExitCode)
            {
                case 0:
                    // Fetch only the requested tag so unrelated local tags are unaffected.
                    var fetch = await process.RunAsync("git", ["fetch", "--no-tags", "origin", $"+{tag}:{tag}"], cancellationToken);
                    if (fetch.ExitCode != 0)
                    {
                        throw new InvalidOperationException("Version tag could not be fetched.");
                    }

                    result = await process.RunAsync("git", ["rev-parse", "--verify", commitRef], cancellationToken, captureOutput: true);
                    if (result.ExitCode != 0)
                    {
                        throw new InvalidOperationException("Tag does not point to a commit.");
                    }

                    commit = result.Output;
                    break;
                case 2 when !publish:
                    commit = environment.Get("GITHUB_SHA")
                        ?? throw new InvalidOperationException("GITHUB_SHA is required to build the selected branch without a tag.");
                    source = $"branch {environment.Get("GITHUB_REF_NAME")} (tag {version} does not exist)";
                    break;
                case 2:
                    throw new InvalidOperationException($"Tag {version} was not found. Publishing requires an existing version tag; push the tag to build and publish it.");
                default:
                    throw new InvalidOperationException("Remote tags could not be listed.");
            }
        }

        var publishValue = publish ? "true" : "false";
        environment.WriteOutput("version", version);
        environment.WriteOutput("commit", commit);
        environment.WriteOutput("publish", publishValue);
        environment.WriteSummary($"Version: {version}\n\nSource: {source}\n\nPublish: {publishValue}");
        return 0;
    }
}
