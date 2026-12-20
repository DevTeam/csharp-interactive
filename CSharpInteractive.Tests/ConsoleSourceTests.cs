namespace CSharpInteractive.Tests;

public class ConsoleSourceTests
{
    [Fact]
    public void ShouldFinishWhenTheInputIsOver()
    {
        // Given
        // A closed input has no next line, so the REPL finishes instead of printing endless prompts.
        var prevIn = System.Console.In;
        try
        {
            System.Console.SetIn(new StringReader("first" + System.Environment.NewLine));
            using var source = CreateInstance();
            using var enumerator = source.GetEnumerator();
            var lines = new List<string?>();

            // When
            while (enumerator.MoveNext())
            {
                lines.Add(enumerator.Current);
            }

            // Then
            // The initial empty line ends the group, the read line follows it and the next `null` ends the group.
            lines.ShouldBe([null, "first", null]);
        }
        finally
        {
            System.Console.SetIn(prevIn);
        }
    }

    [Fact]
    public void ShouldFinishWhenTheInputIsEmpty()
    {
        // Given
        var prevIn = System.Console.In;
        try
        {
            System.Console.SetIn(new StringReader(string.Empty));
            using var source = CreateInstance();
            using var enumerator = source.GetEnumerator();
            var lines = new List<string?>();

            // When
            while (enumerator.MoveNext())
            {
                lines.Add(enumerator.Current);
            }

            // Then
            lines.ShouldBe([null]);
        }
        finally
        {
            System.Console.SetIn(prevIn);
        }
    }

    [Fact]
    public void ShouldReadWithHistoryAndStoreTheLineWhenInteractive()
    {
        // Given
        var history = new Mock<IHistoryStore>();
        var input = new Mock<IConsoleInput>();
        input.SetupGet(i => i.IsInteractive).Returns(true);
        input.Setup(i => i.ReadLine(It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>())).Returns("1 + 1");
        using var source = new ConsoleSource(CancellationToken.None, history.Object, input.Object);
        using var enumerator = source.GetEnumerator();

        // When
        // The first step ends the initial empty group and the next one reads the line.
        enumerator.MoveNext().ShouldBeTrue();
        enumerator.Current.ShouldBeNull();
        enumerator.MoveNext().ShouldBeTrue();

        // Then
        enumerator.Current.ShouldBe("1 + 1");
        history.Verify(i => i.Add("1 + 1"));
    }

    private static ConsoleSource CreateInstance() =>
        new(CancellationToken.None, Mock.Of<IHistoryStore>(), Mock.Of<IConsoleInput>());
}
