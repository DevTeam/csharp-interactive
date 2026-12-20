namespace CSharpInteractive.Tests;

using HostApi;

public class AddReferenceCommandRunnerTests
{
    private readonly Mock<ILog<AddReferenceCommandRunner>> _log = new();
    private readonly Mock<IProjectReferenceResolver> _projectReferenceResolver = new();
    private readonly Mock<IReferenceRegistry> _referenceRegistry = new();
    private readonly Mock<IFileSystem> _fileSystem = new();
    private readonly Mock<IEnvironment> _environment = new();
    private readonly List<Text> _errors = [];

    public AddReferenceCommandRunnerTests()
    {
        _log.Setup(i => i.Error(It.IsAny<ErrorId>(), It.IsAny<Text[]>())).Callback<ErrorId, Text[]>((_, text) => _errors.AddRange(text));
        _environment.Setup(i => i.GetPath(SpecialFolder.Working)).Returns("wd");
        _environment.Setup(i => i.GetPath(SpecialFolder.Script)).Returns("sc");
    }

    [Fact]
    public void ShouldRegisterLocalAssembly()
    {
        // Given
        var runner = CreateInstance();
        var command = new AddReferenceCommand("Abc.dll");
        _fileSystem.Setup(i => i.IsPathRooted("Abc.dll")).Returns(false);
        _fileSystem.Setup(i => i.IsFileExist(Path.Combine("wd", "Abc.dll"))).Returns(true);
        var description = "wd/Abc.dll";
        _referenceRegistry.Setup(i => i.TryRegisterAssembly(Path.Combine("wd", "Abc.dll"), out description)).Returns(true);

        // When
        var result = runner.TryRun(command);

        // Then
        result.ShouldBe(new CommandResult(command, true));
        _referenceRegistry.Verify(i => i.TrackReference("Abc.dll", "wd/Abc.dll"));
        _errors.ShouldBeEmpty();
    }

    [Fact]
    public void ShouldResolveProjectThroughMsBuild()
    {
        // Given
        var runner = CreateInstance();
        var command = new AddReferenceCommand("Abc.csproj");
        _fileSystem.Setup(i => i.IsPathRooted("Abc.csproj")).Returns(false);
        _fileSystem.Setup(i => i.IsFileExist(Path.Combine("wd", "Abc.csproj"))).Returns(true);
        var assemblyPath = "wd/bin/Abc.dll";
        _projectReferenceResolver.Setup(i => i.TryResolve(Path.Combine("wd", "Abc.csproj"), out assemblyPath)).Returns(true);
        var description = assemblyPath;
        _referenceRegistry.Setup(i => i.TryRegisterAssembly(assemblyPath, out description)).Returns(true);

        // When
        var result = runner.TryRun(command);

        // Then
        result.ShouldBe(new CommandResult(command, true));
        _referenceRegistry.Verify(i => i.TrackReference("Abc.csproj", assemblyPath));
    }

    [Fact]
    public void ShouldFailWhenReferenceWasNotFound()
    {
        // Given
        var runner = CreateInstance();
        var command = new AddReferenceCommand("Abc.dll");
        _fileSystem.Setup(i => i.IsPathRooted("Abc.dll")).Returns(false);
        _fileSystem.Setup(i => i.IsFileExist(It.IsAny<string>())).Returns(false);

        // When
        var result = runner.TryRun(command);

        // Then
        result.ShouldBe(new CommandResult(command, false));
        _errors.Count.ShouldNotBe(0);
    }

    [Fact]
    public void ShouldFailWhenProjectCannotBeResolved()
    {
        // Given
        var runner = CreateInstance();
        var command = new AddReferenceCommand("Abc.csproj");
        _fileSystem.Setup(i => i.IsPathRooted("Abc.csproj")).Returns(false);
        _fileSystem.Setup(i => i.IsFileExist(Path.Combine("wd", "Abc.csproj"))).Returns(true);
        var assemblyPath = string.Empty;
        _projectReferenceResolver.Setup(i => i.TryResolve(Path.Combine("wd", "Abc.csproj"), out assemblyPath)).Returns(false);

        // When
        var result = runner.TryRun(command);

        // Then
        result.ShouldBe(new CommandResult(command, false));
    }

    [Fact]
    public void ShouldSkipOtherCommand()
    {
        // Given
        var runner = CreateInstance();

        // When
        var result = runner.TryRun(HelpCommand.Shared);

        // Then
        result.Success.ShouldBeNull();
    }

    private AddReferenceCommandRunner CreateInstance() =>
        new(_log.Object, _projectReferenceResolver.Object, _referenceRegistry.Object, _fileSystem.Object, _environment.Object);
}
