namespace Build.Core.Targets;

using HostApi;

internal sealed class CheckTarget(BuildSettings settings, PackTarget pack, TestTarget test, CompatibilityTarget compatibility) : ITarget<int>
{
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var packages = await pack.RunAsync(cancellationToken);
        await test.RunUnitAsync(cancellationToken);
        await compatibility.RunAsync(cancellationToken);
        await test.RunIntegrationAsync(cancellationToken);

        if (Props.TryGetValue("apiKey", out var apiKey)
            && !string.IsNullOrWhiteSpace(apiKey)
            && settings.PackageVersion.Release != "dev")
        {
            var push = new DotNetNuGetPush().WithApiKey(apiKey).WithSource(BuildSettings.NuGetSource);
            foreach (var package in packages)
            {
                (await push.WithPackage(package.Path).BuildAsync(cancellationToken: cancellationToken)).EnsureSuccess();
            }
        }
        else
        {
            Info("Pushing NuGet packages was skipped.");
        }

        Summary("Package version: ".WithColor(Color.Header), settings.PackageVersion.WithColor(Color.Details));
        return 0;
    }
}
