namespace CSharpInteractive.Tests;

public class MavenGeneratedCommandLineTests
{
    private readonly IHost _host = Mock.Of<IHost>();

    [Fact]
    public void MavenPlacesOptionsBeforeTheGoals()
    {
        var command = new Maven("-T", "1C", "verify")
        {
            ExecutablePath = "fake-mvn",
            File = "pom.xml",
            BatchMode = true,
            Offline = true,
            Properties = ["skipTests=true"],
            Goals = ["clean"]
        };

        command.GetStartInfo(_host).Args.ShouldBe(new[]
        {
            "-D", "skipTests=true", "--file", "pom.xml", "--offline", "--batch-mode",
            "-T", "1C", "verify", "clean"
        });
    }

    [Fact]
    public void MavenRepeatsTheCollectionOptions()
    {
        var command = new Maven
        {
            ExecutablePath = "fake-mvn",
            ActivateProfiles = ["fast", "ci"],
            Projects = [":core", ":api"],
            Properties = ["a=1", "b=2"],
            Goals = ["package"]
        };

        command.GetStartInfo(_host).Args.ShouldBe(new[]
        {
            "--activate-profiles", "fast", "--activate-profiles", "ci",
            "--projects", ":core", "--projects", ":api",
            "-D", "a=1", "-D", "b=2",
            "package"
        });
    }

    [Fact]
    public void MavenSkipsTheEmptyValues()
    {
        var command = new Maven
        {
            ExecutablePath = "fake-mvn",
            File = " ",
            Threads = "",
            Offline = null,
            Properties = ["", " "],
            Goals = []
        };

        command.GetStartInfo(_host).Args.ShouldBe(Array.Empty<string>());
    }

    [Fact]
    public void MavenCustomPassesTheArgumentsAsIs()
    {
        var command = new MavenCustom("dependency:tree", "-Dverbose=true")
        {
            ExecutablePath = "fake-mvn"
        };

        command.GetStartInfo(_host).Args.ShouldBe(new[] {"dependency:tree", "-Dverbose=true"});
    }
}
