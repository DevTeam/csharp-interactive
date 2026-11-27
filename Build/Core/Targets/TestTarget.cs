namespace Build.Core.Targets;

using HostApi;
using static Tools;

internal sealed class TestTarget(BuildSettings settings) : ITarget<int>
{
    private readonly Lazy<bool> _skip = new(() => bool.Parse(GetProperty("skipTests", "false")));

    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        await RunUnitAsync(cancellationToken);
        await RunIntegrationAsync(cancellationToken);
        return 0;
    }

    public async Task RunUnitAsync(CancellationToken cancellationToken)
    {
        if (_skip.Value)
        {
            Warning("The test was skipped.");
            return;
        }

        await RunAsync("Integration!=true&Docker!=true", false, cancellationToken);
    }

    public async Task RunIntegrationAsync(CancellationToken cancellationToken)
    {
        if (_skip.Value)
        {
            return;
        }

        var integrationTests = bool.Parse(GetProperty("integrationTests", CI.ToString()));
        var dockerLinuxTests = await HasLinuxDockerAsync(cancellationToken);
        if (!dockerLinuxTests)
        {
            Warning("Linux Docker is unavailable. Docker tests are skipped.");
        }

        if (integrationTests || dockerLinuxTests)
        {
            var logicOp = integrationTests && dockerLinuxTests ? "|" : "&";
            await RunAsync($"Integration={integrationTests}{logicOp}Docker={dockerLinuxTests}", true, cancellationToken);
        }
    }

    private async Task RunAsync(string filter, bool integration, CancellationToken cancellationToken)
    {
        var test = new DotNetTest()
            .WithProject(Path.Combine(settings.SolutionDirectory, "CSharpInteractive.Tests", "CSharpInteractive.Tests.csproj"))
            .WithConfiguration(settings.Configuration)
            .WithProps(settings.BuildProperties)
            .WithFilter(filter);
        if (integration)
        {
            test = test.AddProps(("TestTfmsInParallel", "false"));
        }

        (await test.BuildAsync(cancellationToken: cancellationToken))
            .EnsureSuccess(result => result is { ExitCode: 0, Summary.FailedTests: 0 });
    }
}
