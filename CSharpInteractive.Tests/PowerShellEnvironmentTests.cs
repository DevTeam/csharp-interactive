namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

[SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments")]
public class PowerShellEnvironmentTests
{
    private readonly Mock<IEnvironment> _environment = new();
    private readonly Mock<IFileExplorer> _fileExplorer = new();

    [Theory]
    [InlineData("Windows", "pwsh.exe")]
    [InlineData("Linux", "pwsh")]
    [InlineData("FreeBSD", "pwsh")]
    [InlineData("Unknown", "pwsh")]
    public void ShouldFindPath(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultPath, "POWERSHELL_HOME")).Returns(["Abc", "Xyz"]);

        // When
        var instance = CreateInstance();

        // Then
        instance.Path.ShouldBe("Abc");
    }

    [Theory]
    [InlineData("Windows", "pwsh.exe")]
    [InlineData("Linux", "pwsh")]
    [InlineData("FreeBSD", "pwsh")]
    [InlineData("Unknown", "pwsh")]
    public void ShouldProvideDefaultPathWhenNoFiles(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultPath, "POWERSHELL_HOME")).Returns([]);

        // When
        var instance = CreateInstance();

        // Then
        instance.Path.ShouldBe(defaultPath);
    }

    [Theory]
    [InlineData("Windows", "pwsh.exe")]
    [InlineData("Linux", "pwsh")]
    public void ShouldProvideDefaultPathWhenException(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultPath, "POWERSHELL_HOME")).Throws<Exception>();

        // When
        var instance = CreateInstance();

        // Then
        instance.Path.ShouldBe(defaultPath);
    }

    private PowerShellEnvironment CreateInstance() =>
        new(_environment.Object, _fileExplorer.Object);
}
