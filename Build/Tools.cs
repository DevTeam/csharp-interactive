using HostApi;
using NuGet.Versioning;
// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming

internal static class Tools
{
    public static bool CI =>
        Environment.GetEnvironmentVariable("TEAMCITY_VERSION") is not null
        || Environment.GetEnvironmentVariable("CI") == "true";

    public static NuGetVersion GetNextNuGetVersion(NuGetRestoreSettings settings, NuGetVersion defaultVersion)
    {
        var floatRange = defaultVersion.Release != string.Empty
            ? new FloatRange(NuGetVersionFloatBehavior.Prerelease, defaultVersion)
            : new FloatRange(NuGetVersionFloatBehavior.Minor, defaultVersion);

        return GetService<INuGet>()
            .Restore(settings.WithHideWarningsAndErrors(true).WithVersionRange(new VersionRange(defaultVersion, floatRange)))
            .Where(i => i.Name == settings.PackageId)
            .Select(i => i.NuGetVersion)
            .Select(i => defaultVersion.Release != string.Empty
                ? new NuGetVersion(i.Major, i.Minor, i.Patch, GetNextRelease(i, defaultVersion.Release))
                : new NuGetVersion(i.Major, i.Minor, i.Patch + 1))
            .Max() ?? defaultVersion;
    }

    private static string GetNextRelease(SemanticVersion curVersion, string release)
    {
        if (!curVersion.Release.StartsWith(release, StringComparison.InvariantCultureIgnoreCase))
        {
            return release;
        }

        return int.TryParse(string.Concat(curVersion.Release.Where(char.IsNumber)), out var num)
            ? $"{string.Concat(curVersion.Release.Where(i => !char.IsNumber(i)))}{num + 1}"
            : release;
    }

    public static string GetProperty(string name, string defaultProp, bool showWarning = false)
    {
        if (Props.TryGetValue(name, out var prop) && !string.IsNullOrWhiteSpace(prop))
        {
            WriteLine($"{name}: {prop}", Color.Highlighted);
            return prop;
        }

        var message = $"The property \"{name}\" was not defined, the default value \"{defaultProp}\" was used.";
        if (showWarning)
        {
            Warning(message);
        }
        else
        {
            Info(message);
        }

        return defaultProp;
    }

    public static async Task<bool> HasLinuxDockerAsync(CancellationToken cancellationToken)
    {
        var hasLinuxDocker = false;
        await new DockerCustom("info").WithShortName("Defining a docker container type")
            .RunAsync(output =>
            {
                WriteLine("    " + output.Line, Color.Details);
                if (output.Line.Contains("OSType: linux"))
                {
                    hasLinuxDocker = true;
                }
            }, cancellationToken: cancellationToken);

        return hasLinuxDocker;
    }
}
