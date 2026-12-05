namespace CSharpInteractive.Core;

using HostApi;

/// <summary>
/// The outcome of a run as the summary shows it.
/// </summary>
internal enum RunVerdict
{
    /// <summary>
    /// The run has succeeded.
    /// </summary>
    Succeeded,

    /// <summary>
    /// The run has succeeded but has warnings.
    /// </summary>
    SucceededWithWarnings,

    /// <summary>
    /// The run has failed.
    /// </summary>
    Failed
}

/// <summary>
/// The single rule that decides the outcome of a run for the console summary and for the report.
/// </summary>
/// <remarks>
/// The report must not disagree with the console output, so the rule lives here instead of being repeated
/// by <see cref="SummaryPresenter"/> and by the report factory.
/// </remarks>
internal static class RunVerdicts
{
    public const string SucceededText = "Running succeeded.";
    public const string SucceededWithWarningsText = "Running succeeded with warnings.";
    public const string FailedText = "Running FAILED.";

    public static RunVerdict Get(bool? success, IEnumerable<StatisticsItem> items)
    {
        var hasError = false;
        var hasWarning = false;
        foreach (var item in items)
        {
            // ReSharper disable once SwitchStatementMissingSomeEnumCasesNoDefault
            switch (item.Type)
            {
                case StatisticsType.Error:
                    hasError = true;
                    break;

                case StatisticsType.Warning:
                    hasWarning = true;
                    break;
            }
        }

        if (success == false || hasError)
        {
            return RunVerdict.Failed;
        }

        return hasWarning ? RunVerdict.SucceededWithWarnings : RunVerdict.Succeeded;
    }

    public static RunVerdict Get(Summary summary, IStatistics statistics) =>
        Get(summary.Success, statistics.Items);

    public static string GetText(this RunVerdict verdict) =>
        verdict switch
        {
            RunVerdict.Succeeded => SucceededText,
            RunVerdict.SucceededWithWarnings => SucceededWithWarningsText,
            _ => FailedText
        };

    public static Color GetColor(this RunVerdict verdict) =>
        verdict switch
        {
            RunVerdict.Succeeded => Color.Success,
            RunVerdict.SucceededWithWarnings => Color.Warning,
            _ => Color.Error
        };
}
