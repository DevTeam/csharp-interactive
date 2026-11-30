namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

[SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments")]
public class JenkinsEnvironmentTests
{
    private readonly Mock<IEnvironment> _environment = new();
    private readonly Mock<IFileExplorer> _fileExplorer = new();

    [Theory]
    [InlineData("Windows", "jenkins-cli.jar")]
    [InlineData("Linux", "jenkins-cli")]
    [InlineData("FreeBSD", "jenkins-cli")]
    [InlineData("Unknown", "jenkins-cli")]
    public void ShouldFindPath(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultPath, "JENKINS_HOME")).Returns(["Abc"]);

        // When
        var instance = CreateInstance();

        // Then
        instance.Path.ShouldBe("Abc");
    }

    [Theory]
    [InlineData("Windows", "jenkins-cli.jar")]
    [InlineData("Linux", "jenkins-cli")]
    [InlineData("FreeBSD", "jenkins-cli")]
    [InlineData("Unknown", "jenkins-cli")]
    public void ShouldProvideDefaultPathWhenNoFiles(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "JENKINS_HOME")).Returns([]);

        // When
        var instance = CreateInstance();

        // Then
        instance.Path.ShouldBe(defaultPath);
    }

    [Theory]
    [InlineData("Windows", "jenkins-cli.jar")]
    [InlineData("Linux", "jenkins-cli")]
    public void ShouldProvideDefaultPathWhenException(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "JENKINS_HOME")).Throws<Exception>();

        // When
        var instance = CreateInstance();

        // Then
        instance.Path.ShouldBe(defaultPath);
    }

    [Fact]
    public void ShouldProvideTrace()
    {
        // Given
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "JENKINS_HOME")).Returns(["Abc"]);
        var instance = CreateInstance();

        // When
        var trace = instance.Trace.ToArray();

        // Then
        trace.Select(i => i.Value).ShouldBe(["JenkinsPath: Abc", Text.NewLine.Value]);
    }

    private JenkinsEnvironment CreateInstance() =>
        new(_environment.Object, _fileExplorer.Object);
}
