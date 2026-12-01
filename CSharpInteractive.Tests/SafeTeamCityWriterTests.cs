namespace CSharpInteractive.Tests;

using JetBrains.TeamCity.ServiceMessages;
using JetBrains.TeamCity.ServiceMessages.Write.Special;

public class SafeTeamCityWriterTests
{
    private readonly Mock<ITeamCityWriter> _writer = new();
    private readonly Mock<ITeamCityWriter> _blockWriter = new();
    private readonly OutputGate _gate = new();

    [Fact]
    public void ShouldDelegateMessage()
    {
        // Given
        var writer = CreateInstance();

        // When
        writer.WriteMessage("msg");

        // Then
        _writer.Verify(i => i.WriteMessage("msg"));
    }

    [Fact]
    public void ShouldDelegateWarning()
    {
        // Given
        var writer = CreateInstance();

        // When
        writer.WriteWarning("warn");

        // Then
        _writer.Verify(i => i.WriteWarning("warn"));
    }

    [Fact]
    public void ShouldDelegateError()
    {
        // Given
        var writer = CreateInstance();

        // When
        writer.WriteError("err", "details");

        // Then
        _writer.Verify(i => i.WriteError("err", "details"));
    }

    [Fact]
    public void ShouldSerializeEveryWriteWithTheSharedGate()
    {
        // Given
        var writer = CreateInstance();
        using var innerWriteCompleted = new ManualResetEventSlim();
        var completedDuringGate = false;
        _writer.Setup(i => i.WriteWarning(It.IsAny<string>())).Callback(() =>
        {
            // No other write from the same gate may happen while the warning is being written.
            var other = Task.Run(() => _gate.Write(innerWriteCompleted.Set));
            completedDuringGate = other.Wait(TimeSpan.FromMilliseconds(200));
        });

        // When
        _gate.Write(() => writer.WriteWarning("warn"));

        // Then
        completedDuringGate.ShouldBeFalse();
        innerWriteCompleted.Wait(TimeSpan.FromSeconds(5)).ShouldBeTrue();
        _writer.Verify(i => i.WriteWarning("warn"));
    }

    [Fact]
    public void ShouldNotDeadlockWhenTheUnderlyingWriterWritesThroughTheConsole()
    {
        // Given
        var writer = CreateInstance();
        _writer.Setup(i => i.WriteMessage(It.IsAny<string>())).Callback<string>(_ =>
            _gate.Write(() => _writer.Object.WriteWarning("nested")));

        // When
        writer.WriteMessage("msg");

        // Then
        _writer.Verify(i => i.WriteWarning("nested"));
    }

    [Fact]
    public void ShouldOpenBlock()
    {
        // Given
        _writer.Setup(i => i.OpenBlock(It.IsAny<string>())).Returns(_blockWriter.Object);
        var writer = CreateInstance();

        // When
        var block = writer.OpenBlock("name");

        // Then
        block.ShouldBe(_blockWriter.Object);
        _writer.Verify(i => i.OpenBlock("name"));
    }

    [Fact]
    public void ShouldWriteRawMessage()
    {
        // Given
        var message = Mock.Of<IServiceMessage>();
        var writer = CreateInstance();

        // When
        writer.WriteRawMessage(message);

        // Then
        _writer.Verify(i => i.WriteRawMessage(message));
    }

    private SafeTeamCityWriter CreateInstance() =>
        new(_writer.Object, _gate);
}
