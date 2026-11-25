namespace Build.HostApi.Targets;

internal sealed class GenerateTarget(HostApiGeneration generation) : ITarget
{
    public async Task<int> RunAsync()
    {
        var files = await generation.GenerateAsync();
        foreach (var file in files)
        {
            if (File.Exists(file.SourcePath)
                && File.ReadAllBytes(file.SourcePath).AsSpan().SequenceEqual(File.ReadAllBytes(file.GeneratedPath)))
            {
                continue;
            }

            File.Copy(file.GeneratedPath, file.SourcePath, overwrite: true);
            Console.WriteLine($"Generated {file.Name}");
        }

        Console.WriteLine($"All {files.Count} HostApi files are up to date.");
        return 0;
    }
}
