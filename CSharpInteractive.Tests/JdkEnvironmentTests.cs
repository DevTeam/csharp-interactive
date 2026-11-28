namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

[SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments")]
public class JdkEnvironmentTests
{
    private readonly Mock<IEnvironment> _environment = new();
    private readonly Mock<IFileExplorer> _fileExplorer = new();

    [Theory]
    [InlineData("Windows", ".exe")]
    [InlineData("Linux", "")]
    [InlineData("FreeBSD", "")]
    [InlineData("Unknown", "")]
    public void ShouldFindJavaPath(string platform, string extension)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles("java" + extension, "JAVA_HOME")).Returns(["Abc", "Xyz"]);

        // When
        var instance = CreateInstance();

        // Then
        instance.JavaPath.ShouldBe("Abc");
    }

    [Theory]
    [InlineData("Windows", ".exe")]
    [InlineData("Linux", "")]
    public void ShouldFindJavacPath(string platform, string extension)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles("javac" + extension, "JAVA_HOME")).Returns(["Abc", "Xyz"]);

        // When
        var instance = CreateInstance();

        // Then
        instance.JavacPath.ShouldBe("Abc");
    }

    [Theory]
    [InlineData("Windows", ".exe")]
    [InlineData("Linux", "")]
    public void ShouldFindJarJavadocAndJshellPaths(string platform, string extension)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles("jar" + extension, "JAVA_HOME")).Returns(["Jar"]);
        _fileExplorer.Setup(i => i.FindFiles("javadoc" + extension, "JAVA_HOME")).Returns(["Javadoc"]);
        _fileExplorer.Setup(i => i.FindFiles("jshell" + extension, "JAVA_HOME")).Returns(["Jshell"]);

        // When
        var instance = CreateInstance();

        // Then
        instance.JarPath.ShouldBe("Jar");
        instance.JavadocPath.ShouldBe("Javadoc");
        instance.JshellPath.ShouldBe("Jshell");
    }

    [Theory]
    [InlineData("Windows", "java.exe")]
    [InlineData("Linux", "java")]
    [InlineData("FreeBSD", "java")]
    [InlineData("Unknown", "java")]
    public void ShouldProvideDefaultPathWhenNoFiles(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultPath, "JAVA_HOME")).Returns([]);

        // When
        var instance = CreateInstance();

        // Then
        instance.JavaPath.ShouldBe(defaultPath);
    }

    [Theory]
    [InlineData("Windows", "java.exe")]
    [InlineData("Linux", "java")]
    public void ShouldProvideDefaultPathWhenException(string platform, string defaultPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultPath, "JAVA_HOME")).Throws<Exception>();

        // When
        var instance = CreateInstance();

        // Then
        instance.JavaPath.ShouldBe(defaultPath);
    }

    private JdkEnvironment CreateInstance() =>
        new(_environment.Object, _fileExplorer.Object);
}
