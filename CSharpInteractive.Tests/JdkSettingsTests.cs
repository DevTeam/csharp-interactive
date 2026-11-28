namespace CSharpInteractive.Tests;

public class JdkSettingsTests
{
    private readonly Mock<IJdkEnvironment> _jdkEnvironment = new();

    [Fact]
    public void ShouldGetExecutablePaths()
    {
        // Given
        var settings = CreateInstance();

        // When
        _jdkEnvironment.SetupGet(i => i.JavaPath).Returns("Java");
        _jdkEnvironment.SetupGet(i => i.JavacPath).Returns("Javac");
        _jdkEnvironment.SetupGet(i => i.JarPath).Returns("Jar");
        _jdkEnvironment.SetupGet(i => i.JavadocPath).Returns("Javadoc");
        _jdkEnvironment.SetupGet(i => i.JshellPath).Returns("Jshell");

        // Then
        settings.JavaExecutablePath.ShouldBe("Java");
        settings.JavacExecutablePath.ShouldBe("Javac");
        settings.JarExecutablePath.ShouldBe("Jar");
        settings.JavadocExecutablePath.ShouldBe("Javadoc");
        settings.JshellExecutablePath.ShouldBe("Jshell");
    }

    private JdkSettings CreateInstance() =>
        new(_jdkEnvironment.Object);
}
