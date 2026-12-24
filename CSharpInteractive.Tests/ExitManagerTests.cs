namespace CSharpInteractive.Tests;

using System.Reflection;

public class ExitManagerTests
{
    [Fact]
    public void ShouldInterruptInteractiveRunWithExitCode130()
    {
        // Given
        // Ctrl-C of the REPL is an interruption of the run, as it is for a script: the token is cancelled and the exit code is 130.
        var settings = new Mock<ISettings>();
        settings.SetupGet(i => i.InteractionMode).Returns(InteractionMode.Interactive);
        var summaryPresenter = new Mock<IPresenter<Summary>>();
        var environment = new Mock<IEnvironment>();
        using var cancellationTokenSource = new CancellationTokenSource();
        var exitTracker = new ExitTracker(settings.Object, summaryPresenter.Object, environment.Object, cancellationTokenSource);
        var exitManager = new ExitManager(settings.Object, exitTracker);
        var args = CreateCancelEventArgs();

        // When
        InvokeCancelKeyPress(exitManager, args);

        // Then
        args.Cancel.ShouldBeTrue();
        environment.Verify(i => i.Exit(130));
        cancellationTokenSource.IsCancellationRequested.ShouldBeTrue();
    }

    private static ConsoleCancelEventArgs CreateCancelEventArgs() =>
        (ConsoleCancelEventArgs)Activator.CreateInstance(
            typeof(ConsoleCancelEventArgs),
            BindingFlags.Instance | BindingFlags.NonPublic,
            binder: null,
            args: [ConsoleSpecialKey.ControlC],
            culture: null)!;

    private static void InvokeCancelKeyPress(ExitManager exitManager, ConsoleCancelEventArgs args) =>
        typeof(ExitManager)
            .GetMethod("ConsoleOnCancelKeyPress", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(exitManager, [null, args]);
}
