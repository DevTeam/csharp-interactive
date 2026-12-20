namespace CSharpInteractive.Tests;

using HostApi;

public class ProjectReferenceResolverTests
{
    private readonly Mock<ILog<ProjectReferenceResolver>> _log = new();
    private readonly Mock<ICommandLineRunner> _commandLineRunner = new();
    private readonly Mock<IDotNetEnvironment> _dotNetEnvironment = new();
    private readonly Mock<IFileSystem> _fileSystem = new();
    private readonly List<Text> _errors = [];

    public ProjectReferenceResolverTests()
    {
        _log.Setup(i => i.Error(It.IsAny<ErrorId>(), It.IsAny<Text[]>())).Callback<ErrorId, Text[]>((_, text) => _errors.AddRange(text));
        _dotNetEnvironment.SetupGet(i => i.Path).Returns("dotnet");
    }

    [Fact]
    public void ShouldResolveSingleTargetProject()
    {
        // Given
        var resolver = CreateInstance();
        SetupOutput("""
                    {
                      "Properties": {
                        "TargetPath": "bin/Abc.dll",
                        "TargetFrameworks": ""
                      }
                    }
                    """);
        _fileSystem.Setup(i => i.IsFileExist(Path.GetFullPath("bin/Abc.dll"))).Returns(true);

        // When
        var actualResult = resolver.TryResolve("Abc.csproj", out var assemblyPath);

        // Then
        actualResult.ShouldBeTrue();
        assemblyPath.ShouldBe(Path.GetFullPath("bin/Abc.dll"));
    }

    [Fact]
    public void ShouldSelectTargetFrameworkOfTheHost()
    {
        // Given
        var resolver = CreateInstance(".NETCoreApp,Version=v11.0");
        _commandLineRunner
            .SetupSequence(i => i.Run(It.IsAny<ICommandLine>(), It.IsAny<Action<Output>?>(), It.IsAny<TimeSpan>(), It.IsAny<string?>()))
            .Returns(CreateResult("""
                                  {
                                    "Properties": {
                                      "TargetPath": "",
                                      "TargetFrameworks": "net8.0;net11.0"
                                    }
                                  }
                                  """))
            .Returns(CreateResult(Path.GetFullPath("bin/Abc.dll")));
        _fileSystem.Setup(i => i.IsFileExist(Path.GetFullPath("bin/Abc.dll"))).Returns(true);

        // When
        var actualResult = resolver.TryResolve("Abc.csproj", out var assemblyPath);

        // Then
        actualResult.ShouldBeTrue();
        assemblyPath.ShouldBe(Path.GetFullPath("bin/Abc.dll"));
        _commandLineRunner.Verify(i => i.Run(
            It.Is<CommandLine>(c => c.Args.Contains("-p:TargetFramework=net11.0")),
            It.IsAny<Action<Output>?>(),
            It.IsAny<TimeSpan>(),
            It.IsAny<string?>()), Times.Once);
    }

    [Fact]
    public void ShouldFailWhenTargetPathIsEmpty()
    {
        // Given
        var resolver = CreateInstance();
        SetupOutput("""
                    {
                      "Properties": {
                        "TargetPath": "",
                        "TargetFrameworks": ""
                      }
                    }
                    """);

        // When
        var actualResult = resolver.TryResolve("Abc.csproj", out _);

        // Then
        actualResult.ShouldBeFalse();
        _errors.Count.ShouldNotBe(0);
    }

    [Fact]
    public void ShouldFailWhenAssemblyDoesNotExist()
    {
        // Given
        var resolver = CreateInstance();
        SetupOutput("""
                    {
                      "Properties": {
                        "TargetPath": "bin/Abc.dll",
                        "TargetFrameworks": ""
                      }
                    }
                    """);
        _fileSystem.Setup(i => i.IsFileExist(Path.GetFullPath("bin/Abc.dll"))).Returns(false);

        // When
        var actualResult = resolver.TryResolve("Abc.csproj", out _);

        // Then
        actualResult.ShouldBeFalse();
        _errors.Count.ShouldNotBe(0);
    }

    private void SetupOutput(string output) =>
        _commandLineRunner
            .Setup(i => i.Run(It.IsAny<ICommandLine>(), It.IsAny<Action<Output>?>(), It.IsAny<TimeSpan>(), It.IsAny<string?>()))
            .Returns(CreateResult(output));

    private static ICommandLineResult CreateResult(string output)
    {
        var result = new Mock<ICommandLineResult>();
        result.SetupGet(i => i.ExitCode).Returns(0);
        result.SetupGet(i => i.Error).Returns((Exception?)null);
        result.SetupGet(i => i.Output).Returns(new CommandOutput(output.Split(System.Environment.NewLine), []));
        return result.Object;
    }

    private ProjectReferenceResolver CreateInstance(string targetFrameworkMoniker = ".NETCoreApp,Version=v11.0") =>
        new(_log.Object, _commandLineRunner.Object, _dotNetEnvironment.Object, _fileSystem.Object, targetFrameworkMoniker);
}
