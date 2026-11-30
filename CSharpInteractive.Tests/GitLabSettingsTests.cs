namespace CSharpInteractive.Tests;

public class GitLabSettingsTests
{
    [Fact]
    public void ShouldGetGitLabExecutablePath()
    {
        // Given
        var environment = new Mock<IGitLabEnvironment>();
        var settings = new GitLabSettings(environment.Object);

        // When
        environment.SetupGet(i => i.Path).Returns("Bin");

        // Then
        settings.GitLabExecutablePath.ShouldBe("Bin");
    }
}
