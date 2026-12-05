// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using System.Reflection;
using System.Runtime.InteropServices;
using HostApi;

/// <summary>
/// Creates the report of a run from the statistics the host has collected.
/// </summary>
/// <remarks>
/// The rules of the report are the rules of the console summary: the verdict comes from
/// <see cref="RunVerdicts"/>, the tests are the same distinct tests that <see cref="BuildResult"/> counts, and
/// the error and warning counters are the ones <see cref="StatisticsPresenter"/> shows.
/// </remarks>
internal class ReportFactory(Assembly assembly) : IReportFactory
{
    /// <summary>
    /// The version of the report schema. A field or a meaning that changes requires a new version.
    /// </summary>
    internal const int SchemaVersion = 1;

    public ReportModel Create(IStatistics statistics, Summary summary)
    {
        var verdict = RunVerdicts.Get(summary, statistics);
        var messages = statistics.Items;
        var commands = statistics.CommandLines
            .Select(CreateCommand)
            .ToArray();

        return new ReportModel(
            SchemaVersion,
            CreateTool(),
            new ReportRun(
                summary.Success.HasValue ? verdict != RunVerdict.Failed : null,
                summary.ExitCode,
                // A run stopped before its end has no outcome, so it has no verdict either.
                summary.Success.HasValue ? verdict.GetText() : string.Empty,
                (long)statistics.TimeElapsed.TotalMilliseconds),
            CreateCounts(messages, commands),
            commands,
            messages.Select(CreateMessage).ToArray());
    }

    private ReportTool CreateTool() =>
        new(
            assembly.GetName().Name ?? string.Empty,
            assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? string.Empty,
            RuntimeInformation.FrameworkDescription);

    private static ReportCounts CreateCounts(IReadOnlyCollection<StatisticsItem> messages, IReadOnlyList<ReportCommand> commands)
    {
        var tests = commands.SelectMany(i => i.Tests).ToArray();
        return new ReportCounts(
            commands.Count,
            messages.Count(i => i.Type == StatisticsType.Error),
            messages.Count(i => i.Type == StatisticsType.Warning),
            tests.Length,
            tests.Count(i => i.State == nameof(TestState.Failed)),
            tests.Count(i => i.State == nameof(TestState.Ignored)),
            tests.Count(i => i.State == nameof(TestState.Finished)));
    }

    private static ReportCommand CreateCommand(CommandLineInfo info)
    {
        var result = info.CommandLineResult;
        var startInfo = result.StartInfo;
        var command = new ReportCommand(
            startInfo.ShortName,
            startInfo.ExecutablePath,
            startInfo.WorkingDirectory,
            startInfo.Args.ToArray(),
            result.State.ToString(),
            result.ExitCode,
            result.ElapsedMilliseconds,
            [],
            [],
            []);

        // ReSharper disable once InvertIf
        if (result is IBuildResult buildResult)
        {
            command = command with
            {
                Errors = buildResult.Errors.Select(CreateBuildMessage).ToArray(),
                Warnings = buildResult.Warnings.Select(CreateBuildMessage).ToArray(),
                Tests = GetDistinctTests(buildResult.Tests).Select(CreateTest).ToArray()
            };
        }

        return command;
    }

    /// <summary>
    /// Takes one result per test, as <see cref="BuildResult"/> does for its summary: a test reported twice with
    /// different states counts once, by its worst state.
    /// </summary>
    private static IEnumerable<TestResult> GetDistinctTests(IReadOnlyList<TestResult> tests) =>
        from testGroup in
            from testResult in tests
            group testResult by (testResult.SuiteName, testResult.Name)
        select testGroup.MaxBy(i => i.State);

    private static ReportBuildMessage CreateBuildMessage(BuildMessage message) =>
        new(
            message.State.ToString(),
            message.Text,
            message.Code,
            message.File,
            message.LineNumber,
            message.ColumnNumber,
            message.EndLineNumber,
            message.EndColumnNumber,
            message.ProjectFile,
            message.SenderName);

    private static ReportTest CreateTest(TestResult test) =>
        new(
            test.State.ToString(),
            test.SuiteName,
            test.Name,
            test.FullyQualifiedName,
            test.DisplayName,
            (long)test.Duration.TotalMilliseconds,
            test.CodeFilePath,
            test.LineNumber,
            test.Message,
            test.Details);

    private static ReportMessage CreateMessage(StatisticsItem item) =>
        new(item.Type.ToString(), item.Text.ToSimpleString(), item.IsShown);
}
