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

    private StatisticsPresenter CreateInstance() => new(_log.Object);
}
