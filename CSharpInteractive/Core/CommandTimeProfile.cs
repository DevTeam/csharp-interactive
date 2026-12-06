namespace CSharpInteractive.Core;

using HostApi;

/// <summary>
/// The time of the commands of a run as the summary shows it.
/// </summary>
/// <remarks>
/// The total time of the run (<see cref="IStatistics.TimeElapsed"/>) includes the work of the host itself, for example
/// the compilation of a script, so a share is counted from the sum of the command times and the header shows both
/// numbers. A command that has run more than once counts once with the sum of its times: the profile answers which work
/// has taken the run, not in what order it has happened. Only <see cref="MaxRows"/> commands are shown, because a long
/// script runs dozens of them and the rest would push the errors of the run out of the summary.
/// </remarks>
/// <param name="Header">The header of the profile with the number of the commands and both totals.</param>
/// <param name="Rows">A row per command, the most expensive first.</param>
internal sealed record CommandTimeProfile(Text Header, IReadOnlyList<Text[]> Rows)
{
    /// <summary>
    /// The number of the command rows shown before the rest is summed up into a single row.
    /// </summary>
    public const int MaxRows = 8;

    /// <summary>
    /// The width of the name column; a longer name is cut, so a long list of the similar commands stays readable. The
    /// value keeps a usual name whole: <c>dotnet test CSharpInteractive.Tests.csproj</c> has 41 characters.
    /// </summary>
    public const int MaxNameWidth = 48;

    // The generators of the typed CLI wrappers join a command name and its description this way, and the description
    // says nothing about the time: "dotnet build MyLib.csproj - Builds a project and all of its dependencies.".
    private const string DescriptionSeparator = " - ";
    private const string TruncationMark = "...";
    private const int PercentWidth = 4;
    private static readonly Text Tab = Text.Tab;

    /// <summary>
    /// Creates the profile of a run.
    /// </summary>
    /// <param name="commands">The commands the run has executed.</param>
    /// <param name="timeElapsed">The total time of the run.</param>
    /// <returns>The profile, or <see langword="null"/> when the run has executed no command.</returns>
    public static CommandTimeProfile? Create(IReadOnlyCollection<CommandLineInfo> commands, TimeSpan timeElapsed)
    {
        if (commands.Count == 0)
        {
            return null;
        }

        var items =
            from info in commands
            let startInfo = info.CommandLineResult.StartInfo
            group info by (Name: GetName(startInfo), startInfo.ExecutablePath) into commandGroup
            let results = commandGroup.Select(i => i.CommandLineResult).ToArray()
            select new Item(
                commandGroup.Key.Name,
                results.Sum(i => i.ElapsedMilliseconds),
                results.Length,
                GetState(results));

        var all = items
            .OrderByDescending(i => i.Time)
            .ThenBy(i => i.Name, StringComparer.Ordinal)
            .ToArray();

        var shown = all.Take(MaxRows).ToArray();
        var rest = all.Skip(MaxRows).ToArray();
        var total = all.Sum(i => i.Time);
        var restTime = rest.Sum(i => i.Time);
        var restName = rest.Length == 0 ? string.Empty : GetRestName(rest.Length);
        var hasPercent = total > 0;

        // A column of the number of the launches appears only when at least one command has run twice, so a usual run
        // has no column of ones. A cell of that column is filled only when the row shows something to its right.
        var hasLaunches = shown.Any(i => i.Launches > 1);
        var nameWidth = Math.Max(
            shown.Select(i => i.Name.Length).DefaultIfEmpty(0).Max(),
            restName.Length);
        var timeWidth = Math.Max(
            shown.Select(i => GetTime(i.Time).Length).DefaultIfEmpty(0).Max(),
            rest.Length == 0 ? 0 : GetTime(restTime).Length);

        var rows = new List<Text[]>(shown.Length + 1);
        foreach (var item in shown)
        {
            rows.Add(CreateRow(
                item.Name, nameWidth,
                GetTime(item.Time), timeWidth,
                hasPercent ? GetPercent(item.Time, total) : string.Empty,
                item.Launches, hasLaunches,
                item.State));
        }

        if (rest.Length > 0)
        {
            rows.Add(CreateRow(
                restName, nameWidth,
                GetTime(restTime), timeWidth,
                hasPercent ? GetPercent(restTime, total) : string.Empty,
                0, hasLaunches,
                null));
        }

        return new CommandTimeProfile(CreateHeader(all.Length, commands.Count, total, timeElapsed), rows);
    }

    private static Text CreateHeader(int commandsCount, int runsCount, long total, TimeSpan timeElapsed)
    {
        var commands = $"{commandsCount} command{(commandsCount > 1 ? "s" : string.Empty)}";
        var runs = runsCount > commandsCount ? $", {runsCount} runs" : string.Empty;
        return new Text($"Time profile ({commands}{runs}, {GetTime(total)} of {TimeText.Format(timeElapsed)}):", Color.Header);
    }

    private static Text[] CreateRow(
        string name,
        int nameWidth,
        string time,
        int timeWidth,
        string percent,
        int launches,
        bool hasLaunches,
        (string Text, Color Color)? state)
    {
        var text = new List<Text>
        {
            new(name.PadRight(nameWidth)),
            Tab,
            new(time.PadRight(timeWidth))
        };

        if (percent.Length > 0)
        {
            text.Add(Tab);
            text.Add(new Text(percent.PadLeft(PercentWidth)));
        }

        if (hasLaunches && (launches > 1 || state is not null))
        {
            text.Add(Tab);
            text.Add(new Text(launches > 1 ? $"{launches}x" : "  "));
        }

        // ReSharper disable once InvertIf
        if (state is { } stateValue)
        {
            text.Add(Tab);
            text.Add(new Text(stateValue.Text, stateValue.Color));
        }

        return text.ToArray();
    }

    private static string GetName(IStartInfo startInfo)
    {
        var name = startInfo.ShortName;
        if (string.IsNullOrWhiteSpace(name))
        {
            name = startInfo.ExecutablePath;
        }

        var separatorIndex = name.IndexOf(DescriptionSeparator, StringComparison.Ordinal);
        if (separatorIndex > 0)
        {
            name = name[..separatorIndex];
        }

        name = name.Trim();
        return name.Length <= MaxNameWidth
            ? name
            : name[..(MaxNameWidth - TruncationMark.Length)] + TruncationMark;
    }

    /// <summary>
    /// Takes the worst state of the commands of a row: a row that has failed once has failed, whatever the other runs of
    /// the same command say.
    /// </summary>
    private static (string Text, Color Color)? GetState(IReadOnlyList<ICommandLineResult> results)
    {
        if (results.Any(i => i.State == ProcessState.FailedToStart))
        {
            return ("failed to start", Color.Error);
        }

        if (results.Any(i => i.State == ProcessState.Canceled))
        {
            return ("canceled", Color.Warning);
        }

        return results.Any(i => i.State == ProcessState.Finished && (i.ExitCode != 0 || i.Error != null))
            ? ("failed", Color.Error)
            : null;
    }

    private static string GetRestName(int count) =>
        $"{count} more command{(count > 1 ? "s" : string.Empty)}";

    private static string GetTime(long milliseconds) =>
        TimeText.Format(TimeSpan.FromMilliseconds(milliseconds));

    private static string GetPercent(long time, long total)
    {
        if (time <= 0)
        {
            return "0%";
        }

        var percent = (int)Math.Round(100d * time / total, MidpointRounding.AwayFromZero);
        return percent == 0 ? "<1%" : $"{percent}%";
    }

    private readonly record struct Item(string Name, long Time, int Launches, (string Text, Color Color)? State);
}
