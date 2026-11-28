namespace CSharpInteractive.Tests;

public class PythonCommandLineTests
{
    private readonly IHost _host = Mock.Of<IHost>();

    [Fact]
    public void PythonKeepsInterpreterOptionsBeforeTheScript()
    {
        var command = new Python("-X", "utf8")
        {
            ExecutablePath = "fake-python",
            BytesWarnings = true,
            Isolated = true,
            Unbuffered = true,
            Warnings = ["ignore::DeprecationWarning"],
            Script = "script.py",
            ScriptArguments = ["first", "second"]
        };

        command.GetStartInfo(_host).Args.ShouldBe(new[]
        {
            "-W", "ignore::DeprecationWarning", "-b", "-I", "-u", "-X", "utf8", "script.py", "first", "second"
        });
    }

    [Fact]
    public void PipKeepsTheSubcommandBeforeItsOptions()
    {
        var command = new PipInstall("requests")
        {
            ExecutablePath = "fake-pip",
            Packages = ["flask"],
            Requirements = ["requirements.txt"],
            NoDeps = true,
            Upgrade = true
        };

        command.GetStartInfo(_host).Args.ShouldBe(new[]
        {
            "install", "--requirement", "requirements.txt", "--no-deps", "--upgrade", "requests", "flask"
        });
    }

    [Fact]
    public void PipCacheKeepsTheSubcommandBeforeItsPattern()
    {
        var command = new PipCache
        {
            ExecutablePath = "fake-pip",
            Subcommand = "list",
            Pattern = "*.whl",
            Format = "abspath"
        };

        command.GetStartInfo(_host).Args.ShouldBe(new[] { "cache", "--format", "abspath", "list", "*.whl" });
    }

    [Fact]
    public void PipConfigKeepsUnmodelledArgumentsAfterTheSubcommand()
    {
        var command = new PipConfig("--proxy", "http://proxy:8080")
        {
            ExecutablePath = "fake-pip",
            Subcommand = "list",
            User = true
        };

        command.GetStartInfo(_host).Args.ShouldBe(new[] { "config", "--user", "list", "--proxy", "http://proxy:8080" });
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \t")]
    public void PipSkipsBlankOptionValues(string blank)
    {
        var command = new PipList
        {
            ExecutablePath = "fake-pip",
            Format = blank,
            Excludes = [blank, "pip"],
            Paths = [blank]
        };

        command.GetStartInfo(_host).Args.ShouldBe(new[] { "list", "--exclude", "pip" });
    }
}
