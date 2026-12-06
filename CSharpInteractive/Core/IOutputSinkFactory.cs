namespace CSharpInteractive.Core;

/// <summary>
/// Creates the sink a message of the host is shown through.
/// </summary>
/// <remarks>
/// The sink of a continuous integration service decorates the console sink instead of replacing it: only a message
/// that the service can annotate takes the new route, and the rest of the output keeps the ordinary one.
/// The log of the host is created through the factory, so a CI that annotates problems is chosen by the type of CI
/// instead of by a separate injection of every log.
/// </remarks>
internal interface IOutputSinkFactory
{
    /// <summary>
    /// Creates the sink.
    /// </summary>
    /// <param name="stdOut">The standard output the sink writes an annotation to.</param>
    /// <param name="stdErr">The standard error the sink writes an ordinary message to.</param>
    /// <returns>The sink.</returns>
    IOutputSink Create(IStdOut stdOut, IStdErr stdErr);
}
