namespace CSharpInteractive.Tests;

public class NodeSettingsTests
{
    [Fact]
    public void ShouldProvidePathsFromEnvironment()
    {
        // Given
        var environment = new Mock<INodeEnvironment>();
        environment.SetupGet(i => i.NodePath).Returns("node");
        environment.SetupGet(i => i.NpmPath).Returns("npm");
        var settings = new NodeSettings(environment.Object);

        // When
        var nodePath = settings.NodeExecutablePath;
        var npmPath = settings.NpmExecutablePath;

        // Then
        nodePath.ShouldBe("node");
        npmPath.ShouldBe("npm");
    }
}
