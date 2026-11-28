// ReSharper disable InconsistentNaming
// ReSharper disable UnusedType.Global
// ReSharper disable UnusedMember.Global
// ReSharper disable MemberCanBePrivate.Global

// ReSharper disable ConvertToExtensionBlock
namespace HostApi.Internal.Cmake;

using System.Diagnostics.Contracts;
using System.Text;

[ExcludeFromCodeCoverage]
internal static class CMakeCommandLineExtensions
{
    internal const string CMakeExecutable = "cmake";

    internal const string CTestExecutable = "ctest";

    internal const string CPackExecutable = "cpack";

    internal static CommandLine CreateCommandLine(this IHost host, string executablePath, string defaultExecutable) =>
        new(host.GetExecutablePath(executablePath, defaultExecutable));

    [Pure]
    private static string GetExecutablePath(this IHost host, string executablePath, string defaultExecutable)
    {
        if (!string.IsNullOrWhiteSpace(executablePath))
        {
            return executablePath;
        }

        var settings = host.GetService<HostComponents>().CmakeSettings;
        return defaultExecutable == CTestExecutable
            ? settings.CTestExecutablePath
            : defaultExecutable == CPackExecutable
                ? settings.CPackExecutablePath
                : settings.CMakeExecutablePath;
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

    // The name of a grouped option is emitted once, followed by all its values, because some
    // options accept several values at once, for example the source and the build directories.
    [Pure]
    public static CommandLine AddArgsGroup(this CommandLine cmd, string name, IEnumerable<string> values)
    {
        var args = values.Where(i => !string.IsNullOrWhiteSpace(i)).ToArray();
        return args.Length == 0
            ? cmd
            : cmd.AddNotEmptyArgs(name).AddNotEmptyArgs(args);
    }

    // The arguments after the "--" separator are passed to the native tool or to the test
    // executables as they are. Nothing is added when there is no such argument.
    [Pure]
    public static CommandLine AddAfterDoubleDash(this CommandLine cmd, IEnumerable<string> values)
    {
        var args = values.Where(i => !string.IsNullOrWhiteSpace(i)).ToArray();
        return args.Length == 0
            ? cmd
            : cmd.AddNotEmptyArgs("--").AddNotEmptyArgs(args);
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
