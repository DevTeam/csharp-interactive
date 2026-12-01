// ReSharper disable ClassNeverInstantiated.Global
namespace CSharpInteractive.Core;

using JetBrains.TeamCity.ServiceMessages;
using JetBrains.TeamCity.ServiceMessages.Write.Special;
using Pure.DI;
using static Pure.DI.Tag;

/// <summary>
/// Serializes the TeamCity service messages with every other write to the standard streams.
/// </summary>
/// <remarks>
/// The writer takes the same <see cref="IOutputGate"/> as <see cref="Console"/> and <see cref="AnsiInOut"/>.
/// The gate is reentrant, so a service message that the underlying writer puts on the stream through the console
/// does not deadlock.
/// </remarks>
internal class SafeTeamCityWriter(
    [Tag(BaseTag)] ITeamCityWriter writer,
    IOutputGate outputGate) : ITeamCityWriter
{
    public ITeamCityWriter OpenBlock(string blockName) =>
        outputGate.Write(() => writer.OpenBlock(blockName));

    public ITeamCityWriter OpenFlow() =>
        outputGate.Write(writer.OpenFlow);

    public void WriteMessage(string text) =>
        outputGate.Write(() => writer.WriteMessage(text));

    public void WriteWarning(string text) =>
        outputGate.Write(() => writer.WriteWarning(text));

    public void WriteError(string text, string? errorDetails = null) =>
        outputGate.Write(() => writer.WriteError(text, errorDetails));

    public ITeamCityTestsSubWriter OpenTestSuite(string suiteName) =>
        outputGate.Write(() => writer.OpenTestSuite(suiteName));

    public ITeamCityTestWriter OpenTest(string testName) =>
        outputGate.Write(() => writer.OpenTest(testName));

    public ITeamCityWriter OpenCompilationBlock(string compilerName) =>
        outputGate.Write(() => writer.OpenCompilationBlock(compilerName));

    public void PublishArtifact(string rules) =>
        outputGate.Write(() => writer.PublishArtifact(rules));

    public void WriteBuildNumber(string buildNumber) =>
        outputGate.Write(() => writer.WriteBuildNumber(buildNumber));

    public void WriteBuildProblem(string identity, string description) =>
        outputGate.Write(() => writer.WriteBuildProblem(identity, description));

    public void WriteBuildParameter(string parameterName, string parameterValue) =>
        outputGate.Write(() => writer.WriteBuildParameter(parameterName, parameterValue));

    public void WriteBuildStatistics(string statisticsKey, string statisticsValue) =>
        outputGate.Write(() => writer.WriteBuildStatistics(statisticsKey, statisticsValue));

    public void Dispose() =>
        outputGate.Write(writer.Dispose);

    public void WriteRawMessage(IServiceMessage message) =>
        outputGate.Write(() => writer.WriteRawMessage(message));
}
