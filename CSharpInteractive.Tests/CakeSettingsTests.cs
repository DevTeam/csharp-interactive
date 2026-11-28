namespace CSharpInteractive.Tests;

public class CakeSettingsTests
{
    [Fact]
    public void ShouldProvidePathFromEnvironment()
    {
        // Given
        var environment = new Mock<ICakeEnvironment>();
        environment.SetupGet(i => i.Path).Returns("cake");
        var settings = new CakeSettings(environment.Object);

        // When
        var actualPath = settings.CakeExecutablePath;

        // Then
        actualPath.ShouldBe("cake");
    }
}
