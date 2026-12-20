namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;

[SuppressMessage("Usage", "xUnit1042:The member referenced by the MemberData attribute returns untyped data rows")]
public class AddReferenceCommandFactoryTests
{
    [Theory]
    [MemberData(nameof(Data))]
    internal void ShouldCreateCommands(string replCommand, ICommand[] expectedCommands)
    {
        // Given
        var factory = new AddReferenceCommandFactory(Mock.Of<ILog<AddReferenceCommandFactory>>());

        // When
        var actualCommands = factory.Create(replCommand).ToArray();

        // Then
        actualCommands.ShouldBe(expectedCommands);
    }

    public static IEnumerable<object[]> Data => new List<object[]>
    {
        new object[] {"#r \"Abc.dll\"", new[] {new AddReferenceCommand("Abc.dll")}},
        new object[] {"#r \"Abc.csproj\"", new[] {new AddReferenceCommand("Abc.csproj")}},
        new object[] {"#r \"D:\\Libs\\Abc.dll\"", new[] {new AddReferenceCommand("D:\\Libs\\Abc.dll")}},
        new object[] {"#r Abc.dll", new[] {new AddReferenceCommand("Abc.dll")}},
        new object[] {"  #r   \"Abc.csproj\"  ", new[] {new AddReferenceCommand("Abc.csproj")}},
        new object[] {"#R \"Abc.DLL\"", new[] {new AddReferenceCommand("Abc.DLL")}},
        new object[] {"#r \"nuget:Abc, 1.2.3\"", Array.Empty<ICommand>()},
        new object[] {"#r \"nuget:Abc\"", Array.Empty<ICommand>()},
        new object[] {"#r \"Abc\"", Array.Empty<ICommand>()},
        new object[] {"#r \"\"", Array.Empty<ICommand>()},
        new object[] {"#r", Array.Empty<ICommand>()},
        new object[] {"#r   ", Array.Empty<ICommand>()},
        new object[] {"#", Array.Empty<ICommand>()},
        new object[] {"", Array.Empty<ICommand>()}
    };
}
