namespace CSharpInteractive.Tests;

public class PaketSettingsTests
{
    [Fact]
    public void ShouldProvidePathFromEnvironment()
    {
        // Given
        var environment = new Mock<IPaketEnvironment>();
        environment.SetupGet(i => i.Path).Returns("paket");
        var settings = new PaketSettings(environment.Object);

        // When
        var actualPath = settings.PaketExecutablePath;

        // Then
        actualPath.ShouldBe("paket");
    }
}
