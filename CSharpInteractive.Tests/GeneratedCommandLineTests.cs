namespace CSharpInteractive.Tests;

public class GeneratedCommandLineTests
{
    private readonly IHost _host = Mock.Of<IHost>();

    [Fact]
    public void GitCheckoutKeepsGlobalOptionsBeforeTheCommand()
    {
        var command = new GitCheckout("--guess")
        {
            ExecutablePath = "fake-git",
            Configs = ["core.quotepath=false"],
            DirectoryPath = "source tree",
            NoPager = true,
            CreateBranch = "new-branch",
            Branch = "main"
        };

        command.GetStartInfo(_host).Args.ShouldBe(new[]
        {
            "-c", "core.quotepath=false", "-C", "source tree", "--no-pager", "checkout",
            "--guess", "-b", "new-branch", "main"
        });
    }

    [Fact]
    public void DockerBuildEmitsOneFlagPerTagAndKeepsDuplicates()
    {
        var command = new DockerBuild
        {
            ExecutablePath = "fake-docker",
            Tags = ["app:a", "app:b", "app:a"],
            Path = "build context"
        };

        command.GetStartInfo(_host).Args.ShouldBe(new[]
        {
            "build", "--tag", "app:a", "--tag", "app:b", "--tag", "app:a", "build context"
        });
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \t")]
    public void GhApiSkipsEmptyOptionValues(string blank)
    {
        var command = new GhApi
        {
            ExecutablePath = "fake-gh",
            Header = blank,
            Preview = ["alpha", "", " ", "beta"],
            Endpoint = "repos/devteam/csharp-interactive"
        };

        command.GetStartInfo(_host).Args.ShouldBe(new[]
        {
            "api", "--preview", "alpha", "--preview", "beta", "repos/devteam/csharp-interactive"
        });
    }

    [Fact]
    public void GitCheckoutAddsSeparatorBeforePathspecs()
    {
        var command = new GitCheckout
        {
            ExecutablePath = "fake-git",
            Branch = "main",
            Pathspecs = ["first file.cs", " ", "-name.cs"]
        };

        command.GetStartInfo(_host).Args.ShouldBe(new[] { "checkout", "main", "--", "first file.cs", "-name.cs" });
    }

    [Fact]
    public void GitCheckoutOmitsSeparatorWhenThereAreNoNonemptyPathspecs()
    {
        var command = new GitCheckout { ExecutablePath = "fake-git", Branch = "main" };
        var commandWithEmptyPathspecs = command with { Pathspecs = ["", " "] };

        command.GetStartInfo(_host).Args.ShouldBe(new[] { "checkout", "main" });
        commandWithEmptyPathspecs.GetStartInfo(_host).Args.ShouldBe(new[] { "checkout", "main" });
    }

    [Fact]
    public void GhRepoClonePreservesTheSeparatorForNestedGitOptions()
    {
        var command = new GhRepoClone("--", "--depth", "1")
        {
            ExecutablePath = "fake-gh",
            NoUpstream = true,
            Repository = "devteam/csharp-interactive",
            Directory = "local checkout"
        };

        command.GetStartInfo(_host).Args.ShouldBe(new[]
        {
            "repo", "clone", "--no-upstream", "devteam/csharp-interactive", "local checkout", "--", "--depth", "1"
        });
    }

    [Fact]
    public void DotNetRunKeepsAppArgumentsAfterTheSeparator()
    {
        var command = new DotNetRun("--", "--configuration", "app value")
        {
            ExecutablePath = "fake-dotnet",
            Configuration = "Release",
            NoBuild = true
        };

        command.GetStartInfo(_host).Args.ShouldBe(new[]
        {
            "run", "--configuration", "Release", "--no-build", "--", "--configuration", "app value"
        });
    }

    // The unity install CLI takes the version as a positional argument and --module <module...>
    // is variadic, so a version after the modules would be consumed by --module.
    [Fact]
    public void UnityInstallKeepsTheVersionBeforeTheModuleFlags()
    {
        var command = new UnityInstall
        {
            ExecutablePath = "fake-unity",
            Module = ["android", "webgl"],
            Version = "6000.0.0f1"
        };

        command.GetStartInfo(_host).Args.ShouldBe(new[]
        {
            "install", "6000.0.0f1", "--module", "android", "--module", "webgl"
        });
    }
}
