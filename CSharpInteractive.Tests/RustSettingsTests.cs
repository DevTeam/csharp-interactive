namespace CSharpInteractive.Tests;

public class RustSettingsTests
{
    [Fact]
    public void ShouldProvidePathsFromEnvironment()
    {
        // Given
        var environment = new Mock<IRustEnvironment>();
        environment.SetupGet(i => i.CargoPath).Returns("cargo");
        environment.SetupGet(i => i.RustcPath).Returns("rustc");
        var settings = new RustSettings(environment.Object);

        // When
        var cargoPath = settings.CargoExecutablePath;
        var rustcPath = settings.RustcExecutablePath;

        // Then
        cargoPath.ShouldBe("cargo");
        rustcPath.ShouldBe("rustc");
    }
}
