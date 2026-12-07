// ReSharper disable EventNeverSubscribedTo.Global
// ReSharper disable UnusedMethodReturnValue.Global

namespace CSharpInteractive.Core;

using HostApi;

internal interface IProcessManager : IDisposable
{
    event Action<Output> OnOutput;

    event Action OnExit;

    int Id { get; }

    int ExitCode { get; }

    bool Start(IStartInfo info, out Exception? error, string? input = null);

    bool WaitForExit(TimeSpan timeout);

    Task WaitForExitAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Waits for the end of the redirected streams and returns the collected output.
    /// </summary>
    CommandOutput CollectOutput();

    bool Kill();
}