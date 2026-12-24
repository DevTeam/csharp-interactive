// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable UnusedType.Global

namespace CSharpInteractive.Core;

[ExcludeFromCodeCoverage]
internal class ExitManager(
    ISettings settings,
    IExitTracker exitTracker) : IActive
{
    public IDisposable Activate()
    {
        if (settings.InteractionMode != InteractionMode.Interactive)
        {
            return Disposable.Empty;
        }

        try
        {
            System.Console.TreatControlCAsInput = false;
            System.Console.CancelKeyPress += ConsoleOnCancelKeyPress;
        }
        catch
        {
            // ignored
        }

        return Disposable.Create(() => System.Console.CancelKeyPress -= ConsoleOnCancelKeyPress);
    }

    private void ConsoleOnCancelKeyPress(object? sender, ConsoleCancelEventArgs e)
    {
        // Without this the runtime kills the process at once, and the REPL loses its report and its summary.
        // The token is not disposed: the interruption cancels it, and the caller owns it.
        e.Cancel = true;
        exitTracker.Interrupt();
    }
}