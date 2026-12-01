// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi;
using JetBrains.TeamCity.ServiceMessages.Write.Special;

/// <summary>
/// Shows messages as the TeamCity service messages.
/// </summary>
/// <remarks>
/// The build log keeps its own list of problems and warnings, so a message sent here is not shown to the user
/// at once in the sense of the console: the summary still lists it.
/// </remarks>
internal class TeamCityOutputSink(
    ITeamCityWriter teamCityWriter,
    ITeamCityLineFormatter lineFormatter) : IOutputSink
{
    public bool ShowsImmediately => false;

    public void Write(OutputMessage message)
    {
        switch (message.Level)
        {
            case OutputLevel.Error:
                teamCityWriter.WriteBuildProblem(
                    (message.ErrorId ?? new ErrorId("Unknown")).Id,
                    message.Text.ToSimpleString());
                break;

            case OutputLevel.Warning:
                teamCityWriter.WriteWarning(message.Text.ToSimpleString());
                break;

            default:
                teamCityWriter.WriteMessage(lineFormatter.Format(message.Text));
                break;
        }
    }
}
