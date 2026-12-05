// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;
using Pure.DI;
using static Pure.DI.Tag;

/// <summary>
/// Shows the summary and writes the machine-readable report of the run.
/// </summary>
/// <remarks>
/// The summary is shown from more than one place: the end of a script run (<see cref="ScriptRunner"/>), Ctrl-C and
/// the end of the process (<see cref="ExitTracker"/>). Each of them calls <see cref="IPresenter{T}"/>, so the report
/// is written here instead of the program entry point: then one file describes a normal run, an interrupted run and
/// one finished by <see cref="IEnvironment.Exit"/>, and the report is never written twice for a single run.
/// The report is written before the summary, so a failure to write it is counted by the statistics and the run fails
/// instead of losing the file silently.
/// </remarks>
internal class ReportPresenter(
    ISettings settings,
    IReportFactory reportFactory,
    IReportWriter reportWriter,
    ILog<ReportPresenter> log,
    IStatistics statistics,
    [Tag(BaseTag)] IPresenter<Summary> summaryPresenter)
    : IPresenter<Summary>
{
    public void Show(Summary summary)
    {
        var reportPath = settings.ReportPath;
        if (!string.IsNullOrWhiteSpace(reportPath))
        {
            Write(reportPath, summary);
        }

        summaryPresenter.Show(summary);
    }

    private void Write(string reportPath, Summary summary)
    {
        try
        {
            reportWriter.Write(reportPath, reportFactory.Create(statistics, summary));
            log.Info(new Text("Report: "), new Text(Path.GetFullPath(reportPath), Color.Details));
        }
        catch (Exception error)
        {
            log.Error(ErrorId.Report, new Text($"Failed to write the report \"{reportPath}\"."), Text.NewLine, new Text(error.Message));
        }
    }
}
