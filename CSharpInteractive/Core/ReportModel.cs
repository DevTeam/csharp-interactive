// ReSharper disable NotAccessedPositionalProperty.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

/// <summary>
/// The machine-readable report of a run.
/// </summary>
/// <param name="SchemaVersion">The version of the report schema.</param>
/// <param name="Tool">The tool that produced the report.</param>
/// <param name="Run">The outcome of the run.</param>
/// <param name="Counts">The counters of the run.</param>
/// <param name="Commands">The commands the run has executed.</param>
/// <param name="Messages">The messages the host has registered.</param>
/// <remarks>
/// The report is written instead of the console summary being parsed, so its shape is a contract for
/// external tools. A change of a field name or of a meaning requires <paramref name="SchemaVersion"/> to grow.
/// The report never contains the environment variables of a child process: they may hold a token or a password.
/// </remarks>
internal sealed record ReportModel(
    int SchemaVersion,
    ReportTool Tool,
    ReportRun Run,
    ReportCounts Counts,
    IReadOnlyList<ReportCommand> Commands,
    IReadOnlyList<ReportMessage> Messages);

/// <summary>
/// The tool that produced the report.
/// </summary>
/// <param name="Name">The name of the tool assembly, for example <c>dotnet-csi</c>.</param>
/// <param name="Version">The informational version of the tool.</param>
/// <param name="Runtime">The version of the runtime the tool runs on.</param>
internal sealed record ReportTool(string Name, string Version, string Runtime);

/// <summary>
/// The outcome of a run.
/// </summary>
/// <param name="Success">
/// <see langword="false"/> when the run has failed, <see langword="true"/> when it has succeeded and
/// <see langword="null"/> when the tool has been stopped before the outcome was known, for example by Ctrl-C.
/// </param>
/// <param name="ExitCode">The exit code of the tool, or <see langword="null"/> when it is not known yet.</param>
/// <param name="Verdict">The final message of the console summary.</param>
/// <param name="ElapsedMilliseconds">The time the commands of the run have taken.</param>
internal sealed record ReportRun(bool? Success, int? ExitCode, string Verdict, long ElapsedMilliseconds);

/// <summary>
/// The counters of a run.
/// </summary>
/// <param name="Commands">The number of the executed commands.</param>
/// <param name="Errors">The number of the errors the host has registered.</param>
/// <param name="Warnings">The number of the warnings the host has registered.</param>
/// <param name="Tests">The number of the distinct tests of every build.</param>
/// <param name="FailedTests">The number of the failed tests.</param>
/// <param name="IgnoredTests">The number of the ignored tests.</param>
/// <param name="PassedTests">The number of the passed tests.</param>
internal sealed record ReportCounts(
    int Commands,
    int Errors,
    int Warnings,
    int Tests,
    int FailedTests,
    int IgnoredTests,
    int PassedTests);

/// <summary>
/// A command the run has executed.
/// </summary>
/// <param name="ShortName">The short name of the command line.</param>
/// <param name="ExecutablePath">The path to the executed file.</param>
/// <param name="WorkingDirectory">The working directory of the process.</param>
/// <param name="Args">The arguments of the process.</param>
/// <param name="State">The state of the process completion.</param>
/// <param name="ExitCode">The exit code of the process.</param>
/// <param name="ElapsedMilliseconds">The duration of the process.</param>
/// <param name="Errors">The errors of a build.</param>
/// <param name="Warnings">The warnings of a build.</param>
/// <param name="Tests">The distinct tests of a build.</param>
internal sealed record ReportCommand(
    string ShortName,
    string ExecutablePath,
    string WorkingDirectory,
    IReadOnlyList<string> Args,
    string State,
    int? ExitCode,
    long ElapsedMilliseconds,
    IReadOnlyList<ReportBuildMessage> Errors,
    IReadOnlyList<ReportBuildMessage> Warnings,
    IReadOnlyList<ReportTest> Tests);

/// <summary>
/// A warning or an error of a build.
/// </summary>
/// <param name="State">The state of the build message.</param>
/// <param name="Text">The text of the message.</param>
/// <param name="Code">The code of the message, for example <c>CS8618</c>.</param>
/// <param name="File">The file the message relates to.</param>
/// <param name="LineNumber">The first line of the file.</param>
/// <param name="ColumnNumber">The start position in the line.</param>
/// <param name="EndLineNumber">The last line of the file.</param>
/// <param name="EndColumnNumber">The end position in the line.</param>
/// <param name="ProjectFile">The project the message relates to.</param>
/// <param name="SenderName">The task that has produced the message.</param>
internal sealed record ReportBuildMessage(
    string State,
    string Text,
    string Code,
    string File,
    int? LineNumber,
    int? ColumnNumber,
    int? EndLineNumber,
    int? EndColumnNumber,
    string ProjectFile,
    string SenderName);

/// <summary>
/// A test of a build.
/// </summary>
/// <param name="State">The state of the test.</param>
/// <param name="SuiteName">The name of the suite that includes the test.</param>
/// <param name="Name">The user-friendly name of the test.</param>
/// <param name="FullyQualifiedName">The fully qualified name of the test.</param>
/// <param name="DisplayName">The displayed name of the test.</param>
/// <param name="DurationMilliseconds">The duration of the test.</param>
/// <param name="CodeFilePath">The source file of the test.</param>
/// <param name="LineNumber">The line of the test in the source file.</param>
/// <param name="Message">The message of a failed or ignored test.</param>
/// <param name="Details">The details of a failure.</param>
internal sealed record ReportTest(
    string State,
    string SuiteName,
    string Name,
    string FullyQualifiedName,
    string DisplayName,
    long DurationMilliseconds,
    string CodeFilePath,
    int? LineNumber,
    string Message,
    string Details);

/// <summary>
/// A message the host has registered.
/// </summary>
/// <param name="Type">The kind of the message.</param>
/// <param name="Text">The text of the message.</param>
/// <param name="Shown">
/// <see langword="true"/> when the user has already seen the message, so the console summary does not repeat its text.
/// </param>
internal sealed record ReportMessage(string Type, string Text, bool Shown);
