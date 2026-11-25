using System.Text.RegularExpressions;

namespace Build.Release;

internal sealed partial class ReleaseEnvironment
{
    public string PackageVersion => RequireVersion(Get("PACKAGE_VERSION"));
    public string PackageDirectory => Get("PACKAGES_DIRECTORY") ?? "packages";

    public string RequireVersion(string? version) => version is not null && CanonicalVersion().IsMatch(version)
        ? version
        : throw new InvalidOperationException($"Version must be canonical, such as 1.2.3 or 1.0.4-beta7, but it is '{version}'.");

    public string? Get(string name) => Environment.GetEnvironmentVariable(name);

    public void WriteOutput(string name, string value) => Write("GITHUB_OUTPUT", $"{name}={value}");

    public void WriteSummary(string text) => Write("GITHUB_STEP_SUMMARY", text);

    private void Write(string variable, string text)
    {
        var path = Get(variable);
        if (!string.IsNullOrWhiteSpace(path))
        {
            File.AppendAllText(path, text + Environment.NewLine);
        }
        else
        {
            Console.WriteLine(text);
        }
    }

    // Canonical SemVer without a v prefix or build metadata.
    [GeneratedRegex(@"\A(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-((0|[1-9][0-9]*|[0-9]*[A-Za-z-][0-9A-Za-z-]*)(\.(0|[1-9][0-9]*|[0-9]*[A-Za-z-][0-9A-Za-z-]*))*))?\z", RegexOptions.CultureInvariant)]
    private static partial Regex CanonicalVersion();
}
