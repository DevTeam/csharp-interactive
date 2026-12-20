namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;

[SuppressMessage("Usage", "xUnit1042:The member referenced by the MemberData attribute returns untyped data rows")]
public class VarsCommandFactoryTests
{
    [Theory]
    [MemberData(nameof(Data))]
    internal void ShouldCreate(string replCommand, ICommand[] expectedCommands)
    {
        // Given
        var factory = new VarsCommandFactory(Mock.Of<ILog<VarsCommandFactory>>());

        // When
        var actualResult = factory.Create(replCommand).ToArray();

        // Then
        actualResult.ShouldBe(expectedCommands);
    }

    public static IEnumerable<object[]> Data => new List<object[]>
    {
        new object[] {"#vars", new[] {VarsCommand.Shared}},
        new object[] {"#Vars", new[] {VarsCommand.Shared}},
        new object[] {"#VARS", new[] {VarsCommand.Shared}},
        new object[] {"#vars ", new[] {VarsCommand.Shared}},
        new object[] {"#  vars", Array.Empty<ICommand>()},
        new object[] {"#vars now", Array.Empty<ICommand>()},
        new object[] {"#vars1", Array.Empty<ICommand>()},
        new object[] {"#help", Array.Empty<ICommand>()},
        new object[] {"#", Array.Empty<ICommand>()},
        new object[] {"", Array.Empty<ICommand>()}
    };
}
