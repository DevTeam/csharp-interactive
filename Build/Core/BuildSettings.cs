namespace Build.Core;

using HostApi;
using NuGet.Versioning;
using static Tools;

internal sealed class BuildSettings
{
    public const string SolutionFile = "CSharpInteractive.slnx";
    public const string NuGetSource = "https://api.nuget.org/v3/index.json";

    private readonly Lazy<NuGetVersion> _packageVersion = new(ResolvePackageVersion);
    private readonly Lazy<string> _configuration = new(() => GetProperty("configuration", "Release"));

    public string SolutionDirectory { get; } = Environment.CurrentDirectory;
    public string Configuration => _configuration.Value;
    public NuGetVersion PackageVersion => _packageVersion.Value;
    public string OutputDirectory => Path.Combine(SolutionDirectory, "CSharpInteractive", "bin", Configuration);
    public string TemplateOutputDirectory => Path.Combine(SolutionDirectory, "CSharpInteractive.Templates", "bin", Configuration);
    public (string name, string value)[] BuildProperties => [("configuration", Configuration), ("version", PackageVersion.ToString())];

    public PackageInfo[] GetPackages() =>
        PackageLayout.GetBuildOutputs(SolutionDirectory, Configuration, PackageVersion.ToString());

    private static NuGetVersion ResolvePackageVersion()
    {
        var defaultVersion = NuGetVersion.Parse(GetProperty("version", "1.1.0-dev", CI));
        var exactVersion = GetProperty("packageVersion", "");
        if (!string.IsNullOrWhiteSpace(exactVersion))
        {
            return NuGetVersion.TryParse(exactVersion, out var version)
                ? version
                : throw new InvalidOperationException($"The property \"packageVersion\" has an invalid version \"{exactVersion}\".");
        }

        return new[]
        {
            defaultVersion,
            GetNextNuGetVersion(new NuGetRestoreSettings(PackageLayout.ToolId).WithPackageType(NuGetPackageType.Tool), defaultVersion),
            GetNextNuGetVersion(new NuGetRestoreSettings(PackageLayout.LibraryId), defaultVersion)
        }.Max()!;
    }
}
