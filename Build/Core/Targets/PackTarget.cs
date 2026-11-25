using HostApi;
using JetBrains.TeamCity.ServiceMessages.Write.Special;

internal sealed class PackTarget(BuildSettings settings) : ITarget<PackageInfo[]>
{
    public async Task<PackageInfo[]> RunAsync(CancellationToken cancellationToken)
    {
        var packages = settings.GetPackages();
        (await new DotNetClean()
            .WithProject(BuildSettings.SolutionFile)
            .WithVerbosity(DotNetVerbosity.Quiet)
            .WithConfiguration(settings.Configuration)
            .BuildAsync(cancellationToken: cancellationToken)).EnsureSuccess();

        foreach (var package in packages)
        {
            var cachePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages", package.Id, settings.PackageVersion.ToString());
            if (Directory.Exists(cachePath))
            {
                Directory.Delete(cachePath, true);
            }

            var packageOutput = Path.GetDirectoryName(package.Path)!;
            if (Directory.Exists(packageOutput))
            {
                Directory.Delete(packageOutput, true);
            }
        }

        (await new MSBuild()
            .WithProject(Path.Combine(settings.SolutionDirectory, "CSharpInteractive", "CSharpInteractive.Tool.csproj"))
            .WithRestore(true)
            .WithTarget("Rebuild;GetDependencyTargetPaths")
            .WithProps(settings.BuildProperties)
            .BuildAsync(cancellationToken: cancellationToken)).EnsureSuccess();

        var templateJson = Path.Combine("CSharpInteractive.Templates", "content", "ConsoleApplication-CSharp", ".template.config", "template.json");
        var content = File.ReadAllBytes(templateJson);
        try
        {
            File.WriteAllText(templateJson, File.ReadAllText(templateJson).Replace("$(version)", settings.PackageVersion.ToString()));
            (await new DotNetPack()
                .WithProject(BuildSettings.SolutionFile)
                .WithConfiguration(settings.Configuration)
                .WithProps(settings.BuildProperties)
                .BuildAsync(cancellationToken: cancellationToken)).EnsureSuccess();
        }
        finally
        {
            File.WriteAllBytes(templateJson, content);
        }

        foreach (var package in packages)
        {
            if (!File.Exists(package.Path))
            {
                throw new InvalidOperationException($"The NuGet package {package.Path} was not found.");
            }

            GetService<ITeamCityWriter>().PublishArtifact($"{package.Path} => .");
        }

        return packages;
    }
}
