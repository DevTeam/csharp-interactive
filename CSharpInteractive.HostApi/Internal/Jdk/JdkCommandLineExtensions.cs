// ReSharper disable InconsistentNaming
// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Global
// ReSharper disable MemberCanBePrivate.Global

// ReSharper disable ConvertToExtensionBlock
namespace HostApi.Internal.Jdk;

using System.Diagnostics.Contracts;
using System.Text;

[ExcludeFromCodeCoverage]
internal static class JdkCommandLineExtensions
{
    internal static CommandLine CreateCommandLine(this IHost host, JdkTool tool, string executablePath) =>
        new(host.GetExecutablePath(tool, executablePath));

    [Pure]
    public static string GetExecutableName(this JdkTool tool) =>
        tool switch
        {
            JdkTool.Javac => "javac",
            JdkTool.Jar => "jar",
            JdkTool.Javadoc => "javadoc",
            JdkTool.Jshell => "jshell",
            _ => "java"
        };

    // The short name falls back to the real executable file name when the path is overridden.
    [Pure]
    public static string GetExecutableName(this JdkTool tool, string executablePath) =>
        string.IsNullOrWhiteSpace(executablePath)
            ? tool.GetExecutableName()
            : Path.GetFileNameWithoutExtension(executablePath);

    [Pure]
    private static string GetExecutablePath(this IHost host, JdkTool tool, string executablePath)
    {
        if (!string.IsNullOrWhiteSpace(executablePath))
        {
            return executablePath;
        }

        var settings = host.GetService<HostComponents>().JdkSettings;
        return tool switch
        {
            JdkTool.Javac => settings.JavacExecutablePath,
            JdkTool.Jar => settings.JarExecutablePath,
            JdkTool.Javadoc => settings.JavadocExecutablePath,
            JdkTool.Jshell => settings.JshellExecutablePath,
            _ => settings.JavaExecutablePath
        };
    }

    [Pure]
    public static string GetShortName(this string baseName, string description, string shortName, params string[] args)
    {
        if (!string.IsNullOrWhiteSpace(shortName))
        {
            return shortName;
        }

        var name = new StringBuilder();
        name.Append(baseName);
        foreach (var arg in args)
        {
            if (string.IsNullOrWhiteSpace(arg))
            {
                continue;
            }

            if (name.Length > 0)
            {
                name.Append(' ');
            }

            name.Append(arg);
        }

        name.Append(" - ");
        name.Append(description);
        return name.ToString();
    }

    [Pure]
    public static CommandLine AddNotEmptyArgs(this CommandLine cmd, params string[] args) =>
        cmd.AddArgs(args.Where(i => !string.IsNullOrWhiteSpace(i)).ToArray());

    [Pure]
    public static CommandLine AddBooleanArgs(this CommandLine cmd, params (string name, bool? value)[] args) =>
        cmd.AddArgs((
                from arg in args
                where arg.value ?? false
                select arg.name)
            .ToArray());

    [Pure]
    public static CommandLine AddArgs(this CommandLine cmd, params (string name, string? value)[] args) =>
        cmd.AddArgs((
                from arg in args
                where !string.IsNullOrWhiteSpace(arg.value)
                select new[] {arg.name, arg.value!})
            .SelectMany(i => i)
            .ToArray());

    [Pure]
    public static CommandLine AddArgs(this CommandLine cmd, string name, IEnumerable<string> values) =>
        cmd.AddArgs((
                from val in values
                where !string.IsNullOrWhiteSpace(val)
                select new[] {name, val})
            .SelectMany(i => i)
            .ToArray());

    // A value that is glued to its option, for example -Xmx512m or -Dname=value.
    [Pure]
    public static CommandLine AddPrefixedValue(this CommandLine cmd, string prefix, string? value) =>
        string.IsNullOrWhiteSpace(value) ? cmd : cmd.AddNotEmptyArgs(prefix + value);

    // A collection of values glued to the same option prefix, for example -D per system property.
    [Pure]
    public static CommandLine AddPrefixedValues(this CommandLine cmd, string prefix, IEnumerable<string> values) =>
        cmd.AddNotEmptyArgs(values.Where(i => !string.IsNullOrWhiteSpace(i)).Select(i => prefix + i).ToArray());

    public static string[] ToArgs<T>(this T value, string name, string collectionSeparator)
    {
        // ReSharper disable once HeapView.PossibleBoxingAllocation
        var valueStr = value?.ToString();
        if (string.IsNullOrWhiteSpace(valueStr))
        {
            return [];
        }

        return string.IsNullOrWhiteSpace(collectionSeparator)
            ? [name, valueStr!]
            : [name + collectionSeparator + valueStr];
    }

    public static string[] ToArgs(this IEnumerable<string> values, string name, string collectionSeparator) =>
        string.IsNullOrWhiteSpace(collectionSeparator)
            ? values.SelectMany(value => string.IsNullOrWhiteSpace(value) ? [] : new[] {name, value}).ToArray()
            : string.Join(collectionSeparator, values) is var str && !string.IsNullOrWhiteSpace(str) ? [name, str] : [];

    // ReSharper disable once HeapView.PossibleBoxingAllocation
    public static string ToArg<T>(this T value) => value?.ToString() ?? string.Empty;
}
