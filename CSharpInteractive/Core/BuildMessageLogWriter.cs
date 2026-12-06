// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;

/// <summary>
/// Shows the messages extracted from the output of a build.
/// </summary>
/// <remarks>
/// The standard output and the standard error of a build go to the sink as the process lines of the
/// <see cref="OutputCategory.Build"/> category, so they take the same route as any other line.
/// A warning and an error of a build go through the log, which owns the statistics and the CI service messages.
/// The file, the line and the code of a build message travel with it, so a CI that annotates problems shows them
/// next to the source instead of only in the log.
/// </remarks>
internal class BuildMessageLogWriter(
    ILog<BuildMessageLogWriter> log,
    IStdOut stdOut,
    IStdErr stdErr,
    IOutputSinkFactory outputSinkFactory)
    : IBuildMessageLogWriter
{
    private readonly IOutputSink _outputSink = outputSinkFactory.Create(stdOut, stdErr);

    public void Write(ProcessInfo processInfo, BuildMessage message)
    {
        // ReSharper disable once SwitchStatementMissingSomeEnumCasesNoDefault
        switch (message.State)
        {
            case BuildMessageState.StdOut:
                _outputSink.Write(OutputMessage.Info(OutputCategory.Build, [new Text(message.Text)], StandardStream.Out));
                break;

            case BuildMessageState.StdError:
                _outputSink.Write(OutputMessage.Info(OutputCategory.Build, [new Text(message.Text)], StandardStream.Error));
                break;

            case BuildMessageState.Warning:
                var warning = new Text(message.Text, Color.Warning);
                log.Warning(GetLocation(message), warning);
                break;

            case BuildMessageState.Failure:
            case BuildMessageState.BuildProblem:
                var error = new Text(message.Text, Color.Error);
                log.Error(ErrorId.Build, GetLocation(message), error);
                break;
        }
    }

    private static SourceLocation GetLocation(BuildMessage message) =>
        new(
            message.File,
            message.LineNumber,
            message.ColumnNumber,
            message.EndLineNumber,
            message.EndColumnNumber,
            message.Code);
}
