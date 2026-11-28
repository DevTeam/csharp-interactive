// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace HostApi;
using Internal.Pwsh;

/// <summary>
/// Runs the PowerShell script, the command text or the encoded command.
/// <p>
/// The <c>pwsh</c> command runs a PowerShell script file, a command text or a Base64-encoded command, and passes the remaining arguments to the script or to the command. The <c>FilePath</c>, the <c>Command</c> and the <c>CommandWithArgs</c> modes are mutually exclusive and are emitted last together with their arguments, because every later argument belongs to the script or to the command, for example <c>new PowerShell().WithFilePath("build.ps1").WithFileArguments("-Configuration", "Release")</c>.
/// </p>
/// <p>
/// The <c>Sta</c> and the <c>Mta</c> options are mutually exclusive, and so are <c>NoExit</c> and <c>NonInteractive</c>. This command line models <c>pwsh</c> 7.7.0; Windows PowerShell 5.1 has no <c>-Login</c>, <c>-ConfigurationFile</c>, <c>-CustomPipeName</c>, <c>-SettingsFile</c>, <c>-NoProfileLoadTime</c>, <c>-SSHServerMode</c> and <c>-WorkingDirectory</c> options, and its <c>-Version</c> takes a version number instead of being a switch.
/// </p>
/// <br/><a href="https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.core/about/about_pwsh">pwsh command line</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the modelled options and before the mode options, so the options that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Login">Starts PowerShell as a login shell on Linux and macOS, which is ignored on Windows. pwsh accepts the option only as the first argument.</param>
/// <param name="NoLogo">Hides the banner text at the startup of the interactive sessions.</param>
/// <param name="NoExit">Does not exit after running the startup commands.</param>
/// <param name="Sta">Starts PowerShell using a single-threaded apartment, which is the default and is available on Windows only.</param>
/// <param name="Mta">Starts PowerShell using a multi-threaded apartment, which is available on Windows only.</param>
/// <param name="NoProfile">Does not load the PowerShell profiles.</param>
/// <param name="NoProfileLoadTime">Hides the profile load time text shown at the startup when the load time exceeds 500 milliseconds.</param>
/// <param name="NonInteractive">Creates a session that should not require the user input, so the attempts to use the interactive features fail instead of hanging.</param>
/// <param name="Interactive">Presents an interactive prompt to the user.</param>
/// <param name="InputFormat">The format of the data sent to PowerShell: <c>Text</c> or <c>XML</c>, where <c>XML</c> is the serialized CLIXML format.</param>
/// <param name="OutputFormat">The format of the PowerShell output: <c>Text</c> or <c>XML</c>, where <c>XML</c> is the serialized CLIXML format.</param>
/// <param name="WindowStyle">The window style of the session: <c>Normal</c>, <c>Minimized</c>, <c>Maximized</c> or <c>Hidden</c>.</param>
/// <param name="ConfigurationName">The configuration endpoint in which PowerShell is run, for example a remoting endpoint registered on the local machine.</param>
/// <param name="ConfigurationFile">The path to the session configuration <c>.pssc</c> file applied to the PowerShell session.</param>
/// <param name="SettingsFile">Overrides the system-wide <c>powershell.config.json</c> settings file for the session.</param>
/// <param name="CustomPipeName">The name of the additional IPC server named pipe used for the debugging and the other cross-process communication.</param>
/// <param name="ExecutionPolicy">The default execution policy of the current session and of the sessions it starts: <c>Restricted</c>, <c>AllSigned</c>, <c>RemoteSigned</c>, <c>Unrestricted</c> or <c>Bypass</c>. It applies to Windows only.</param>
/// <param name="InitialWorkingDirectory">The initial working directory of the session, which is applied before the first command runs.</param>
/// <param name="EncodedCommand">The Base64-encoded UTF-16 string of the command to run, which avoids the complex nested quoting.</param>
/// <param name="ShowVersion">Displays the version of PowerShell, and the additional parameters are ignored.</param>
/// <param name="SSHServerMode">Runs PowerShell as an SSH subsystem. It is intended for the <c>sshd_config</c> only.</param>
/// <param name="Help">Displays the help for pwsh. The aliases <c>-?</c> and <c>/?</c> are accepted by pwsh.</param>
/// <param name="FilePath">The script file to run, <c>-</c> to read the command text from the standard input. Every argument that follows it is passed to the script.</param>
/// <param name="FileArguments">The arguments passed to the script file of the <c>FilePath</c> mode.</param>
/// <param name="Command">The command text, <c>-</c> to read the command text from the standard input, or a script block. Every argument that follows it is passed to the command.</param>
/// <param name="CommandArguments">The parameters of the <c>Command</c> mode, which follow the command text.</param>
/// <param name="CommandWithArgs">The command to run in the experimental mode, where the following arguments are exposed by the <c>$args</c> variable.</param>
/// <param name="CommandWithArgsArguments">The arguments of the <c>CommandWithArgs</c> mode, which are available in <c>$args</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PowerShell(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> FileArguments,
    IEnumerable<string> CommandArguments,
    IEnumerable<string> CommandWithArgsArguments,
    bool? Login = null,
    bool? NoLogo = null,
    bool? NoExit = null,
    bool? Sta = null,
    bool? Mta = null,
    bool? NoProfile = null,
    bool? NoProfileLoadTime = null,
    bool? NonInteractive = null,
    bool? Interactive = null,
    string InputFormat = "",
    string OutputFormat = "",
    string WindowStyle = "",
    string ConfigurationName = "",
    string ConfigurationFile = "",
    string SettingsFile = "",
    string CustomPipeName = "",
    string ExecutionPolicy = "",
    string InitialWorkingDirectory = "",
    string EncodedCommand = "",
    bool? ShowVersion = null,
    bool? SSHServerMode = null,
    bool? Help = null,
    string FilePath = "",
    string Command = "",
    string CommandWithArgs = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PowerShell(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PowerShell()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddBooleanArgs(("-Login", Login));
        cmd = cmd.AddArgs(InputFormat.ToArgs("-InputFormat", ""));
        cmd = cmd.AddArgs(OutputFormat.ToArgs("-OutputFormat", ""));
        cmd = cmd.AddArgs(WindowStyle.ToArgs("-WindowStyle", ""));
        cmd = cmd.AddArgs(ConfigurationName.ToArgs("-ConfigurationName", ""));
        cmd = cmd.AddArgs(ConfigurationFile.ToArgs("-ConfigurationFile", ""));
        cmd = cmd.AddArgs(SettingsFile.ToArgs("-SettingsFile", ""));
        cmd = cmd.AddArgs(CustomPipeName.ToArgs("-CustomPipeName", ""));
        cmd = cmd.AddArgs(ExecutionPolicy.ToArgs("-ExecutionPolicy", ""));
        cmd = cmd.AddArgs(InitialWorkingDirectory.ToArgs("-WorkingDirectory", ""));
        cmd = cmd.AddArgs(EncodedCommand.ToArgs("-EncodedCommand", ""));
        cmd = cmd.AddBooleanArgs(
            ("-NoLogo", NoLogo),
            ("-NoExit", NoExit),
            ("-STA", Sta),
            ("-MTA", Mta),
            ("-NoProfile", NoProfile),
            ("-NoProfileLoadTime", NoProfileLoadTime),
            ("-NonInteractive", NonInteractive),
            ("-Interactive", Interactive),
            ("-Version", ShowVersion),
            ("-SSHServerMode", SSHServerMode),
            ("-Help", Help)
        );
        // The unmodelled arguments follow the options, because the mode options must be the last ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        // Every argument after the mode option belongs to the mode, so its payload follows it as it is.
        cmd = cmd.AddTrailingArgs("-File", FilePath.ToArg(), FileArguments.ToArray());
        // Every argument after the mode option belongs to the mode, so its payload follows it as it is.
        cmd = cmd.AddTrailingArgs("-Command", Command.ToArg(), CommandArguments.ToArray());
        // Every argument after the mode option belongs to the mode, so its payload follows it as it is.
        cmd = cmd.AddTrailingArgs("-CommandWithArgs", CommandWithArgs.ToArg(), CommandWithArgsArguments.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "pwsh" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Runs the PowerShell script, the command text or the encoded command.", ShortName);
}
