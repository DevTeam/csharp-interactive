// ReSharper disable InconsistentNaming

namespace CSharpInteractive.Tests;

public class OutputSinkFactoryTests
{
    private readonly Mock<ICISettings> _settings = new();
    private readonly Mock<IStdOut> _stdOut = new();
    private readonly Mock<IStdErr> _stdErr = new();

    [Fact]
    public void ShouldAnnotateInGitHubActions()
    {
        // When
        var actual = CreateSink(CIType.GitHubActions);

        // Then
        actual.ShouldBeOfType<GitHubActionsOutputSink>();
    }

    [Fact]
    public void ShouldAnnotateInAzureDevOps()
    {
        // When
        var actual = CreateSink(CIType.AzureDevOps);

        // Then
        actual.ShouldBeOfType<AzureDevOpsOutputSink>();
    }

    [Fact]
    public void ShouldUseTheConsoleSinkInTeamCity()
    {
        // When
        var actual = CreateSink(CIType.TeamCity);

        // Then
        actual.ShouldBeOfType<ConsoleOutputSink>();
    }

    [Fact]
    public void ShouldUseTheConsoleSinkInGitLab()
    {
        // When
        var actual = CreateSink(CIType.GitLab);

        // Then
        actual.ShouldBeOfType<ConsoleOutputSink>();
    }

    [Fact]
    public void ShouldUseTheConsoleSinkWithoutCI()
    {
        // When
        var actual = CreateSink(CIType.Unknown);

        // Then
        actual.ShouldBeOfType<ConsoleOutputSink>();
    }

    [Fact]
    public void ShouldWriteAnErrorOfAGitHubActionThroughTheWorkflowCommand()
    {
        // Given
        var sink = CreateSink(CIType.GitHubActions);

        // When
        sink.Write(OutputMessage.Error(
            new ErrorId("id"),
            OutputCategory.Host,
            [new Text("err")],
            new SourceLocation("a.cs", 1)));

        // Then
        _stdOut.Verify(i => i.WriteLine(It.Is<Text[]>(text => text.ToSimpleString().StartsWith("::error ", StringComparison.Ordinal))));
        _stdErr.Verify(i => i.WriteLine(It.IsAny<Text[]>()), Times.Never);
    }

    private IOutputSink CreateSink(CIType ciType)
    {
        _settings.SetupGet(i => i.CIType).Returns(ciType);
        return new OutputSinkFactory(_settings.Object).Create(_stdOut.Object, _stdErr.Object);
    }
}
