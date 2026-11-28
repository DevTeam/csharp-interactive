namespace CSharpInteractive.Tests;

public class PowerShellSettingsTests
{
    [Fact]
    public void ShouldProvidePathFromEnvironment()
    {
        // Given
        var environment = new Mock<IPowerShellEnvironment>();
        environment.SetupGet(i => i.Path).Returns("pwsh");
        var settings = new PowerShellSettings(environment.Object);

        // When
        var actualPath = settings.PowerShellExecutablePath;

        // Then
        actualPath.ShouldBe("pwsh");
    }
}
