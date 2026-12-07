// ReSharper disable StringLiteralTypo

namespace CSharpInteractive.Tests.Integration;

using System.Diagnostics;
using Core;
using Microsoft.Extensions.DependencyInjection;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
public class CommandLineTests
{
    [Fact]
    public void ShouldRun()
    {
        // Given
        var events = new List<Output>();

        // When
        var result = GetService<ICommandLineRunner>().Run(DotNetScript.Create("WriteLine(\"Hello\");"), events.Add);

        // Then
        var exitCode = result.ExitCode;
        exitCode.HasValue.ShouldBeTrue();
        exitCode.ShouldBe(0);
        events.Any(i => i.IsError).ShouldBeFalse();
        events.Any(i => !i.IsError && i.Line.Contains("Hello")).ShouldBeTrue();
    }

    [Fact]
    public void ShouldRunWithEnvironmentVariable()
    {
        // Given
        var events = new List<Output>();

        // When
        var result = GetService<ICommandLineRunner>().Run(
            DotNetScript.Create("WriteLine(\"VAL=\" + System.Environment.GetEnvironmentVariable(\"ABC\"));").AddVars(("ABC", "123")),
            events.Add);

        // Then
        var exitCode = result.ExitCode;
        exitCode.HasValue.ShouldBeTrue();
        exitCode.ShouldBe(0);
        events.Any(i => i.IsError).ShouldBeFalse();
        events.Any(i => !i.IsError && i.Line.Contains("VAL=123")).ShouldBeTrue();
    }

    [Fact]
    public Task ShouldRunUsingTimeout() =>
        ShouldStopChildProcess(cancel: false);

    [Fact]
    public async Task ShouldRunAsync()
    {
        // Given
        var events = new List<Output>();

        // When
        var result = await GetService<ICommandLineRunner>().RunAsync(DotNetScript.Create("WriteLine(\"Hello\");"), events.Add);

        // Then
        var exitCode = result.ExitCode;
        exitCode.HasValue.ShouldBeTrue();
        exitCode.ShouldBe(0);
        events.Any(i => i.IsError).ShouldBeFalse();
        events.Any(i => !i.IsError && i.Line.Contains("Hello")).ShouldBeTrue();
    }

    [Fact]
    public Task ShouldRunAsyncUsingCancellationToken() =>
        ShouldStopChildProcess(cancel: true);

    [Fact]
    public void ShouldCollectOutputWithoutHandler()
    {
        // Given
        // A command line that is run for its result alone must not need a handler to read what it has printed.
        var command = DotNetScript.Create("Console.WriteLine(\"Hello\");", "Console.Error.WriteLine(\"Oops\");");

        // When
        var result = GetService<ICommandLineRunner>().Run(command);

        // Then
        result.ExitCode.ShouldBe(0);
        result.Output.StdOut.ShouldContain("Hello");
        result.Output.StdErr.ShouldContain("Oops");
        result.Output.DroppedStdOutLines.ShouldBe(0);
        result.Output.DroppedStdErrLines.ShouldBe(0);
    }

    [Fact]
    public async Task ShouldCollectOutputOfBuild()
    {
        // Given
        var command = DotNetScript.Create("WriteLine(\"Hello\");");

        // When
        var result = await GetService<IBuildRunner>().BuildAsync(command);

        // Then
        result.ExitCode.ShouldBe(0);
        result.Output.StdOut.ShouldContain("Hello");
    }

    [Fact]
    public void ShouldWriteInputToTheStandardInputOfTheProcess()
    {
        // Given
        // A tool like `docker login --password-stdin` reads its secret from the input instead of the arguments.
        var command = DotNetScript.Create("WriteLine(System.Console.In.ReadToEnd());");

        // When
        var result = GetService<ICommandLineRunner>().Run(command, input: "Hello");

        // Then
        result.ExitCode.ShouldBe(0);
        result.Output.StdOut.ShouldContain("Hello");
    }

    private static async Task ShouldStopChildProcess(bool cancel)
    {
        const string childPidPrefix = "CHILD_PID=";
        var commandTimeout = TimeSpan.FromSeconds(10);
        var command = OperatingSystem.IsWindows()
            ? new CommandLine(
                Path.Combine(System.Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe"),
                "-NoProfile", "-NonInteractive", "-Command", $$"""
                $child = Start-Process "$env:SystemRoot\System32\PING.EXE" -ArgumentList '-n', '121', '127.0.0.1' -NoNewWindow -PassThru
                [Console]::WriteLine('{{childPidPrefix}}' + $child.Id)
                $child.WaitForExit()
                """)
            : new CommandLine("/bin/sh", "-c", $$"""
                sleep 120 &
                child=$!
                printf '{{childPidPrefix}}%s\n' "$child"
                wait "$child"
                """);
        using var cancellationTokenSource = new CancellationTokenSource();
        var childStarted = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var runner = GetService<ICommandLineRunner>();
        var run = cancel
            ? runner.RunAsync(command, OnOutput, cancellationTokenSource.Token)
            : Task.Run(() => runner.Run(command, OnOutput, commandTimeout));

        Process? child = null;
        try
        {
            await Task.WhenAny(run, childStarted.Task).WaitAsync(TimeSpan.FromSeconds(30));
            childStarted.Task.IsCompletedSuccessfully.ShouldBeTrue("the child must start before the command ends");
            child = Process.GetProcessById(await childStarted.Task);
            child.HasExited.ShouldBeFalse();

            if (cancel)
            {
                cancellationTokenSource.Cancel();
            }

            var result = await run.WaitAsync(TimeSpan.FromSeconds(30));
            result.State.ShouldBe(ProcessState.Canceled);
            result.ExitCode.ShouldBeNull();
            if (!cancel)
            {
                result.ElapsedMilliseconds.ShouldBeGreaterThanOrEqualTo((long)commandTimeout.TotalMilliseconds);
            }

            using var exitDeadline = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            await child.WaitForExitAsync(exitDeadline.Token);
            child.HasExited.ShouldBeTrue($"child process {child.Id} should exit after the command is canceled");
        }
        finally
        {
            cancellationTokenSource.Cancel();
            using (child)
            {
                if (child is { HasExited: false })
                {
                    child.Kill();
                }
            }
        }

        void OnOutput(Output output)
        {
            if (!output.IsError && output.Line.StartsWith(childPidPrefix, StringComparison.Ordinal)
                && int.TryParse(output.Line.AsSpan(childPidPrefix.Length), out var pid))
            {
                childStarted.TrySetResult(pid);
            }
        }
    }

    private static T GetService<T>() => Composition.Shared.Root.GetService<T>()!;
}
