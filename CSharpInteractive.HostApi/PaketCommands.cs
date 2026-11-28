// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace HostApi;
using Internal.Paket;

/// <summary>
/// Adds a NuGet dependency.
/// <p>
/// The <c>paket add</c> command adds the dependency to <c>paket.dependencies</c>, resolves the dependency graph, downloads the packages and updates the projects that have the matching <c>paket.references</c> file.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-add.html">paket add command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Version">The dependency version constraint. It can also be a branch, a commit hash or a tag for the git and the github dependencies.</param>
/// <param name="Project">The single project to change, given by its path.</param>
/// <param name="Group">The dependency group name, the <c>Main</c> group by default.</param>
/// <param name="CreateNewBindingFiles">Creates the binding redirect files when they are needed.</param>
/// <param name="Force">Forces the download and the reinstallation of all the dependencies.</param>
/// <param name="Interactive">Asks for every project.</param>
/// <param name="Redirects">Creates the binding redirects.</param>
/// <param name="CleanRedirects">Removes the binding redirects that were not created by Paket.</param>
/// <param name="NoInstall">Does not modify the projects.</param>
/// <param name="NoResolve">Does not resolve the dependencies.</param>
/// <param name="KeepMajor">Allows only the updates that preserve the major version.</param>
/// <param name="KeepMinor">Allows only the updates that preserve the minor version.</param>
/// <param name="KeepPatch">Allows only the updates that preserve the patch version.</param>
/// <param name="TouchAffectedRefs">Touches the project files that reference the affected dependencies, so the incremental build tools detect the change.</param>
/// <param name="PackageType">The type of the dependency: <c>nuget</c> or <c>clitool</c>, <c>nuget</c> by default.</param>
/// <param name="PackageId">The NuGet package ID.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string Version = "",
    string Project = "",
    string Group = "",
    bool? CreateNewBindingFiles = null,
    bool? Force = null,
    bool? Interactive = null,
    bool? Redirects = null,
    bool? CleanRedirects = null,
    bool? NoInstall = null,
    bool? NoResolve = null,
    bool? KeepMajor = null,
    bool? KeepMinor = null,
    bool? KeepPatch = null,
    bool? TouchAffectedRefs = null,
    string PackageType = "",
    string PackageId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("add");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Version.ToArgs("--version", ""));
        cmd = cmd.AddArgs(Project.ToArgs("--project", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(PackageType.ToArgs("--type", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help),
            ("--create-new-binding-files", CreateNewBindingFiles),
            ("--force", Force),
            ("--interactive", Interactive),
            ("--redirects", Redirects),
            ("--clean-redirects", CleanRedirects),
            ("--no-install", NoInstall),
            ("--no-resolve", NoResolve),
            ("--keep-major", KeepMajor),
            ("--keep-minor", KeepMinor),
            ("--keep-patch", KeepPatch),
            ("--touch-affected-refs", TouchAffectedRefs)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(PackageId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Adds a NuGet dependency.", ShortName, "add");
}

/// <summary>
/// Computes the dependency graph, downloads the dependencies and updates the projects.
/// <p>
/// The <c>paket install</c> command restores the dependencies of <c>paket.dependencies</c> or of <c>paket.lock</c> when it is up to date, and updates the project files with the package references.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-install.html">paket install command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Framework">The framework identifier to generate the scripts for, for example <c>net45</c> or <c>netstandard1.6</c>. The option is repeated for every value.</param>
/// <param name="ScriptType">The language to generate the scripts for, <c>csx</c> or <c>fsx</c>. The option is repeated for every value.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Force">Forces the download and the reinstallation of all the dependencies.</param>
/// <param name="Redirects">Creates the binding redirects.</param>
/// <param name="CreateNewBindingFiles">Creates the binding redirect files when they are needed.</param>
/// <param name="CleanRedirects">Removes the binding redirects that were not created by Paket.</param>
/// <param name="KeepMajor">Allows only the updates that preserve the major version.</param>
/// <param name="KeepMinor">Allows only the updates that preserve the minor version.</param>
/// <param name="KeepPatch">Allows only the updates that preserve the patch version.</param>
/// <param name="OnlyReferenced">Installs only the dependencies that are listed in the <c>paket.references</c> files, instead of all the packages of <c>paket.dependencies</c>.</param>
/// <param name="TouchAffectedRefs">Touches the project files that reference the affected dependencies, so the incremental build tools detect the change.</param>
/// <param name="GenerateLoadScripts">Generates the F# and C# include scripts that reference the installed packages.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketInstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Framework,
    IEnumerable<string> ScriptType,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    bool? Force = null,
    bool? Redirects = null,
    bool? CreateNewBindingFiles = null,
    bool? CleanRedirects = null,
    bool? KeepMajor = null,
    bool? KeepMinor = null,
    bool? KeepPatch = null,
    bool? OnlyReferenced = null,
    bool? TouchAffectedRefs = null,
    bool? GenerateLoadScripts = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketInstall(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketInstall()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("install");
        cmd = cmd.AddArgs(Framework.ToArgs("--load-script-framework", ""));
        cmd = cmd.AddArgs(ScriptType.ToArgs("--load-script-type", ""));
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help),
            ("--force", Force),
            ("--redirects", Redirects),
            ("--create-new-binding-files", CreateNewBindingFiles),
            ("--clean-redirects", CleanRedirects),
            ("--keep-major", KeepMajor),
            ("--keep-minor", KeepMinor),
            ("--keep-patch", KeepPatch),
            ("--only-referenced", OnlyReferenced),
            ("--touch-affected-refs", TouchAffectedRefs),
            ("--generate-load-scripts", GenerateLoadScripts)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Computes the dependency graph, downloads the dependencies and updates the projects.", ShortName, "install");
}

/// <summary>
/// Downloads the computed dependency graph.
/// <p>
/// The <c>paket restore</c> command downloads the packages of <c>paket.lock</c> and is used by the MSBuild targets and by the build servers, so the restore step does not resolve anything and stays deterministic.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-restore.html">paket restore command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ReferencesFiles">Restores the packages from the given <c>paket.references</c> file. The option is repeated for every file.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Force">Forces the download and the reinstallation of all the dependencies.</param>
/// <param name="OnlyReferenced">Restores only the packages that are referenced by the <c>paket.references</c> files.</param>
/// <param name="TouchAffectedRefs">Touches the project files that reference the affected dependencies, so the incremental build tools detect the change.</param>
/// <param name="IgnoreChecks">Does not check whether <c>paket.dependencies</c> and <c>paket.lock</c> are in sync.</param>
/// <param name="FailOnChecks">Aborts when any check fails.</param>
/// <param name="Group">The dependency group name, the <c>Main</c> group by default.</param>
/// <param name="Project">The single project to change, given by its path.</param>
/// <param name="TargetFramework">Restores only for the specified target framework.</param>
/// <param name="OutputPath">The output path directory of MSBuild. With the dotnet CLI based SDK, Paket writes the supporting files (<c>nuget.config</c> and <c>paket.resolved</c>) there.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketRestore(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> ReferencesFiles,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    bool? Force = null,
    bool? OnlyReferenced = null,
    bool? TouchAffectedRefs = null,
    bool? IgnoreChecks = null,
    bool? FailOnChecks = null,
    string Group = "",
    string Project = "",
    string TargetFramework = "",
    string OutputPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketRestore(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketRestore()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("restore");
        cmd = cmd.AddArgs(ReferencesFiles.ToArgs("--references-file", ""));
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Project.ToArgs("--project", ""));
        cmd = cmd.AddArgs(TargetFramework.ToArgs("--target-framework", ""));
        cmd = cmd.AddArgs(OutputPath.ToArgs("--output-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help),
            ("--force", Force),
            ("--only-referenced", OnlyReferenced),
            ("--touch-affected-refs", TouchAffectedRefs),
            ("--ignore-checks", IgnoreChecks),
            ("--fail-on-checks", FailOnChecks)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Downloads the computed dependency graph.", ShortName, "restore");
}

/// <summary>
/// Updates the dependencies to their latest versions.
/// <p>
/// The <c>paket update</c> command updates the dependencies of <c>paket.dependencies</c> to the newest versions allowed by their constraints, writes <c>paket.lock</c> and updates the projects. Without the package ID all the dependencies are updated.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-update.html">paket update command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Version">The dependency version constraint. It can also be a branch, a commit hash or a tag for the git and the github dependencies.</param>
/// <param name="Group">The dependency group to update, all the groups by default.</param>
/// <param name="CreateNewBindingFiles">Creates the binding redirect files when they are needed.</param>
/// <param name="Force">Forces the download and the reinstallation of all the dependencies.</param>
/// <param name="Redirects">Creates the binding redirects.</param>
/// <param name="CleanRedirects">Removes the binding redirects that were not created by Paket.</param>
/// <param name="NoInstall">Does not modify the projects.</param>
/// <param name="KeepMajor">Allows only the updates that preserve the major version.</param>
/// <param name="KeepMinor">Allows only the updates that preserve the minor version.</param>
/// <param name="KeepPatch">Allows only the updates that preserve the patch version.</param>
/// <param name="Filter">Treats the NuGet package ID as a regular expression to filter the packages.</param>
/// <param name="TouchAffectedRefs">Touches the project files that reference the affected dependencies, so the incremental build tools detect the change.</param>
/// <param name="PackageId">The NuGet package ID to update. All the dependencies are updated when it is omitted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string Version = "",
    string Group = "",
    bool? CreateNewBindingFiles = null,
    bool? Force = null,
    bool? Redirects = null,
    bool? CleanRedirects = null,
    bool? NoInstall = null,
    bool? KeepMajor = null,
    bool? KeepMinor = null,
    bool? KeepPatch = null,
    bool? Filter = null,
    bool? TouchAffectedRefs = null,
    string PackageId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("update");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Version.ToArgs("--version", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help),
            ("--create-new-binding-files", CreateNewBindingFiles),
            ("--force", Force),
            ("--redirects", Redirects),
            ("--clean-redirects", CleanRedirects),
            ("--no-install", NoInstall),
            ("--keep-major", KeepMajor),
            ("--keep-minor", KeepMinor),
            ("--keep-patch", KeepPatch),
            ("--filter", Filter),
            ("--touch-affected-refs", TouchAffectedRefs)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(PackageId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Updates the dependencies to their latest versions.", ShortName, "update");
}

/// <summary>
/// Removes a dependency.
/// <p>
/// The <c>paket remove</c> command removes the dependency from <c>paket.dependencies</c>, updates <c>paket.lock</c> and removes the package from the projects that reference it.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-remove.html">paket remove command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Project">Removes the dependency from the single project only, given by its path.</param>
/// <param name="Group">The dependency group to remove the dependency from, the <c>Main</c> group by default.</param>
/// <param name="Force">Forces the download and the reinstallation of all the dependencies.</param>
/// <param name="Interactive">Asks for every project whether to remove the dependency.</param>
/// <param name="NoInstall">Does not modify the projects.</param>
/// <param name="PackageId">The NuGet package ID.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketRemove(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string Project = "",
    string Group = "",
    bool? Force = null,
    bool? Interactive = null,
    bool? NoInstall = null,
    string PackageId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketRemove(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketRemove()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("remove");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Project.ToArgs("--project", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help),
            ("--force", Force),
            ("--interactive", Interactive),
            ("--no-install", NoInstall)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(PackageId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Removes a dependency.", ShortName, "remove");
}

/// <summary>
/// Creates an empty paket.dependencies file in the current working directory.
/// <p>
/// The <c>paket init</c> command creates an empty <c>paket.dependencies</c> file in the current working directory, which is the starting point of the Paket dependency management.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-init.html">paket init command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketInit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketInit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketInit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("init");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Creates an empty paket.dependencies file in the current working directory.", ShortName, "init");
}

/// <summary>
/// Manages the automatic package restore during the build process inside Visual Studio.
/// <p>
/// The <c>paket auto-restore</c> command enables or disables the automatic package restore during the build inside Visual Studio by changing the repository settings.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-auto-restore.html">paket auto-restore command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Flag">Enables or disables the automatic package restore: <c>on</c> or <c>off</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketAutoRestore(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string Flag = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketAutoRestore(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketAutoRestore()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("auto-restore");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Flag.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manages the automatic package restore during the build process inside Visual Studio.", ShortName, "auto-restore");
}

/// <summary>
/// Clears the global and optionally the local NuGet and cache directories.
/// <p>
/// The <c>paket clear-cache</c> command empties the global Paket cache with the downloaded packages, and the local <c>packages</c> and <c>paket-files</c> directories when the <c>--clear-local</c> switch is given.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-clear-cache.html">paket clear-cache command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="ClearLocal">Also clears the local <c>packages</c> and <c>paket-files</c> directories.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketClearCache(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    bool? ClearLocal = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketClearCache(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketClearCache()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("clear-cache");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help),
            ("--clear-local", ClearLocal)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Clears the global and optionally the local NuGet and cache directories.", ShortName, "clear-cache");
}

/// <summary>
/// Stores the global configuration values like the NuGet credentials.
/// <p>
/// The <c>paket config</c> command stores the credentials and the tokens of the NuGet sources in the Paket configuration. The credentials are added by the <c>add-credentials</c> keyword and the tokens by the <c>add-token</c> keyword, for example <c>new PaketConfig().WithCredentials("https://api.nuget.org/v3/index.json").WithUsername("me")</c>.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-config.html">paket config command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand, its options and its positional arguments, so the arguments that are not modelled explicitly are passed to the subcommand.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Username">The user name of the credentials.</param>
/// <param name="Password">The password of the credentials.</param>
/// <param name="AuthType">The authentication type: <c>basic</c> or <c>ntlm</c>, <c>basic</c> by default.</param>
/// <param name="Verify">Verifies the credentials against the source.</param>
/// <param name="Credentials">The URL or the credential key to add the credentials for, passed after the <c>add-credentials</c> keyword.</param>
/// <param name="TokenKey">The URL or the credential key to add the token for, passed after the <c>add-token</c> keyword together with the token.</param>
/// <param name="Token">The token to add, passed after the <c>add-token</c> keyword and its key.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketConfig(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string Username = "",
    string Password = "",
    string AuthType = "",
    bool? Verify = null,
    string Credentials = "",
    string TokenKey = "",
    string Token = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketConfig(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketConfig()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("config");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Username.ToArgs("--username", ""));
        cmd = cmd.AddArgs(Password.ToArgs("--password", ""));
        cmd = cmd.AddArgs(AuthType.ToArgs("--authtype", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help),
            ("--verify", Verify)
        );
if (!string.IsNullOrWhiteSpace(Credentials))
        {
            cmd = cmd.AddNotEmptyArgs("add-credentials").AddNotEmptyArgs(Credentials);
        }
if (!string.IsNullOrWhiteSpace(Credentials))
        {
            cmd = cmd.AddNotEmptyArgs("add-credentials").AddNotEmptyArgs(Credentials);
        }
        // The unmodelled arguments follow the subcommand, its options and its positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Stores the global configuration values like the NuGet credentials.", ShortName, "config");
}

