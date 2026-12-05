namespace CSharpInteractive.Core;

/// <summary>
/// Creates the machine-readable report of a run.
/// </summary>
internal interface IReportFactory
{
    /// <summary>
    /// Creates the report of a run.
    /// </summary>
    /// <param name="statistics">The statistics of the run.</param>
    /// <param name="summary">The outcome of the run.</param>
    /// <returns>The report.</returns>
    ReportModel Create(IStatistics statistics, Summary summary);
}
