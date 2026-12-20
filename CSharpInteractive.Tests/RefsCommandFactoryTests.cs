namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;

[SuppressMessage("Usage", "xUnit1042:The member referenced by the MemberData attribute returns untyped data rows")]
public class RefsCommandFactoryTests
{
    [Theory]
    [MemberData(nameof(Data))]
    internal void ShouldCreate(string replCommand, ICommand[] expectedCommands)
    {
        // Given
        var factory = new RefsCommandFactory(Mock.Of<ILog<RefsCommandFactory>>());

        // When
        var actualResult = factory.Create(replCommand).ToArray();

        // Then
        actualResult.ShouldBe(expectedCommands);
    }

    public static IEnumerable<object[]> Data => new List<object[]>
    {
        new object[] {"#refs", new[] {RefsCommand.Shared}},
        new object[] {"#Refs", new[] {RefsCommand.Shared}},
        new object[] {"#REFS", new[] {RefsCommand.Shared}},
        new object[] {"#refs ", new[] {RefsCommand.Shared}},
        new object[] {"#  refs", Array.Empty<ICommand>()},
        new object[] {"#refs now", Array.Empty<ICommand>()},
        new object[] {"#refs1", Array.Empty<ICommand>()},
        new object[] {"#help", Array.Empty<ICommand>()},
        new object[] {"#", Array.Empty<ICommand>()},
        new object[] {"", Array.Empty<ICommand>()}
    };
}
