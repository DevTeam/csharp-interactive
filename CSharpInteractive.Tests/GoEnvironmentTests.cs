namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

[SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments")]
public class GoEnvironmentTests
{
    private readonly Mock<IEnvironment> _environment = new();
    private readonly Mock<IFileExplorer> _fileExplorer = new();

    [Theory]
    [InlineData("Windows", "go.exe")]
    [InlineData("Linux", "go")]
    [InlineData("FreeBSD", "go")]
    [InlineData("Unknown", "go")]
    public void ShouldFindPath(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultPath, "GO_HOME")).Returns(["Abc", "Xyz"]);

        // When
        var instance = CreateInstance();

        // Then
        instance.Path.ShouldBe("Abc");
    }

    [Theory]
    [InlineData("Windows", "go.exe")]
    [InlineData("Linux", "go")]
    [InlineData("FreeBSD", "go")]
    [InlineData("Unknown", "go")]
    public void ShouldProvideDefaultPathWhenNoFiles(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultPath, "GO_HOME")).Returns([]);

        // When
        var instance = CreateInstance();

        // Then
        instance.Path.ShouldBe(defaultPath);
    }

    [Theory]
    [InlineData("Windows", "go.exe")]
    [InlineData("Linux", "go")]
    public void ShouldProvideDefaultPathWhenException(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultPath, "GO_HOME")).Throws<Exception>();

        // When
        var instance = CreateInstance();

        // Then
        instance.Path.ShouldBe(defaultPath);
    }

    [Fact]
    public void ShouldProvideTrace()
    {
        // Given
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "GO_HOME")).Returns(["Abc"]);
        var instance = CreateInstance();

        // When
        var trace = instance.Trace.ToArray();

        // Then
        trace.ShouldBe([new Text("GoPath: Abc"), Text.NewLine]);
    }

    private GoEnvironment CreateInstance() =>
        new(_environment.Object, _fileExplorer.Object);
}
