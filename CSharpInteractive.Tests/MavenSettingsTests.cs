namespace CSharpInteractive.Tests;

public class MavenSettingsTests
{
    private readonly Mock<IMavenEnvironment> _mavenEnvironment = new();

    [Fact]
    public void ShouldGetMavenExecutablePath()
    {
        // Given
        var settings = CreateInstance();

        // When
        _mavenEnvironment.SetupGet(i => i.Path).Returns("Bin");

        // Then
        settings.MavenExecutablePath.ShouldBe("Bin");
    }

    private MavenSettings CreateInstance() =>
        new(_mavenEnvironment.Object);
}
