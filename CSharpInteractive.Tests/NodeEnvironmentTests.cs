namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

[SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments")]
public class NodeEnvironmentTests
{
    private readonly Mock<IEnvironment> _environment = new();
    private readonly Mock<IFileExplorer> _fileExplorer = new();

    [Theory]
    [InlineData("Windows", "node.exe", "npm.cmd")]
    [InlineData("Linux", "node", "npm")]
    [InlineData("FreeBSD", "node", "npm")]
    [InlineData("Unknown", "node", "npm")]
    public void ShouldFindPaths(string platform, string defaultNodePath, string defaultNpmPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultNodePath, "NODE_HOME")).Returns(["Abc", "Xyz"]);
        _fileExplorer.Setup(i => i.FindFiles(defaultNpmPath, "NODE_HOME")).Returns(["Def"]);

        // When
        var instance = CreateInstance();

        // Then
        instance.NodePath.ShouldBe("Abc");
        instance.NpmPath.ShouldBe("Def");
    }

    [Theory]
    [InlineData("Windows", "node.exe", "npm.cmd")]
    [InlineData("Linux", "node", "npm")]
    [InlineData("FreeBSD", "node", "npm")]
    [InlineData("Unknown", "node", "npm")]
    public void ShouldProvideDefaultPathsWhenNoFiles(string platform, string defaultNodePath, string defaultNpmPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "NODE_HOME")).Returns([]);

        // When
        var instance = CreateInstance();

        // Then
        instance.NodePath.ShouldBe(defaultNodePath);
        instance.NpmPath.ShouldBe(defaultNpmPath);
    }

    [Theory]
    [InlineData("Windows", "node.exe", "npm.cmd")]
    [InlineData("Linux", "node", "npm")]
    public void ShouldProvideDefaultPathsWhenException(string platform, string defaultNodePath, string defaultNpmPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "NODE_HOME")).Throws<Exception>();

        // When
        var instance = CreateInstance();

        // Then
        instance.NodePath.ShouldBe(defaultNodePath);
        instance.NpmPath.ShouldBe(defaultNpmPath);
    }

    [Fact]
    public void ShouldTracePaths()
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create("Linux"));
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "NODE_HOME")).Returns([]);

        // When
        var instance = CreateInstance();
        var trace = instance.Trace.ToArray();

        // Then
        trace.Select(i => i.Value).ShouldBe(["NodePath: node", Text.NewLine.Value, "NpmPath: npm", Text.NewLine.Value]);
    }

    private NodeEnvironment CreateInstance() =>
        new(_environment.Object, _fileExplorer.Object);
}
