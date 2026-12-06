// ReSharper disable InconsistentNaming

namespace CSharpInteractive.Tests;

public class CISettingsTests
{
    private readonly Mock<IHostEnvironment> _hostEnvironment = new();
    private readonly Mock<IEnvironment> _environment = new();

    [Theory]
    [InlineData("Abc", "1", true)]
    [InlineData("Abc", null, true)]
    [InlineData("Abc", "  ", true)]
    [InlineData("Abc", "", true)]
    [InlineData(null, "1", true)]
    [InlineData("", "", false)]
    [InlineData("", "  ", false)]
    [InlineData("   ", "", false)]
    [InlineData("  ", "   ", false)]
    [InlineData("  ", null, false)]
    [InlineData(null, "  ", false)]
    [InlineData(null, null, false)]
    public void ShouldProvideIsUnderTeamCity(string? projectName, string? version, bool expectedIsUnderTeamCity)
    {
        // Given
        var settings = CreateInstance();
        _hostEnvironment.Setup(i => i.GetEnvironmentVariable("TEAMCITY_PROJECT_NAME")).Returns(projectName);
        _hostEnvironment.Setup(i => i.GetEnvironmentVariable("TEAMCITY_VERSION")).Returns(version);

        // When
        var actualIsUnderTeamCity = settings.CIType;

        // Then
        actualIsUnderTeamCity.ShouldBe(expectedIsUnderTeamCity ? CIType.TeamCity : CIType.Unknown);
    }

    [Theory]
    [InlineData("Abc", true)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData(null, false)]
    public void ShouldProvideIsGitLab(string? pipelineId, bool expectedIsUnderGitLab)
    {
        // Given
        var settings = CreateInstance();
        _hostEnvironment.Setup(i => i.GetEnvironmentVariable("CI_PIPELINE_ID")).Returns(pipelineId);

        // When
        var actualIsUnderGitLab = settings.CIType;

        // Then
        actualIsUnderGitLab.ShouldBe(expectedIsUnderGitLab ? CIType.GitLab : CIType.Unknown);
    }

    [Theory]
    [InlineData("Abc", true)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData(null, false)]
    public void ShouldProvideIsAzureDevOps(string? pipelineId, bool expectedIsUnderAzureDevOps)
    {
        // Given
        var settings = CreateInstance();
        _hostEnvironment.Setup(i => i.GetEnvironmentVariable("TF_BUILD")).Returns(pipelineId);

        // When
        var actualIsUnderAzureDevOps = settings.CIType;

        // Then
        actualIsUnderAzureDevOps.ShouldBe(expectedIsUnderAzureDevOps ? CIType.AzureDevOps : CIType.Unknown);
    }

    [Theory]
    [InlineData("true", true)]
    [InlineData("TRUE", true)]
    [InlineData(" true ", true)]
    [InlineData("false", false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData(null, false)]
    public void ShouldProvideIsGitHubActions(string? value, bool expectedIsUnderGitHubActions)
    {
        // Given
        var settings = CreateInstance();
        _hostEnvironment.Setup(i => i.GetEnvironmentVariable("GITHUB_ACTIONS")).Returns(value);

        // When
        var actualIsUnderGitHubActions = settings.CIType;

        // Then
        actualIsUnderGitHubActions.ShouldBe(expectedIsUnderGitHubActions ? CIType.GitHubActions : CIType.Unknown);
    }

    [Fact]
    public void ShouldPreferAzureDevOpsOverGitHubActions()
    {
        // Given
        var settings = CreateInstance();
        _hostEnvironment.Setup(i => i.GetEnvironmentVariable("TF_BUILD")).Returns("True");
        _hostEnvironment.Setup(i => i.GetEnvironmentVariable("GITHUB_ACTIONS")).Returns("true");

        // When
        var actualCIType = settings.CIType;

        // Then
        actualCIType.ShouldBe(CIType.AzureDevOps);
    }

    [Theory]
    [InlineData("Abc", "Abc")]
    [InlineData(null, "ROOT")]
    [InlineData("  ", "ROOT")]
    public void ShouldProvideFlowId(string? flowId, string expectedFlowId)
    {
        // Given
        var settings = CreateInstance();
        _hostEnvironment.Setup(i => i.GetEnvironmentVariable("TEAMCITY_PROCESS_FLOW_ID")).Returns(flowId);

        // When
        var actualFlowId = settings.FlowId;

        // Then
        actualFlowId.ShouldBe(expectedFlowId);
    }

    private CISettings CreateInstance() => new(_hostEnvironment.Object, _environment.Object);
}