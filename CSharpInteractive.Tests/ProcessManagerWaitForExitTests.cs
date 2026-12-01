namespace CSharpInteractive.Tests;

public class ProcessManagerWaitForExitTests
{
    // 30 days are 2 592 000 000 ms, which does not fit into an int, so the old code cast it to a negative value.
    // On net8.0 the cast gives -2147483648 and Process.WaitForExit(int) throws ArgumentOutOfRangeException
    // instead of waiting. On net11.0 the same cast saturates to int.MaxValue, so the defect shows on net8.0 only.
    private static readonly TimeSpan HugeTimeout = TimeSpan.FromDays(30);

    [Fact]
    public void ShouldSaturateHugeTimeout() =>
        ProcessManager.GetMilliseconds(HugeTimeout).ShouldBe(int.MaxValue);

    [Fact]
    public void ShouldSaturateMaxTimeSpan() =>
        ProcessManager.GetMilliseconds(TimeSpan.MaxValue).ShouldBe(int.MaxValue);

    [Theory]
    [InlineData(0, Timeout.Infinite)]
    [InlineData(-1, Timeout.Infinite)]
    [InlineData(-1000, Timeout.Infinite)]
    public void ShouldTreatNonPositiveTimeoutAsInfinite(int milliseconds, int expected) =>
        ProcessManager.GetMilliseconds(TimeSpan.FromMilliseconds(milliseconds)).ShouldBe(expected);

    [Theory]
    [InlineData(1)]
    [InlineData(1000)]
    [InlineData(int.MaxValue - 1)]
    [InlineData(int.MaxValue)]
    public void ShouldKeepTimeoutWithinIntRange(int milliseconds) =>
        ProcessManager.GetMilliseconds(TimeSpan.FromMilliseconds(milliseconds)).ShouldBe(milliseconds);

    [Fact]
    public void ShouldNeverReturnNegativeValueForHugeTimeout() =>
        // A negative value other than -1 makes Process.WaitForExit(int) throw ArgumentOutOfRangeException.
        ProcessManager.GetMilliseconds(HugeTimeout).ShouldBeGreaterThan(Timeout.Infinite);
}
