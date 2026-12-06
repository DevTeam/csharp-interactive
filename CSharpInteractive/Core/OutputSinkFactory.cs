// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

/// <summary>
/// Creates the console sink, decorated by the sink of a continuous integration service that annotates problems.
/// </summary>
/// <remarks>
/// GitHub Actions and Azure DevOps show a file, a line and a code of an error next to the source of a pull request,
/// so their sinks turn a located message into a command of the build log. GitLab and TeamCity either do not have
/// such a command or receive their service messages through another channel, so they keep the console sink.
/// </remarks>
internal class OutputSinkFactory(ICISettings ciSettings) : IOutputSinkFactory
{
    public IOutputSink Create(IStdOut stdOut, IStdErr stdErr)
    {
        var consoleSink = new ConsoleOutputSink(stdOut, stdErr);
        return ciSettings.CIType switch
        {
            CIType.GitHubActions => new GitHubActionsOutputSink(stdOut, consoleSink),
            CIType.AzureDevOps => new AzureDevOpsOutputSink(stdOut, consoleSink),
            _ => consoleSink
        };
    }
}
