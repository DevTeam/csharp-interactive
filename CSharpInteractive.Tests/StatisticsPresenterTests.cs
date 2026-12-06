// ReSharper disable RedundantExplicitParamsArrayCreation
namespace CSharpInteractive.Tests;

public class StatisticsPresenterTests
{
    private readonly Mock<ILog<StatisticsPresenter>> _log = new();
    private readonly Mock<IStatistics> _statistics = new();

    public StatisticsPresenterTests()
    {
        _statistics.SetupGet(i => i.CommandLines).Returns([]);
        _statistics.SetupGet(i => i.Items).Returns([]);
    }

    [Fact]
    public void ShouldNotRepeatTextOfShownMessage()
    {
        // Given
        _statistics.SetupGet(i => i.Items).Returns([new StatisticsItem(StatisticsType.Error, [new Text("err")], true)]);
        var presenter = CreateInstance();

        // When
        presenter.Show(_statistics.Object);

        // Then
        _log.Verify(i => i.Info(It.Is<Text[]>(text => text.ToSimpleString().Contains("err", StringComparison.Ordinal))), Times.Never);
    }

    [Fact]
    public void ShouldCountShownError()
    {
        // Given
        _statistics.SetupGet(i => i.Items).Returns([new StatisticsItem(StatisticsType.Error, [new Text("err")], true)]);
        var presenter = CreateInstance();

        // When
        presenter.Show(_statistics.Object);

        // Then
        _log.Verify(i => i.Info(It.Is<Text[]>(text => text.ToSimpleString() == "1 Error")));
    }

    [Fact]
    public void ShouldCountShownWarnings()
    {
        // Given
        _statistics.SetupGet(i => i.Items).Returns(
        [
            new StatisticsItem(StatisticsType.Warning, [new Text("w1")], true),
            new StatisticsItem(StatisticsType.Warning, [new Text("w2")], true)
        ]);
        var presenter = CreateInstance();

        // When
        presenter.Show(_statistics.Object);

        // Then
        _log.Verify(i => i.Info(It.Is<Text[]>(text => text.ToSimpleString() == "2 Warnings")));
    }

    [Fact]
    public void ShouldRepeatTextOfHiddenMessage()
    {
        // Given
        _statistics.SetupGet(i => i.Items).Returns([new StatisticsItem(StatisticsType.Error, [new Text("err")])]);
        var presenter = CreateInstance();

        // When
        presenter.Show(_statistics.Object);

        // Then
        _log.Verify(i => i.Info(It.Is<Text[]>(text => text.ToSimpleString().Contains("err", StringComparison.Ordinal))));
        _log.Verify(i => i.Info(It.Is<Text[]>(text => text.ToSimpleString() == "1 Error")));
    }

    [Fact]
    public void ShouldShowTimeElapsed()
    {
        // Given
        _statistics.SetupGet(i => i.TimeElapsed).Returns(TimeSpan.FromSeconds(1));
        var presenter = CreateInstance();

        // When
        presenter.Show(_statistics.Object);

        // Then
        _log.Verify(i => i.Info(It.Is<Text[]>(text => text.ToSimpleString().StartsWith("Time Elapsed", StringComparison.Ordinal))));
    }

    [Fact]
    public void ShouldShowTimeProfileOfCommands()
    {
        // Given
        _statistics.SetupGet(i => i.TimeElapsed).Returns(TimeSpan.FromSeconds(1));
        _statistics.SetupGet(i => i.CommandLines).Returns([CreateCommand("build", 250)]);
        var presenter = CreateInstance();

        // When
        presenter.Show(_statistics.Object);

        // Then
        _log.Verify(i => i.Info(It.Is<Text[]>(text => text.ToSimpleString().Contains("Time profile (1 command", StringComparison.Ordinal))));
        _log.Verify(i => i.Info(It.Is<Text[]>(text => text.ToSimpleString().Contains("build", StringComparison.Ordinal))));
    }

    [Fact]
    public void ShouldShowTheSameTotalInProfileAndTimeElapsed()
    {
        // Given
        _statistics.SetupGet(i => i.TimeElapsed).Returns(TimeSpan.FromMilliseconds(94_076.9459));
        _statistics.SetupGet(i => i.CommandLines).Returns([CreateCommand("build", 250)]);
        var presenter = CreateInstance();
        var lines = new List<string>();
        _log.Setup(i => i.Info(It.IsAny<Text[]>())).Callback<Text[]>(text => lines.Add(text.ToSimpleString()));

        // When
        presenter.Show(_statistics.Object);

        // Then
        var total = TimeText.Format(TimeSpan.FromMilliseconds(94_077));
        lines.ShouldContain(i => i.Contains($"of {total}", StringComparison.Ordinal));
        lines.ShouldContain(i => i == $"Time Elapsed {total}");
    }

    [Fact]
    public void ShouldNotShowTimeProfileWhenNoCommandHasRun()
    {
        // Given
        _statistics.SetupGet(i => i.TimeElapsed).Returns(TimeSpan.FromSeconds(1));
        var presenter = CreateInstance();

        // When
        presenter.Show(_statistics.Object);

        // Then
        _log.Verify(i => i.Info(It.Is<Text[]>(text => text.ToSimpleString().Contains("Time profile", StringComparison.Ordinal))), Times.Never);
    }

    private static CommandLineInfo CreateCommand(string shortName, long elapsedMilliseconds)
    {
        var startInfo = new Mock<IStartInfo>();
        startInfo.SetupGet(i => i.ShortName).Returns(shortName);
        var commandLineResult = new CommandLineResult(Mock.Of<IStartInfoDescription>(), startInfo.Object, ProcessState.Finished, elapsedMilliseconds, 0);
        var processResult = new ProcessResult(new ProcessInfo(startInfo.Object, Mock.Of<IProcessMonitor>(), 1), ProcessState.Finished, elapsedMilliseconds, [], 0);
        return new CommandLineInfo(commandLineResult, processResult);
    }

    private StatisticsPresenter CreateInstance() => new(_log.Object);
}
