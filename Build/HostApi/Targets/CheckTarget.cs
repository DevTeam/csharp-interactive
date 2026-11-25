using System.Text;

namespace Build.HostApi.Targets;

internal sealed class CheckTarget(HostApiGeneration generation) : ITarget
{
    public async Task<int> RunAsync()
    {
        var files = await generation.GenerateAsync();
        var outdatedFiles = new List<string>();
        foreach (var file in files)
        {
            if (!File.Exists(file.SourcePath))
            {
                Console.Error.WriteLine($"Missing generated file: {file.Name}");
                outdatedFiles.Add(file.Name);
                continue;
            }

            // Keep a UTF-8 BOM in the comparison and tolerate checkout line endings.
            var sourceText = Encoding.UTF8.GetString(File.ReadAllBytes(file.SourcePath))
                .Replace("\r\n", "\n", StringComparison.Ordinal);
            if (string.Equals(sourceText, File.ReadAllText(file.GeneratedPath), StringComparison.Ordinal))
            {
                continue;
            }

            outdatedFiles.Add(file.Name);
            var diffExitCode = await generation.RunAsync("git", [
                "--no-pager", "diff", "--no-index", "--ignore-cr-at-eol", "--", file.SourcePath, file.GeneratedPath]);
            if (diffExitCode > 1)
            {
                Console.Error.WriteLine($"Git diff failed for {file.Name} with exit code {diffExitCode}.");
            }
        }

        if (outdatedFiles.Count == 0)
        {
            Console.WriteLine($"All {files.Count} HostApi files are up to date.");
            return 0;
        }

        Console.Error.WriteLine($"Outdated HostApi files: {string.Join(", ", outdatedFiles)}.");
        Console.Error.WriteLine("Run dotnet run --project ./Build/HostApi -- generate from the repository root.");
        return 1;
    }
}
