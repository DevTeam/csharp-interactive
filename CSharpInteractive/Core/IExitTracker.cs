namespace CSharpInteractive.Core;

internal interface IExitTracker
{
    bool IsTerminating { get; }

    IDisposable Track();

    void Exit(int exitCode);

    /// <summary>
    /// Stops a run as an interruption by Ctrl-C and reports the outcome before the process exits.
    /// </summary>
    void Interrupt();
}