/// <summary>
/// Converts the projects from NuGet to Paket.
/// <p>
/// The <c>paket convert-from-nuget</c> command converts a solution that uses the NuGet package references to Paket: it creates <c>paket.dependencies</c>, downloads the packages, replaces the references in the projects and removes the <c>packages.config</c> files.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-convert-from-nuget.html">paket convert-from-nuget command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Force">Forces the conversion even when the <c>paket.dependencies</c> or the <c>paket.references</c> files are present.</param>
/// <param name="NoInstall">Does not modify the projects.</param>
/// <param name="NoAutoRestore">Does not enable the automatic package restore.</param>
/// <param name="MigrateCredentials">The mode of the NuGet source credential migration: <c>encrypt</c>, <c>plaintext</c> or <c>selective</c>, <c>encrypt</c> by default.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketConvertFromNuGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    bool? Force = null,
    bool? NoInstall = null,
    bool? NoAutoRestore = null,
    string MigrateCredentials = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketConvertFromNuGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketConvertFromNuGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("convert-from-nuget");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(MigrateCredentials.ToArgs("--migrate-credentials", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help),
            ("--force", Force),
            ("--no-install", NoInstall),
            ("--no-auto-restore", NoAutoRestore)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Converts the projects from NuGet to Paket.", ShortName, "convert-from-nuget");
}

