namespace CSharpInteractive.Tests;

public class GitSettingsTests
{
    private readonly Mock<IGitEnvironment> _gitEnvironment = new();

    [Fact]
    public void ShouldGetGitExecutablePath()
    {
        // Given
        var settings = CreateInstance();

        // When
        _gitEnvironment.SetupGet(i => i.Path).Returns("Bin");

        // Then
        settings.GitExecutablePath.ShouldBe("Bin");
    }

    private GitSettings CreateInstance() =>
        new(_gitEnvironment.Object);
}
