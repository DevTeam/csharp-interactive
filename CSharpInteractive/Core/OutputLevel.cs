namespace CSharpInteractive.Core;

/// <summary>
/// The importance of an output message.
/// </summary>
internal enum OutputLevel
{
    /// <summary>
    /// A regular line, the output of a child process included.
    /// </summary>
    Info,

    /// <summary>
    /// A message about a problem that does not fail the run.
    /// </summary>
    Warning,

    /// <summary>
    /// A message about a failure.
    /// </summary>
    Error,

    /// <summary>
    /// A part of the final summary.
    /// </summary>
    Summary,

    /// <summary>
    /// A diagnostic message.
    /// </summary>
    Trace
}
