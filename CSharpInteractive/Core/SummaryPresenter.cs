// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable RedundantExplicitParamsArrayCreation
namespace CSharpInteractive.Core;

using HostApi;

internal class SummaryPresenter(
    ILog<SummaryPresenter> log,
    IStatistics statistics,
    IPresenter<IStatistics> statisticsPresenter)
    : IPresenter<Summary>
{
    internal const string RunningSucceeded = RunVerdicts.SucceededText;
    internal const string RunningSucceededWithWarnings = RunVerdicts.SucceededWithWarningsText;
    internal const string RunningFailed = RunVerdicts.FailedText;

    public void Show(Summary summary)
    {
        log.Info();
        if (!statistics.IsEmpty)
        {
            log.Info(new Text("Summary:", Color.Header));
            statisticsPresenter.Show(statistics);
        }

        var verdict = RunVerdicts.Get(summary, statistics);
        log.Info(new Text(verdict.GetText(), verdict.GetColor()));
    }
}
