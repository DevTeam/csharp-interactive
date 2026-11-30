namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

[SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments")]
public class GitLabEnvironmentTests
{
    private readonly Mock<IEnvironment> _environment = new();
    private readonly Mock<IFileExplorer> _fileExplorer = new();

    [Theory]
    [InlineData("Windows", "glab.exe")]
    [InlineData("Linux", "glab")]
    [InlineData("FreeBSD", "glab")]
    [InlineData("Unknown", "glab")]
    public void ShouldFindPath(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultPath, "GLAB_HOME")).Returns(["Abc"]);

        // When
        var instance = CreateInstance();

        // Then
        instance.Path.ShouldBe("Abc");
    }

    [Theory]
    [InlineData("Windows", "glab.exe")]
    [InlineData("Linux", "glab")]
    [InlineData("FreeBSD", "glab")]
    [InlineData("Unknown", "glab")]
    public void ShouldProvideDefaultPathWhenNoFiles(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "GLAB_HOME")).Returns([]);

        // When
        var instance = CreateInstance();

        // Then
        instance.Path.ShouldBe(defaultPath);
    }

    [Theory]
    [InlineData("Windows", "glab.exe")]
    [InlineData("Linux", "glab")]
    public void ShouldProvideDefaultPathWhenException(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "GLAB_HOME")).Throws<Exception>();

        // When
        var instance = CreateInstance();

        // Then
        instance.Path.ShouldBe(defaultPath);
    }

    [Fact]
    public void ShouldProvideTrace()
    {
        // Given
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "GLAB_HOME")).Returns(["Abc"]);
        var instance = CreateInstance();

        // When
        var trace = instance.Trace.ToArray();

        // Then
        trace.Select(i => i.Value).ShouldBe(["GitLabPath: Abc", Text.NewLine.Value]);
    }

    private GitLabEnvironment CreateInstance() =>
        new(_environment.Object, _fileExplorer.Object);
}
