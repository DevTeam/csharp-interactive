namespace CSharpInteractive.Core;

/// <summary>
/// Writes the machine-readable report of a run.
/// </summary>
internal interface IReportWriter
{
    /// <summary>
    /// Writes the report to a file.
    /// </summary>
    /// <param name="file">The path to the report file. A relative path is resolved against the working directory.</param>
    /// <param name="report">The report.</param>
    void Write(string file, ReportModel report);
}
