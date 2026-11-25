namespace CSharpInteractive.Tests;

public class UnitySettingsTests
{
    private readonly Mock<IUnityEnvironment> _unityEnvironment = new();

    [Fact]
    public void ShouldGetUnityExecutablePath()
    {
        // Given
        var settings = CreateInstance();

        // When
        _unityEnvironment.SetupGet(i => i.Path).Returns("Bin");

        // Then
        settings.UnityExecutablePath.ShouldBe("Bin");
    }

    private UnitySettings CreateInstance() =>
        new(_unityEnvironment.Object);
}
