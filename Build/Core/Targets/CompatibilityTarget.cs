namespace Build.Core.Targets;

using HostApi;
using NuGet.Versioning;

internal sealed class CompatibilityTarget(BuildSettings settings) : ITarget<int>
{
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        const int minSdk = 8;
        var maxSdk = minSdk;
        (await new DotNet().WithVersion(true)
            .RunAsync(output => maxSdk = NuGetVersion.Parse(output.Line).Major, cancellationToken: cancellationToken))
            .EnsureSuccess();

        var frameworks = Enumerable.Range(minSdk, maxSdk - minSdk + 1).Select(i => $"net{i}.0").ToArray();
        Summary("Frameworks: ".WithColor(Color.Header), string.Join(";", frameworks).WithColor(Color.Details));
        Summary("Framework: ".WithColor(Color.Header), $"net{maxSdk}.0".WithColor(Color.Details));

        var toolList = await new DotNetToolList().WithPackage(PackageLayout.ToolId).WithGlobal(true)
            .RunAsync(cancellationToken: cancellationToken);
        if (toolList.ExitCode == 0)
        {
            (await new DotNetToolUninstall().WithPackage(PackageLayout.ToolId).WithGlobal(true)
                .RunAsync(cancellationToken: cancellationToken)).EnsureSuccess();
        }

        if (!OperatingSystem.IsWindows())
        {
            var toolsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".dotnet", "tools");
            var path = Environment.GetEnvironmentVariable("PATH");
            Environment.SetEnvironmentVariable("PATH", $"{path}{Path.PathSeparator}{toolsDir}");
        }

        (await new DotNetBuild().WithProject(Path.Combine("Samples", "MySampleLib"))
            .BuildAsync(cancellationToken: cancellationToken)).EnsureSuccess();
        (await new DotNetToolInstall()
            .WithPackage(PackageLayout.ToolId).WithGlobal(true).WithNoCache(true)
            .WithVersion(settings.PackageVersion.ToString()).AddSources(Path.Combine(settings.OutputDirectory, "CSharpInteractive.Tool"))
            .RunAsync(cancellationToken: cancellationToken)).EnsureSuccess();
        (await new DotNetCsi().WithVersion(true).WithShortName("Checking csi tool")
            .RunAsync(cancellationToken: cancellationToken)).EnsureSuccess();

        await new DotNetNewUninstall().WithPackage(PackageLayout.TemplatesId).RunAsync(cancellationToken: cancellationToken);
        (await new DotNetNewInstall().WithPackage($"{PackageLayout.TemplatesId}::{settings.PackageVersion}")
            .AddSources(settings.TemplateOutputDirectory).RunAsync(cancellationToken: cancellationToken)).EnsureSuccess();

        foreach (var framework in frameworks)
        {
            await CheckFrameworkAsync(framework, cancellationToken);
        }

        return 0;
    }

    private async Task CheckFrameworkAsync(string framework, CancellationToken cancellationToken)
    {
        Info($"Checking {framework}");
        var buildProjectDir = Directory.CreateTempSubdirectory("csi-compatibility-");
        // Reused MSBuild nodes keep logger assemblies in the temporary project open.
        var previousNodeReuse = Environment.GetEnvironmentVariable("MSBUILDDISABLENODEREUSE");
        Environment.SetEnvironmentVariable("MSBUILDDISABLENODEREUSE", "1");
        try
        {
            (await new DotNetNew().WithTemplateName("build").WithNoRestore(true)
                .WithArgs($"--version={settings.PackageVersion}", "-T", framework).WithWorkingDirectory(buildProjectDir.FullName)
                .RunAsync(cancellationToken: cancellationToken)).EnsureSuccess();
            (await new DotNetBuild().WithProject(buildProjectDir.FullName)
                .WithSources(BuildSettings.NuGetSource, Path.Combine(settings.OutputDirectory, "CSharpInteractive"))
                .BuildAsync(cancellationToken: cancellationToken)).EnsureSuccess();
            (await new DotNetRun().WithWorkingDirectory(buildProjectDir.FullName)
                .WithNoRestore(true).WithNoBuild(true).WithFramework(framework)
                .RunAsync(cancellationToken: cancellationToken)).EnsureSuccess();
            (await new DotNetCsi().WithScript(Path.Combine(buildProjectDir.FullName, "Program.csx"))
                .WithWorkingDirectory(Path.Combine("Samples", "MySampleLib", "MySampleLib.Tests"))
                .RunAsync(cancellationToken: cancellationToken)).EnsureSuccess();
        }
        finally
        {
            Environment.SetEnvironmentVariable("MSBUILDDISABLENODEREUSE", previousNodeReuse);
            buildProjectDir.Delete(recursive: true);
        }
    }
}
