namespace CSharpInteractive.Tests;

public class GoSettingsTests
{
    [Fact]
    public void ShouldProvidePathFromEnvironment()
    {
        // Given
        var environment = new Mock<IGoEnvironment>();
        environment.SetupGet(i => i.Path).Returns("go");
        var settings = new GoSettings(environment.Object);

        // When
        var actualPath = settings.GoExecutablePath;

        // Then
        actualPath.ShouldBe("go");
    }
}
