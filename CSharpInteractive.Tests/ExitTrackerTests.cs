namespace CSharpInteractive.Tests;

public class ExitTrackerTests
{
    private readonly Mock<ISettings> _settings = new();
    private readonly Mock<IPresenter<Summary>> _summaryPresenter = new();
    private readonly Mock<IEnvironment> _environment = new();
    private readonly CancellationTokenSource _cancellationTokenSource = new();

    [Fact]
    public void ShouldReportInterruptionAsExitCode130()
    {
        // Given
        // 130 is the code a shell reports for a process it has interrupted, so a build script sees Ctrl-C like any other tool.
        _settings.SetupGet(i => i.InteractionMode).Returns(InteractionMode.NonInteractive);
        var exitTracker = CreateInstance();

        // When
        exitTracker.Interrupt();

        // Then
        _summaryPresenter.Verify(i => i.Show(Summary.Empty));
        _environment.Verify(i => i.Exit(130));
    }

    [Fact]
    public void ShouldReportSummaryOnlyOnce()
    {
        // Given
        // A second interruption must not print the summary again.
        _settings.SetupGet(i => i.InteractionMode).Returns(InteractionMode.NonInteractive);
        var exitTracker = CreateInstance();

        // When
        exitTracker.Interrupt();
        exitTracker.Interrupt();

        // Then
        _summaryPresenter.Verify(i => i.Show(Summary.Empty), Times.Once);
    }

    private ExitTracker CreateInstance() =>
        new(_settings.Object, _summaryPresenter.Object, _environment.Object, _cancellationTokenSource);
}
