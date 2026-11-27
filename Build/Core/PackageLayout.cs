namespace Build.Core;

internal static class PackageLayout
{
    public const string LibraryId = "CSharpInteractive";
    public const string ToolId = "dotnet-csi";
    public const string TemplatesId = "CSharpInteractive.Templates";

    public static PackageInfo[] GetBuildOutputs(string solutionDirectory, string configuration, string version)
    {
        var libraryOutput = Path.Combine(solutionDirectory, LibraryId, "bin", configuration);
        var templatesOutput = Path.Combine(solutionDirectory, TemplatesId, "bin", configuration);
        return
        [
            GetPackage(Path.Combine(libraryOutput, LibraryId), LibraryId, version),
            GetPackage(Path.Combine(libraryOutput, "CSharpInteractive.Tool"), ToolId, version),
            GetPackage(templatesOutput, TemplatesId, version)
        ];
    }

    public static PackageInfo[] GetArtifacts(string directory, string version) =>
    [
        GetPackage(directory, LibraryId, version),
        GetPackage(directory, ToolId, version),
        GetPackage(directory, TemplatesId, version)
    ];

    private static PackageInfo GetPackage(string directory, string id, string version) =>
        new(id, Path.Combine(directory, $"{id}.{version}.nupkg"));
}

internal sealed record PackageInfo(string Id, string Path);
