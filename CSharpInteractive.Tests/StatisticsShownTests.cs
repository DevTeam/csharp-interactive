namespace CSharpInteractive.Tests;

/// <summary>
/// Covers the "already shown" mark of a statistics item: the summary counts such a message without repeating it.
/// </summary>
public class StatisticsShownTests
{
    [Fact]
    public void ShouldRegisterMessageAsNotShownByDefault()
    {
        // Given
        var statistics = new Statistics();

        // When
        statistics.Register(StatisticsType.Error, [new Text("err")]);

        // Then
        statistics.Items.ShouldHaveSingleItem().IsShown.ShouldBeFalse();
    }

    [Fact]
    public void ShouldRegisterShownMessage()
    {
        // Given
        var statistics = new Statistics();

        // When
        statistics.Register(StatisticsType.Error, [new Text("err")], true);

        // Then
        var item = statistics.Items.ShouldHaveSingleItem();
        item.IsShown.ShouldBeTrue();
        item.Type.ShouldBe(StatisticsType.Error);
    }

    [Fact]
    public void ShouldSkipShownMessageWithoutText()
    {
        // Given
        var statistics = new Statistics();

        // When
        statistics.Register(StatisticsType.Error, [new Text("   ")], true);

        // Then
        statistics.Items.ShouldBeEmpty();
    }

    [Fact]
    public void ShouldKeepCountersOfShownMessages()
    {
        // Given
        var statistics = new Statistics();

        // When
        statistics.Register(StatisticsType.Warning, [new Text("warn")], true);
        statistics.Register(StatisticsType.Warning, [new Text("warn2")], true);
        statistics.Register(StatisticsType.Error, [new Text("err")], true);

        // Then
        statistics.Items.Count(i => i.Type == StatisticsType.Warning).ShouldBe(2);
        statistics.Items.Count(i => i.Type == StatisticsType.Error).ShouldBe(1);
    }

    [Fact]
    public void ShouldReportNotEmptyWithShownMessage()
    {
        // Given
        var statistics = new Statistics();

        // When
        statistics.Register(StatisticsType.Error, [new Text("err")], true);

        // Then
        statistics.IsEmpty.ShouldBeFalse();
    }

    [Fact]
    public void ShouldNotCompareShownAndHiddenItem()
    {
        // Given
        var text = new Text[] { new("err") };

        // When
        var shown = new StatisticsItem(StatisticsType.Error, text, true);
        var hidden = new StatisticsItem(StatisticsType.Error, text);

        // Then
        shown.ShouldNotBe(hidden);
    }
}
