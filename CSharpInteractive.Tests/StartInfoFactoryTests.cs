namespace CSharpInteractive.Tests;

public class StartInfoFactoryTests
{
    private readonly Mock<IEnvironment> _environment = new();
    private readonly Mock<IStartInfoDescription> _startInfoDescription = new();
    private readonly Mock<IHostEnvironment> _hostEnvironment = new();

    [Fact]
    public void ShouldCreateStartInfo()
    {
        // Given
        var instance = CreateInstance();

        // When
        var startInfo = instance.Create(new CommandLine("WhoAmI", "/Abc", "xyz").AddVars(("Var1", "Val1"), ("Var2", "Val2")).WithWorkingDirectory("Wd"));

        // Then
        startInfo.FileName.ShouldBe("WhoAmI");
        startInfo.ArgumentList.ShouldBe(new List<string> {"/Abc", "xyz"});
        startInfo.Environment["Var1"].ShouldBe("Val1");
        startInfo.Environment["Var2"].ShouldBe("Val2");
        startInfo.UseShellExecute.ShouldBeFalse();
        startInfo.CreateNoWindow.ShouldBeTrue();
        startInfo.RedirectStandardOutput.ShouldBeTrue();
        startInfo.RedirectStandardError.ShouldBeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ShouldReplaceWorkingDirectoryWhenEmpty(string workingDirectory)
    {
        // Given
        _environment.Setup(i => i.GetPath(SpecialFolder.Working)).Returns("WD");
        var instance = CreateInstance();

        // When
        var startInfo = instance.Create(new CommandLine("WhoAmI").WithWorkingDirectory(workingDirectory));

        // Then
        startInfo.WorkingDirectory.ShouldBe("WD");
    }

    [Fact]
    public void ShouldNotForceUtf8ForChildProcessOutput()
    {
        // Given
        var instance = CreateInstance();

        // When
        var startInfo = instance.Create(new CommandLine("WhoAmI"));

        // Then
        startInfo.StandardOutputEncoding.ShouldBeSameAs(startInfo.StandardErrorEncoding);
        // The console tools of Windows write the OEM code page, so a forced UTF-8 turns their Cyrillic into '????'.
        startInfo.StandardOutputEncoding.ShouldNotBe(System.Text.Encoding.UTF8);
        startInfo.StandardOutputEncoding.ShouldBeOfType<AutoDetectEncoding>();    }

    [Theory]
    [InlineData("utf-8")]
    [InlineData("UTF8")]
    [InlineData("65001")]
    public void ShouldUseUtf8WhenOverridden(string overrideValue)
    {
        // Given
        _hostEnvironment.Setup(i => i.GetEnvironmentVariable(ProcessOutputEncoding.OverrideVariableName)).Returns(overrideValue);
        var instance = CreateInstance();

        // When
        var startInfo = instance.Create(new CommandLine("WhoAmI"));

        // Then
        startInfo.StandardOutputEncoding!.WebName.ShouldBe(System.Text.Encoding.UTF8.WebName);
        startInfo.StandardErrorEncoding!.WebName.ShouldBe(System.Text.Encoding.UTF8.WebName);
    }

    [Fact]
    public void ShouldFallBackToAutoDetectWhenOverrideIsUnknown()
    {
        // Given
        _hostEnvironment.Setup(i => i.GetEnvironmentVariable(ProcessOutputEncoding.OverrideVariableName)).Returns("unknown-encoding");
        var instance = CreateInstance();

        // When
        var startInfo = instance.Create(new CommandLine("WhoAmI"));

        // Then
        startInfo.StandardOutputEncoding.ShouldBeOfType<AutoDetectEncoding>();
    }

    [Fact]
    public void ShouldRedirectInputOnlyWhenItIsGiven()
    {
        // Given
        // A tool that asks for a keyboard must keep the inherited streams, so the input is redirected only for the input that is written.
        var instance = CreateInstance();

        // When
        var inherited = instance.Create(new CommandLine("WhoAmI"));
        var redirected = instance.Create(new CommandLine("WhoAmI"), "text");

        // Then
        inherited.RedirectStandardInput.ShouldBeFalse();
        redirected.RedirectStandardInput.ShouldBeTrue();
        redirected.StandardInputEncoding.ShouldNotBeNull();
    }

    private StartInfoFactory CreateInstance() =>
        new(Mock.Of<ILog<StartInfoFactory>>(),
            _environment.Object,
            _startInfoDescription.Object,
            _hostEnvironment.Object);
}
