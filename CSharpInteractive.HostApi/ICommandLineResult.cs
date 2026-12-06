namespace HostApi;

/// <summary>
/// Provides information about a running of the command line.
/// </summary>
/// <seealso cref="ICommandLineRunner.Run"/>
/// <seealso cref="ICommandLineRunner.RunAsync"/>
/// <seealso cref="IBuildRunner.Build"/>
/// <seealso cref="IBuildRunner.BuildAsync"/>
public interface ICommandLineResult
{
    /// <summary>
    /// Process startup information.
    /// </summary>
    IStartInfo StartInfo { get; }

    /// <summary>
    /// The state of the process completion.
    /// </summary>
    ProcessState State { get; }

    /// <summary>
    /// Process execution time in ms.
    /// </summary>
    long ElapsedMilliseconds { get; }

    /// <summary>
    /// Process exit code. Empty if the process has been cancelled.
    /// </summary>
    int? ExitCode { get; }

    /// <summary>
    /// Exception when the process was executed or empty if it was not.
    /// </summary>
    Exception? Error { get; }

    /// <summary>
    /// The output of the process, which keeps the end of each standard stream.
    /// </summary>
    /// <remarks>
    /// The output is collected whether or not a handler is passed to the runner, so a command line that is run for
    /// its result alone does not need a handler to read what it has printed.
    /// </remarks>
    /// <seealso cref="CommandOutput"/>
    CommandOutput Output { get; }
}