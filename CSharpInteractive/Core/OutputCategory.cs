namespace CSharpInteractive.Core;

/// <summary>
/// The origin of an output message.
/// </summary>
/// <remarks>
/// A sink may filter or route messages by the category, so a CI log can separate the output of a child process
/// from the messages of the host itself.
/// </remarks>
internal enum OutputCategory
{
    /// <summary>
    /// A message of the host itself.
    /// </summary>
    Host,

    /// <summary>
    /// A line of a child process output.
    /// </summary>
    Process,

    /// <summary>
    /// A message extracted from the output of a build.
    /// </summary>
    Build,

    /// <summary>
    /// A message produced by a script.
    /// </summary>
    Script
}
