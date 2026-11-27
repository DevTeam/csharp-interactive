using System.Security.Cryptography;
using Build.Core;

namespace Build.Release;

internal sealed class StagePackagesTarget(ReleaseEnvironment environment) : ITarget<int>
{
    public Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var buildDirectory = environment.Get("RELEASE_BUILD_DIRECTORY") ?? Directory.GetCurrentDirectory();
        var outputs = PackageLayout.GetBuildOutputs(buildDirectory, "Release", environment.PackageVersion);
        foreach (var package in outputs)
        {
            if (!File.Exists(package.Path))
            {
                throw new FileNotFoundException($"The package {package.Path} was not found.");
            }
        }

        var directory = Directory.CreateDirectory(Path.Combine(buildDirectory, environment.PackageDirectory));
        foreach (var package in outputs)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var destination = Path.Combine(directory.FullName, Path.GetFileName(package.Path));
            File.Copy(package.Path, destination, overwrite: true);
            Console.WriteLine(destination);
        }

        return Task.FromResult(0);
    }
}

internal sealed class ValidatePackagesTarget(ReleaseEnvironment environment, ReleasePackages packages) : ITarget<int>
{
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var version = environment.PackageVersion;
        foreach (var package in packages.Validate(environment.PackageDirectory, version))
        {
            await using var stream = File.OpenRead(package.Path);
            var hash = Convert.ToHexString(await SHA256.HashDataAsync(stream, cancellationToken));
            var line = $"{package.Id} {version} SHA256: {hash}";
            Console.WriteLine(line);
            if (!string.IsNullOrWhiteSpace(environment.Get("GITHUB_STEP_SUMMARY")))
            {
                environment.WriteSummary(line);
            }
        }

        return 0;
    }
}

internal sealed class PublishPackagesTarget(ReleaseEnvironment environment, ReleasePackages packages, ReleaseProcess process) : ITarget<int>
{
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var key = environment.Get("NUGET_API_KEY");
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new InvalidOperationException("NUGET_API_KEY is required to publish packages.");
        }

        var version = environment.PackageVersion;
        foreach (var package in packages.Validate(environment.PackageDirectory, version))
        {
            var result = await process.RunAsync("dotnet",
                ["nuget", "push", package.Path, "--source", "https://api.nuget.org/v3/index.json", "--api-key", key, "--skip-duplicate"],
                cancellationToken);
            if (result.ExitCode != 0)
            {
                throw new InvalidOperationException($"Publishing {package.Id} failed. Already pushed packages remain published; rerun this job to resume.");
            }

            environment.WriteSummary($"Processed {package.Id} {version} (existing versions skipped).");
        }

        environment.WriteSummary($"\nRelease commit: {environment.Get("RELEASE_COMMIT")}");
        return 0;
    }
}
