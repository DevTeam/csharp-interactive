namespace CSharpInteractive.Tests;

public class JenkinsSettingsTests
{
    [Fact]
    public void ShouldGetJenkinsExecutablePath()
    {
        // Given
        var environment = new Mock<IJenkinsEnvironment>();
        var settings = new JenkinsSettings(environment.Object);

        // When
        environment.SetupGet(i => i.Path).Returns("Bin");

        // Then
        settings.JenkinsExecutablePath.ShouldBe("Bin");
    }
}
