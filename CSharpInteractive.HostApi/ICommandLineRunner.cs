// ReSharper disable UnusedMember.Global

namespace HostApi;

/// <summary>
/// An abstraction for running command lines.
/// <example>
/// <code>
/// GetService&lt;ICommandLineRunner&gt;()
///     .Run(new CommandLine("cmd", "/c", "DIR"))
///     .EnsureSuccess();
/// </code>
/// </example>
/// </summary>
/// <seealso cref="IBuildRunner"/>
public interface ICommandLineRunner
{
    /// <summary>
    /// Runs a command line.
    /// <example>
    /// <code>
    /// var runner = GetService&lt;ICommandLineRunner&gt;();
    /// runner.Run(new CommandLine("whoami"));
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="commandLine">Command line to run.</param>
    /// <param name="handler">Event handler for running command line events, optional.</param>
    /// <param name="timeout">Time to wait for command line running to complete, optional. By default, waits for the end of running without limit. If the value is exceeded, the command line process and its children will be cancelled.</param>
    /// <param name="input">Text to write to the standard input of the process, optional. The input is closed after it is written, so a tool that reads its input until the end finishes. Without the value the standard input of the process is inherited as usual, so a tool that asks for a keyboard does not hang.</param>
    /// <returns>The result of a command line running.</returns>
    /// <seealso cref="RunAsync"/>
    /// <seealso cref="Output"/>
    ICommandLineResult Run(
        ICommandLine commandLine,
        Action<Output>? handler = null,
        TimeSpan timeout = default,
        string? input = null);

    /// <summary>
    /// Runs a command line in asynchronous way.
    /// <example>
    /// <code>
    /// var runner = GetService&lt;ICommandLineRunner&gt;();
    /// await runner.RunAsync(new CommandLine("whoami"));
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="commandLine">Command line to run.</param>
    /// <param name="handler">Event handler for running command line events, optional.</param>
    /// <param name="cancellationToken">Propagates notification that a running should be canceled, optional.</param>
    /// <param name="input">Text to write to the standard input of the process, optional. The input is closed after it is written, so a tool that reads its input until the end finishes. Without the value the standard input of the process is inherited as usual, so a tool that asks for a keyboard does not hang.</param>
    /// <returns>The result of an asynchronous command line running.</returns>
    /// <seealso cref="Run"/>
    /// <seealso cref="Task{T}"/>
    /// <seealso cref="Output"/>
    /// <seealso cref="CancellationToken"/>
    Task<ICommandLineResult> RunAsync(
        ICommandLine commandLine,
        Action<Output>? handler = null,
        CancellationToken cancellationToken = default,
        string? input = null);
}