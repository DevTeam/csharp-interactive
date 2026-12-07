// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using System.Diagnostics;
using System.Text;
using HostApi;

internal class StartInfoFactory(
    ILog<StartInfoFactory> log,
    IEnvironment environment,
    IStartInfoDescription startInfoDescription,
    IHostEnvironment hostEnvironment) : IStartInfoFactory
{
    /// <summary>
    /// The encoding of the text that is written to the standard input of a child process.
    /// </summary>
    /// <remarks>
    /// It is the encoding a child process reads from a redirected stream by default, so a tool receives the same
    /// text whether the host writes it or a shell pipes it.
    /// </remarks>
    private static readonly Encoding InputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    public ProcessStartInfo Create(IStartInfo info, string? input = null)
    {        var workingDirectory = info.WorkingDirectory;
        var directory = workingDirectory;
        var description = startInfoDescription.GetDescription(info);
        log.Trace(() => [new Text($"Working directory: \"{directory}\".")], description);
        if (string.IsNullOrWhiteSpace(workingDirectory))
        {
            workingDirectory = environment.GetPath(SpecialFolder.Working);
            log.Trace(() => [new Text($"The working directory has been replaced with the directory \"{workingDirectory}\".")], description);
        }

        var outputEncoding = ProcessOutputEncoding.Resolve(hostEnvironment.GetEnvironmentVariable(ProcessOutputEncoding.OverrideVariableName));
        var startInfo = new ProcessStartInfo
        {
            FileName = info.ExecutablePath,
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            // Without an input the standard input is inherited: a tool that asks for a keyboard would see a closed
            // stream instead of the terminal and would fail or finish at once.
            RedirectStandardInput = input != null,
            StandardErrorEncoding = outputEncoding,
            StandardOutputEncoding = outputEncoding
        };

        if (input != null)
        {
            // The output encoding decodes only, so the input of the process needs its own encoding: UTF-8 is what
            // a child process reads from a redirected stream by default.
            startInfo.StandardInputEncoding = InputEncoding;
        }

        log.Trace(() => [new Text($"File name: \"{startInfo.FileName}\"."), Text.NewLine, new Text($"Output encoding: {outputEncoding.WebName} ({outputEncoding.CodePage}).")], description);

        foreach (var arg in info.Args)
        {
            startInfo.ArgumentList.Add(arg);
            log.Trace(() => [new Text($"Add the argument \"{arg}\".")], description);
        }

        foreach (var (name, value) in info.Vars)
        {
            startInfo.Environment[name] = value;
            log.Trace(() => [new Text($"Add the environment variable {name}={value}.")], description);
        }

        return startInfo;
    }
}