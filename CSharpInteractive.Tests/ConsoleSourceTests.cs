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
            using var source = new ConsoleSource(CancellationToken.None);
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
            using var source = new ConsoleSource(CancellationToken.None);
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
}
