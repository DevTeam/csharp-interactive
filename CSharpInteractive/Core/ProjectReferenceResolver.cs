// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using System.Text.Json;
using HostApi;
using Pure.DI;
using static Pure.DI.Tag;

internal class ProjectReferenceResolver(
    ILog<ProjectReferenceResolver> log,
    ICommandLineRunner commandLineRunner,
    IDotNetEnvironment dotNetEnvironment,
    IFileSystem fileSystem,
    [Tag(TargetFrameworkMonikerTag)] string targetFrameworkMoniker) : IProjectReferenceResolver
{
    public bool TryResolve(string projectPath, out string assemblyPath)
    {
        assemblyPath = string.Empty;
        var properties = GetProperties(projectPath);
        if (properties is null)
        {
            return false;
        }

        if (properties.TryGetValue("TargetPath", out var targetPath) && !string.IsNullOrWhiteSpace(targetPath))
        {
            return Complete(projectPath, targetPath, out assemblyPath);
        }

        if (!properties.TryGetValue("TargetFrameworks", out var targetFrameworks)
            || string.IsNullOrWhiteSpace(targetFrameworks))
        {
            log.Error(ErrorId.Reference, $"Cannot find the target path of the project \"{projectPath}\".");
            return false;
        }

        var targetFramework = SelectTargetFramework(targetFrameworks);
        if (string.IsNullOrWhiteSpace(targetFramework))
        {
            log.Error(ErrorId.Reference, $"Cannot find the target framework of the project \"{projectPath}\".");
            return false;
        }

        var targetFrameworkProperties = GetProperties(projectPath, targetFramework);
        if (targetFrameworkProperties is null)
        {
            return false;
        }

        if (!targetFrameworkProperties.TryGetValue("TargetPath", out targetPath) || string.IsNullOrWhiteSpace(targetPath))
        {
            log.Error(ErrorId.Reference, $"Cannot find the target path of the project \"{projectPath}\" for the target framework \"{targetFramework}\".");
            return false;
        }

        return Complete(projectPath, targetPath, out assemblyPath);
    }

    private bool Complete(string projectPath, string targetPath, out string assemblyPath)
    {
        var fullPath = Path.GetFullPath(targetPath);
        assemblyPath = fullPath;
        if (!fileSystem.IsFileExist(fullPath))
        {
            log.Error(ErrorId.Reference, $"Cannot find the assembly \"{fullPath}\" of the project \"{projectPath}\". Build the project first.");
            return false;
        }

        log.Trace(() => [new Text($"The project \"{projectPath}\" has resolved to \"{fullPath}\".")]);
        return true;
    }

    private Dictionary<string, string>? GetProperties(string projectPath, string? targetFramework = null)
    {
        var args = new List<string>
        {
            "msbuild",
            projectPath,
            "-getProperty:TargetPath"
        };

        if (targetFramework is null)
        {
            args.Add("-getProperty:TargetFrameworks");
        }
        else
        {
            args.Add("-p:TargetFramework=" + targetFramework);
        }

        args.Add("-nologo");
        args.Add("-verbosity:quiet");

        var result = commandLineRunner.Run(
            new CommandLine(dotNetEnvironment.Path, args.ToArray()),
            output => output.Handled = true);

        if (result.ExitCode != 0 || result.Error is not null)
        {
            var details = string.Join(System.Environment.NewLine, result.Output.StdErr);
            log.Error(ErrorId.Reference, $"Cannot resolve the project \"{projectPath}\".{System.Environment.NewLine}{details}");
            return null;
        }

        var lines = result.Output.StdOut.Where(i => !string.IsNullOrWhiteSpace(i)).ToArray();
        if (lines.Length == 0)
        {
            log.Error(ErrorId.Reference, $"Cannot resolve the project \"{projectPath}\": the output is empty.");
            return null;
        }

        return ParseProperties(lines)
            ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["TargetPath"] = lines[0].Trim()
            };
    }

    private static Dictionary<string, string>? ParseProperties(IEnumerable<string> lines)
    {
        var text = string.Join(System.Environment.NewLine, lines);
        if (!text.TrimStart().StartsWith('{'))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(text);
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (document.RootElement.TryGetProperty("Properties", out var propertiesElement)
                && propertiesElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var property in propertiesElement.EnumerateObject())
                {
                    var value = property.Value.ValueKind == JsonValueKind.String ? property.Value.GetString() ?? string.Empty : property.Value.ToString();
                    result[property.Name] = value;
                }
            }

            return result;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private string? SelectTargetFramework(string targetFrameworks)
    {
        var frameworks = targetFrameworks
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (frameworks.Length == 0)
        {
            return null;
        }

        var hostFramework = GetHostFramework();
        if (!string.IsNullOrWhiteSpace(hostFramework))
        {
            var exactMatch = frameworks.FirstOrDefault(i => string.Equals(i, hostFramework, StringComparison.OrdinalIgnoreCase));
            if (exactMatch is not null)
            {
                return exactMatch;
            }

            if (TryGetVersion(hostFramework, out var hostVersion))
            {
                var compatible = frameworks
                    .Select(i => (Name: i, Version: GetVersion(i)))
                    .Where(i => i.Version is not null && i.Version.Value.Major < hostVersion.Major || (i.Version is not null && i.Version.Value.Major == hostVersion.Major && i.Version.Value.Minor <= hostVersion.Minor))
                    .OrderByDescending(i => i.Version.HasValue ? i.Version.Value.Major : 0)
                    .ThenByDescending(i => i.Version.HasValue ? i.Version.Value.Minor : 0)
                    .FirstOrDefault();
                if (compatible.Name is not null)
                {
                    return compatible.Name;
                }
            }
        }

        return frameworks[^1];
    }

    private string? GetHostFramework()
    {
        const string Prefix = ".NETCoreApp,Version=v";
        var moniker = targetFrameworkMoniker.Trim();
        return moniker.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase)
            ? "net" + moniker[Prefix.Length..]
            : null;
    }

    private static (int Major, int Minor)? GetVersion(string framework)
    {
        const string Prefix = "net";
        if (!framework.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return TryGetVersion(framework, out var version) ? version : null;
    }

    private static bool TryGetVersion(string framework, out (int Major, int Minor) version)
    {
        version = default;
        const string Prefix = "net";
        if (!framework.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var text = framework[Prefix.Length..];
        var parts = text.Split('.', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 1 || !int.TryParse(parts[0], out var major))
        {
            return false;
        }

        var minor = 0;
        if (parts.Length >= 2 && !int.TryParse(parts[1], out minor))
        {
            return false;
        }

        version = (major, minor);
        return true;
    }
}
