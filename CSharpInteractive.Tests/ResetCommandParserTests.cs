namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;

[SuppressMessage("Usage", "xUnit1042:The member referenced by the MemberData attribute returns untyped data rows")]
public class ResetCommandParserTests
{
    [Theory]
    [MemberData(nameof(Data))]
    internal void ShouldReset(string replCommand, ICommand[] expectedCommands)
    {
        // Given
        var parser = new ResetCommandFactory(Mock.Of<ILog<ResetCommandFactory>>());

        // When
        var actualResult = parser.Create(replCommand);

        // Then
        actualResult.ShouldBe(expectedCommands);
    }

    public static IEnumerable<object[]> Data => new List<object[]>
    {
        new object[] {"#reset", new[] {ResetCommand.Shared}},
        new object[] {"#Reset", new[] {ResetCommand.Shared}},
        new object[] {"#RESET", new[] {ResetCommand.Shared}},
        new object[] {"#reset ", new[] {ResetCommand.Shared}},
        new object[] {"#  reset", Array.Empty<ICommand>()},
        new object[] {"#reset now", Array.Empty<ICommand>()},
        new object[] {"#resets", Array.Empty<ICommand>()},
        new object[] {"#help", Array.Empty<ICommand>()},
        new object[] {"#", Array.Empty<ICommand>()},
        new object[] {"", Array.Empty<ICommand>()}
    };
}
