namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

[SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments")]
public class PythonEnvironmentTests
{
    private readonly Mock<IEnvironment> _environment = new();
    private readonly Mock<IFileExplorer> _fileExplorer = new();

    [Theory]
    [InlineData("Windows", "python.exe", "pip.exe")]
    [InlineData("Linux", "python", "pip")]
    [InlineData("FreeBSD", "python", "pip")]
    [InlineData("Unknown", "python", "pip")]
    public void ShouldFindPaths(string platform, string defaultPythonPath, string defaultPipPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultPythonPath, "PYTHON_HOME")).Returns(["Abc", "Xyz"]);
        _fileExplorer.Setup(i => i.FindFiles(defaultPipPath, "PYTHON_HOME")).Returns(["Def"]);

        // When
        var instance = CreateInstance();

        // Then
        instance.PythonPath.ShouldBe("Abc");
        instance.PipPath.ShouldBe("Def");
    }

    [Theory]
    [InlineData("Windows", "python.exe", "pip.exe")]
    [InlineData("Linux", "python", "pip")]
    [InlineData("FreeBSD", "python", "pip")]
    [InlineData("Unknown", "python", "pip")]
    public void ShouldProvideDefaultPathsWhenNoFiles(string platform, string defaultPythonPath, string defaultPipPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "PYTHON_HOME")).Returns([]);

        // When
        var instance = CreateInstance();

        // Then
        instance.PythonPath.ShouldBe(defaultPythonPath);
        instance.PipPath.ShouldBe(defaultPipPath);
    }

    [Theory]
    [InlineData("Windows", "python.exe", "pip.exe")]
    [InlineData("Linux", "python", "pip")]
    public void ShouldProvideDefaultPathsWhenException(string platform, string defaultPythonPath, string defaultPipPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "PYTHON_HOME")).Throws<Exception>();

        // When
        var instance = CreateInstance();

        // Then
        instance.PythonPath.ShouldBe(defaultPythonPath);
        instance.PipPath.ShouldBe(defaultPipPath);
    }

    [Fact]
    public void ShouldTracePaths()
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create("Linux"));
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "PYTHON_HOME")).Returns([]);

        // When
        var instance = CreateInstance();
        var trace = instance.Trace.ToArray();

        // Then
        trace.Select(i => i.Value).ShouldBe(["PythonPath: python", Text.NewLine.Value, "PipPath: pip", Text.NewLine.Value]);
    }

    private PythonEnvironment CreateInstance() =>
        new(_environment.Object, _fileExplorer.Object);
}
