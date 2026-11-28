namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

[SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments")]
public class PaketEnvironmentTests
{
    private readonly Mock<IEnvironment> _environment = new();
    private readonly Mock<IFileExplorer> _fileExplorer = new();

    [Theory]
    [InlineData("Windows", "paket.exe")]
    [InlineData("Linux", "paket")]
    [InlineData("FreeBSD", "paket")]
    [InlineData("Unknown", "paket")]
    public void ShouldFindPath(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultPath, "PAKET_HOME")).Returns(["Abc", "Xyz"]);

        // When
        var instance = CreateInstance();

        // Then
        instance.Path.ShouldBe("Abc");
    }

    [Theory]
    [InlineData("Windows", "paket.exe")]
    [InlineData("Linux", "paket")]
    [InlineData("FreeBSD", "paket")]
    [InlineData("Unknown", "paket")]
    public void ShouldProvideDefaultPathWhenNoFiles(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultPath, "PAKET_HOME")).Returns([]);

        // When
        var instance = CreateInstance();

        // Then
        instance.Path.ShouldBe(defaultPath);
    }

    [Theory]
    [InlineData("Windows", "paket.exe")]
    [InlineData("Linux", "paket")]
    public void ShouldProvideDefaultPathWhenException(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultPath, "PAKET_HOME")).Throws<Exception>();

        // When
        var instance = CreateInstance();

        // Then
        instance.Path.ShouldBe(defaultPath);
    }

    private PaketEnvironment CreateInstance() =>
        new(_environment.Object, _fileExplorer.Object);
}
