// ReSharper disable InconsistentNaming
// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Global
// ReSharper disable MemberCanBePrivate.Global

// ReSharper disable ConvertToExtensionBlock
namespace HostApi.Internal.Paket;

using System.Diagnostics.Contracts;
using System.Text;

[ExcludeFromCodeCoverage]
internal static class PaketCommandLineExtensions
{
    internal const string PaketTool = "paket";

    internal static CommandLine CreateCommandLine(this IHost host, string executablePath) =>
        new(host.GetExecutablePath(executablePath));

    [Pure]
    private static string GetExecutablePath(this IHost host, string executablePath) =>
        !string.IsNullOrWhiteSpace(executablePath)
            ? executablePath
            : host.GetService<HostComponents>().PaketSettings.PaketExecutablePath;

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

    // A keyword precedes its value, and both are omitted together when the value is not given.
    // A keyword that accepts several values is emitted once, followed by all of them.
    [Pure]
    public static CommandLine AddKeywordArgs(this CommandLine cmd, string keyword, string value) =>
        string.IsNullOrWhiteSpace(value)
            ? cmd
            : cmd.AddNotEmptyArgs(keyword, value);

    [Pure]
    public static CommandLine AddKeywordArgs(this CommandLine cmd, string keyword, IEnumerable<string> values)
    {
        var args = values.Where(i => !string.IsNullOrWhiteSpace(i)).ToArray();
        return args.Length == 0
            ? cmd
            : cmd.AddNotEmptyArgs(keyword).AddNotEmptyArgs(args);
    }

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
            : [$"{name}{collectionSeparator}{valueStr}"];
    }

    public static string[] ToArgs(this IEnumerable<string> values, string name, string collectionSeparator) =>
        string.IsNullOrWhiteSpace(collectionSeparator)
            ? values.SelectMany(value => string.IsNullOrWhiteSpace(value) ? [] : new[] {name, value}).ToArray()
            : string.Join(collectionSeparator, values) is var str && !string.IsNullOrWhiteSpace(str) ? [name, str] : [];

    // ReSharper disable once HeapView.PossibleBoxingAllocation
    public static string ToArg<T>(this T value) => value?.ToString() ?? string.Empty;
}
