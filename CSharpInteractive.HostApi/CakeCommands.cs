// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace HostApi;
using Internal.Cake;

/// <summary>
/// Runs the Cake build script.
/// <p>
/// The <c>dotnet cake</c> command finds, compiles and runs the Cake script. The script path is the only positional argument, the options control Cake itself, and every other argument is passed to the script.
/// </p>
/// <p>
/// The script arguments are passed as <c>--name value</c> pairs. The target task is selected by the repeated <c>--target</c> option, so several targets run in the order they are given, for example <c>new Cake().WithTargets("Clean", "Build")</c>. The arguments that are not modelled explicitly are placed after all the other ones, so they are available to the script as well.
/// </p>
/// <br/><a href="https://cakebuild.net/docs/running-builds/configuration/">Cake configuration</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly are passed to the build script.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Targets">The name of the target task to run. The option is repeated for every target.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Help">Prints the help information. The alias <c>-h</c> is accepted by Cake.</param>
/// <param name="Bootstrap">Downloads and installs the modules defined by the <c>#module</c> directives, but does not run the build.</param>
/// <param name="SkipBootstrap">Skips the bootstrapping when running the build.</param>
/// <param name="Debug">Launches the script in the debug mode. The alias <c>-d</c> is accepted by Cake.</param>
/// <param name="Verbosity">The amount of the information to be displayed: <c>Quiet</c>, <c>Minimal</c>, <c>Normal</c>, <c>Verbose</c> or <c>Diagnostic</c>. When omitted, it is taken from the configuration, <c>Normal</c> by default. The alias <c>-v</c> is accepted by Cake.</param>
/// <param name="Description">Shows the description for each task. Cake also accepts the aliases <c>--descriptions</c>, <c>--showdescription</c> and <c>--showdescriptions</c>.</param>
/// <param name="Tree">Shows the task dependency tree. Cake also accepts the alias <c>--showtree</c>.</param>
/// <param name="DryRun">Performs a dry run. Cake also accepts the aliases <c>--noop</c> and <c>--whatif</c>.</param>
/// <param name="Exclusive">Executes the target task without any dependencies. The alias <c>-e</c> is accepted by Cake.</param>
/// <param name="ShowVersion">Displays the version information and exits. Cake also accepts the alias <c>--ver</c>.</param>
/// <param name="ShowInfo">Displays the additional information about Cake and exits.</param>
/// <param name="InvalidateScriptCache">Forces the script to be recompiled when the script caching is enabled.</param>
/// <param name="NoReport">Prevents the display of the summary report at the end of the Cake execution.</param>
/// <param name="Script">The Cake script to run, <c>build.cake</c> in the current directory by default.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record Cake(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Targets,
    bool? Help = null,
    bool? Bootstrap = null,
    bool? SkipBootstrap = null,
    bool? Debug = null,
    string Verbosity = "",
    bool? Description = null,
    bool? Tree = null,
    bool? DryRun = null,
    bool? Exclusive = null,
    bool? ShowVersion = null,
    bool? ShowInfo = null,
    bool? InvalidateScriptCache = null,
    bool? NoReport = null,
    string Script = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public Cake(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public Cake()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Targets.ToArgs("--target", ""));
        cmd = cmd.AddArgs(Verbosity.ToArgs("--verbosity", ""));
        cmd = cmd.AddBooleanArgs(
            ("--help", Help),
            ("--bootstrap", Bootstrap),
            ("--skip-bootstrap", SkipBootstrap),
            ("--debug", Debug),
            ("--description", Description),
            ("--tree", Tree),
            ("--dryrun", DryRun),
            ("--exclusive", Exclusive),
            ("--version", ShowVersion),
            ("--info", ShowInfo),
            ("--invalidate-script-cache", InvalidateScriptCache),
            ("--no-report", NoReport)
        );
        cmd = cmd.AddNotEmptyArgs(Script.ToArg());
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cake" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Runs the Cake build script.", ShortName);
}
