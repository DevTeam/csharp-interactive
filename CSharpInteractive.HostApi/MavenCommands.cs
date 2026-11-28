// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace HostApi;
using Internal.Mvn;

/// <summary>
/// Runs an Apache Maven build.
/// <p>
/// The <c>mvn</c> tool parses its options first and then executes the goals and the lifecycle phases in the order they are given, for example <c>mvn clean verify</c>. The options are placed before the goals, so the reactor and the build behavior are set by the command line rather than by the POM files.
/// </p>
/// <br/><a href="https://maven.apache.org/ref/3.9.15/maven-embedder/cli.html">Maven CLI options</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the modelled options and before the goals, so the options and the goals that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ActivateProfiles">The comma-delimited list of the profiles to activate. The option is repeated for every value.</param>
/// <param name="Projects">The comma-delimited list of the reactor projects to build instead of all the projects, given by <c>[groupId]:artifactId</c> or by the relative path. The option is repeated for every value.</param>
/// <param name="Properties">Define a user property in the format <c>name=value</c>.</param>
/// <param name="Goals">The goals or the lifecycle phases to execute, in the order they are given, for example <c>clean</c> and <c>verify</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="File">The alternate POM file, or the directory that contains <c>pom.xml</c>.</param>
/// <param name="Settings">The alternate path for the user settings file.</param>
/// <param name="GlobalSettings">The alternate path for the global settings file.</param>
/// <param name="Toolchains">The alternate path for the user toolchains file.</param>
/// <param name="GlobalToolchains">The alternate path for the global toolchains file.</param>
/// <param name="Offline">Work offline.</param>
/// <param name="Quiet">Quiet output, only show the errors.</param>
/// <param name="Debug">Produce the execution debug output.</param>
/// <param name="Errors">Produce the execution error messages.</param>
/// <param name="NonRecursive">Do not recurse into the sub-projects.</param>
/// <param name="UpdateSnapshots">Check for the missing releases and the updated snapshots on the remote repositories.</param>
/// <param name="NoSnapshotUpdates">Suppress the <c>SNAPSHOT</c> updates.</param>
/// <param name="NoTransferProgress">Do not display the transfer progress when downloading or uploading.</param>
/// <param name="BatchMode">Run in the non-interactive batch mode, which also disables the output color.</param>
/// <param name="ShowVersion">Display the version information without stopping the build.</param>
/// <param name="Version">Display the version information and stop.</param>
/// <param name="Help">Display the help information.</param>
/// <param name="LogFile">The log file to write all the build output to, which disables the output color.</param>
/// <param name="Threads">The thread count, for example <c>4</c>, or <c>2C</c> and <c>2.5C</c> where <c>C</c> is the number of the processor cores multiplied by the given value.</param>
/// <param name="Builder">The id of the build strategy to use, for example <c>multithreaded</c> or <c>smart</c>.</param>
/// <param name="AlsoMake">When the project list is specified, also build the projects the list requires.</param>
/// <param name="AlsoMakeDependents">When the project list is specified, also build the projects that depend on the projects in the list.</param>
/// <param name="ResumeFrom">Resume the reactor from the specified project.</param>
/// <param name="FailAtEnd">Fail the build only at the end, so that all the non-impacted builds continue.</param>
/// <param name="FailFast">Stop at the first failure in the reactorized builds.</param>
/// <param name="FailNever">Never fail the build, whatever the project result is.</param>
/// <param name="StrictChecksums">Fail the build when the checksums do not match.</param>
/// <param name="LaxChecksums">Warn when the checksums do not match.</param>
/// <param name="IgnoreTransitiveRepositories">Ignore the remote repositories introduced by the transitive dependencies.</param>
/// <param name="Color">The color mode of the output: <c>auto</c>, <c>always</c> or <c>never</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record Maven(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> ActivateProfiles,
    IEnumerable<string> Projects,
    IEnumerable<string> Properties,
    IEnumerable<string> Goals,
    string File = "",
    string Settings = "",
    string GlobalSettings = "",
    string Toolchains = "",
    string GlobalToolchains = "",
    bool? Offline = null,
    bool? Quiet = null,
    bool? Debug = null,
    bool? Errors = null,
    bool? NonRecursive = null,
    bool? UpdateSnapshots = null,
    bool? NoSnapshotUpdates = null,
    bool? NoTransferProgress = null,
    bool? BatchMode = null,
    bool? ShowVersion = null,
    bool? Version = null,
    bool? Help = null,
    string LogFile = "",
    string Threads = "",
    string Builder = "",
    bool? AlsoMake = null,
    bool? AlsoMakeDependents = null,
    string ResumeFrom = "",
    bool? FailAtEnd = null,
    bool? FailFast = null,
    bool? FailNever = null,
    bool? StrictChecksums = null,
    bool? LaxChecksums = null,
    bool? IgnoreTransitiveRepositories = null,
    string Color = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public Maven(params string[] args)
        : this(args, [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public Maven()
        : this([], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(ActivateProfiles.ToArgs("--activate-profiles", ""));
        cmd = cmd.AddArgs(Projects.ToArgs("--projects", ""));
        cmd = cmd.AddArgs(Properties.ToArgs("-D", ""));
        cmd = cmd.AddArgs(File.ToArgs("--file", ""));
        cmd = cmd.AddArgs(Settings.ToArgs("--settings", ""));
        cmd = cmd.AddArgs(GlobalSettings.ToArgs("--global-settings", ""));
        cmd = cmd.AddArgs(Toolchains.ToArgs("--toolchains", ""));
        cmd = cmd.AddArgs(GlobalToolchains.ToArgs("--global-toolchains", ""));
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Threads.ToArgs("--threads", ""));
        cmd = cmd.AddArgs(Builder.ToArgs("--builder", ""));
        cmd = cmd.AddArgs(ResumeFrom.ToArgs("--resume-from", ""));
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddBooleanArgs(
            ("--offline", Offline),
            ("--quiet", Quiet),
            ("--debug", Debug),
            ("--errors", Errors),
            ("--non-recursive", NonRecursive),
            ("--update-snapshots", UpdateSnapshots),
            ("--no-snapshot-updates", NoSnapshotUpdates),
            ("--no-transfer-progress", NoTransferProgress),
            ("--batch-mode", BatchMode),
            ("--show-version", ShowVersion),
            ("--version", Version),
            ("--help", Help),
            ("--also-make", AlsoMake),
            ("--also-make-dependents", AlsoMakeDependents),
            ("--fail-at-end", FailAtEnd),
            ("--fail-fast", FailFast),
            ("--fail-never", FailNever),
            ("--strict-checksums", StrictChecksums),
            ("--lax-checksums", LaxChecksums),
            ("--ignore-transitive-repositories", IgnoreTransitiveRepositories)
        );
        // The unmodelled arguments follow the options, because mvn reads the first non-option
        // argument as a goal and every later argument as a goal too.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Goals.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "mvn" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Runs an Apache Maven build.", ShortName);
}