/// <summary>
/// Finds all the project files that have a dependency installed.
/// <p>
/// The <c>paket find-refs</c> command prints the <c>paket.references</c> files that reference the given packages, which shows what is affected by a dependency.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-find-refs.html">paket find-refs command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="PackageIds">The NuGet package IDs to look for.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Group">The dependency group name, the <c>Main</c> group by default.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketFindRefs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> PackageIds,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string Group = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketFindRefs(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketFindRefs()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("find-refs");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(PackageIds.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Finds all the project files that have a dependency installed.", ShortName, "find-refs");
}

/// <summary>
/// Searches for the NuGet packages.
/// <p>
/// The <c>paket find-packages</c> command searches the NuGet source for the packages whose ID contains the given text.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-find-packages.html">paket find-packages command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Source">The source URL to search in.</param>
/// <param name="Max">The maximum number of the results to return.</param>
/// <param name="PackageId">The text to search the NuGet package IDs for.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketFindPackages(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string Source = "",
    int? Max = null,
    string PackageId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketFindPackages(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketFindPackages()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("find-packages");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Source.ToArgs("--source", ""));
        cmd = cmd.AddArgs(Max.ToArgs("--max", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(PackageId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Searches for the NuGet packages.", ShortName, "find-packages");
}

/// <summary>
/// Searches for the versions of a NuGet package.
/// <p>
/// The <c>paket find-package-versions</c> command lists the available versions of the package in the NuGet source.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-find-package-versions.html">paket find-package-versions command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Source">The source URL to search in.</param>
/// <param name="Max">The maximum number of the results to return.</param>
/// <param name="PackageId">The NuGet package ID.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketFindPackageVersions(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string Source = "",
    int? Max = null,
    string PackageId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketFindPackageVersions(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketFindPackageVersions()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("find-package-versions");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Source.ToArgs("--source", ""));
        cmd = cmd.AddArgs(Max.ToArgs("--max", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(PackageId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Searches for the versions of a NuGet package.", ShortName, "find-package-versions");
}

/// <summary>
/// Finds the dependencies that have newer versions available.
/// <p>
/// The <c>paket outdated</c> command compares the constrained dependencies with the versions published in the NuGet sources and reports the ones that can be updated.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-outdated.html">paket outdated command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Force">Forces the download and the reinstallation of all the dependencies.</param>
/// <param name="IgnoreConstraints">Ignores the version constraints of <c>paket.dependencies</c>.</param>
/// <param name="Group">The dependency group to check, all the groups by default.</param>
/// <param name="IncludePrereleases">Considers the prerelease versions as updates. Paket also accepts the alias <c>--pre</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketOutdated(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    bool? Force = null,
    bool? IgnoreConstraints = null,
    string Group = "",
    bool? IncludePrereleases = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketOutdated(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketOutdated()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("outdated");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help),
            ("--force", Force),
            ("--ignore-constraints", IgnoreConstraints),
            ("--include-prereleases", IncludePrereleases)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Finds the dependencies that have newer versions available.", ShortName, "outdated");
}

/// <summary>
/// Simplifies the declared dependencies by removing the transitive dependencies.
/// <p>
/// The <c>paket simplify</c> command removes the transitive dependencies from <c>paket.dependencies</c>, because they are resolved automatically. The transitive dependencies are kept when <c>paket.lock</c> restricts them directly.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-simplify.html">paket simplify command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Interactive">Asks for the confirmation of the deletion of every transitive dependency.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketSimplify(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    bool? Interactive = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketSimplify(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketSimplify()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("simplify");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help),
            ("--interactive", Interactive)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Simplifies the declared dependencies by removing the transitive dependencies.", ShortName, "simplify");
}

/// <summary>
/// Patches a list of the .nuspec files to correct the transitive dependencies.
/// <p>
/// The <c>paket fix-nuspecs</c> command updates the dependency declarations of the given <c>.nuspec</c> files from the project file: the <c>files</c> keyword precedes the nuspec paths and the <c>project-file</c> keyword precedes the project path, for example <c>new PaketFixNuspecs().WithNuspecPaths("a.nuspec")</c>.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-fix-nuspecs.html">paket fix-nuspecs command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="NuspecPaths">The <c>.nuspec</c> files to fix the transitive dependencies in.</param>
/// <param name="Conditions">The group conditions to filter by. It is a list of the values that follow the keyword.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="ProjectFile">The project file to use.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketFixNuspecs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> NuspecPaths,
    IEnumerable<string> Conditions,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string ProjectFile = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketFixNuspecs(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketFixNuspecs()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("fix-nuspecs");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddKeywordArgs("files", NuspecPaths.ToArray());
        cmd = cmd.AddKeywordArgs("project-file", ProjectFile.ToArg());
        cmd = cmd.AddKeywordArgs("--conditions", Conditions.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Patches a list of the .nuspec files to correct the transitive dependencies.", ShortName, "fix-nuspecs");
}

/// <summary>
/// Generates a default nuspec for a project including its direct dependencies.
/// <p>
/// The <c>paket generate-nuspec</c> command writes a <c>.nuspec</c> file for the project from its dependencies: the <c>project</c>, the <c>dependencies</c> and the optional <c>output</c> keywords precede their values, for example <c>new PaketGenerateNuspec().WithProject("src/App/App.fsproj")</c>.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-generate-nuspec.html">paket generate-nuspec command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="ProjectPath">The project file to generate the <c>.nuspec</c> for.</param>
/// <param name="DependenciesPath">The <c>paket.dependencies</c> file used to populate the <c>.nuspec</c> file.</param>
/// <param name="OutputPath">The output directory of the <c>.nuspec</c> file.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketGenerateNuspec(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string ProjectPath = "",
    string DependenciesPath = "",
    string OutputPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketGenerateNuspec(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketGenerateNuspec()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("generate-nuspec");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddKeywordArgs("project", ProjectPath.ToArg());
        cmd = cmd.AddKeywordArgs("dependencies", DependenciesPath.ToArg());
        cmd = cmd.AddKeywordArgs("output", OutputPath.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Generates a default nuspec for a project including its direct dependencies.", ShortName, "generate-nuspec");
}

/// <summary>
/// Shows the installed top-level packages.
/// <p>
/// The <c>paket show-installed-packages</c> command prints the packages installed in the projects, with the transitive dependencies when the <c>--all</c> switch is given.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-show-installed-packages.html">paket show-installed-packages command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="All">Includes the transitive dependencies.</param>
/// <param name="Project">Shows the dependencies of the specified project.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketShowInstalledPackages(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    bool? All = null,
    string Project = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketShowInstalledPackages(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketShowInstalledPackages()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("show-installed-packages");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Project.ToArgs("--project", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help),
            ("--all", All)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Shows the installed top-level packages.", ShortName, "show-installed-packages");
}

/// <summary>
/// Shows the dependency groups.
/// <p>
/// The <c>paket show-groups</c> command prints the dependency groups defined in <c>paket.dependencies</c> together with their restrictions.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-show-groups.html">paket show-groups command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketShowGroups(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketShowGroups(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketShowGroups()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("show-groups");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Shows the dependency groups.", ShortName, "show-groups");
}

/// <summary>
/// Shows the conditions defined on the groups.
/// <p>
/// The <c>paket show-conditions</c> command prints the conditions that are defined on the dependency groups of <c>paket.dependencies</c>.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-show-conditions.html">paket show-conditions command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketShowConditions(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketShowConditions(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketShowConditions()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("show-conditions");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Shows the conditions defined on the groups.", ShortName, "show-conditions");
}

/// <summary>
/// Creates the NuGet packages from the paket.template files.
/// <p>
/// The <c>paket pack</c> command builds the packages described by the <c>paket.template</c> files and puts the <c>.nupkg</c> files into the given directory. A single template can be packed with the <c>--template</c> option, and the version and the release notes are overridden from the command line.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-pack.html">paket pack command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Excludes">Excludes the <c>paket.template</c> file of the given package ID. The option is repeated for every package.</param>
/// <param name="SpecificVersions">The package ID followed by its version, which overrides the version of that single package. The option is repeated for every pair.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="BuildConfig">The build configuration to package, <c>Release</c> by default.</param>
/// <param name="BuildPlatform">The build platform to package. All the known platform targets are checked by default.</param>
/// <param name="Version">The version of the packages.</param>
/// <param name="Template">Packs the single <c>paket.template</c> file.</param>
/// <param name="ReleaseNotes">The release notes of the packages.</param>
/// <param name="LockDependencies">Uses the version constraints of <c>paket.lock</c> instead of <c>paket.dependencies</c>.</param>
/// <param name="MinimumFromLockFile">Uses the version constraints of <c>paket.lock</c> as the minimum versions. The <c>--lock-dependencies</c> option overrides this one.</param>
/// <param name="PinProjectReferences">Pins the dependencies generated from the project references to the exact versions.</param>
/// <param name="InterprojectReferences">The constraints for the referenced project versions: <c>min</c>, <c>fix</c>, <c>keep-major</c>, <c>keep-minor</c> or <c>keep-patch</c>.</param>
/// <param name="Symbols">Creates the symbol and the source packages in addition to the library and the content packages.</param>
/// <param name="IncludeReferencedProjects">Includes the symbols and the sources of the referenced projects.</param>
/// <param name="ProjectUrl">The homepage URL of the packages.</param>
/// <param name="ReleaseNotesFile">The path to the release notes file.</param>
/// <param name="Path">The output directory for the <c>.nupkg</c> files.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketPack(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Excludes,
    IEnumerable<(string packageId, string version)> SpecificVersions,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string BuildConfig = "",
    string BuildPlatform = "",
    string Version = "",
    string Template = "",
    string ReleaseNotes = "",
    bool? LockDependencies = null,
    bool? MinimumFromLockFile = null,
    bool? PinProjectReferences = null,
    string InterprojectReferences = "",
    bool? Symbols = null,
    bool? IncludeReferencedProjects = null,
    string ProjectUrl = "",
    string ReleaseNotesFile = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketPack(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketPack()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pack");
        cmd = cmd.AddArgs(Excludes.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(BuildConfig.ToArgs("--build-config", ""));
        cmd = cmd.AddArgs(BuildPlatform.ToArgs("--build-platform", ""));
        cmd = cmd.AddArgs(Version.ToArgs("--version", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(ReleaseNotes.ToArgs("--release-notes", ""));
        cmd = cmd.AddArgs(InterprojectReferences.ToArgs("--interproject-references", ""));
        cmd = cmd.AddArgs(ProjectUrl.ToArgs("--project-url", ""));
        cmd = cmd.AddArgs(ReleaseNotesFile.ToArgs("--release-notes-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help),
            ("--lock-dependencies", LockDependencies),
            ("--minimum-from-lock-file", MinimumFromLockFile),
            ("--pin-project-references", PinProjectReferences),
            ("--symbols", Symbols),
            ("--include-referenced-projects", IncludeReferencedProjects)
        );
foreach (var (packageId, packageVersion) in SpecificVersions)
        {
            cmd = cmd.AddNotEmptyArgs("--specific-version").AddNotEmptyArgs(packageId).AddNotEmptyArgs(packageVersion);
        }
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Creates the NuGet packages from the paket.template files.", ShortName, "pack");
}

/// <summary>
/// Pushes a NuGet package.
/// <p>
/// The <c>paket push</c> command uploads the <c>.nupkg</c> file to the NuGet feed. The API key falls back to the <c>NUGET_KEY</c> environment variable when it is not given.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-push.html">paket push command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Url">The URL of the NuGet feed.</param>
/// <param name="ApiKey">The API key of the URL. The value of the <c>NUGET_KEY</c> environment variable is used by default.</param>
/// <param name="Endpoint">The API endpoint to push to, <c>/api/v2/package</c> by default.</param>
/// <param name="IgnoreConflicts">Ignores the HTTP 409 (Conflict) errors and treats them as a success.</param>
/// <param name="Path">The path to the <c>.nupkg</c> file.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketPush(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string Url = "",
    string ApiKey = "",
    string Endpoint = "",
    bool? IgnoreConflicts = null,
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketPush(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketPush()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("push");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Url.ToArgs("--url", ""));
        cmd = cmd.AddArgs(ApiKey.ToArgs("--api-key", ""));
        cmd = cmd.AddArgs(Endpoint.ToArgs("--endpoint", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help),
            ("--ignoreConflicts", IgnoreConflicts)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Pushes a NuGet package.", ShortName, "push");
}

/// <summary>
/// Generates the F# and C# include scripts that reference the installed packages.
/// <p>
/// The <c>paket generate-load-scripts</c> command writes the <c>.csx</c> and the <c>.fsx</c> scripts that reference all the installed packages, so they can be loaded into an interactive environment like the F# Interactive or the C# scripting.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-generate-load-scripts.html">paket generate-load-scripts command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Groups">The groups to generate the scripts for, all the groups by default. The option is repeated for every group.</param>
/// <param name="Framework">The framework identifier to generate the scripts for, for example <c>net45</c> or <c>netstandard1.6</c>. The option is repeated for every value.</param>
/// <param name="ScriptType">The language to generate the scripts for, <c>csx</c> or <c>fsx</c>. The option is repeated for every value.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketGenerateLoadScripts(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Groups,
    IEnumerable<string> Framework,
    IEnumerable<string> ScriptType,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketGenerateLoadScripts(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketGenerateLoadScripts()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("generate-load-scripts");
        cmd = cmd.AddArgs(Groups.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Framework.ToArgs("--framework", ""));
        cmd = cmd.AddArgs(ScriptType.ToArgs("--type", ""));
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Generates the F# and C# include scripts that reference the installed packages.", ShortName, "generate-load-scripts");
}

/// <summary>
/// Determines why a dependency is required.
/// <p>
/// The <c>paket why</c> command explains which dependencies pull the given package into the dependency graph, with all the paths, the versions and the framework restrictions when the <c>--details</c> switch is given.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-why.html">paket why command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Group">The dependency group name, the <c>Main</c> group by default.</param>
/// <param name="Details">Displays the detailed information with all the paths, the versions and the framework restrictions.</param>
/// <param name="PackageId">The NuGet package ID.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketWhy(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string Group = "",
    bool? Details = null,
    string PackageId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketWhy(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketWhy()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("why");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help),
            ("--details", Details)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(PackageId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Determines why a dependency is required.", ShortName, "why");
}

/// <summary>
/// Resolves a framework restriction and shows the details.
/// <p>
/// The <c>paket restriction</c> command resolves the framework restriction expression, for example <c>net45</c> or <c>&gt;= netstandard2.0</c>, and shows the matching frameworks.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-restriction.html">paket restriction command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Restriction">The restriction to resolve, for example <c>netstandard2.0</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketRestriction(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string Restriction = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketRestriction(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketRestriction()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("restriction");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Restriction.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Resolves a framework restriction and shows the details.", ShortName, "restriction");
}

/// <summary>
/// Shows the information about the current project.
/// <p>
/// The <c>paket info</c> command prints the information about the current repository, or the absolute path of the <c>paket.dependencies</c> directory when the <c>--paket-dependencies-dir</c> switch is given.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-info.html">paket info command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="PaketDependenciesDir">Prints the absolute path of the <c>paket.dependencies</c> directory instead of the project information.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketInfo(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    bool? PaketDependenciesDir = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketInfo(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketInfo()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("info");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help),
            ("--paket-dependencies-dir", PaketDependenciesDir)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Shows the information about the current project.", ShortName, "info");
}

/// <summary>
/// Manages the git repository references.
/// <p>
/// The <c>paket git</c> command manipulates the git repository dependencies of <c>paket.dependencies</c>. The only subcommand is <c>add</c>, which is modelled by the <c>PaketGitAdd</c> command line.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-git.html">paket git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketGit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketGit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketGit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("git");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manages the git repository references.", ShortName, "git");
}

/// <summary>
/// Adds a git repository reference.
/// <p>
/// The <c>paket git add</c> command adds a git repository dependency to <c>paket.dependencies</c>. The version can be a branch, a commit hash or a tag.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-git.html">paket git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Version">The dependency version constraint. It can also be a branch, a commit hash or a tag for the git and the github dependencies.</param>
/// <param name="Group">The dependency group name, the <c>Main</c> group by default.</param>
/// <param name="Repository">The path or the URL of the git repository.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketGitAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string Version = "",
    string Group = "",
    string Repository = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketGitAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketGitAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("git", "add");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Version.ToArgs("--version", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Repository.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Adds a git repository reference.", ShortName, "git", "add");
}

/// <summary>
/// Manages the GitHub repository references.
/// <p>
/// The <c>paket github</c> command manipulates the GitHub repository dependencies of <c>paket.dependencies</c>. The only subcommand is <c>add</c>, which is modelled by the <c>PaketGithubAdd</c> command line.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-github.html">paket github command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketGithub(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketGithub(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketGithub()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("github");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manages the GitHub repository references.", ShortName, "github");
}

/// <summary>
/// Adds a GitHub repository reference.
/// <p>
/// The <c>paket github add</c> command adds the GitHub repository dependency to <c>paket.dependencies</c>, for example <c>new PaketGithubAdd("fsprojects/Paket")</c>. A single file can be taken from the repository with the <c>--file</c> option.
/// </p>
/// <br/><a href="https://fsprojects.github.io/Paket/paket-github.html">paket github command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Silent">Suppresses the console output.</param>
/// <param name="Verbose">Prints the detailed information to the console.</param>
/// <param name="LogFile">Prints the output to the file.</param>
/// <param name="Help">Displays the list of the options.</param>
/// <param name="Version">The dependency version constraint. It can also be a branch, a commit hash or a tag for the git and the github dependencies.</param>
/// <param name="Group">The dependency group name, the <c>Main</c> group by default.</param>
/// <param name="File">Adds only the specified file of the repository.</param>
/// <param name="Repository">The <c>&lt;author&gt;/&lt;repo&gt;</c> name of the GitHub repository.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PaketGithubAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Silent = null,
    bool? Verbose = null,
    string LogFile = "",
    bool? Help = null,
    string Version = "",
    string Group = "",
    string File = "",
    string Repository = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PaketGithubAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PaketGithubAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("github", "add");
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Version.ToArgs("--version", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(File.ToArgs("--file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--silent", Silent),
            ("--verbose", Verbose),
            ("--help", Help)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Repository.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "paket" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Adds a GitHub repository reference.", ShortName, "github", "add");
}
