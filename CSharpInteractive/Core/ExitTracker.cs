// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable SwitchStatementHandlesSomeKnownEnumValuesWithDefault

namespace CSharpInteractive.Core;

using System.Reflection;

[ExcludeFromCodeCoverage]
internal class ExitTracker(
    ISettings settings,
    IPresenter<Summary> summaryPresenter,
    IEnvironment environment,
    CancellationTokenSource cancellationTokenSource)
    : IExitTracker
{
    /// <summary>
    /// The exit code of a run interrupted by Ctrl-C, as the shells report it.
    /// </summary>
    internal const int InterruptedExitCode = 130;

    private volatile bool _isTerminating;

    public bool IsTerminating => _isTerminating;

    public IDisposable Track()
    {
        switch (settings.InteractionMode)
        {
            // The REPL is ended by ExitManager: it releases the read that waits for a keyboard before the exit.
            case InteractionMode.Interactive:
                AppDomain.CurrentDomain.ProcessExit += CurrentDomainOnProcessExit;
                return Disposable.Create(() => AppDomain.CurrentDomain.ProcessExit -= CurrentDomainOnProcessExit);

            default:
                System.Console.CancelKeyPress += ConsoleOnCancelKeyPress;
                AppDomain.CurrentDomain.ProcessExit += CurrentDomainOnProcessExit;
                return Disposable.Create(
                    () =>
                    {
                        System.Console.CancelKeyPress -= ConsoleOnCancelKeyPress;
                        AppDomain.CurrentDomain.ProcessExit -= CurrentDomainOnProcessExit;
                    });
        }
    }

    public void Exit(int exitCode)
    {
        Finish();
#if APPLICATION
        Host.Finish();
#endif
        ClearEvents(typeof(AppContext));
        environment.Exit(exitCode);
    }

    private static void ClearEvents(Type type)
    {
        var events = type.GetEvents(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
        foreach (var eventInfo in events)
        {
            var fieldInfo = type.GetField(eventInfo.Name, BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);
            if (fieldInfo?.GetValue(null) is not Delegate eventHandler)
            {
                continue;
            }

            foreach (var invocation in eventHandler.GetInvocationList())
            {
                eventInfo?.GetRemoveMethod(fieldInfo.IsPrivate)?.Invoke(null, [invocation]);
            }
        }
    }

    private void CurrentDomainOnProcessExit(object? sender, EventArgs e) =>
        Finish();

    private void ConsoleOnCancelKeyPress(object? sender, ConsoleCancelEventArgs e)
    {
        // Without this the runtime kills the process at once, and a script run loses its report and its summary.
        e.Cancel = true;
        Interrupt();
    }

    /// <summary>
    /// Stops a run as an interruption by Ctrl-C and reports the outcome before the process exits.
    /// </summary>
    internal void Interrupt() =>
        Exit(InterruptedExitCode);

    private void Finish()
    {
        if (_isTerminating)
        {
            return;
        }

        _isTerminating = true;
        summaryPresenter.Show(Summary.Empty);
        try
        {
            cancellationTokenSource.Cancel();
        }
        catch (Exception)
        {
            //
        }
    }
}