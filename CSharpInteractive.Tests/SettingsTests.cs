namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;

[SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments")]
public class SettingsTests
{
    private readonly Mock<IEnvironment> _environment = new();
    private readonly Mock<ICommandLineParser> _commandLineParser = new();
    private readonly ICodeSource _consoleCodeSource = Mock.Of<ICodeSource>();
    private readonly Mock<Func<string, ICodeSource>> _fileCodeSourceFactory = new();

    [Fact]
    public void ShouldProvideSettingsWhenScriptMode()
    {
        // Given
        var settings = CreateInstance(RunningMode.Tool);
        var codeSource = Mock.Of<ICodeSource>();
        _fileCodeSourceFactory.Setup(i => i("myScript")).Returns(codeSource);

        // When
        _environment.Setup(i => i.GetCommandLineArgs()).Returns(["arg0", "arg1", "arg2"]);
        _commandLineParser.Setup(i => i.Parse(new[] {"arg1", "arg2"}, CommandLineArgumentType.ScriptFile)).Returns(
        [
            new CommandLineArgument(CommandLineArgumentType.Version),
            new CommandLineArgument(CommandLineArgumentType.NuGetSource, "Src1"),
            new CommandLineArgument(CommandLineArgumentType.ScriptFile, "myScript"),
            new CommandLineArgument(CommandLineArgumentType.ScriptArgument, "Arg1"),
            new CommandLineArgument(CommandLineArgumentType.NuGetSource, "Src2"),
            new CommandLineArgument(CommandLineArgumentType.ScriptArgument, "Arg2"),
            new CommandLineArgument(CommandLineArgumentType.Report, "report.json"),
            new CommandLineArgument(CommandLineArgumentType.Log, "build.log")
        ]);

        // Then
        settings.VerbosityLevel.ShouldBe(VerbosityLevel.Normal);
        settings.InteractionMode.ShouldBe(InteractionMode.NonInteractive);
        settings.ShowVersionAndExit.ShouldBeTrue();
        settings.CodeSources.ToArray().ShouldBe([codeSource]);
        settings.NuGetSources.ToArray().ShouldBe(["Src1", "Src2"]);
        settings.ScriptArguments.ToArray().ShouldBe(["Arg1", "Arg2"]);
        settings.ReportPath.ShouldBe("report.json");
        settings.LogPath.ShouldBe("build.log");
    }

    [Fact]
    public void ShouldProvideSettingsWhenApplication()
    {
        // Given
        var settings = CreateInstance(RunningMode.Application);
        var codeSource = Mock.Of<ICodeSource>();
        _fileCodeSourceFactory.Setup(i => i("myScript")).Returns(codeSource);

        // When
        _environment.Setup(i => i.GetCommandLineArgs()).Returns(["arg0", "arg1", "arg2"]);
        _commandLineParser.Setup(i => i.Parse(new[] {"arg1", "arg2"}, CommandLineArgumentType.ScriptArgument)).Returns(
        [
            new CommandLineArgument(CommandLineArgumentType.Version),
            new CommandLineArgument(CommandLineArgumentType.NuGetSource, "Src1"),
            new CommandLineArgument(CommandLineArgumentType.ScriptArgument, "Arg1"),
            new CommandLineArgument(CommandLineArgumentType.NuGetSource, "Src2"),
            new CommandLineArgument(CommandLineArgumentType.ScriptArgument, "Arg2")
        ]);

        // Then
        settings.VerbosityLevel.ShouldBe(VerbosityLevel.Normal);
        settings.InteractionMode.ShouldBe(InteractionMode.NonInteractive);
        settings.ShowVersionAndExit.ShouldBeTrue();
        settings.CodeSources.ShouldBeEmpty();
        settings.NuGetSources.ToArray().ShouldBe(["Src1", "Src2"]);
        settings.ScriptArguments.ToArray().ShouldBe(["Arg1", "Arg2"]);
        settings.ReportPath.ShouldBeEmpty();
        settings.LogPath.ShouldBeEmpty();
    }

    [Fact]
    public void ShouldProvideSettingsWhenInteractiveMode()
    {
        // Given
        var settings = CreateInstance(RunningMode.Tool);

        // When
        _environment.Setup(i => i.GetCommandLineArgs()).Returns(["arg0"]);

        // Then
        settings.VerbosityLevel.ShouldBe(VerbosityLevel.Quiet);
        settings.InteractionMode.ShouldBe(InteractionMode.Interactive);
        settings.CodeSources.ToArray().ShouldBe([_consoleCodeSource]);
        settings.ReportPath.ShouldBeEmpty();
        settings.LogPath.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("Quiet", VerbosityLevel.Quiet)]
    [InlineData("normal", VerbosityLevel.Normal)]
    [InlineData("DIAGNOSTIC", VerbosityLevel.Diagnostic)]
    [InlineData(" D ", VerbosityLevel.Diagnostic)]
    [InlineData("q", VerbosityLevel.Quiet)]
    internal void ShouldTakeVerbosityOfScriptRunFromTheCommandLine(string value, VerbosityLevel expected)
    {
        // Given
        var settings = CreateInstance(RunningMode.Tool);

        // When
        _environment.Setup(i => i.GetCommandLineArgs()).Returns(["arg0", "script.csx"]);
        _commandLineParser.Setup(i => i.Parse(It.IsAny<IEnumerable<string>>(), It.IsAny<CommandLineArgumentType>())).Returns(
        [
            new CommandLineArgument(CommandLineArgumentType.ScriptFile, "script.csx"),
            new CommandLineArgument(CommandLineArgumentType.Verbosity, value)
        ]);

        // Then
        settings.VerbosityLevel.ShouldBe(expected);
    }

    [Fact]
    public void ShouldKeepDefaultVerbosityWhenTheCommandLineValueIsUnknown()
    {
        // Given
        // A misprint in the level must not stop a run, so the default level of the mode applies.
        var settings = CreateInstance(RunningMode.Tool);

        // When
        _environment.Setup(i => i.GetCommandLineArgs()).Returns(["arg0", "script.csx"]);
        _commandLineParser.Setup(i => i.Parse(It.IsAny<IEnumerable<string>>(), It.IsAny<CommandLineArgumentType>())).Returns(
        [
            new CommandLineArgument(CommandLineArgumentType.ScriptFile, "script.csx"),
            new CommandLineArgument(CommandLineArgumentType.Verbosity, "verbose")]);

        // Then
        settings.VerbosityLevel.ShouldBe(VerbosityLevel.Normal);
    }

    private Settings CreateInstance(RunningMode runningMode) =>
        new(runningMode, _environment.Object, _commandLineParser.Object, _consoleCodeSource, _fileCodeSourceFactory.Object);
}