using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.Hosting;

namespace Build;

internal static class ReadmeTarget
{
    public static async Task<int> RunAsync(string solutionDirectory)
    {
        var testsDirectory = Path.Combine(solutionDirectory, "CSharpInteractive.Tests");
        var scenariosDirectory = Path.Combine(testsDirectory, "UsageScenarios");
        var scenarios = new List<ReadmeScenario>();
        foreach (var path in Directory.EnumerateFiles(scenariosDirectory, "*.cs"))
        {
            if (await ReadScenarioAsync(path) is { } scenario)
            {
                scenarios.Add(scenario);
            }
        }

        var groups = scenarios.GroupBy(scenario => scenario.Tag)
            .OrderBy(group => group.Key, StringComparer.InvariantCulture)
            .Select(group => new ReadmeGroup(
                group.Key[(group.Key.IndexOf(' ') + 1)..],
                group.OrderBy(scenario => scenario.Priority + "_" + scenario.Title, StringComparer.InvariantCulture).ToArray()))
            .ToArray();
        var api = await RenderApiAsync(groups);
        var body = await File.ReadAllTextAsync(Path.Combine(solutionDirectory, "README_BODY.md"));
        var footer = await File.ReadAllTextAsync(Path.Combine(solutionDirectory, "README_FOOTER.md"));
        var commentsDirectory = Path.Combine(scenariosDirectory, "Comments");
        Directory.CreateDirectory(commentsDirectory);
        var snippetPaths = new HashSet<string>(StringComparer.Ordinal);
        foreach (var scenario in scenarios)
        {
            var path = Path.Combine(commentsDirectory, scenario.FileName + ".txt");
            snippetPaths.Add(path);
            await File.WriteAllTextAsync(path, scenario.Code);
        }

        await File.WriteAllTextAsync(Path.Combine(testsDirectory, "README_TEMPLATE.md"), api, Encoding.UTF8);
        var readmePath = Path.Combine(solutionDirectory, "README.md");
        var readme = body + api.TrimEnd() + Environment.NewLine + Environment.NewLine + footer;
        await File.WriteAllTextAsync(readmePath, readme.ReplaceLineEndings(Environment.NewLine));
        foreach (var path in Directory.EnumerateFiles(commentsDirectory, "*.txt"))
        {
            if (!snippetPaths.Contains(path))
            {
                File.Delete(path);
            }
        }

        Info($"Generated: {readmePath}");
        return 0;
    }

    private static async Task<string> RenderApiAsync(ReadmeGroup[] groups)
    {
        const string template = "/Templates/Readme.cshtml";
        var item = new RazorCompiledItemLoader().LoadItems(typeof(ReadmeTarget).Assembly)
            .Single(item => item.Identifier == template);
        await using var writer = new StringWriter();
        var page = (RazorPage<ReadmeGroup[]>)Activator.CreateInstance(item.Type)!;
        page.ViewData = new ViewDataDictionary<ReadmeGroup[]>(
            new EmptyModelMetadataProvider(),
            new ModelStateDictionary()) { Model = groups };
        page.ViewContext = new ViewContext { Writer = writer };
        page.HtmlEncoder = HtmlEncoder.Default;
        await page.ExecuteAsync();
        return writer.ToString().ReplaceLineEndings(Environment.NewLine);
    }

    private static async Task<ReadmeScenario?> ReadScenarioAsync(string path)
    {
        var metadata = new Dictionary<string, string>(StringComparer.Ordinal);
        var code = new List<string>();
        var inBody = false;
        var offset = int.MaxValue;
        foreach (var line in await File.ReadAllLinesAsync(path))
        {
            var trimmed = line.Trim();
            switch (trimmed)
            {
                case "// {":
                    inBody = true;
                    continue;
                case "// }":
                    inBody = false;
                    continue;
            }

            if (trimmed.StartsWith("// $", StringComparison.Ordinal))
            {
                var parts = trimmed[4..].Split('=', 2, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 2)
                {
                    var (key, value) = (parts[0], parts[1]);
                    if (key is "header" or "footer" && metadata.TryGetValue(key, out var previous))
                    {
                        value = previous + Environment.NewLine + value;
                    }

                    metadata[key] = value;
                }

                continue;
            }

            if (!inBody)
            {
                continue;
            }

            const string include = "// ## ";
            if (line.TrimStart().StartsWith(include, StringComparison.Ordinal))
            {
                code.Add(line.Replace(include, string.Empty));
                continue;
            }

            if (trimmed.Length > 0)
            {
                offset = Math.Min(offset, line.Length - line.TrimStart().Length);
            }

            code.Add(line);
        }

        if (metadata.GetValueOrDefault("visible") != "true")
        {
            return null;
        }

        var indentation = offset == int.MaxValue ? 0 : offset;
        var title = metadata.GetValueOrDefault("description", "");
        return new ReadmeScenario(
            Path.GetFileNameWithoutExtension(path),
            metadata.GetValueOrDefault("tag", ""),
            metadata.GetValueOrDefault("priority", ""),
            title,
            "#" + title.Replace(' ', '-').Replace("'", "").Replace("/", "").Replace("`", "").Replace("\\", "").ToLowerInvariant(),
            metadata.GetValueOrDefault("header", ""),
            metadata.GetValueOrDefault("footer", ""),
            string.Join(Environment.NewLine, code.Select(line => line.Length > indentation ? line[indentation..] : line.Trim())) + Environment.NewLine);
    }
}

internal sealed record ReadmeGroup(string Title, IReadOnlyList<ReadmeScenario> Scenarios);

internal sealed record ReadmeScenario(
    string FileName,
    string Tag,
    string Priority,
    string Title,
    string Anchor,
    string Header,
    string Footer,
    string Code);
