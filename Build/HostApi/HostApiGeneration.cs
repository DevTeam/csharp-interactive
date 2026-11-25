using System.Diagnostics;
using System.Xml.Linq;

namespace Build.HostApi;

internal sealed class HostApiGeneration(string repositoryDirectory) : IDisposable
{
    private readonly string _projectDirectory = Path.Combine(repositoryDirectory, "CSharpInteractive.HostApi");
    private readonly DirectoryInfo _scratchDirectory = Directory.CreateTempSubdirectory("csi-hostapi-");

    public async Task<IReadOnlyList<GeneratedFile>> GenerateAsync()
    {
        var projectPath = Path.Combine(_projectDirectory, "CSharpInteractive.HostApi.csproj");
        var templates = XDocument.Load(projectPath).Root!
            .Elements("ItemGroup").Elements("None")
            .Where(item => (string?)item.Element("Generator") == "TextTemplatingFileGenerator")
            .ToArray();
        if (templates.Length == 0)
        {
            throw new InvalidOperationException($"No T4 templates are registered in {projectPath}.");
        }

        var manifestPath = Path.Combine(repositoryDirectory, ".config", "dotnet-tools.json");
        if (await RunAsync("dotnet", ["tool", "restore", "--tool-manifest", manifestPath]) != 0)
        {
            throw new InvalidOperationException("Failed to restore the repository T4 tool.");
        }

        var files = new List<GeneratedFile>(templates.Length);
        foreach (var template in templates)
        {
            var input = (string?)template.Attribute("Update");
            var output = (string?)template.Element("LastGenOutput");
            if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(output))
            {
                throw new InvalidOperationException($"A T4 template in {projectPath} is missing Update or LastGenOutput.");
            }

            var inputPath = Path.Combine(_projectDirectory, input);
            var generatedPath = Path.Combine(_scratchDirectory.FullName, output);

            // Run from the project directory so relative paths to example snippets resolve.
            // Templates that use XmlDocument require an explicit assembly reference.
            if (await RunAsync("dotnet", ["tool", "run", "t4", "--", "-r=System.Private.Xml", "-o", generatedPath, inputPath]) != 0)
            {
                throw new InvalidOperationException($"Failed to generate {output} from {inputPath}.");
            }

            var text = File.ReadAllText(generatedPath).Replace("\r\n", "\n", StringComparison.Ordinal);
            File.WriteAllText(generatedPath, text);
            files.Add(new GeneratedFile(output, Path.Combine(_projectDirectory, output), generatedPath));
        }

        return files;
    }

    public async Task<int> RunAsync(string executable, IReadOnlyList<string> arguments)
    {
        var startInfo = new ProcessStartInfo(executable)
        {
            WorkingDirectory = _projectDirectory,
            UseShellExecute = false
        };
        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"Failed to start {executable}.");
        await process.WaitForExitAsync();
        return process.ExitCode;
    }

    public void Dispose() => _scratchDirectory.Delete(recursive: true);
}

internal sealed record GeneratedFile(string Name, string SourcePath, string GeneratedPath);
