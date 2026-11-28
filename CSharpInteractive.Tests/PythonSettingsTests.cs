namespace CSharpInteractive.Tests;

public class PythonSettingsTests
{
    [Fact]
    public void ShouldProvidePathsFromEnvironment()
    {
        // Given
        var environment = new Mock<IPythonEnvironment>();
        environment.SetupGet(i => i.PythonPath).Returns("python");
        environment.SetupGet(i => i.PipPath).Returns("pip");
        var settings = new PythonSettings(environment.Object);

        // When
        var actualPythonPath = settings.PythonExecutablePath;
        var actualPipPath = settings.PipExecutablePath;

        // Then
        actualPythonPath.ShouldBe("python");
        actualPipPath.ShouldBe("pip");
    }
}
