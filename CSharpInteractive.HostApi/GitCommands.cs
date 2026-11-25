// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace HostApi;
using Internal.Git;
using Internal;

/// <summary>
/// Display version information about Git.
/// <p>
/// The <c>git version</c> command prints the version of the installed Git.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-version">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="BuildOptions">Also print the build options, which is useful to diagnose the installed Git.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitVersion(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? BuildOptions = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitVersion(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitVersion()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("version");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddBooleanArgs(
            ("--build-options", BuildOptions)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Display version information about Git.", ShortName, "version");
}

/// <summary>
/// Create an empty Git repository or reinitialize an existing one.
/// <p>
/// The <c>git init</c> command creates an empty Git repository, in other words a <c>.git</c> directory with subdirectories for the objects, the refs, the templates and the other administrative files. An initial <c>HEAD</c> that points to an unborn branch is created.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-init">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Path">The directory to initialize the repository in.</param>
/// <param name="Bare">Create a bare repository that has no working tree.</param>
/// <param name="Template">The directory to take the templates from.</param>
/// <param name="SeparateGitDir">Separate the git directory from the working tree.</param>
/// <param name="ObjectFormat">The hash algorithm to use, either <c>sha1</c> or <c>sha256</c>.</param>
/// <param name="RefFormat">The reference format to use, for example <c>files</c> or <c>reftable</c>.</param>
/// <param name="InitialBranch">The name of the initial branch.</param>
/// <param name="Shared">Set up the repository to be shared amongst several users, optionally with the specified permissions.</param>
/// <param name="Quiet">Print only the errors and the warnings.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitInit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Path = "",
    bool? Bare = null,
    string Template = "",
    string SeparateGitDir = "",
    string ObjectFormat = "",
    string RefFormat = "",
    string InitialBranch = "",
    string Shared = "",
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitInit(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitInit()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("init");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(SeparateGitDir.ToArgs("--separate-git-dir", ""));
        cmd = cmd.AddArgs(ObjectFormat.ToArgs("--object-format", "="));
        cmd = cmd.AddArgs(RefFormat.ToArgs("--ref-format", "="));
        cmd = cmd.AddArgs(InitialBranch.ToArgs("--initial-branch", "="));
        cmd = cmd.AddArgs(Shared.ToArgs("--shared", "="));
        cmd = cmd.AddBooleanArgs(
            ("--bare", Bare),
            ("--quiet", Quiet)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create an empty Git repository or reinitialize an existing one.", ShortName, "init");
}

/// <summary>
/// Clone a repository into a new directory.
/// <p>
/// The <c>git clone</c> command clones a repository into a newly created directory, creates the remote-tracking branches for each branch in the cloned repository, and creates and checks out an initial branch.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-clone">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ShallowExcludes">The deepens of a shallow repository, excluding the specified revisions.</param>
/// <param name="ConfigOverrides">Set the configuration inside the new repository, in the format <c>key=value</c>.</param>
/// <param name="ServerOptions">The option to transmit to the server, which is passed through to the remote helper.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Repository">The repository to clone from, either a URL or a local path.</param>
/// <param name="Path">The directory to clone into.</param>
/// <param name="Bare">Create a bare repository that has no working tree.</param>
/// <param name="Mirror">Create a mirror repository, which implies <c>--bare</c>.</param>
/// <param name="Checkout">Create the checkout, which is the default.</param>
/// <param name="Local">Clone from a local repository by using the hardlinks when possible.</param>
/// <param name="HardLinks">Use the local hardlinks, which is the default.</param>
/// <param name="Shared">Set up the repository to be shared amongst several users.</param>
/// <param name="Filter">The partial clone filter, for example <c>blob:none</c> or <c>tree:0</c>.</param>
/// <param name="Sparse">Initialize the sparse-checkout file to include only the files at the root.</param>
/// <param name="RejectShallow">Fail when the source repository is shallow.</param>
/// <param name="Branch">Check out the specified branch instead of the remote <c>HEAD</c>.</param>
/// <param name="Origin">Use the specified name instead of <c>origin</c> to track the upstream.</param>
/// <param name="UploadPack">The path to <c>git-upload-pack</c> on the remote.</param>
/// <param name="Template">The directory to take the templates from.</param>
/// <param name="SingleBranch">Clone only one branch, either the <c>HEAD</c> or the <c>--branch</c> one.</param>
/// <param name="ShallowSubmodules">Make any cloned submodule shallow.</param>
/// <param name="RemoteSubmodules">Let any cloned submodule use its remote-tracking branch.</param>
/// <param name="SeparateGitDir">Separate the git directory from the working tree.</param>
/// <param name="Reference">A reference repository that speeds up the clone.</param>
/// <param name="ReferenceIfAble">A reference repository that speeds up the clone when it is accessible.</param>
/// <param name="Dissociate">Use the reference repository only while cloning.</param>
/// <param name="BundleUri">A URI for downloading bundles before fetching from the origin remote.</param>
/// <param name="RefFormat">The reference format to use, for example <c>files</c> or <c>reftable</c>.</param>
/// <param name="Depth">Create a shallow history truncated to the specified number of commits.</param>
/// <param name="ShallowSince">Deepen or shorten the history to include all the reachable commits after the specified time, for example <c>2013-01-02</c> or <c>2 weeks ago</c>.</param>
/// <param name="Jobs">The number of the submodules fetched in parallel.</param>
/// <param name="RecurseSubmodules">Control the recursive update of the submodules, for example <c>check</c>, <c>on-demand</c> or <c>no</c>.</param>
/// <param name="NoTags">Do not fetch any tags.</param>
/// <param name="Progress">Force the progress reporting even when it is not attached to a terminal.</param>
/// <param name="Quiet">Suppress the output.</param>
/// <param name="Verbose">Be more verbose.</param>
/// <param name="Ipv4">Use IPv4 addresses only.</param>
/// <param name="Ipv6">Use IPv6 addresses only.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitClone(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> ShallowExcludes,
    IEnumerable<string> ConfigOverrides,
    IEnumerable<string> ServerOptions,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Repository = "",
    string Path = "",
    bool? Bare = null,
    bool? Mirror = null,
    bool? Checkout = null,
    bool? Local = null,
    bool? HardLinks = null,
    bool? Shared = null,
    string Filter = "",
    bool? Sparse = null,
    bool? RejectShallow = null,
    string Branch = "",
    string Origin = "",
    string UploadPack = "",
    string Template = "",
    bool? SingleBranch = null,
    bool? ShallowSubmodules = null,
    bool? RemoteSubmodules = null,
    string SeparateGitDir = "",
    string Reference = "",
    string ReferenceIfAble = "",
    bool? Dissociate = null,
    string BundleUri = "",
    string RefFormat = "",
    int? Depth = null,
    string ShallowSince = "",
    int? Jobs = null,
    string RecurseSubmodules = "",
    bool? NoTags = null,
    bool? Progress = null,
    bool? Quiet = null,
    bool? Verbose = null,
    bool? Ipv4 = null,
    bool? Ipv6 = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitClone(params string[] args)
        : this(args, [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitClone()
        : this([], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("clone");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(ShallowExcludes.ToArgs("--shallow-exclude", ""));
        cmd = cmd.AddArgs(ConfigOverrides.ToArgs("--config", ""));
        cmd = cmd.AddArgs(ServerOptions.ToArgs("--server-option", ""));
        cmd = cmd.AddArgs(Filter.ToArgs("--filter", "="));
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Origin.ToArgs("--origin", ""));
        cmd = cmd.AddArgs(UploadPack.ToArgs("--upload-pack", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(SeparateGitDir.ToArgs("--separate-git-dir", ""));
        cmd = cmd.AddArgs(Reference.ToArgs("--reference", ""));
        cmd = cmd.AddArgs(ReferenceIfAble.ToArgs("--reference-if-able", ""));
        cmd = cmd.AddArgs(BundleUri.ToArgs("--bundle-uri", "="));
        cmd = cmd.AddArgs(RefFormat.ToArgs("--ref-format", "="));
        cmd = cmd.AddArgs(Depth.ToArgs("--depth", "="));
        cmd = cmd.AddArgs(ShallowSince.ToArgs("--shallow-since", "="));
        cmd = cmd.AddArgs(Jobs.ToArgs("--jobs", "="));
        cmd = cmd.AddArgs(RecurseSubmodules.ToArgs("--recurse-submodules", "="));
        cmd = cmd.AddBooleanArgs(
            ("--bare", Bare),
            ("--mirror", Mirror),
            ("--checkout", Checkout),
            ("--local", Local),
            ("--hardlinks", HardLinks),
            ("--shared", Shared),
            ("--sparse", Sparse),
            ("--reject-shallow", RejectShallow),
            ("--single-branch", SingleBranch),
            ("--shallow-submodules", ShallowSubmodules),
            ("--remote-submodules", RemoteSubmodules),
            ("--dissociate", Dissociate),
            ("--no-tags", NoTags),
            ("--progress", Progress),
            ("--quiet", Quiet),
            ("--verbose", Verbose),
            ("-4", Ipv4),
            ("-6", Ipv6)
        );
        cmd = cmd.AddNotEmptyArgs(Repository.ToArg());
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Clone a repository into a new directory.", ShortName, "clone");
}

/// <summary>
/// Add the file contents to the index.
/// <p>
/// The <c>git add</c> command updates the index by using the current content found in the working tree, to prepare the content staged for the next commit.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-add">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Pathspecs">The paths to limit the operation to. They are passed after the <c>--</c> separator.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="DryRun">Do not add the files, only show what would be added.</param>
/// <param name="Verbose">Be verbose.</param>
/// <param name="Update">Update the index only where it already has an entry matching the path.</param>
/// <param name="All">Add the changes from all the tracked and untracked files.</param>
/// <param name="IntentToAdd">Record only the fact that the path will be added later.</param>
/// <param name="Force">Allow adding the otherwise ignored files.</param>
/// <param name="Renormalize">Renormalize the end of line of the tracked files.</param>
/// <param name="Refresh">Do not add the files, only refresh the index entries.</param>
/// <param name="IgnoreErrors">Skip the files that cannot be added because of errors.</param>
/// <param name="IgnoreMissing">Check whether the missing files are ignored, which requires <c>--dry-run</c>.</param>
/// <param name="Sparse">Allow updating the entries outside the sparse-checkout cone.</param>
/// <param name="Chmod">Override the executable bit of the listed files, either <c>+x</c> or <c>-x</c>.</param>
/// <param name="PathspecFromFile">Read the pathspecs from the file, or from the standard input when the value is <c>-</c>.</param>
/// <param name="PathspecFileNul">With <c>--pathspec-from-file</c>, separate the pathspec elements with the NUL character.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Pathspecs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? DryRun = null,
    bool? Verbose = null,
    bool? Update = null,
    bool? All = null,
    bool? IntentToAdd = null,
    bool? Force = null,
    bool? Renormalize = null,
    bool? Refresh = null,
    bool? IgnoreErrors = null,
    bool? IgnoreMissing = null,
    bool? Sparse = null,
    string Chmod = "",
    string PathspecFromFile = "",
    bool? PathspecFileNul = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitAdd(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitAdd()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("add");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Chmod.ToArgs("--chmod", "="));
        cmd = cmd.AddArgs(PathspecFromFile.ToArgs("--pathspec-from-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--verbose", Verbose),
            ("--update", Update),
            ("--all", All),
            ("--intent-to-add", IntentToAdd),
            ("--force", Force),
            ("--renormalize", Renormalize),
            ("--refresh", Refresh),
            ("--ignore-errors", IgnoreErrors),
            ("--ignore-missing", IgnoreMissing),
            ("--sparse", Sparse),
            ("--pathspec-file-nul", PathspecFileNul)
        );
        // The paths always follow the "--" separator, so that a path is never taken for a revision.
        cmd = cmd.AddPathspecs(Pathspecs);

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add the file contents to the index.", ShortName, "add");
}

/// <summary>
/// Remove the files from the working tree and from the index.
/// <p>
/// The <c>git rm</c> command removes the files that match the pathspecs from the index, and optionally from the working directory as well.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-rm">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Pathspecs">The paths to limit the operation to. They are passed after the <c>--</c> separator.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Recursive">Allow the recursive removal when a leading directory name is given.</param>
/// <param name="Cached">Only remove the files from the index, keep the working tree copies.</param>
/// <param name="Force">Override the up-to-date check.</param>
/// <param name="DryRun">Do not remove the files, only show what would be removed.</param>
/// <param name="Quiet">Do not list the removed files.</param>
/// <param name="IgnoreUnmatch">Exit with a zero status even if nothing matched.</param>
/// <param name="Sparse">Allow updating the entries outside the sparse-checkout cone.</param>
/// <param name="PathspecFromFile">Read the pathspecs from the file, or from the standard input when the value is <c>-</c>.</param>
/// <param name="PathspecFileNul">With <c>--pathspec-from-file</c>, separate the pathspec elements with the NUL character.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitRm(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Pathspecs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Recursive = null,
    bool? Cached = null,
    bool? Force = null,
    bool? DryRun = null,
    bool? Quiet = null,
    bool? IgnoreUnmatch = null,
    bool? Sparse = null,
    string PathspecFromFile = "",
    bool? PathspecFileNul = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitRm(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitRm()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("rm");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(PathspecFromFile.ToArgs("--pathspec-from-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("-r", Recursive),
            ("--cached", Cached),
            ("--force", Force),
            ("--dry-run", DryRun),
            ("--quiet", Quiet),
            ("--ignore-unmatch", IgnoreUnmatch),
            ("--sparse", Sparse),
            ("--pathspec-file-nul", PathspecFileNul)
        );
        // The paths always follow the "--" separator, so that a path is never taken for a revision.
        cmd = cmd.AddPathspecs(Pathspecs);

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove the files from the working tree and from the index.", ShortName, "rm");
}

/// <summary>
/// Move or rename a file, a directory, or a symlink.
/// <p>
/// The <c>git mv</c> command moves or renames a file, a directory, or a symlink, and updates the index accordingly.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-mv">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Sources">The files or the directories to move.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Destination">The destination directory or the new name.</param>
/// <param name="Verbose">Be verbose.</param>
/// <param name="DryRun">Do not move the files, only show what would be moved.</param>
/// <param name="Force">Force the move or the rename even if the destination exists.</param>
/// <param name="SkipErrors">Skip the move and the rename errors.</param>
/// <param name="Sparse">Allow updating the entries outside the sparse-checkout cone.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitMv(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Sources,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Destination = "",
    bool? Verbose = null,
    bool? DryRun = null,
    bool? Force = null,
    bool? SkipErrors = null,
    bool? Sparse = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitMv(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitMv()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("mv");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddBooleanArgs(
            ("--verbose", Verbose),
            ("--dry-run", DryRun),
            ("--force", Force),
            ("-k", SkipErrors),
            ("--sparse", Sparse)
        );
        cmd = cmd.AddNotEmptyArgs(Sources.ToArray());
        cmd = cmd.AddNotEmptyArgs(Destination.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Move or rename a file, a directory, or a symlink.", ShortName, "mv");
}

/// <summary>
/// Record the changes to the repository.
/// <p>
/// The <c>git commit</c> command creates a new commit that contains the current contents of the index and the given log message that describes the changes.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-commit">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Messages">The commit message. Each message is separated by a blank line.</param>
/// <param name="Trailers">Add a custom trailer to the commit message, in the format <c>Token: value</c>.</param>
/// <param name="Pathspecs">The paths to limit the operation to. They are passed after the <c>--</c> separator.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="MessageFile">Read the commit message from the file, or from the standard input when the value is <c>-</c>.</param>
/// <param name="All">Commit all the currently changed files, which also stages them.</param>
/// <param name="Amend">Replace the tip of the current branch by creating a new commit.</param>
/// <param name="NoEdit">Use the selected commit message without launching an editor.</param>
/// <param name="AllowEmpty">Allow an empty commit, which is useful for the automation markers.</param>
/// <param name="AllowEmptyMessage">Allow a commit with an empty message.</param>
/// <param name="Author">Override the author of the commit, in the format <c>Name &lt;email&gt;</c>.</param>
/// <param name="Date">Override the author date of the commit.</param>
/// <param name="ResetAuthor">Declare that the commit is authored by the current user, which is used with <c>--amend</c>.</param>
/// <param name="Fixup">Create a <c>fixup!</c> commit that amends the specified commit when it is autosquashed.</param>
/// <param name="Squash">Create a <c>squash!</c> commit that squashes into the specified commit when it is autosquashed.</param>
/// <param name="ReuseMessage">Reuse the message of the specified commit.</param>
/// <param name="ReeditMessage">Reuse and edit the message of the specified commit.</param>
/// <param name="Only">Commit only the specified files, ignoring the other staged changes.</param>
/// <param name="Include">Add the specified files to the index for this commit as well.</param>
/// <param name="Quiet">Suppress the summary after a successful commit.</param>
/// <param name="Verbose">Show the diff in the commit message template.</param>
/// <param name="Status">Include the status in the commit message template.</param>
/// <param name="Short">Show the status concisely.</param>
/// <param name="Porcelain">Show the status in a machine-readable format.</param>
/// <param name="Null">Terminate the status entries with the NUL character.</param>
/// <param name="Template">Use the specified template file for the commit message.</param>
/// <param name="Edit">Force the edit of the commit message.</param>
/// <param name="Cleanup">How to strip spaces and the <c>#</c> comments from the message: <c>strip</c>, <c>whitespace</c>, <c>verbatim</c> or <c>scissors</c>.</param>
/// <param name="Signoff">Add a <c>Signed-off-by</c> trailer to the commit message.</param>
/// <param name="GpgSign">GPG-sign the commit.</param>
/// <param name="DryRun">Show what would be committed without creating the commit.</param>
/// <param name="NoVerify">Bypass the pre-commit and the commit-msg hooks.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitCommit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Messages,
    IEnumerable<string> Trailers,
    IEnumerable<string> Pathspecs,
    string DirectoryPath = "",
    bool? NoPager = null,
    string MessageFile = "",
    bool? All = null,
    bool? Amend = null,
    bool? NoEdit = null,
    bool? AllowEmpty = null,
    bool? AllowEmptyMessage = null,
    string Author = "",
    string Date = "",
    bool? ResetAuthor = null,
    string Fixup = "",
    string Squash = "",
    string ReuseMessage = "",
    string ReeditMessage = "",
    bool? Only = null,
    bool? Include = null,
    bool? Quiet = null,
    bool? Verbose = null,
    bool? Status = null,
    bool? Short = null,
    bool? Porcelain = null,
    bool? Null = null,
    string Template = "",
    bool? Edit = null,
    string Cleanup = "",
    bool? Signoff = null,
    bool? GpgSign = null,
    bool? DryRun = null,
    bool? NoVerify = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitCommit(params string[] args)
        : this(args, [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitCommit()
        : this([], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("commit");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Messages.ToArgs("--message", ""));
        cmd = cmd.AddArgs(Trailers.ToArgs("--trailer", ""));
        cmd = cmd.AddArgs(MessageFile.ToArgs("--file", ""));
        cmd = cmd.AddArgs(Author.ToArgs("--author", ""));
        cmd = cmd.AddArgs(Date.ToArgs("--date", ""));
        cmd = cmd.AddArgs(Fixup.ToArgs("--fixup", ""));
        cmd = cmd.AddArgs(Squash.ToArgs("--squash", ""));
        cmd = cmd.AddArgs(ReuseMessage.ToArgs("--reuse-message", "="));
        cmd = cmd.AddArgs(ReeditMessage.ToArgs("--reedit-message", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Cleanup.ToArgs("--cleanup", "="));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--amend", Amend),
            ("--no-edit", NoEdit),
            ("--allow-empty", AllowEmpty),
            ("--allow-empty-message", AllowEmptyMessage),
            ("--reset-author", ResetAuthor),
            ("--only", Only),
            ("--include", Include),
            ("--quiet", Quiet),
            ("--verbose", Verbose),
            ("--status", Status),
            ("--short", Short),
            ("--porcelain", Porcelain),
            ("--null", Null),
            ("--edit", Edit),
            ("--signoff", Signoff),
            ("--gpg-sign", GpgSign),
            ("--dry-run", DryRun),
            ("--no-verify", NoVerify)
        );
        // The paths always follow the "--" separator, so that a path is never taken for a revision.
        cmd = cmd.AddPathspecs(Pathspecs);

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Record the changes to the repository.", ShortName, "commit");
}

/// <summary>
/// Show the working tree status.
/// <p>
/// The <c>git status</c> command displays the paths that have differences between the index file and the current <c>HEAD</c> commit, the paths that have differences between the working tree and the index file, and the paths that are untracked.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-status">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Pathspecs">The paths to limit the operation to. They are passed after the <c>--</c> separator.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Short">Show the status in the short format.</param>
/// <param name="Branch">Show the branch and the tracking information, even in the short format.</param>
/// <param name="PorcelainVersion">Show the status in a machine-readable format, either <c>v1</c> or <c>v2</c>.</param>
/// <param name="Long">Show the status in the long format, which is the default.</param>
/// <param name="Verbose">Be verbose.</param>
/// <param name="ShowStash">Show the number of the stash entries.</param>
/// <param name="AheadBehind">Compute the full ahead and behind values instead of the approximate ones.</param>
/// <param name="UntrackedFiles">Show the untracked files: <c>no</c>, <c>normal</c> or <c>all</c>.</param>
/// <param name="Ignored">Show the ignored files: <c>traditional</c>, <c>matching</c> or <c>no</c>.</param>
/// <param name="IgnoreSubmodules">Ignore the changes to the submodules: <c>none</c>, <c>untracked</c>, <c>dirty</c> or <c>all</c>.</param>
/// <param name="NoRenames">Do not detect the renames.</param>
/// <param name="FindRenames">Detect the renames, optionally with the specified similarity index.</param>
/// <param name="Column">List the untracked files in columns, optionally with the specified style.</param>
/// <param name="Null">Terminate the entries with the NUL character.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitStatus(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Pathspecs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Short = null,
    bool? Branch = null,
    string PorcelainVersion = "",
    bool? Long = null,
    bool? Verbose = null,
    bool? ShowStash = null,
    bool? AheadBehind = null,
    string UntrackedFiles = "",
    string Ignored = "",
    string IgnoreSubmodules = "",
    bool? NoRenames = null,
    string FindRenames = "",
    string Column = "",
    bool? Null = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitStatus(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitStatus()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("status");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(PorcelainVersion.ToArgs("--porcelain", "="));
        cmd = cmd.AddArgs(UntrackedFiles.ToArgs("--untracked-files", "="));
        cmd = cmd.AddArgs(Ignored.ToArgs("--ignored", "="));
        cmd = cmd.AddArgs(IgnoreSubmodules.ToArgs("--ignore-submodules", "="));
        cmd = cmd.AddArgs(FindRenames.ToArgs("--find-renames", "="));
        cmd = cmd.AddArgs(Column.ToArgs("--column", "="));
        cmd = cmd.AddBooleanArgs(
            ("--short", Short),
            ("--branch", Branch),
            ("--long", Long),
            ("--verbose", Verbose),
            ("--show-stash", ShowStash),
            ("--ahead-behind", AheadBehind),
            ("--no-renames", NoRenames),
            ("--null", Null)
        );
        // The paths always follow the "--" separator, so that a path is never taken for a revision.
        cmd = cmd.AddPathspecs(Pathspecs);

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show the working tree status.", ShortName, "status");
}

/// <summary>
/// Show the changes between the commits, the commit and the working tree, and so on.
/// <p>
/// The <c>git diff</c> command shows the changes between the working tree and the index or a tree, the changes between the index and a tree, the changes between two trees, the changes between two blob objects, or the changes between two files on disk.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-diff">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Revisions">The commits or the revision range to compare.</param>
/// <param name="Pathspecs">The paths to limit the operation to. They are passed after the <c>--</c> separator.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Cached">Compare the staged changes with the named commit, which is <c>HEAD</c> by default.</param>
/// <param name="Staged">A synonym for <c>--cached</c>.</param>
/// <param name="NameOnly">Show only the names of the changed files.</param>
/// <param name="NameStatus">Show only the names and the status of the changed files.</param>
/// <param name="Stat">Generate a diffstat.</param>
/// <param name="ShortStat">Output only the last line of the diffstat.</param>
/// <param name="NumStat">Show the diffstat in a machine-friendly format.</param>
/// <param name="Raw">Generate the diff in the raw format.</param>
/// <param name="Patch">Generate the patch, which is the default.</param>
/// <param name="NoPatch">Suppress the diff output.</param>
/// <param name="PatchWithStat">A synonym for <c>--patch --stat</c>.</param>
/// <param name="Summary">Output a condensed summary of the extended header information.</param>
/// <param name="Check">Warn if the changes introduce conflict markers or whitespace errors.</param>
/// <param name="ExitCode">Exit with the code 1 if there were differences, and 0 otherwise.</param>
/// <param name="Quiet">Disable all the output of the program, which implies <c>--exit-code</c>.</param>
/// <param name="Relative">Exclude the changes outside the current directory and show the relative paths.</param>
/// <param name="DiffFilter">Select only the files by the type of the change: <c>A</c>, <c>C</c>, <c>D</c>, <c>M</c>, <c>R</c>, <c>T</c>, <c>U</c>, <c>X</c> or <c>B</c>.</param>
/// <param name="FindRenames">Detect the renames, optionally with the specified similarity index.</param>
/// <param name="FindCopies">Detect the copies, optionally with the specified similarity index.</param>
/// <param name="FindCopiesHarder">Use the unmodified files as a source to find the copies.</param>
/// <param name="NoRenames">Disable the rename detection.</param>
/// <param name="BreakRewrites">Break the complete rewrites into the pairs of a delete and a create.</param>
/// <param name="IgnoreAllSpace">Ignore the whitespace when comparing the lines.</param>
/// <param name="IgnoreSpaceChange">Ignore the changes in the amount of the whitespace.</param>
/// <param name="IgnoreSpaceAtEol">Ignore the changes in the whitespace at the end of a line.</param>
/// <param name="IgnoreBlankLines">Ignore the changes whose lines are all blank.</param>
/// <param name="IgnoreMatchingLines">Ignore the changes whose all lines match the regular expression.</param>
/// <param name="Unified">Generate the diffs with the specified number of the context lines.</param>
/// <param name="InterHunkContext">Show the context between the diff hunks up to the specified number of lines.</param>
/// <param name="WordDiff">Show a word diff, using the mode to delimit the changed words: <c>plain</c>, <c>color</c> or <c>porcelain</c>.</param>
/// <param name="Color">Show the colored diff, which is <c>always</c>, <c>never</c> or <c>auto</c>.</param>
/// <param name="Submodule">Specify how the differences in the submodules are shown.</param>
/// <param name="IgnoreSubmodules">Ignore the changes to the submodules in the diff generation.</param>
/// <param name="DiffAlgorithm">Choose the diff algorithm, for example <c>myers</c>, <c>minimal</c>, <c>patience</c> or <c>histogram</c>.</param>
/// <param name="Minimal">Spend the extra time to produce the smallest possible diff.</param>
/// <param name="Patience">Generate the diff by using the patience algorithm.</param>
/// <param name="Histogram">Generate the diff by using the histogram algorithm.</param>
/// <param name="Text">Treat all the files as text.</param>
/// <param name="Binary">Output a binary diff that can be applied.</param>
/// <param name="FullIndex">Show the full pre-image and post-image object names on the index lines.</param>
/// <param name="NoExtDiff">Disallow the external diff helper to be executed.</param>
/// <param name="SrcPrefix">Show the specified source prefix instead of <c>a/</c>.</param>
/// <param name="DstPrefix">Show the specified destination prefix instead of <c>b/</c>.</param>
/// <param name="NoPrefix">Do not show any source or destination prefix.</param>
/// <param name="LinePrefix">Prepend an additional prefix to every line of the output.</param>
/// <param name="Output">Output to the specified file instead of the standard output.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitDiff(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Revisions,
    IEnumerable<string> Pathspecs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Cached = null,
    bool? Staged = null,
    bool? NameOnly = null,
    bool? NameStatus = null,
    bool? Stat = null,
    bool? ShortStat = null,
    bool? NumStat = null,
    bool? Raw = null,
    bool? Patch = null,
    bool? NoPatch = null,
    bool? PatchWithStat = null,
    bool? Summary = null,
    bool? Check = null,
    bool? ExitCode = null,
    bool? Quiet = null,
    string Relative = "",
    string DiffFilter = "",
    string FindRenames = "",
    string FindCopies = "",
    bool? FindCopiesHarder = null,
    bool? NoRenames = null,
    string BreakRewrites = "",
    bool? IgnoreAllSpace = null,
    bool? IgnoreSpaceChange = null,
    bool? IgnoreSpaceAtEol = null,
    bool? IgnoreBlankLines = null,
    string IgnoreMatchingLines = "",
    int? Unified = null,
    int? InterHunkContext = null,
    string WordDiff = "",
    string Color = "",
    string Submodule = "",
    string IgnoreSubmodules = "",
    string DiffAlgorithm = "",
    bool? Minimal = null,
    bool? Patience = null,
    bool? Histogram = null,
    bool? Text = null,
    bool? Binary = null,
    bool? FullIndex = null,
    bool? NoExtDiff = null,
    string SrcPrefix = "",
    string DstPrefix = "",
    bool? NoPrefix = null,
    string LinePrefix = "",
    string Output = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitDiff(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitDiff()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("diff");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Relative.ToArgs("--relative", "="));
        cmd = cmd.AddArgs(DiffFilter.ToArgs("--diff-filter", "="));
        cmd = cmd.AddArgs(FindRenames.ToArgs("--find-renames", "="));
        cmd = cmd.AddArgs(FindCopies.ToArgs("--find-copies", "="));
        cmd = cmd.AddArgs(BreakRewrites.ToArgs("--break-rewrites", "="));
        cmd = cmd.AddArgs(IgnoreMatchingLines.ToArgs("--ignore-matching-lines", "="));
        cmd = cmd.AddArgs(Unified.ToArgs("--unified", "="));
        cmd = cmd.AddArgs(InterHunkContext.ToArgs("--inter-hunk-context", "="));
        cmd = cmd.AddArgs(WordDiff.ToArgs("--word-diff", "="));
        cmd = cmd.AddArgs(Color.ToArgs("--color", "="));
        cmd = cmd.AddArgs(Submodule.ToArgs("--submodule", "="));
        cmd = cmd.AddArgs(IgnoreSubmodules.ToArgs("--ignore-submodules", "="));
        cmd = cmd.AddArgs(DiffAlgorithm.ToArgs("--diff-algorithm", "="));
        cmd = cmd.AddArgs(SrcPrefix.ToArgs("--src-prefix", ""));
        cmd = cmd.AddArgs(DstPrefix.ToArgs("--dst-prefix", ""));
        cmd = cmd.AddArgs(LinePrefix.ToArgs("--line-prefix", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddBooleanArgs(
            ("--cached", Cached),
            ("--staged", Staged),
            ("--name-only", NameOnly),
            ("--name-status", NameStatus),
            ("--stat", Stat),
            ("--shortstat", ShortStat),
            ("--numstat", NumStat),
            ("--raw", Raw),
            ("--patch", Patch),
            ("--no-patch", NoPatch),
            ("--patch-with-stat", PatchWithStat),
            ("--summary", Summary),
            ("--check", Check),
            ("--exit-code", ExitCode),
            ("--quiet", Quiet),
            ("--find-copies-harder", FindCopiesHarder),
            ("--no-renames", NoRenames),
            ("--ignore-all-space", IgnoreAllSpace),
            ("--ignore-space-change", IgnoreSpaceChange),
            ("--ignore-space-at-eol", IgnoreSpaceAtEol),
            ("--ignore-blank-lines", IgnoreBlankLines),
            ("--minimal", Minimal),
            ("--patience", Patience),
            ("--histogram", Histogram),
            ("--text", Text),
            ("--binary", Binary),
            ("--full-index", FullIndex),
            ("--no-ext-diff", NoExtDiff),
            ("--no-prefix", NoPrefix)
        );
        cmd = cmd.AddNotEmptyArgs(Revisions.ToArray());
        // The paths always follow the "--" separator, so that a path is never taken for a revision.
        cmd = cmd.AddPathspecs(Pathspecs);

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show the changes between the commits, the commit and the working tree, and so on.", ShortName, "diff");
}

/// <summary>
/// Show the commit logs.
/// <p>
/// The <c>git log</c> command shows the commit logs, starting from the given commits and following the parent links.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-log">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Revisions">The commits or the revision range to operate on.</param>
/// <param name="Pathspecs">The paths to limit the operation to. They are passed after the <c>--</c> separator.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="MaxCount">Limit the number of the commits to output.</param>
/// <param name="Skip">Skip the specified number of the commits before starting to show the output.</param>
/// <param name="Oneline">Show each commit on a single line.</param>
/// <param name="Format">Use the specified pretty format for the output, for example <c>%H %s</c>.</param>
/// <param name="Date">Use the specified date format, for example <c>iso</c>, <c>short</c> or <c>relative</c>.</param>
/// <param name="Author">Limit the commits to those whose author matches the pattern.</param>
/// <param name="Committer">Limit the commits to those whose committer matches the pattern.</param>
/// <param name="Grep">Limit the commits to those whose message matches the pattern.</param>
/// <param name="Since">Show only the commits more recent than the specified date.</param>
/// <param name="Until">Show only the commits older than the specified date.</param>
/// <param name="After">A synonym for <c>--since</c>.</param>
/// <param name="Before">A synonym for <c>--until</c>.</param>
/// <param name="DiffFilter">Select only the commits that change the files of the specified types.</param>
/// <param name="All">Pretend as if all the refs are listed on the command line.</param>
/// <param name="FirstParent">Follow only the first parent commit upon seeing a merge commit.</param>
/// <param name="NoMerges">Do not show the merge commits.</param>
/// <param name="Merges">Show only the merge commits.</param>
/// <param name="MinParents">Show only the commits with at least the specified number of the parents.</param>
/// <param name="MaxParents">Show only the commits with at most the specified number of the parents.</param>
/// <param name="Follow">Continue listing the history of a file beyond the renames, which requires exactly one path.</param>
/// <param name="Graph">Draw a text-based graphical representation of the commit history.</param>
/// <param name="Stat">Generate a diffstat for each commit.</param>
/// <param name="NameOnly">Show only the names of the changed files.</param>
/// <param name="NameStatus">Show the names and the status of the changed files.</param>
/// <param name="NumStat">Show the diffstat in a machine-friendly format.</param>
/// <param name="ShortStat">Output only the last line of the diffstat.</param>
/// <param name="Patch">Generate the patch for each commit.</param>
/// <param name="NoPatch">Suppress the diff output.</param>
/// <param name="Reverse">Output the commits in the reverse order.</param>
/// <param name="TopoOrder">Show the commits in the topological order.</param>
/// <param name="DateOrder">Show the commits in the commit timestamp order.</param>
/// <param name="AbbrevCommit">Show the abbreviated commit object names.</param>
/// <param name="Decorate">Print the ref names of the commits, optionally with the specified style.</param>
/// <param name="NoDecorate">Do not print the ref names of the commits.</param>
/// <param name="Source">Print the ref name that was used to reach the commit.</param>
/// <param name="Encoding">Re-code the commit log messages in the specified encoding.</param>
/// <param name="NoColor">Do not show the colored output.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLog(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Revisions,
    IEnumerable<string> Pathspecs,
    string DirectoryPath = "",
    bool? NoPager = null,
    int? MaxCount = null,
    int? Skip = null,
    bool? Oneline = null,
    string Format = "",
    string Date = "",
    string Author = "",
    string Committer = "",
    string Grep = "",
    string Since = "",
    string Until = "",
    string After = "",
    string Before = "",
    string DiffFilter = "",
    bool? All = null,
    bool? FirstParent = null,
    bool? NoMerges = null,
    bool? Merges = null,
    int? MinParents = null,
    int? MaxParents = null,
    bool? Follow = null,
    bool? Graph = null,
    bool? Stat = null,
    bool? NameOnly = null,
    bool? NameStatus = null,
    bool? NumStat = null,
    bool? ShortStat = null,
    bool? Patch = null,
    bool? NoPatch = null,
    bool? Reverse = null,
    bool? TopoOrder = null,
    bool? DateOrder = null,
    bool? AbbrevCommit = null,
    string Decorate = "",
    bool? NoDecorate = null,
    bool? Source = null,
    string Encoding = "",
    bool? NoColor = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLog(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLog()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("log");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(MaxCount.ToArgs("--max-count", "="));
        cmd = cmd.AddArgs(Skip.ToArgs("--skip", "="));
        cmd = cmd.AddArgs(Format.ToArgs("--format", "="));
        cmd = cmd.AddArgs(Date.ToArgs("--date", "="));
        cmd = cmd.AddArgs(Author.ToArgs("--author", "="));
        cmd = cmd.AddArgs(Committer.ToArgs("--committer", "="));
        cmd = cmd.AddArgs(Grep.ToArgs("--grep", "="));
        cmd = cmd.AddArgs(Since.ToArgs("--since", "="));
        cmd = cmd.AddArgs(Until.ToArgs("--until", "="));
        cmd = cmd.AddArgs(After.ToArgs("--after", "="));
        cmd = cmd.AddArgs(Before.ToArgs("--before", "="));
        cmd = cmd.AddArgs(DiffFilter.ToArgs("--diff-filter", "="));
        cmd = cmd.AddArgs(MinParents.ToArgs("--min-parents", "="));
        cmd = cmd.AddArgs(MaxParents.ToArgs("--max-parents", "="));
        cmd = cmd.AddArgs(Decorate.ToArgs("--decorate", "="));
        cmd = cmd.AddArgs(Encoding.ToArgs("--encoding", "="));
        cmd = cmd.AddBooleanArgs(
            ("--oneline", Oneline),
            ("--all", All),
            ("--first-parent", FirstParent),
            ("--no-merges", NoMerges),
            ("--merges", Merges),
            ("--follow", Follow),
            ("--graph", Graph),
            ("--stat", Stat),
            ("--name-only", NameOnly),
            ("--name-status", NameStatus),
            ("--numstat", NumStat),
            ("--shortstat", ShortStat),
            ("--patch", Patch),
            ("--no-patch", NoPatch),
            ("--reverse", Reverse),
            ("--topo-order", TopoOrder),
            ("--date-order", DateOrder),
            ("--abbrev-commit", AbbrevCommit),
            ("--no-decorate", NoDecorate),
            ("--source", Source),
            ("--no-color", NoColor)
        );
        cmd = cmd.AddNotEmptyArgs(Revisions.ToArray());
        // The paths always follow the "--" separator, so that a path is never taken for a revision.
        cmd = cmd.AddPathspecs(Pathspecs);

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show the commit logs.", ShortName, "log");
}

/// <summary>
/// Show various types of objects.
/// <p>
/// The <c>git show</c> command shows one or more objects, such as a commit, a tag, a tree or a blob. For a commit it shows the log message and the textual diff.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-show">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Revisions">The commits or the revision range to operate on.</param>
/// <param name="Pathspecs">The paths to limit the operation to. They are passed after the <c>--</c> separator.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Oneline">Show each commit on a single line.</param>
/// <param name="Format">Use the specified pretty format for the output, for example <c>%H</c>.</param>
/// <param name="Stat">Generate a diffstat.</param>
/// <param name="NameOnly">Show only the names of the changed files.</param>
/// <param name="NameStatus">Show the names and the status of the changed files.</param>
/// <param name="NumStat">Show the diffstat in a machine-friendly format.</param>
/// <param name="Patch">Generate the patch.</param>
/// <param name="NoPatch">Suppress the diff output.</param>
/// <param name="NoColor">Do not show the colored output.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitShow(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Revisions,
    IEnumerable<string> Pathspecs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Oneline = null,
    string Format = "",
    bool? Stat = null,
    bool? NameOnly = null,
    bool? NameStatus = null,
    bool? NumStat = null,
    bool? Patch = null,
    bool? NoPatch = null,
    bool? NoColor = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitShow(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitShow()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("show");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Format.ToArgs("--format", "="));
        cmd = cmd.AddBooleanArgs(
            ("--oneline", Oneline),
            ("--stat", Stat),
            ("--name-only", NameOnly),
            ("--name-status", NameStatus),
            ("--numstat", NumStat),
            ("--patch", Patch),
            ("--no-patch", NoPatch),
            ("--no-color", NoColor)
        );
        cmd = cmd.AddNotEmptyArgs(Revisions.ToArray());
        // The paths always follow the "--" separator, so that a path is never taken for a revision.
        cmd = cmd.AddPathspecs(Pathspecs);

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show various types of objects.", ShortName, "show");
}

/// <summary>
/// Pick out and massage the parameters.
/// <p>
/// The <c>git rev-parse</c> command is used in many porcelain-ish commands and scripts to parse the revisions and to obtain the repository information, such as the top level directory or the current branch.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-rev-parse">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Revisions">The revisions and the options to parse.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="ShowToplevel">Show the absolute path of the top-level directory.</param>
/// <param name="GitDir">Show the path to the <c>.git</c> directory.</param>
/// <param name="AbsoluteGitDir">Show the absolute path to the <c>.git</c> directory.</param>
/// <param name="GitCommonDir">Show the path to the common git directory that is shared by all the worktrees.</param>
/// <param name="GitPath">Resolve the path relative to the <c>.git</c> directory, for example <c>HEAD</c>.</param>
/// <param name="IsInsideWorkTree">Show <c>true</c> when the current directory is inside a working tree.</param>
/// <param name="IsInsideGitDir">Show <c>true</c> when the current directory is inside the git directory.</param>
/// <param name="IsBareRepository">Show <c>true</c> when the repository is bare.</param>
/// <param name="IsShallowRepository">Show <c>true</c> when the repository is shallow.</param>
/// <param name="ShowPrefix">Show the path of the current directory relative to the top-level directory.</param>
/// <param name="ShowCdup">Show the path to the top-level directory relative to the current directory.</param>
/// <param name="AbbrevRef">Show the abbreviated name of the specified ref, for example the current branch name.</param>
/// <param name="Short">Show the abbreviated object name, optionally with the specified length.</param>
/// <param name="Verify">Verify that exactly one parameter is provided and that it names an object.</param>
/// <param name="Quiet">Do not print the value, which is used with <c>--verify</c> to test a revision.</param>
/// <param name="Symbolic">Show the ref name instead of the object name where possible.</param>
/// <param name="SymbolicFullName">Show the full ref name of the specified ref.</param>
/// <param name="RevsOnly">Show only the revisions and ignore the other parameters.</param>
/// <param name="Flags">Show only the flags and ignore the other parameters.</param>
/// <param name="NoFlags">Do not try to verify that the parameters are the revision flags.</param>
/// <param name="Not">Show the revisions with the <c>^</c> prefix that negates them.</param>
/// <param name="All">Show all the refs that are found in the refs directory.</param>
/// <param name="Branches">Show the branches, optionally limited to the matching refs.</param>
/// <param name="Tags">Show the tags, optionally limited to the matching refs.</param>
/// <param name="Remotes">Show the remote-tracking branches, optionally limited to the matching refs.</param>
/// <param name="Glob">Show the refs that match the glob pattern.</param>
/// <param name="Exclude">Exclude the refs that match the pattern from the next <c>--all</c>, <c>--branches</c> or <c>--tags</c>.</param>
/// <param name="PathFormat">Control the path output: <c>absolute</c> or <c>relative</c>.</param>
/// <param name="Default">Use the specified value when the parameter does not resolve to an object.</param>
/// <param name="Since">Show the time in a format that is accepted by the other git commands.</param>
/// <param name="After">A synonym for <c>--since</c>.</param>
/// <param name="LocalEnvVars">List the environment variables that git itself sets.</param>
/// <param name="SharedIndexPath">Show the path to the shared index file in the split index mode.</param>
/// <param name="ResolveGitDir">Check whether the specified path is a git directory and show it.</param>
/// <param name="Sq">Make a single-line output that is suitable for the shell.</param>
/// <param name="SqQuote">Use the arguments as a shell program text, which is suitable for the <c>eval</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitRevParse(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Revisions,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? ShowToplevel = null,
    bool? GitDir = null,
    bool? AbsoluteGitDir = null,
    bool? GitCommonDir = null,
    string GitPath = "",
    bool? IsInsideWorkTree = null,
    bool? IsInsideGitDir = null,
    bool? IsBareRepository = null,
    bool? IsShallowRepository = null,
    bool? ShowPrefix = null,
    bool? ShowCdup = null,
    string AbbrevRef = "",
    string Short = "",
    bool? Verify = null,
    bool? Quiet = null,
    bool? Symbolic = null,
    bool? SymbolicFullName = null,
    bool? RevsOnly = null,
    bool? Flags = null,
    bool? NoFlags = null,
    bool? Not = null,
    bool? All = null,
    string Branches = "",
    string Tags = "",
    string Remotes = "",
    string Glob = "",
    string Exclude = "",
    string PathFormat = "",
    string Default = "",
    string Since = "",
    string After = "",
    bool? LocalEnvVars = null,
    bool? SharedIndexPath = null,
    string ResolveGitDir = "",
    bool? Sq = null,
    bool? SqQuote = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitRevParse(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitRevParse()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("rev-parse");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(GitPath.ToArgs("--git-path", ""));
        cmd = cmd.AddArgs(AbbrevRef.ToArgs("--abbrev-ref", "="));
        cmd = cmd.AddArgs(Short.ToArgs("--short", "="));
        cmd = cmd.AddArgs(Branches.ToArgs("--branches", "="));
        cmd = cmd.AddArgs(Tags.ToArgs("--tags", "="));
        cmd = cmd.AddArgs(Remotes.ToArgs("--remotes", "="));
        cmd = cmd.AddArgs(Glob.ToArgs("--glob", "="));
        cmd = cmd.AddArgs(Exclude.ToArgs("--exclude", "="));
        cmd = cmd.AddArgs(PathFormat.ToArgs("--path-format", "="));
        cmd = cmd.AddArgs(Default.ToArgs("--default", "="));
        cmd = cmd.AddArgs(Since.ToArgs("--since", "="));
        cmd = cmd.AddArgs(After.ToArgs("--after", "="));
        cmd = cmd.AddArgs(ResolveGitDir.ToArgs("--resolve-git-dir", "="));
        cmd = cmd.AddBooleanArgs(
            ("--show-toplevel", ShowToplevel),
            ("--git-dir", GitDir),
            ("--absolute-git-dir", AbsoluteGitDir),
            ("--git-common-dir", GitCommonDir),
            ("--is-inside-work-tree", IsInsideWorkTree),
            ("--is-inside-git-dir", IsInsideGitDir),
            ("--is-bare-repository", IsBareRepository),
            ("--is-shallow-repository", IsShallowRepository),
            ("--show-prefix", ShowPrefix),
            ("--show-cdup", ShowCdup),
            ("--verify", Verify),
            ("--quiet", Quiet),
            ("--symbolic", Symbolic),
            ("--symbolic-full-name", SymbolicFullName),
            ("--revs-only", RevsOnly),
            ("--flags", Flags),
            ("--no-flags", NoFlags),
            ("--not", Not),
            ("--all", All),
            ("--local-env-vars", LocalEnvVars),
            ("--shared-index-path", SharedIndexPath),
            ("--sq", Sq),
            ("--sq-quote", SqQuote)
        );
        cmd = cmd.AddNotEmptyArgs(Revisions.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Pick out and massage the parameters.", ShortName, "rev-parse");
}

/// <summary>
/// List the commit objects in the reverse chronological order.
/// <p>
/// The <c>git rev-list</c> command lists the commits that are reachable from the given commits and are not reachable from the commits prefixed by <c>^</c>.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-rev-list">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Revisions">The commits or the revision range to operate on.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Count">Show only the number of the commits.</param>
/// <param name="MaxCount">Limit the number of the commits to output.</param>
/// <param name="MaxAge">Limit the commits to those more recent than the specified timestamp.</param>
/// <param name="MinAge">Limit the commits to those older than the specified timestamp.</param>
/// <param name="All">Pretend as if all the refs are listed on the command line.</param>
/// <param name="Branches">Pretend as if the matching branches are listed on the command line.</param>
/// <param name="Tags">Pretend as if the matching tags are listed on the command line.</param>
/// <param name="Remotes">Pretend as if the matching remote-tracking branches are listed on the command line.</param>
/// <param name="NoMerges">Do not show the merge commits.</param>
/// <param name="Merges">Show only the merge commits.</param>
/// <param name="MinParents">Show only the commits with at least the specified number of the parents.</param>
/// <param name="MaxParents">Show only the commits with at most the specified number of the parents.</param>
/// <param name="FirstParent">Follow only the first parent commit upon seeing a merge commit.</param>
/// <param name="Reverse">Output the commits in the reverse order.</param>
/// <param name="TopoOrder">Show the commits in the topological order.</param>
/// <param name="DateOrder">Show the commits in the commit timestamp order.</param>
/// <param name="AbbrevCommit">Show the abbreviated commit object names.</param>
/// <param name="Abbrev">Use the specified number of the digits to display the object names.</param>
/// <param name="Parents">Show the parent commits as well.</param>
/// <param name="Children">Show the child commits as well.</param>
/// <param name="Objects">Show the object names along with the commits.</param>
/// <param name="Header">Show the contents of the commit in a format that is similar to the raw commit.</param>
/// <param name="Pretty">Show the commits in the specified pretty format.</param>
/// <param name="LeftRight">Mark the commits that are reachable from the left or the right side.</param>
/// <param name="Quiet">Do not print anything, which is useful together with <c>--count</c> and the exit code.</param>
/// <param name="Stdin">Read the revisions from the standard input.</param>
/// <param name="DiskUsage">Show the disk usage of the commits, optionally in a human-readable form.</param>
/// <param name="Bisect">Limit the output to the commits in the bisect range.</param>
/// <param name="ExcludeHidden">Exclude the refs that are hidden by the specified command: <c>fetch</c>, <c>receive</c> or <c>uploadpack</c>.</param>
/// <param name="Sparse">Consider the commits that are not reachable in the sparse-checkout as present.</param>
/// <param name="Unpacked">Show only the objects that are not in a pack file.</param>
/// <param name="NoObjectNames">Do not print the object names along with the paths.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitRevList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Revisions,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Count = null,
    int? MaxCount = null,
    int? MaxAge = null,
    int? MinAge = null,
    bool? All = null,
    string Branches = "",
    string Tags = "",
    string Remotes = "",
    bool? NoMerges = null,
    bool? Merges = null,
    int? MinParents = null,
    int? MaxParents = null,
    bool? FirstParent = null,
    bool? Reverse = null,
    bool? TopoOrder = null,
    bool? DateOrder = null,
    bool? AbbrevCommit = null,
    int? Abbrev = null,
    bool? Parents = null,
    bool? Children = null,
    bool? Objects = null,
    bool? Header = null,
    string Pretty = "",
    bool? LeftRight = null,
    bool? Quiet = null,
    bool? Stdin = null,
    string DiskUsage = "",
    bool? Bisect = null,
    string ExcludeHidden = "",
    bool? Sparse = null,
    bool? Unpacked = null,
    bool? NoObjectNames = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitRevList(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitRevList()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("rev-list");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(MaxCount.ToArgs("--max-count", "="));
        cmd = cmd.AddArgs(MaxAge.ToArgs("--max-age", "="));
        cmd = cmd.AddArgs(MinAge.ToArgs("--min-age", "="));
        cmd = cmd.AddArgs(Branches.ToArgs("--branches", "="));
        cmd = cmd.AddArgs(Tags.ToArgs("--tags", "="));
        cmd = cmd.AddArgs(Remotes.ToArgs("--remotes", "="));
        cmd = cmd.AddArgs(MinParents.ToArgs("--min-parents", "="));
        cmd = cmd.AddArgs(MaxParents.ToArgs("--max-parents", "="));
        cmd = cmd.AddArgs(Abbrev.ToArgs("--abbrev", "="));
        cmd = cmd.AddArgs(Pretty.ToArgs("--pretty", "="));
        cmd = cmd.AddArgs(DiskUsage.ToArgs("--disk-usage", "="));
        cmd = cmd.AddArgs(ExcludeHidden.ToArgs("--exclude-hidden", "="));
        cmd = cmd.AddBooleanArgs(
            ("--count", Count),
            ("--all", All),
            ("--no-merges", NoMerges),
            ("--merges", Merges),
            ("--first-parent", FirstParent),
            ("--reverse", Reverse),
            ("--topo-order", TopoOrder),
            ("--date-order", DateOrder),
            ("--abbrev-commit", AbbrevCommit),
            ("--parents", Parents),
            ("--children", Children),
            ("--objects", Objects),
            ("--header", Header),
            ("--left-right", LeftRight),
            ("--quiet", Quiet),
            ("--stdin", Stdin),
            ("--bisect", Bisect),
            ("--sparse", Sparse),
            ("--unpacked", Unpacked),
            ("--no-object-names", NoObjectNames)
        );
        cmd = cmd.AddNotEmptyArgs(Revisions.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List the commit objects in the reverse chronological order.", ShortName, "rev-list");
}

/// <summary>
/// Give an object a human-readable name based on an available ref.
/// <p>
/// The <c>git describe</c> command shows the most recent tag that is reachable from a commit. When the tag points to the commit itself, only the tag is shown. Otherwise it suffixes the tag name with the number of the additional commits and the abbreviated object name of the most recent commit.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-describe">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Commitishes">The commits to describe, <c>HEAD</c> by default.</param>
/// <param name="MatchPatterns">Consider only the tags that match the pattern.</param>
/// <param name="ExcludePatterns">Do not consider the tags that match the pattern.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Tags">Use any tag that is found, even an unannotated one.</param>
/// <param name="All">Use any ref that is found in the refs namespace, not only the tags.</param>
/// <param name="Long">Always use the long format, even when the tag matches exactly.</param>
/// <param name="Always">Show the abbreviated commit object name as a fallback.</param>
/// <param name="Dirty">Append the mark to the output when the working tree is dirty, which is <c>-dirty</c> by default.</param>
/// <param name="Broken">Append the mark to the output when the working tree is broken, which is <c>-broken</c> by default.</param>
/// <param name="Contains">Find the tag that comes after the commit instead of the one before.</param>
/// <param name="Abbrev">Use the specified number of the digits to display the object names.</param>
/// <param name="ExactMatch">Output only the exact matches.</param>
/// <param name="Candidates">Consider the specified number of the most recent tags, which is 10 by default.</param>
/// <param name="FirstParent">Follow only the first parent of the merge commits.</param>
/// <param name="Debug">Show the debug search strategy on the standard error.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitDescribe(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Commitishes,
    IEnumerable<string> MatchPatterns,
    IEnumerable<string> ExcludePatterns,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Tags = null,
    bool? All = null,
    bool? Long = null,
    bool? Always = null,
    string Dirty = "",
    string Broken = "",
    bool? Contains = null,
    int? Abbrev = null,
    bool? ExactMatch = null,
    int? Candidates = null,
    bool? FirstParent = null,
    bool? Debug = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitDescribe(params string[] args)
        : this(args, [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitDescribe()
        : this([], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("describe");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(MatchPatterns.ToArgs("--match", ""));
        cmd = cmd.AddArgs(ExcludePatterns.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(Dirty.ToArgs("--dirty", "="));
        cmd = cmd.AddArgs(Broken.ToArgs("--broken", "="));
        cmd = cmd.AddArgs(Abbrev.ToArgs("--abbrev", "="));
        cmd = cmd.AddArgs(Candidates.ToArgs("--candidates", "="));
        cmd = cmd.AddBooleanArgs(
            ("--tags", Tags),
            ("--all", All),
            ("--long", Long),
            ("--always", Always),
            ("--contains", Contains),
            ("--exact-match", ExactMatch),
            ("--first-parent", FirstParent),
            ("--debug", Debug)
        );
        cmd = cmd.AddNotEmptyArgs(Commitishes.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Give an object a human-readable name based on an available ref.", ShortName, "describe");
}

/// <summary>
/// Show the information about the files in the index and the working tree.
/// <p>
/// The <c>git ls-files</c> command shows the information about the files in the index and the working tree, which is used to find the tracked, the modified and the untracked files.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-ls-files">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ExcludePatterns">Skip the files that match the pattern.</param>
/// <param name="ExcludeFrom">Read the exclude patterns from the file.</param>
/// <param name="Pathspecs">The paths to limit the operation to. They are passed after the <c>--</c> separator.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Cached">Show the cached files in the output, which is the default.</param>
/// <param name="Deleted">Show the deleted files in the output.</param>
/// <param name="Modified">Show the modified files in the output.</param>
/// <param name="Others">Show the other files, which are untracked, in the output.</param>
/// <param name="Ignored">Show the ignored files in the output, which requires <c>--others</c> or <c>--cached</c>.</param>
/// <param name="Stage">Show the staged contents object name, the mode and the stage number.</param>
/// <param name="Killed">Show the files on the filesystem that need to be removed.</param>
/// <param name="Directory">Show only the names of the other directories.</param>
/// <param name="Eol">Show the line endings of the files.</param>
/// <param name="Unmerged">Show the unmerged files in the output.</param>
/// <param name="ResolveUndo">Show the resolve-undo information.</param>
/// <param name="ErrorUnmatch">Treat the file that is not in the index as an error.</param>
/// <param name="FullName">Make the output relative to the project top directory.</param>
/// <param name="WithTree">Pretend that the paths removed since the specified tree are still present.</param>
/// <param name="Deduplicate">Suppress the duplicate entries.</param>
/// <param name="Sparse">Show the sparse directories in the presence of a sparse index.</param>
/// <param name="RecurseSubmodules">Recurse through the submodules.</param>
/// <param name="Null">Separate the paths with the NUL character.</param>
/// <param name="Abbrev">Use the specified number of the digits to display the object names.</param>
/// <param name="ExcludeStandard">Add the standard git exclusions.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLsFiles(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> ExcludePatterns,
    IEnumerable<string> ExcludeFrom,
    IEnumerable<string> Pathspecs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Cached = null,
    bool? Deleted = null,
    bool? Modified = null,
    bool? Others = null,
    bool? Ignored = null,
    bool? Stage = null,
    bool? Killed = null,
    bool? Directory = null,
    bool? Eol = null,
    bool? Unmerged = null,
    bool? ResolveUndo = null,
    bool? ErrorUnmatch = null,
    bool? FullName = null,
    string WithTree = "",
    bool? Deduplicate = null,
    bool? Sparse = null,
    bool? RecurseSubmodules = null,
    bool? Null = null,
    int? Abbrev = null,
    bool? ExcludeStandard = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLsFiles(params string[] args)
        : this(args, [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLsFiles()
        : this([], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("ls-files");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(ExcludePatterns.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(ExcludeFrom.ToArgs("--exclude-from", ""));
        cmd = cmd.AddArgs(WithTree.ToArgs("--with-tree", "="));
        cmd = cmd.AddArgs(Abbrev.ToArgs("--abbrev", "="));
        cmd = cmd.AddBooleanArgs(
            ("--cached", Cached),
            ("--deleted", Deleted),
            ("--modified", Modified),
            ("--others", Others),
            ("--ignored", Ignored),
            ("--stage", Stage),
            ("--killed", Killed),
            ("--directory", Directory),
            ("--eol", Eol),
            ("--unmerged", Unmerged),
            ("--resolve-undo", ResolveUndo),
            ("--error-unmatch", ErrorUnmatch),
            ("--full-name", FullName),
            ("--deduplicate", Deduplicate),
            ("--sparse", Sparse),
            ("--recurse-submodules", RecurseSubmodules),
            ("-z", Null),
            ("--exclude-standard", ExcludeStandard)
        );
        // The paths always follow the "--" separator, so that a path is never taken for a revision.
        cmd = cmd.AddPathspecs(Pathspecs);

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show the information about the files in the index and the working tree.", ShortName, "ls-files");
}

/// <summary>
/// Print the lines that match a pattern.
/// <p>
/// The <c>git grep</c> command looks for the specified patterns in the tracked files in the working tree, the index or a given tree, and prints the matching lines.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-grep">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Revisions">The trees or the commits to search in instead of the working tree.</param>
/// <param name="Pathspecs">The paths to limit the operation to. They are passed after the <c>--</c> separator.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Pattern">The pattern to search for.</param>
/// <param name="Cached">Search in the index instead of the working tree.</param>
/// <param name="Untracked">Search in both the tracked and the untracked files.</param>
/// <param name="NoIndex">Find in the contents that are not managed by git.</param>
/// <param name="ExcludeStandard">Skip the files that are specified in the <c>.gitignore</c>.</param>
/// <param name="RecurseSubmodules">Recursively search in each submodule.</param>
/// <param name="InvertMatch">Show the non-matching lines.</param>
/// <param name="IgnoreCase">Match without the case sensitivity.</param>
/// <param name="WordRegexp">Match the patterns only at the word boundaries.</param>
/// <param name="Text">Process the binary files as text.</param>
/// <param name="LineNumber">Show the line numbers.</param>
/// <param name="Column">Show the column number of the first match.</param>
/// <param name="FullName">Show the file names relative to the top directory.</param>
/// <param name="FilesWithMatches">Show only the names of the files instead of the matching lines.</param>
/// <param name="FilesWithoutMatch">Show only the names of the files without a match.</param>
/// <param name="OnlyMatching">Show only the matching parts of a line.</param>
/// <param name="Count">Show the number of the matches instead of the matching lines.</param>
/// <param name="Quiet">Indicate a hit with the exit status without any output.</param>
/// <param name="Null">Print the NUL character after the file names.</param>
/// <param name="MaxDepth">Descend at most the specified number of the levels.</param>
/// <param name="MaxCount">Limit the number of the results per file.</param>
/// <param name="ExtendedRegexp">Use the extended POSIX regular expressions.</param>
/// <param name="BasicRegexp">Use the basic POSIX regular expressions, which is the default.</param>
/// <param name="FixedStrings">Interpret the patterns as the fixed strings.</param>
/// <param name="PerlRegexp">Use the Perl-compatible regular expressions.</param>
/// <param name="Heading">Show the file name only once above the matches from the same file.</param>
/// <param name="Break">Print an empty line between the matches from the different files.</param>
/// <param name="And">Combine the patterns with a logical and.</param>
/// <param name="Or">Combine the patterns with a logical or.</param>
/// <param name="Not">Negate the next pattern.</param>
/// <param name="AllMatch">Show only the matches from the files that match all the patterns.</param>
/// <param name="Context">Show the specified number of the context lines before and after the matches.</param>
/// <param name="BeforeContext">Show the specified number of the context lines before the matches.</param>
/// <param name="AfterContext">Show the specified number of the context lines after the matches.</param>
/// <param name="ShowFunction">Show a line with the function name before the matches.</param>
/// <param name="FunctionContext">Show the whole surrounding function.</param>
/// <param name="Threads">Use the specified number of the worker threads.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitGrep(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Revisions,
    IEnumerable<string> Pathspecs,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Pattern = "",
    bool? Cached = null,
    bool? Untracked = null,
    bool? NoIndex = null,
    bool? ExcludeStandard = null,
    bool? RecurseSubmodules = null,
    bool? InvertMatch = null,
    bool? IgnoreCase = null,
    bool? WordRegexp = null,
    bool? Text = null,
    bool? LineNumber = null,
    bool? Column = null,
    bool? FullName = null,
    bool? FilesWithMatches = null,
    bool? FilesWithoutMatch = null,
    bool? OnlyMatching = null,
    bool? Count = null,
    bool? Quiet = null,
    bool? Null = null,
    int? MaxDepth = null,
    int? MaxCount = null,
    bool? ExtendedRegexp = null,
    bool? BasicRegexp = null,
    bool? FixedStrings = null,
    bool? PerlRegexp = null,
    bool? Heading = null,
    bool? Break = null,
    bool? And = null,
    bool? Or = null,
    bool? Not = null,
    bool? AllMatch = null,
    int? Context = null,
    int? BeforeContext = null,
    int? AfterContext = null,
    bool? ShowFunction = null,
    bool? FunctionContext = null,
    int? Threads = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitGrep(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitGrep()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("grep");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(MaxDepth.ToArgs("--max-depth", ""));
        cmd = cmd.AddArgs(MaxCount.ToArgs("--max-count", "="));
        cmd = cmd.AddArgs(Context.ToArgs("--context", ""));
        cmd = cmd.AddArgs(BeforeContext.ToArgs("--before-context", ""));
        cmd = cmd.AddArgs(AfterContext.ToArgs("--after-context", ""));
        cmd = cmd.AddArgs(Threads.ToArgs("--threads", "="));
        cmd = cmd.AddBooleanArgs(
            ("--cached", Cached),
            ("--untracked", Untracked),
            ("--no-index", NoIndex),
            ("--exclude-standard", ExcludeStandard),
            ("--recurse-submodules", RecurseSubmodules),
            ("--invert-match", InvertMatch),
            ("--ignore-case", IgnoreCase),
            ("--word-regexp", WordRegexp),
            ("--text", Text),
            ("--line-number", LineNumber),
            ("--column", Column),
            ("--full-name", FullName),
            ("--files-with-matches", FilesWithMatches),
            ("--files-without-match", FilesWithoutMatch),
            ("--only-matching", OnlyMatching),
            ("--count", Count),
            ("--quiet", Quiet),
            ("-z", Null),
            ("--extended-regexp", ExtendedRegexp),
            ("--basic-regexp", BasicRegexp),
            ("--fixed-strings", FixedStrings),
            ("--perl-regexp", PerlRegexp),
            ("--heading", Heading),
            ("--break", Break),
            ("--and", And),
            ("--or", Or),
            ("--not", Not),
            ("--all-match", AllMatch),
            ("--show-function", ShowFunction),
            ("--function-context", FunctionContext)
        );
        cmd = cmd.AddNotEmptyArgs(Pattern.ToArg());
        cmd = cmd.AddNotEmptyArgs(Revisions.ToArray());
        // The paths always follow the "--" separator, so that a path is never taken for a revision.
        cmd = cmd.AddPathspecs(Pathspecs);

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print the lines that match a pattern.", ShortName, "grep");
}

/// <summary>
/// Show what revision and author last modified each line of a file.
/// <p>
/// The <c>git blame</c> command annotates each line in the given file with the information from the revision in which the line was last changed.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-blame">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="IgnoreRevs">Ignore the specified revision when blaming.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Revision">The revision to start the blame from, which is <c>HEAD</c> by default.</param>
/// <param name="File">The file to annotate.</param>
/// <param name="Lines">Process only the specified line range, for example <c>1,10</c> or <c>:MyFunction</c>.</param>
/// <param name="Porcelain">Show the output in a format that is designed for the machine consumption.</param>
/// <param name="LinePorcelain">Show the porcelain format with the per-line commit information.</param>
/// <param name="Incremental">Show the blame entries as they are found, incrementally.</param>
/// <param name="ShowName">Show the original file name.</param>
/// <param name="ShowNumber">Show the original line number.</param>
/// <param name="ShowEmail">Show the author email instead of the name.</param>
/// <param name="Root">Do not treat the root commits as boundaries.</param>
/// <param name="Minimal">Spend the extra cycles to find a better match.</param>
/// <param name="IgnoreWhitespace">Ignore the whitespace differences when finding the origins.</param>
/// <param name="IgnoreRevsFile">Ignore the revisions that are listed in the file.</param>
/// <param name="Contents">Use the contents of the file as the final image.</param>
/// <param name="Abbrev">Use the specified number of the digits to display the object names.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitBlame(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> IgnoreRevs,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Revision = "",
    string File = "",
    string Lines = "",
    bool? Porcelain = null,
    bool? LinePorcelain = null,
    bool? Incremental = null,
    bool? ShowName = null,
    bool? ShowNumber = null,
    bool? ShowEmail = null,
    bool? Root = null,
    bool? Minimal = null,
    bool? IgnoreWhitespace = null,
    string IgnoreRevsFile = "",
    string Contents = "",
    int? Abbrev = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitBlame(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitBlame()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("blame");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(IgnoreRevs.ToArgs("--ignore-rev", ""));
        cmd = cmd.AddArgs(Lines.ToArgs("-L", ""));
        cmd = cmd.AddArgs(IgnoreRevsFile.ToArgs("--ignore-revs-file", ""));
        cmd = cmd.AddArgs(Contents.ToArgs("--contents", ""));
        cmd = cmd.AddArgs(Abbrev.ToArgs("--abbrev", "="));
        cmd = cmd.AddBooleanArgs(
            ("--porcelain", Porcelain),
            ("--line-porcelain", LinePorcelain),
            ("--incremental", Incremental),
            ("--show-name", ShowName),
            ("--show-number", ShowNumber),
            ("--show-email", ShowEmail),
            ("--root", Root),
            ("--minimal", Minimal),
            ("-w", IgnoreWhitespace)
        );
        cmd = cmd.AddNotEmptyArgs(Revision.ToArg());
        cmd = cmd.AddNotEmptyArgs(File.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show what revision and author last modified each line of a file.", ShortName, "blame");
}

/// <summary>
/// Summarize the <c>git log</c> output.
/// <p>
/// The <c>git shortlog</c> command summarizes the <c>git log</c> output in a format that is suitable for the inclusion in the announcements, grouping each commit by the author.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-shortlog">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Revisions">The commits or the revision range to operate on.</param>
/// <param name="Pathspecs">The paths to limit the operation to. They are passed after the <c>--</c> separator.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Numbered">Sort the output according to the number of the commits per author.</param>
/// <param name="Summary">Suppress the commit descriptions and provide only the commit count.</param>
/// <param name="Email">Show the email address of each author.</param>
/// <param name="Committer">Group by the committer rather than the author.</param>
/// <param name="Group">Group by the specified field, either <c>author</c> or <c>committer</c>.</param>
/// <param name="LineWrap">Linewrap the output, optionally with the indent values.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitShortlog(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Revisions,
    IEnumerable<string> Pathspecs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Numbered = null,
    bool? Summary = null,
    bool? Email = null,
    bool? Committer = null,
    string Group = "",
    string LineWrap = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitShortlog(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitShortlog()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("shortlog");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Group.ToArgs("--group", "="));
        cmd = cmd.AddArgs(LineWrap.ToArgs("-w", ""));
        cmd = cmd.AddBooleanArgs(
            ("--numbered", Numbered),
            ("--summary", Summary),
            ("--email", Email),
            ("--committer", Committer)
        );
        cmd = cmd.AddNotEmptyArgs(Revisions.ToArray());
        // The paths always follow the "--" separator, so that a path is never taken for a revision.
        cmd = cmd.AddPathspecs(Pathspecs);

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Summarize the <c>git log</c> output.", ShortName, "shortlog");
}

/// <summary>
/// Create, list, delete or verify a tag object.
/// <p>
/// The <c>git tag</c> command adds a tag reference in the <c>refs/tags</c> namespace, unless <c>--list</c>, <c>--delete</c> or <c>--verify</c> is used.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-tag">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Patterns">The patterns to limit the listed or the deleted tags to.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Name">The name of the tag to create, delete or verify.</param>
/// <param name="Commit">The commit or the object to tag, <c>HEAD</c> by default.</param>
/// <param name="List">List the tags.</param>
/// <param name="Delete">Delete the tags.</param>
/// <param name="Verify">Verify the GPG signature of the tags.</param>
/// <param name="Annotate">Create an annotated tag object instead of a lightweight tag.</param>
/// <param name="Message">Use the specified tag message, which implies <c>--annotate</c>.</param>
/// <param name="MessageFile">Take the tag message from the file.</param>
/// <param name="Force">Replace the tag when it exists.</param>
/// <param name="Sign">Create an annotated and GPG-signed tag.</param>
/// <param name="Edit">Force the edit of the tag message.</param>
/// <param name="CreateReflog">Create a reflog for the tag.</param>
/// <param name="Contains">Print only the tags that contain the specified commit.</param>
/// <param name="NoContains">Print only the tags that do not contain the specified commit.</param>
/// <param name="Merged">Print only the tags that are merged into the specified commit.</param>
/// <param name="NoMerged">Print only the tags that are not merged into the specified commit.</param>
/// <param name="PointsAt">Print only the tags of the specified object.</param>
/// <param name="Sort">Sort the tags by the specified key, for example <c>-v:refname</c>.</param>
/// <param name="Format">Use the specified format for the output, for example <c>%(refname:short)</c>.</param>
/// <param name="IgnoreCase">Sort and filter the tags without the case sensitivity.</param>
/// <param name="OmitEmpty">Do not output a newline after the empty formatted refs.</param>
/// <param name="NoColumn">Do not show the tag list in columns.</param>
/// <param name="Cleanup">How to strip the spaces and the <c>#</c> comments from the message.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitTag(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Patterns,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Name = "",
    string Commit = "",
    bool? List = null,
    bool? Delete = null,
    bool? Verify = null,
    bool? Annotate = null,
    string Message = "",
    string MessageFile = "",
    bool? Force = null,
    bool? Sign = null,
    bool? Edit = null,
    bool? CreateReflog = null,
    string Contains = "",
    string NoContains = "",
    string Merged = "",
    string NoMerged = "",
    string PointsAt = "",
    string Sort = "",
    string Format = "",
    bool? IgnoreCase = null,
    bool? OmitEmpty = null,
    bool? NoColumn = null,
    string Cleanup = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitTag(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitTag()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("tag");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Message.ToArgs("--message", ""));
        cmd = cmd.AddArgs(MessageFile.ToArgs("--file", ""));
        cmd = cmd.AddArgs(Contains.ToArgs("--contains", "="));
        cmd = cmd.AddArgs(NoContains.ToArgs("--no-contains", "="));
        cmd = cmd.AddArgs(Merged.ToArgs("--merged", "="));
        cmd = cmd.AddArgs(NoMerged.ToArgs("--no-merged", "="));
        cmd = cmd.AddArgs(PointsAt.ToArgs("--points-at", "="));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", "="));
        cmd = cmd.AddArgs(Format.ToArgs("--format", "="));
        cmd = cmd.AddArgs(Cleanup.ToArgs("--cleanup", "="));
        cmd = cmd.AddBooleanArgs(
            ("--list", List),
            ("--delete", Delete),
            ("--verify", Verify),
            ("--annotate", Annotate),
            ("--force", Force),
            ("--sign", Sign),
            ("--edit", Edit),
            ("--create-reflog", CreateReflog),
            ("--ignore-case", IgnoreCase),
            ("--omit-empty", OmitEmpty),
            ("--no-column", NoColumn)
        );
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());
        cmd = cmd.AddNotEmptyArgs(Commit.ToArg());
        cmd = cmd.AddNotEmptyArgs(Patterns.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create, list, delete or verify a tag object.", ShortName, "tag");
}

/// <summary>
/// List, create, or delete the branches.
/// <p>
/// The <c>git branch</c> command lists, creates, renames or deletes the branches. The branches are created from the specified start point, which is <c>HEAD</c> by default.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-branch">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Patterns">The patterns to limit the listed or the deleted branches to.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Name">The name of the branch to create, list or change.</param>
/// <param name="StartPoint">The commit to create the branch from.</param>
/// <param name="List">List the branches.</param>
/// <param name="All">List both the remote-tracking and the local branches.</param>
/// <param name="Remotes">List or act on the remote-tracking branches.</param>
/// <param name="ShowCurrent">Show the name of the current branch.</param>
/// <param name="Delete">Delete a fully merged branch.</param>
/// <param name="Force">Force the creation, the move, the rename or the deletion.</param>
/// <param name="Move">Move or rename a branch and its reflog.</param>
/// <param name="Copy">Copy a branch and its reflog.</param>
/// <param name="SetUpstreamTo">Change the upstream information of the branch to the specified upstream.</param>
/// <param name="UnsetUpstream">Remove the upstream information of the branch.</param>
/// <param name="Track">Set the branch tracking configuration, either <c>direct</c> or <c>inherit</c>.</param>
/// <param name="Contains">Print only the branches that contain the specified commit.</param>
/// <param name="NoContains">Print only the branches that do not contain the specified commit.</param>
/// <param name="Merged">Print only the branches that are merged into the specified commit.</param>
/// <param name="NoMerged">Print only the branches that are not merged into the specified commit.</param>
/// <param name="PointsAt">Print only the branches of the specified object.</param>
/// <param name="Sort">Sort the branches by the specified key, for example <c>-committerdate</c>.</param>
/// <param name="Format">Use the specified format for the output, for example <c>%(refname:short)</c>.</param>
/// <param name="IgnoreCase">Sort and filter the branches without the case sensitivity.</param>
/// <param name="OmitEmpty">Do not output a newline after the empty formatted refs.</param>
/// <param name="NoColumn">Do not show the branch list in columns.</param>
/// <param name="CreateReflog">Create the reflog of the branch.</param>
/// <param name="Color">Use the colored output, which is <c>always</c>, <c>never</c> or <c>auto</c>.</param>
/// <param name="Quiet">Suppress the informational messages.</param>
/// <param name="Verbose">Show the hash and the subject, and the upstream branch when the value is greater than 1.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitBranch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Patterns,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Name = "",
    string StartPoint = "",
    bool? List = null,
    bool? All = null,
    bool? Remotes = null,
    bool? ShowCurrent = null,
    bool? Delete = null,
    bool? Force = null,
    bool? Move = null,
    bool? Copy = null,
    string SetUpstreamTo = "",
    bool? UnsetUpstream = null,
    string Track = "",
    string Contains = "",
    string NoContains = "",
    string Merged = "",
    string NoMerged = "",
    string PointsAt = "",
    string Sort = "",
    string Format = "",
    bool? IgnoreCase = null,
    bool? OmitEmpty = null,
    bool? NoColumn = null,
    bool? CreateReflog = null,
    string Color = "",
    bool? Quiet = null,
    bool? Verbose = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitBranch(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitBranch()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("branch");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(SetUpstreamTo.ToArgs("--set-upstream-to", "="));
        cmd = cmd.AddArgs(Track.ToArgs("--track", "="));
        cmd = cmd.AddArgs(Contains.ToArgs("--contains", "="));
        cmd = cmd.AddArgs(NoContains.ToArgs("--no-contains", "="));
        cmd = cmd.AddArgs(Merged.ToArgs("--merged", "="));
        cmd = cmd.AddArgs(NoMerged.ToArgs("--no-merged", "="));
        cmd = cmd.AddArgs(PointsAt.ToArgs("--points-at", "="));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", "="));
        cmd = cmd.AddArgs(Format.ToArgs("--format", "="));
        cmd = cmd.AddArgs(Color.ToArgs("--color", "="));
        cmd = cmd.AddBooleanArgs(
            ("--list", List),
            ("--all", All),
            ("--remotes", Remotes),
            ("--show-current", ShowCurrent),
            ("--delete", Delete),
            ("--force", Force),
            ("--move", Move),
            ("--copy", Copy),
            ("--unset-upstream", UnsetUpstream),
            ("--ignore-case", IgnoreCase),
            ("--omit-empty", OmitEmpty),
            ("--no-column", NoColumn),
            ("--create-reflog", CreateReflog),
            ("--quiet", Quiet),
            ("--verbose", Verbose)
        );
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());
        cmd = cmd.AddNotEmptyArgs(StartPoint.ToArg());
        cmd = cmd.AddNotEmptyArgs(Patterns.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List, create, or delete the branches.", ShortName, "branch");
}

/// <summary>
/// Switch the branches or restore the working tree files.
/// <p>
/// The <c>git checkout</c> command switches the branches, or restores the working tree files from the index or from the specified tree.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-checkout">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Pathspecs">The paths to limit the operation to. They are passed after the <c>--</c> separator.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Branch">The branch or the commit to check out.</param>
/// <param name="CreateBranch">Create and check out a new branch.</param>
/// <param name="ForceBranch">Create or reset and check out a branch.</param>
/// <param name="Orphan">Create and check out a new unborn branch.</param>
/// <param name="Detach">Detach the <c>HEAD</c> at the named commit.</param>
/// <param name="Force">Force the checkout, which throws away the local modifications.</param>
/// <param name="Merge">Perform a three-way merge with the new branch.</param>
/// <param name="Conflict">The conflict style: <c>merge</c>, <c>diff3</c> or <c>zdiff3</c>.</param>
/// <param name="Track">Set the branch tracking configuration, either <c>direct</c> or <c>inherit</c>.</param>
/// <param name="Ours">Check out the current branch version of the unmerged files.</param>
/// <param name="Theirs">Check out the other branch version of the unmerged files.</param>
/// <param name="OverwriteIgnore">Update the ignored files, which is the default.</param>
/// <param name="IgnoreOtherWorktrees">Do not check if another worktree is holding the given ref.</param>
/// <param name="IgnoreSkipWorktreeBits">Do not limit the pathspecs to the sparse entries only.</param>
/// <param name="Patch">Select the hunks interactively.</param>
/// <param name="Progress">Force the progress reporting.</param>
/// <param name="RecurseSubmodules">Control the recursive update of the submodules, for example <c>check</c>, <c>on-demand</c> or <c>no</c>.</param>
/// <param name="PathspecFromFile">Read the pathspecs from the file, or from the standard input when the value is <c>-</c>.</param>
/// <param name="PathspecFileNul">With <c>--pathspec-from-file</c>, separate the pathspec elements with the NUL character.</param>
/// <param name="Quiet">Suppress the progress reporting.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitCheckout(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Pathspecs,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Branch = "",
    string CreateBranch = "",
    string ForceBranch = "",
    string Orphan = "",
    bool? Detach = null,
    bool? Force = null,
    bool? Merge = null,
    string Conflict = "",
    string Track = "",
    bool? Ours = null,
    bool? Theirs = null,
    bool? OverwriteIgnore = null,
    bool? IgnoreOtherWorktrees = null,
    bool? IgnoreSkipWorktreeBits = null,
    bool? Patch = null,
    bool? Progress = null,
    string RecurseSubmodules = "",
    string PathspecFromFile = "",
    bool? PathspecFileNul = null,
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitCheckout(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitCheckout()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("checkout");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(CreateBranch.ToArgs("-b", ""));
        cmd = cmd.AddArgs(ForceBranch.ToArgs("-B", ""));
        cmd = cmd.AddArgs(Orphan.ToArgs("--orphan", ""));
        cmd = cmd.AddArgs(Conflict.ToArgs("--conflict", "="));
        cmd = cmd.AddArgs(Track.ToArgs("--track", "="));
        cmd = cmd.AddArgs(RecurseSubmodules.ToArgs("--recurse-submodules", "="));
        cmd = cmd.AddArgs(PathspecFromFile.ToArgs("--pathspec-from-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--detach", Detach),
            ("--force", Force),
            ("--merge", Merge),
            ("--ours", Ours),
            ("--theirs", Theirs),
            ("--overwrite-ignore", OverwriteIgnore),
            ("--ignore-other-worktrees", IgnoreOtherWorktrees),
            ("--ignore-skip-worktree-bits", IgnoreSkipWorktreeBits),
            ("--patch", Patch),
            ("--progress", Progress),
            ("--pathspec-file-nul", PathspecFileNul),
            ("--quiet", Quiet)
        );
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());
        // The paths always follow the "--" separator, so that a path is never taken for a revision.
        cmd = cmd.AddPathspecs(Pathspecs);

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Switch the branches or restore the working tree files.", ShortName, "checkout");
}

/// <summary>
/// Switch the branches.
/// <p>
/// The <c>git switch</c> command switches to the specified branch. The working tree and the index files are updated to match the branch, and neither the new nor the modified files are touched.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-switch">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Branch">The branch to switch to.</param>
/// <param name="Create">Create and switch to a new branch.</param>
/// <param name="ForceCreate">Create or reset and switch to a branch.</param>
/// <param name="Detach">Detach the <c>HEAD</c> at the named commit.</param>
/// <param name="DiscardChanges">Throw away the local modifications, which is like <c>--force</c>.</param>
/// <param name="Force">Force the checkout, which throws away the local modifications.</param>
/// <param name="Merge">Perform a three-way merge with the new branch.</param>
/// <param name="Conflict">The conflict style: <c>merge</c>, <c>diff3</c> or <c>zdiff3</c>.</param>
/// <param name="Track">Set the branch tracking configuration, either <c>direct</c> or <c>inherit</c>.</param>
/// <param name="Orphan">Create and switch to a new unborn branch.</param>
/// <param name="OverwriteIgnore">Update the ignored files, which is the default.</param>
/// <param name="IgnoreOtherWorktrees">Do not check if another worktree is holding the given ref.</param>
/// <param name="Progress">Force the progress reporting.</param>
/// <param name="RecurseSubmodules">Control the recursive update of the submodules, for example <c>check</c>, <c>on-demand</c> or <c>no</c>.</param>
/// <param name="Quiet">Suppress the progress reporting.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitSwitch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Branch = "",
    string Create = "",
    string ForceCreate = "",
    bool? Detach = null,
    bool? DiscardChanges = null,
    bool? Force = null,
    bool? Merge = null,
    string Conflict = "",
    string Track = "",
    string Orphan = "",
    bool? OverwriteIgnore = null,
    bool? IgnoreOtherWorktrees = null,
    bool? Progress = null,
    string RecurseSubmodules = "",
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitSwitch(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitSwitch()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("switch");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Create.ToArgs("--create", ""));
        cmd = cmd.AddArgs(ForceCreate.ToArgs("--force-create", ""));
        cmd = cmd.AddArgs(Conflict.ToArgs("--conflict", "="));
        cmd = cmd.AddArgs(Track.ToArgs("--track", "="));
        cmd = cmd.AddArgs(Orphan.ToArgs("--orphan", ""));
        cmd = cmd.AddArgs(RecurseSubmodules.ToArgs("--recurse-submodules", "="));
        cmd = cmd.AddBooleanArgs(
            ("--detach", Detach),
            ("--discard-changes", DiscardChanges),
            ("--force", Force),
            ("--merge", Merge),
            ("--overwrite-ignore", OverwriteIgnore),
            ("--ignore-other-worktrees", IgnoreOtherWorktrees),
            ("--progress", Progress),
            ("--quiet", Quiet)
        );
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Switch the branches.", ShortName, "switch");
}

/// <summary>
/// Join two or more development histories together.
/// <p>
/// The <c>git merge</c> command incorporates the changes from the named commits, since the time their histories diverged from the current branch, into the current branch.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-merge">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Revisions">The commits or the revision range to operate on.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="NoFastForward">Create a merge commit even when the merge resolves as a fast-forward.</param>
/// <param name="FastForward">Allow a fast-forward, which is the default.</param>
/// <param name="FastForwardOnly">Refuse to merge and exit with a non-zero status unless the current <c>HEAD</c> is already up to date or the merge can be resolved as a fast-forward.</param>
/// <param name="Squash">Produce the working tree and the index state as if a real merge happened, without making a commit.</param>
/// <param name="Commit">Perform a commit when the merge succeeds, which is the default.</param>
/// <param name="NoCommit">Stop before creating the merge commit.</param>
/// <param name="Edit">Invoke an editor before committing the successful merge.</param>
/// <param name="Log">Add at most the specified number of the shortlog entries to the merge commit message.</param>
/// <param name="Stat">Show a diffstat at the end of the merge.</param>
/// <param name="Summary">A synonym for <c>--stat</c>.</param>
/// <param name="Message">Set the commit message of the merge commit.</param>
/// <param name="MessageFile">Read the commit message of the merge commit from the file.</param>
/// <param name="IntoName">Use the name instead of the real target branch name.</param>
/// <param name="AllowUnrelatedHistories">Allow the merging of the histories that do not share a common ancestor.</param>
/// <param name="Autostash">Create a temporary stash before the operation and apply it after the operation.</param>
/// <param name="VerifySignatures">Verify that the named commit has a valid GPG signature.</param>
/// <param name="Abort">Abort the current in-progress merge.</param>
/// <param name="Continue">Continue the current in-progress merge.</param>
/// <param name="Quit">Abort the current in-progress merge but leave the index and the working tree alone.</param>
/// <param name="Progress">Force the progress reporting.</param>
/// <param name="Strategy">The merge strategy to use, for example <c>ort</c>, <c>recursive</c> or <c>subtree</c>.</param>
/// <param name="StrategyOption">An option for the selected merge strategy, for example <c>theirs</c> or <c>ours</c>.</param>
/// <param name="Signoff">Add a <c>Signed-off-by</c> trailer to the commit message.</param>
/// <param name="GpgSign">GPG-sign the commit.</param>
/// <param name="NoVerify">Bypass the pre-commit and the commit-msg hooks.</param>
/// <param name="Quiet">Suppress the output.</param>
/// <param name="Verbose">Be more verbose.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitMerge(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Revisions,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? NoFastForward = null,
    bool? FastForward = null,
    bool? FastForwardOnly = null,
    bool? Squash = null,
    bool? Commit = null,
    bool? NoCommit = null,
    bool? Edit = null,
    string Log = "",
    bool? Stat = null,
    bool? Summary = null,
    string Message = "",
    string MessageFile = "",
    string IntoName = "",
    bool? AllowUnrelatedHistories = null,
    bool? Autostash = null,
    bool? VerifySignatures = null,
    bool? Abort = null,
    bool? Continue = null,
    bool? Quit = null,
    bool? Progress = null,
    string Strategy = "",
    string StrategyOption = "",
    bool? Signoff = null,
    bool? GpgSign = null,
    bool? NoVerify = null,
    bool? Quiet = null,
    bool? Verbose = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitMerge(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitMerge()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("merge");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Log.ToArgs("--log", "="));
        cmd = cmd.AddArgs(Message.ToArgs("--message", ""));
        cmd = cmd.AddArgs(MessageFile.ToArgs("--file", ""));
        cmd = cmd.AddArgs(IntoName.ToArgs("--into-name", ""));
        cmd = cmd.AddArgs(Strategy.ToArgs("--strategy", "="));
        cmd = cmd.AddArgs(StrategyOption.ToArgs("--strategy-option", "="));
        cmd = cmd.AddBooleanArgs(
            ("--no-ff", NoFastForward),
            ("--ff", FastForward),
            ("--ff-only", FastForwardOnly),
            ("--squash", Squash),
            ("--commit", Commit),
            ("--no-commit", NoCommit),
            ("--edit", Edit),
            ("--stat", Stat),
            ("--summary", Summary),
            ("--allow-unrelated-histories", AllowUnrelatedHistories),
            ("--autostash", Autostash),
            ("--verify-signatures", VerifySignatures),
            ("--abort", Abort),
            ("--continue", Continue),
            ("--quit", Quit),
            ("--progress", Progress),
            ("--signoff", Signoff),
            ("--gpg-sign", GpgSign),
            ("--no-verify", NoVerify),
            ("--quiet", Quiet),
            ("--verbose", Verbose)
        );
        cmd = cmd.AddNotEmptyArgs(Revisions.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Join two or more development histories together.", ShortName, "merge");
}

/// <summary>
/// Reapply the commits on top of another base tip.
/// <p>
/// The <c>git rebase</c> command reapplies the commits of the current branch on top of the specified upstream, which is a way to integrate the changes without a merge commit.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-rebase">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Execs">Add an exec line after each commit of the editable list.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Upstream">The upstream branch or the commit to rebase onto.</param>
/// <param name="Branch">The branch to rebase, which is the current branch by default.</param>
/// <param name="Onto">Rebase onto the specified branch instead of the upstream.</param>
/// <param name="KeepBase">Use the merge base of the upstream and the branch as the current base.</param>
/// <param name="Interactive">Let the user edit the list of the commits to rebase.</param>
/// <param name="Merge">Use the merging strategies to rebase.</param>
/// <param name="Apply">Use the applying strategies to rebase.</param>
/// <param name="Root">Rebase all the reachable commits up to the root.</param>
/// <param name="Autosquash">Move the commits that begin with <c>squash!</c> or <c>fixup!</c> under the interactive rebase.</param>
/// <param name="UpdateRefs">Update the branches that point to the commits that are being rebased.</param>
/// <param name="RebaseMerges">Rebase the merges instead of skipping them, optionally with the specified mode.</param>
/// <param name="ForkPoint">Use the merge-base fork point to refine the upstream.</param>
/// <param name="Whitespace">The whitespace action that is passed to <c>git apply</c>.</param>
/// <param name="IgnoreWhitespace">Ignore the changes in the whitespace.</param>
/// <param name="Empty">How to handle the commits that become empty: <c>drop</c>, <c>keep</c> or <c>stop</c>.</param>
/// <param name="ForceRebase">Cherry-pick all the commits, even those that are unchanged.</param>
/// <param name="NoFastForward">Cherry-pick all the commits, even those that are unchanged.</param>
/// <param name="CommitterDateIsAuthorDate">Make the committer date match the author date.</param>
/// <param name="ResetAuthorDate">Ignore the author date and use the current date.</param>
/// <param name="RescheduleFailedExec">Automatically reschedule any exec that fails.</param>
/// <param name="ReapplyCherryPicks">Apply all the changes, even those that are already present upstream.</param>
/// <param name="ShowCurrentPatch">Show the patch file that is being applied or merged.</param>
/// <param name="Continue">Continue the current in-progress rebase.</param>
/// <param name="Skip">Skip the current patch and continue.</param>
/// <param name="Abort">Abort the current in-progress rebase and check out the original branch.</param>
/// <param name="Quit">Abort the current in-progress rebase but keep the <c>HEAD</c> where it is.</param>
/// <param name="EditTodo">Edit the todo list during an interactive rebase.</param>
/// <param name="Autostash">Create a temporary stash before the operation and apply it after the operation.</param>
/// <param name="NoStat">Do not show the diffstat of what changed upstream.</param>
/// <param name="Stat">Show the diffstat of what changed upstream.</param>
/// <param name="RerereAutoupdate">Update the index with the reused conflict resolution.</param>
/// <param name="Strategy">The merge strategy to use, for example <c>ort</c>, <c>recursive</c> or <c>subtree</c>.</param>
/// <param name="StrategyOption">An option for the selected merge strategy, for example <c>theirs</c> or <c>ours</c>.</param>
/// <param name="Signoff">Add a <c>Signed-off-by</c> trailer to the commit message.</param>
/// <param name="GpgSign">GPG-sign the commit.</param>
/// <param name="NoVerify">Bypass the pre-commit and the commit-msg hooks.</param>
/// <param name="Quiet">Suppress the output.</param>
/// <param name="Verbose">Be more verbose.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitRebase(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Execs,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Upstream = "",
    string Branch = "",
    string Onto = "",
    bool? KeepBase = null,
    bool? Interactive = null,
    bool? Merge = null,
    bool? Apply = null,
    bool? Root = null,
    bool? Autosquash = null,
    bool? UpdateRefs = null,
    string RebaseMerges = "",
    bool? ForkPoint = null,
    string Whitespace = "",
    bool? IgnoreWhitespace = null,
    string Empty = "",
    bool? ForceRebase = null,
    bool? NoFastForward = null,
    bool? CommitterDateIsAuthorDate = null,
    bool? ResetAuthorDate = null,
    bool? RescheduleFailedExec = null,
    bool? ReapplyCherryPicks = null,
    bool? ShowCurrentPatch = null,
    bool? Continue = null,
    bool? Skip = null,
    bool? Abort = null,
    bool? Quit = null,
    bool? EditTodo = null,
    bool? Autostash = null,
    bool? NoStat = null,
    bool? Stat = null,
    bool? RerereAutoupdate = null,
    string Strategy = "",
    string StrategyOption = "",
    bool? Signoff = null,
    bool? GpgSign = null,
    bool? NoVerify = null,
    bool? Quiet = null,
    bool? Verbose = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitRebase(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitRebase()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("rebase");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Execs.ToArgs("--exec", ""));
        cmd = cmd.AddArgs(Onto.ToArgs("--onto", ""));
        cmd = cmd.AddArgs(RebaseMerges.ToArgs("--rebase-merges", "="));
        cmd = cmd.AddArgs(Whitespace.ToArgs("--whitespace", "="));
        cmd = cmd.AddArgs(Empty.ToArgs("--empty", "="));
        cmd = cmd.AddArgs(Strategy.ToArgs("--strategy", "="));
        cmd = cmd.AddArgs(StrategyOption.ToArgs("--strategy-option", "="));
        cmd = cmd.AddBooleanArgs(
            ("--keep-base", KeepBase),
            ("--interactive", Interactive),
            ("--merge", Merge),
            ("--apply", Apply),
            ("--root", Root),
            ("--autosquash", Autosquash),
            ("--update-refs", UpdateRefs),
            ("--fork-point", ForkPoint),
            ("--ignore-whitespace", IgnoreWhitespace),
            ("--force-rebase", ForceRebase),
            ("--no-ff", NoFastForward),
            ("--committer-date-is-author-date", CommitterDateIsAuthorDate),
            ("--reset-author-date", ResetAuthorDate),
            ("--reschedule-failed-exec", RescheduleFailedExec),
            ("--reapply-cherry-picks", ReapplyCherryPicks),
            ("--show-current-patch", ShowCurrentPatch),
            ("--continue", Continue),
            ("--skip", Skip),
            ("--abort", Abort),
            ("--quit", Quit),
            ("--edit-todo", EditTodo),
            ("--autostash", Autostash),
            ("--no-stat", NoStat),
            ("--stat", Stat),
            ("--rerere-autoupdate", RerereAutoupdate),
            ("--signoff", Signoff),
            ("--gpg-sign", GpgSign),
            ("--no-verify", NoVerify),
            ("--quiet", Quiet),
            ("--verbose", Verbose)
        );
        cmd = cmd.AddNotEmptyArgs(Upstream.ToArg());
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Reapply the commits on top of another base tip.", ShortName, "rebase");
}

/// <summary>
/// Reset the current <c>HEAD</c> to the specified state.
/// <p>
/// The <c>git reset</c> command resets the current <c>HEAD</c> to the specified state. The <c>--soft</c> mode resets only the <c>HEAD</c>, the <c>--mixed</c> mode resets the <c>HEAD</c> and the index, and the <c>--hard</c> mode resets the <c>HEAD</c>, the index and the working tree.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-reset">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Pathspecs">The paths to limit the operation to. They are passed after the <c>--</c> separator.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Revision">The commit to reset to, <c>HEAD</c> by default.</param>
/// <param name="Soft">Reset only the <c>HEAD</c>.</param>
/// <param name="Mixed">Reset the <c>HEAD</c> and the index, which is the default.</param>
/// <param name="Hard">Reset the <c>HEAD</c>, the index and the working tree.</param>
/// <param name="Merge">Reset the <c>HEAD</c>, the index and the working tree, but keep the local changes that differ.</param>
/// <param name="Keep">Reset the <c>HEAD</c> but keep the local changes.</param>
/// <param name="Patch">Select the hunks interactively.</param>
/// <param name="IntentToAdd">Record only the fact that the removed paths will be added later.</param>
/// <param name="RecurseSubmodules">Control the recursive update of the submodules, for example <c>check</c>, <c>on-demand</c> or <c>no</c>.</param>
/// <param name="PathspecFromFile">Read the pathspecs from the file, or from the standard input when the value is <c>-</c>.</param>
/// <param name="PathspecFileNul">With <c>--pathspec-from-file</c>, separate the pathspec elements with the NUL character.</param>
/// <param name="Quiet">Be quiet, and report only the errors.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitReset(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Pathspecs,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Revision = "",
    bool? Soft = null,
    bool? Mixed = null,
    bool? Hard = null,
    bool? Merge = null,
    bool? Keep = null,
    bool? Patch = null,
    bool? IntentToAdd = null,
    string RecurseSubmodules = "",
    string PathspecFromFile = "",
    bool? PathspecFileNul = null,
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitReset(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitReset()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("reset");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(RecurseSubmodules.ToArgs("--recurse-submodules", "="));
        cmd = cmd.AddArgs(PathspecFromFile.ToArgs("--pathspec-from-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--soft", Soft),
            ("--mixed", Mixed),
            ("--hard", Hard),
            ("--merge", Merge),
            ("--keep", Keep),
            ("--patch", Patch),
            ("--intent-to-add", IntentToAdd),
            ("--pathspec-file-nul", PathspecFileNul),
            ("--quiet", Quiet)
        );
        cmd = cmd.AddNotEmptyArgs(Revision.ToArg());
        // The paths always follow the "--" separator, so that a path is never taken for a revision.
        cmd = cmd.AddPathspecs(Pathspecs);

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Reset the current <c>HEAD</c> to the specified state.", ShortName, "reset");
}

/// <summary>
/// Restore the working tree files.
/// <p>
/// The <c>git restore</c> command restores the specified paths in the working tree from the restore source, or restores the index entries when <c>--staged</c> is used.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-restore">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Pathspecs">The paths to limit the operation to. They are passed after the <c>--</c> separator.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Source">The tree to restore the files from, which is the index or the <c>HEAD</c> by default.</param>
/// <param name="Staged">Restore the index instead of the working tree.</param>
/// <param name="Worktree">Restore the working tree, which is the default.</param>
/// <param name="Ours">Check out the current branch version of the unmerged files.</param>
/// <param name="Theirs">Check out the other branch version of the unmerged files.</param>
/// <param name="Merge">Perform a three-way merge with the new branch.</param>
/// <param name="Conflict">The conflict style: <c>merge</c>, <c>diff3</c> or <c>zdiff3</c>.</param>
/// <param name="IgnoreUnmerged">Ignore the unmerged entries.</param>
/// <param name="Overlay">Use the overlay mode.</param>
/// <param name="Patch">Select the hunks interactively.</param>
/// <param name="IgnoreSkipWorktreeBits">Do not limit the pathspecs to the sparse entries only.</param>
/// <param name="Progress">Force the progress reporting.</param>
/// <param name="RecurseSubmodules">Control the recursive update of the submodules, for example <c>check</c>, <c>on-demand</c> or <c>no</c>.</param>
/// <param name="PathspecFromFile">Read the pathspecs from the file, or from the standard input when the value is <c>-</c>.</param>
/// <param name="PathspecFileNul">With <c>--pathspec-from-file</c>, separate the pathspec elements with the NUL character.</param>
/// <param name="Quiet">Suppress the progress reporting.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitRestore(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Pathspecs,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Source = "",
    bool? Staged = null,
    bool? Worktree = null,
    bool? Ours = null,
    bool? Theirs = null,
    bool? Merge = null,
    string Conflict = "",
    bool? IgnoreUnmerged = null,
    bool? Overlay = null,
    bool? Patch = null,
    bool? IgnoreSkipWorktreeBits = null,
    bool? Progress = null,
    string RecurseSubmodules = "",
    string PathspecFromFile = "",
    bool? PathspecFileNul = null,
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitRestore(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitRestore()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("restore");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Source.ToArgs("--source", "="));
        cmd = cmd.AddArgs(Conflict.ToArgs("--conflict", "="));
        cmd = cmd.AddArgs(RecurseSubmodules.ToArgs("--recurse-submodules", "="));
        cmd = cmd.AddArgs(PathspecFromFile.ToArgs("--pathspec-from-file", ""));
        cmd = cmd.AddBooleanArgs(
            ("--staged", Staged),
            ("--worktree", Worktree),
            ("--ours", Ours),
            ("--theirs", Theirs),
            ("--merge", Merge),
            ("--ignore-unmerged", IgnoreUnmerged),
            ("--overlay", Overlay),
            ("--patch", Patch),
            ("--ignore-skip-worktree-bits", IgnoreSkipWorktreeBits),
            ("--progress", Progress),
            ("--pathspec-file-nul", PathspecFileNul),
            ("--quiet", Quiet)
        );
        // The paths always follow the "--" separator, so that a path is never taken for a revision.
        cmd = cmd.AddPathspecs(Pathspecs);

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Restore the working tree files.", ShortName, "restore");
}

/// <summary>
/// Revert some existing commits.
/// <p>
/// The <c>git revert</c> command creates a new commit that reverts the changes that were introduced by the specified commits.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-revert">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Revisions">The commits or the revision range to operate on.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="NoCommit">Do not create the commits automatically, but only change the index and the working tree.</param>
/// <param name="Edit">Edit the commit message before committing.</param>
/// <param name="Mainline">Select the parent number of the mainline when reverting a merge.</param>
/// <param name="Cleanup">How to strip the spaces and the <c>#</c> comments from the message.</param>
/// <param name="Reference">Use the <c>reference</c> format to refer to the commits.</param>
/// <param name="Continue">Resume the revert sequence.</param>
/// <param name="Skip">Skip the current commit and continue.</param>
/// <param name="Abort">Cancel the revert sequence.</param>
/// <param name="Quit">End the revert sequence.</param>
/// <param name="RerereAutoupdate">Update the index with the reused conflict resolution.</param>
/// <param name="Strategy">The merge strategy to use, for example <c>ort</c>, <c>recursive</c> or <c>subtree</c>.</param>
/// <param name="StrategyOption">An option for the selected merge strategy, for example <c>theirs</c> or <c>ours</c>.</param>
/// <param name="Signoff">Add a <c>Signed-off-by</c> trailer to the commit message.</param>
/// <param name="GpgSign">GPG-sign the commit.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitRevert(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Revisions,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? NoCommit = null,
    bool? Edit = null,
    int? Mainline = null,
    string Cleanup = "",
    bool? Reference = null,
    bool? Continue = null,
    bool? Skip = null,
    bool? Abort = null,
    bool? Quit = null,
    bool? RerereAutoupdate = null,
    string Strategy = "",
    string StrategyOption = "",
    bool? Signoff = null,
    bool? GpgSign = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitRevert(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitRevert()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("revert");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Mainline.ToArgs("--mainline", ""));
        cmd = cmd.AddArgs(Cleanup.ToArgs("--cleanup", "="));
        cmd = cmd.AddArgs(Strategy.ToArgs("--strategy", "="));
        cmd = cmd.AddArgs(StrategyOption.ToArgs("--strategy-option", "="));
        cmd = cmd.AddBooleanArgs(
            ("--no-commit", NoCommit),
            ("--edit", Edit),
            ("--reference", Reference),
            ("--continue", Continue),
            ("--skip", Skip),
            ("--abort", Abort),
            ("--quit", Quit),
            ("--rerere-autoupdate", RerereAutoupdate),
            ("--signoff", Signoff),
            ("--gpg-sign", GpgSign)
        );
        cmd = cmd.AddNotEmptyArgs(Revisions.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Revert some existing commits.", ShortName, "revert");
}

/// <summary>
/// Apply the changes that some existing commits introduce.
/// <p>
/// The <c>git cherry-pick</c> command applies the changes that the specified commits introduce, and records a new commit for each of them.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-cherry-pick">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Revisions">The commits or the revision range to operate on.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="NoCommit">Apply the changes to the working tree and the index without creating a commit.</param>
/// <param name="Edit">Edit the commit message before committing.</param>
/// <param name="Mainline">Select the parent number of the mainline when cherry-picking a merge.</param>
/// <param name="Cleanup">How to strip the spaces and the <c>#</c> comments from the message.</param>
/// <param name="FastForward">Allow a fast-forward when the commit is the parent of the <c>HEAD</c>.</param>
/// <param name="RecordSource">Append a line that names the source commit to the commit message.</param>
/// <param name="AllowEmpty">Preserve the initially empty commits.</param>
/// <param name="AllowEmptyMessage">Allow the commits with the empty messages.</param>
/// <param name="Empty">How to handle the commits that become empty: <c>stop</c>, <c>drop</c> or <c>keep</c>.</param>
/// <param name="Continue">Resume the cherry-pick sequence.</param>
/// <param name="Skip">Skip the current commit and continue.</param>
/// <param name="Abort">Cancel the cherry-pick sequence.</param>
/// <param name="Quit">End the cherry-pick sequence.</param>
/// <param name="RerereAutoupdate">Update the index with the reused conflict resolution.</param>
/// <param name="Strategy">The merge strategy to use, for example <c>ort</c>, <c>recursive</c> or <c>subtree</c>.</param>
/// <param name="StrategyOption">An option for the selected merge strategy, for example <c>theirs</c> or <c>ours</c>.</param>
/// <param name="Signoff">Add a <c>Signed-off-by</c> trailer to the commit message.</param>
/// <param name="GpgSign">GPG-sign the commit.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitCherryPick(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Revisions,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? NoCommit = null,
    bool? Edit = null,
    int? Mainline = null,
    string Cleanup = "",
    bool? FastForward = null,
    bool? RecordSource = null,
    bool? AllowEmpty = null,
    bool? AllowEmptyMessage = null,
    string Empty = "",
    bool? Continue = null,
    bool? Skip = null,
    bool? Abort = null,
    bool? Quit = null,
    bool? RerereAutoupdate = null,
    string Strategy = "",
    string StrategyOption = "",
    bool? Signoff = null,
    bool? GpgSign = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitCherryPick(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitCherryPick()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("cherry-pick");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Mainline.ToArgs("--mainline", ""));
        cmd = cmd.AddArgs(Cleanup.ToArgs("--cleanup", "="));
        cmd = cmd.AddArgs(Empty.ToArgs("--empty", "="));
        cmd = cmd.AddArgs(Strategy.ToArgs("--strategy", "="));
        cmd = cmd.AddArgs(StrategyOption.ToArgs("--strategy-option", "="));
        cmd = cmd.AddBooleanArgs(
            ("--no-commit", NoCommit),
            ("--edit", Edit),
            ("--ff", FastForward),
            ("-x", RecordSource),
            ("--allow-empty", AllowEmpty),
            ("--allow-empty-message", AllowEmptyMessage),
            ("--continue", Continue),
            ("--skip", Skip),
            ("--abort", Abort),
            ("--quit", Quit),
            ("--rerere-autoupdate", RerereAutoupdate),
            ("--signoff", Signoff),
            ("--gpg-sign", GpgSign)
        );
        cmd = cmd.AddNotEmptyArgs(Revisions.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Apply the changes that some existing commits introduce.", ShortName, "cherry-pick");
}

/// <summary>
/// Apply a patch to the files and to the index.
/// <p>
/// The <c>git apply</c> command applies a patch to the files and optionally to the index, and it is the mechanism that the other git commands use, such as <c>git am</c> and the rebase.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-apply">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Patches">The patch files to apply, or the standard input when there is none.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Stat">Show the diffstat of the input instead of applying the patch.</param>
/// <param name="NumStat">Show the number of the added and the deleted lines in a decimal notation.</param>
/// <param name="Summary">Show the summary of the input instead of applying the patch.</param>
/// <param name="Check">Check whether the patch is applicable instead of applying it.</param>
/// <param name="Index">Make sure that the patch is applicable to the current index.</param>
/// <param name="Cached">Apply the patch without touching the working tree.</param>
/// <param name="Apply">Also apply the patch, which is used with <c>--stat</c>, <c>--summary</c> or <c>--check</c>.</param>
/// <param name="ThreeWay">Attempt a three-way merge and fall back on the normal patch when it fails.</param>
/// <param name="Reverse">Apply the patch in the reverse order.</param>
/// <param name="Reject">Leave the rejected hunks in the corresponding <c>*.rej</c> files.</param>
/// <param name="AllowOverlap">Allow the overlapping hunks.</param>
/// <param name="InaccurateEof">Tolerate the incorrectly detected missing new line at the end of a file.</param>
/// <param name="Recount">Do not trust the line counts in the hunk headers.</param>
/// <param name="DirectoryRoot">Prepend the root to all the file names.</param>
/// <param name="AllowEmpty">Do not return an error for the empty patches.</param>
/// <param name="UnidiffZero">Do not expect at least one line of the context.</param>
/// <param name="IgnoreSpaceChange">Ignore the changes in the whitespace when finding the context.</param>
/// <param name="IgnoreWhitespace">Ignore the changes in the whitespace when finding the context.</param>
/// <param name="Whitespace">Detect the new or the modified lines that have the whitespace errors.</param>
/// <param name="Exclude">Do not apply the changes that match the path.</param>
/// <param name="Include">Apply only the changes that match the path.</param>
/// <param name="Strip">Remove the specified number of the leading slashes from the traditional diff paths.</param>
/// <param name="UnsafePaths">Accept a patch that touches the paths outside the working area.</param>
/// <param name="Null">Separate the paths with the NUL character.</param>
/// <param name="Quiet">Suppress the output.</param>
/// <param name="Verbose">Be more verbose.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitApply(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Patches,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Stat = null,
    bool? NumStat = null,
    bool? Summary = null,
    bool? Check = null,
    bool? Index = null,
    bool? Cached = null,
    bool? Apply = null,
    bool? ThreeWay = null,
    bool? Reverse = null,
    bool? Reject = null,
    bool? AllowOverlap = null,
    bool? InaccurateEof = null,
    bool? Recount = null,
    string DirectoryRoot = "",
    bool? AllowEmpty = null,
    bool? UnidiffZero = null,
    bool? IgnoreSpaceChange = null,
    bool? IgnoreWhitespace = null,
    string Whitespace = "",
    string Exclude = "",
    string Include = "",
    int? Strip = null,
    bool? UnsafePaths = null,
    bool? Null = null,
    bool? Quiet = null,
    bool? Verbose = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitApply(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitApply()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("apply");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(DirectoryRoot.ToArgs("--directory", ""));
        cmd = cmd.AddArgs(Whitespace.ToArgs("--whitespace", "="));
        cmd = cmd.AddArgs(Exclude.ToArgs("--exclude", "="));
        cmd = cmd.AddArgs(Include.ToArgs("--include", "="));
        cmd = cmd.AddArgs(Strip.ToArgs("-p", ""));
        cmd = cmd.AddBooleanArgs(
            ("--stat", Stat),
            ("--numstat", NumStat),
            ("--summary", Summary),
            ("--check", Check),
            ("--index", Index),
            ("--cached", Cached),
            ("--apply", Apply),
            ("--3way", ThreeWay),
            ("--reverse", Reverse),
            ("--reject", Reject),
            ("--allow-overlap", AllowOverlap),
            ("--inaccurate-eof", InaccurateEof),
            ("--recount", Recount),
            ("--allow-empty", AllowEmpty),
            ("--unidiff-zero", UnidiffZero),
            ("--ignore-space-change", IgnoreSpaceChange),
            ("--ignore-whitespace", IgnoreWhitespace),
            ("--unsafe-paths", UnsafePaths),
            ("-z", Null),
            ("--quiet", Quiet),
            ("--verbose", Verbose)
        );
        cmd = cmd.AddNotEmptyArgs(Patches.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Apply a patch to the files and to the index.", ShortName, "apply");
}

/// <summary>
/// Apply a series of the patches from a mailbox.
/// <p>
/// The <c>git am</c> command splits the mailboxes that are given on the standard input or in the files, and applies them to the current branch to create the commits.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-am">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="MailFiles">The mailbox files or the mail directories to apply, or the standard input when there is none.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="ThreeWay">Fall back on the three-way merging when the patch does not apply.</param>
/// <param name="Keep">Pass the <c>-k</c> flag to <c>git mailinfo</c>.</param>
/// <param name="KeepNonPatch">Pass the <c>-b</c> flag to <c>git mailinfo</c>, which keeps the bracketed subject prefix.</param>
/// <param name="MessageId">Pass the <c>-m</c> flag to <c>git mailinfo</c> to use the Message-Id as the commit message.</param>
/// <param name="KeepCr">Pass the <c>--keep-cr</c> flag to <c>git mailsplit</c>.</param>
/// <param name="Scissors">Strip everything before a scissors line.</param>
/// <param name="Utf8">Re-code the mail into UTF-8, which is the default.</param>
/// <param name="AllowEmpty">Record the empty patch as an empty commit.</param>
/// <param name="Empty">How to handle the empty patches: <c>stop</c>, <c>drop</c> or <c>keep</c>.</param>
/// <param name="Whitespace">The whitespace action that is passed through to <c>git apply</c>.</param>
/// <param name="IgnoreSpaceChange">Ignore the changes in the whitespace, which is passed through to <c>git apply</c>.</param>
/// <param name="IgnoreWhitespace">Ignore the changes in the whitespace, which is passed through to <c>git apply</c>.</param>
/// <param name="DirectoryRoot">The root that is prepended to all the file names, which is passed through to <c>git apply</c>.</param>
/// <param name="Exclude">Do not apply the changes that match the path, which is passed through to <c>git apply</c>.</param>
/// <param name="Include">Apply only the changes that match the path, which is passed through to <c>git apply</c>.</param>
/// <param name="Reject">Leave the rejected hunks in the <c>*.rej</c> files, which is passed through to <c>git apply</c>.</param>
/// <param name="Strip">Remove the specified number of the leading slashes, which is passed through to <c>git apply</c>.</param>
/// <param name="CommitterDateIsAuthorDate">Use the author date as the committer date.</param>
/// <param name="IgnoreDate">Use the current timestamp for the author date.</param>
/// <param name="RerereAutoupdate">Update the index with the reused conflict resolution.</param>
/// <param name="Continue">Continue applying the patches after resolving a conflict.</param>
/// <param name="Skip">Skip the current patch.</param>
/// <param name="Abort">Restore the original branch and abort the patching operation.</param>
/// <param name="Quit">Abort the patching operation but keep the <c>HEAD</c> where it is.</param>
/// <param name="ShowCurrentPatch">Show the patch that is being applied, optionally in the <c>raw</c> form.</param>
/// <param name="Signoff">Add a <c>Signed-off-by</c> trailer to the commit message.</param>
/// <param name="GpgSign">GPG-sign the commits.</param>
/// <param name="NoVerify">Bypass the <c>pre-applypatch</c> and the <c>applypatch-msg</c> hooks.</param>
/// <param name="Quiet">Suppress the output.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitAm(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> MailFiles,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? ThreeWay = null,
    bool? Keep = null,
    bool? KeepNonPatch = null,
    bool? MessageId = null,
    bool? KeepCr = null,
    bool? Scissors = null,
    bool? Utf8 = null,
    bool? AllowEmpty = null,
    string Empty = "",
    string Whitespace = "",
    bool? IgnoreSpaceChange = null,
    bool? IgnoreWhitespace = null,
    string DirectoryRoot = "",
    string Exclude = "",
    string Include = "",
    bool? Reject = null,
    int? Strip = null,
    bool? CommitterDateIsAuthorDate = null,
    bool? IgnoreDate = null,
    bool? RerereAutoupdate = null,
    bool? Continue = null,
    bool? Skip = null,
    bool? Abort = null,
    bool? Quit = null,
    string ShowCurrentPatch = "",
    bool? Signoff = null,
    bool? GpgSign = null,
    bool? NoVerify = null,
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitAm(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitAm()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("am");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Empty.ToArgs("--empty", "="));
        cmd = cmd.AddArgs(Whitespace.ToArgs("--whitespace", "="));
        cmd = cmd.AddArgs(DirectoryRoot.ToArgs("--directory", ""));
        cmd = cmd.AddArgs(Exclude.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(Include.ToArgs("--include", ""));
        cmd = cmd.AddArgs(Strip.ToArgs("-p", ""));
        cmd = cmd.AddArgs(ShowCurrentPatch.ToArgs("--show-current-patch", "="));
        cmd = cmd.AddBooleanArgs(
            ("--3way", ThreeWay),
            ("--keep", Keep),
            ("--keep-non-patch", KeepNonPatch),
            ("--message-id", MessageId),
            ("--keep-cr", KeepCr),
            ("--scissors", Scissors),
            ("--utf8", Utf8),
            ("--allow-empty", AllowEmpty),
            ("--ignore-space-change", IgnoreSpaceChange),
            ("--ignore-whitespace", IgnoreWhitespace),
            ("--reject", Reject),
            ("--committer-date-is-author-date", CommitterDateIsAuthorDate),
            ("--ignore-date", IgnoreDate),
            ("--rerere-autoupdate", RerereAutoupdate),
            ("--continue", Continue),
            ("--skip", Skip),
            ("--abort", Abort),
            ("--quit", Quit),
            ("--signoff", Signoff),
            ("--gpg-sign", GpgSign),
            ("--no-verify", NoVerify),
            ("--quiet", Quiet)
        );
        cmd = cmd.AddNotEmptyArgs(MailFiles.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Apply a series of the patches from a mailbox.", ShortName, "am");
}

/// <summary>
/// Prepare the patches for the e-mail submission.
/// <p>
/// The <c>git format-patch</c> command prepares each commit in a format that is suitable for the e-mail submission, so that it can be applied with <c>git am</c>.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-format-patch">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Revisions">The commits or the revision range to operate on.</param>
/// <param name="To">Add a <c>To:</c> header with the specified email.</param>
/// <param name="Cc">Add a <c>Cc:</c> header with the specified email.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Stdout">Print the patches to the standard output instead of writing the files.</param>
/// <param name="Numbered">Use the <c>[PATCH n/m]</c> subject even with a single patch.</param>
/// <param name="NoNumbered">Use the <c>[PATCH]</c> subject even with the multiple patches.</param>
/// <param name="NumberedFiles">Use a simple number sequence for the output file names.</param>
/// <param name="CoverLetter">Generate a cover letter.</param>
/// <param name="Signoff">Add a <c>Signed-off-by</c> trailer to each patch.</param>
/// <param name="KeepSubject">Do not strip or add the <c>[PATCH]</c> prefix in the subject.</param>
/// <param name="Binary">Output the binary diffs that can be applied.</param>
/// <param name="ZeroCommit">Output the all-zero hash in the <c>From</c> header.</param>
/// <param name="IgnoreIfInUpstream">Do not include a patch that matches a commit upstream.</param>
/// <param name="NoStat">Show the patch format instead of the default patch with the diffstat.</param>
/// <param name="Suffix">Use the specified suffix instead of <c>.patch</c>.</param>
/// <param name="StartNumber">Start the numbering of the patches at the specified number instead of 1.</param>
/// <param name="RerollCount">Mark the series as the Nth re-roll.</param>
/// <param name="SubjectPrefix">Use the specified prefix instead of <c>[PATCH]</c>.</param>
/// <param name="OutputDirectory">Store the resulting files in the directory.</param>
/// <param name="From">Set the <c>From</c> address to the specified identity.</param>
/// <param name="InReplyTo">Make the first mail a reply to the specified message identifier.</param>
/// <param name="Thread">Enable the message threading, with the <c>shallow</c> or the <c>deep</c> style.</param>
/// <param name="Attach">Create the patches as the attachments.</param>
/// <param name="Signature">Add the specified signature to the messages.</param>
/// <param name="SignatureFile">Add a signature that is read from the file.</param>
/// <param name="Base">Add the prerequisite tree information to the patch series.</param>
/// <param name="Interdiff">Show the changes against the specified revision in the cover letter or in a single patch.</param>
/// <param name="RangeDiff">Show the changes against the specified refspec in the cover letter or in a single patch.</param>
/// <param name="CreationFactor">The percentage by which the creation is weighted.</param>
/// <param name="Rfc">Use the <c>[RFC PATCH]</c> prefix instead of the <c>[PATCH]</c>.</param>
/// <param name="Quiet">Do not print the patch file names.</param>
/// <param name="Progress">Force the progress reporting even when it is not attached to a terminal.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitFormatPatch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Revisions,
    IEnumerable<string> To,
    IEnumerable<string> Cc,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Stdout = null,
    bool? Numbered = null,
    bool? NoNumbered = null,
    bool? NumberedFiles = null,
    bool? CoverLetter = null,
    bool? Signoff = null,
    bool? KeepSubject = null,
    bool? Binary = null,
    bool? ZeroCommit = null,
    bool? IgnoreIfInUpstream = null,
    bool? NoStat = null,
    string Suffix = "",
    int? StartNumber = null,
    int? RerollCount = null,
    string SubjectPrefix = "",
    string OutputDirectory = "",
    string From = "",
    string InReplyTo = "",
    string Thread = "",
    string Attach = "",
    string Signature = "",
    string SignatureFile = "",
    string Base = "",
    string Interdiff = "",
    string RangeDiff = "",
    int? CreationFactor = null,
    bool? Rfc = null,
    bool? Quiet = null,
    bool? Progress = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitFormatPatch(params string[] args)
        : this(args, [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitFormatPatch()
        : this([], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("format-patch");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(To.ToArgs("--to", ""));
        cmd = cmd.AddArgs(Cc.ToArgs("--cc", ""));
        cmd = cmd.AddArgs(Suffix.ToArgs("--suffix", "="));
        cmd = cmd.AddArgs(StartNumber.ToArgs("--start-number", "="));
        cmd = cmd.AddArgs(RerollCount.ToArgs("--reroll-count", "="));
        cmd = cmd.AddArgs(SubjectPrefix.ToArgs("--subject-prefix", "="));
        cmd = cmd.AddArgs(OutputDirectory.ToArgs("--output-directory", ""));
        cmd = cmd.AddArgs(From.ToArgs("--from", ""));
        cmd = cmd.AddArgs(InReplyTo.ToArgs("--in-reply-to", ""));
        cmd = cmd.AddArgs(Thread.ToArgs("--thread", "="));
        cmd = cmd.AddArgs(Attach.ToArgs("--attach", ""));
        cmd = cmd.AddArgs(Signature.ToArgs("--signature", ""));
        cmd = cmd.AddArgs(SignatureFile.ToArgs("--signature-file", ""));
        cmd = cmd.AddArgs(Base.ToArgs("--base", "="));
        cmd = cmd.AddArgs(Interdiff.ToArgs("--interdiff", ""));
        cmd = cmd.AddArgs(RangeDiff.ToArgs("--range-diff", ""));
        cmd = cmd.AddArgs(CreationFactor.ToArgs("--creation-factor", "="));
        cmd = cmd.AddBooleanArgs(
            ("--stdout", Stdout),
            ("--numbered", Numbered),
            ("--no-numbered", NoNumbered),
            ("--numbered-files", NumberedFiles),
            ("--cover-letter", CoverLetter),
            ("--signoff", Signoff),
            ("--keep-subject", KeepSubject),
            ("--binary", Binary),
            ("--zero-commit", ZeroCommit),
            ("--ignore-if-in-upstream", IgnoreIfInUpstream),
            ("--no-stat", NoStat),
            ("--rfc", Rfc),
            ("--quiet", Quiet),
            ("--progress", Progress)
        );
        cmd = cmd.AddNotEmptyArgs(Revisions.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Prepare the patches for the e-mail submission.", ShortName, "format-patch");
}

/// <summary>
/// Compare two commit ranges.
/// <p>
/// The <c>git range-diff</c> command shows the difference between two versions of a patch series, which is useful to review the changes between the re-rolls.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-range-diff">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Ranges">The two commit ranges to compare, for example <c>old-base..old-tip new-base..new-tip</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="CreationFactor">The percentage by which the creation is weighted.</param>
/// <param name="NoDualColor">Use the simple diff colors.</param>
/// <param name="DualColor">Use the two-sided coloring, which is the default.</param>
/// <param name="Notes">Show the notes in the output, optionally from the specified notes ref.</param>
/// <param name="NoNotes">Do not show any notes.</param>
/// <param name="LeftOnly">Emit only the output that is related to the first range.</param>
/// <param name="RightOnly">Emit only the output that is related to the second range.</param>
/// <param name="Stat">Generate the diffstat of the commit changes.</param>
/// <param name="NameOnly">Show only the names of the changed files.</param>
/// <param name="NameStatus">Show the names and the status of the changed files.</param>
/// <param name="Patch">Generate the patches of the commit changes.</param>
/// <param name="NoPatch">Suppress the diff output.</param>
/// <param name="Color">Show the colored output, which is <c>always</c>, <c>never</c> or <c>auto</c>.</param>
/// <param name="FullIndex">Show the full pre-image and post-image object names.</param>
/// <param name="Binary">Output the binary diffs.</param>
/// <param name="IgnoreSpaceChange">Ignore the changes in the amount of the whitespace.</param>
/// <param name="IgnoreBlankLines">Ignore the changes whose lines are all blank.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitRangeDiff(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Ranges,
    string DirectoryPath = "",
    bool? NoPager = null,
    int? CreationFactor = null,
    bool? NoDualColor = null,
    bool? DualColor = null,
    string Notes = "",
    bool? NoNotes = null,
    bool? LeftOnly = null,
    bool? RightOnly = null,
    bool? Stat = null,
    bool? NameOnly = null,
    bool? NameStatus = null,
    bool? Patch = null,
    bool? NoPatch = null,
    string Color = "",
    bool? FullIndex = null,
    bool? Binary = null,
    bool? IgnoreSpaceChange = null,
    bool? IgnoreBlankLines = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitRangeDiff(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitRangeDiff()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("range-diff");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(CreationFactor.ToArgs("--creation-factor", "="));
        cmd = cmd.AddArgs(Notes.ToArgs("--notes", "="));
        cmd = cmd.AddArgs(Color.ToArgs("--color", "="));
        cmd = cmd.AddBooleanArgs(
            ("--no-dual-color", NoDualColor),
            ("--dual-color", DualColor),
            ("--no-notes", NoNotes),
            ("--left-only", LeftOnly),
            ("--right-only", RightOnly),
            ("--stat", Stat),
            ("--name-only", NameOnly),
            ("--name-status", NameStatus),
            ("--patch", Patch),
            ("--no-patch", NoPatch),
            ("--full-index", FullIndex),
            ("--binary", Binary),
            ("--ignore-space-change", IgnoreSpaceChange),
            ("--ignore-blank-lines", IgnoreBlankLines)
        );
        cmd = cmd.AddNotEmptyArgs(Ranges.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Compare two commit ranges.", ShortName, "range-diff");
}

/// <summary>
/// Create an archive of the files from a named tree.
/// <p>
/// The <c>git archive</c> command creates an archive of the files from a named tree, which is often used to package a release without the version control metadata.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-archive">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="AddFiles">Add the untracked file to the archive.</param>
/// <param name="AddVirtualFiles">Add the untracked file that is given in the format <c>path:content</c> to the archive.</param>
/// <param name="Pathspecs">The paths to limit the operation to. They are passed after the <c>--</c> separator.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Treeish">The tree or the commit to create the archive from.</param>
/// <param name="Format">The archive format, for example <c>tar</c>, <c>zip</c> or <c>tar.gz</c>.</param>
/// <param name="Prefix">Prepend the prefix to each path name in the archive.</param>
/// <param name="Output">Write the archive to the file.</param>
/// <param name="List">List the supported archive formats.</param>
/// <param name="WorktreeAttributes">Read the <c>.gitattributes</c> in the working directory.</param>
/// <param name="Remote">Retrieve the archive from the remote repository.</param>
/// <param name="Exec">The path to the remote <c>git-upload-archive</c> command.</param>
/// <param name="Mtime">Set the modification time of the archive entries.</param>
/// <param name="Verbose">Report the archived files on the standard error.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitArchive(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> AddFiles,
    IEnumerable<string> AddVirtualFiles,
    IEnumerable<string> Pathspecs,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Treeish = "",
    string Format = "",
    string Prefix = "",
    string Output = "",
    bool? List = null,
    bool? WorktreeAttributes = null,
    string Remote = "",
    string Exec = "",
    string Mtime = "",
    bool? Verbose = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitArchive(params string[] args)
        : this(args, [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitArchive()
        : this([], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("archive");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(AddFiles.ToArgs("--add-file", ""));
        cmd = cmd.AddArgs(AddVirtualFiles.ToArgs("--add-virtual-file", ""));
        cmd = cmd.AddArgs(Format.ToArgs("--format", "="));
        cmd = cmd.AddArgs(Prefix.ToArgs("--prefix", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Remote.ToArgs("--remote", ""));
        cmd = cmd.AddArgs(Exec.ToArgs("--exec", ""));
        cmd = cmd.AddArgs(Mtime.ToArgs("--mtime", ""));
        cmd = cmd.AddBooleanArgs(
            ("--list", List),
            ("--worktree-attributes", WorktreeAttributes),
            ("--verbose", Verbose)
        );
        cmd = cmd.AddNotEmptyArgs(Treeish.ToArg());
        // The paths always follow the "--" separator, so that a path is never taken for a revision.
        cmd = cmd.AddPathspecs(Pathspecs);

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create an archive of the files from a named tree.", ShortName, "archive");
}

/// <summary>
/// Remove the untracked files from the working tree.
/// <p>
/// The <c>git clean</c> command removes the untracked files from the working tree. Without <c>--dry-run</c> or <c>--interactive</c>, the removal is destructive.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-clean">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="Excludes">Add the pattern to the ignore rules.</param>
/// <param name="Pathspecs">The paths to limit the operation to. They are passed after the <c>--</c> separator.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="DryRun">Do not remove anything, only show what would be removed.</param>
/// <param name="Force">Force the removal, which is required when the configuration does not define a <c>clean.requireForce</c> of false.</param>
/// <param name="Directories">Remove the whole directories as well.</param>
/// <param name="Ignored">Remove the ignored files as well.</param>
/// <param name="IgnoredOnly">Remove only the ignored files.</param>
/// <param name="Interactive">Clean interactively.</param>
/// <param name="Quiet">Do not print the names of the removed files.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitClean(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> Excludes,
    IEnumerable<string> Pathspecs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? DryRun = null,
    bool? Force = null,
    bool? Directories = null,
    bool? Ignored = null,
    bool? IgnoredOnly = null,
    bool? Interactive = null,
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitClean(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitClean()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("clean");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Excludes.ToArgs("--exclude", ""));
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--force", Force),
            ("-d", Directories),
            ("-x", Ignored),
            ("-X", IgnoredOnly),
            ("--interactive", Interactive),
            ("--quiet", Quiet)
        );
        // The paths always follow the "--" separator, so that a path is never taken for a revision.
        cmd = cmd.AddPathspecs(Pathspecs);

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove the untracked files from the working tree.", ShortName, "clean");
}

/// <summary>
/// Cleanup the unnecessary files and optimize the local repository.
/// <p>
/// The <c>git gc</c> command runs a number of the housekeeping tasks, such as compressing the file revisions, which is done with the loose objects packing, removing the unreachable objects, and packing the refs.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-gc">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Aggressive">Be more thorough, which increases the run time.</param>
/// <param name="Auto">Enable the auto-gc mode, which honours <c>gc.auto</c> and <c>gc.autoPackLimit</c>.</param>
/// <param name="Prune">Prune the unreferenced objects, optionally with the specified date.</param>
/// <param name="Cruft">Pack the unreferenced objects separately.</param>
/// <param name="MaxCruftSize">With <c>--cruft</c>, limit the size of the new cruft packs.</param>
/// <param name="KeepLargestPack">Repack all the other packs except the largest pack.</param>
/// <param name="Force">Force running the gc even if there may be another gc running.</param>
/// <param name="Quiet">Suppress the progress reporting.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitGc(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Aggressive = null,
    bool? Auto = null,
    string Prune = "",
    bool? Cruft = null,
    string MaxCruftSize = "",
    bool? KeepLargestPack = null,
    bool? Force = null,
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitGc(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitGc()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("gc");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Prune.ToArgs("--prune", "="));
        cmd = cmd.AddArgs(MaxCruftSize.ToArgs("--max-cruft-size", "="));
        cmd = cmd.AddBooleanArgs(
            ("--aggressive", Aggressive),
            ("--auto", Auto),
            ("--cruft", Cruft),
            ("--keep-largest-pack", KeepLargestPack),
            ("--force", Force),
            ("--quiet", Quiet)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Cleanup the unnecessary files and optimize the local repository.", ShortName, "gc");
}

/// <summary>
/// Download the objects and the refs from another repository.
/// <p>
/// The <c>git fetch</c> command fetches the branches and the tags from one or more other repositories, along with the objects that are necessary to complete their histories.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-fetch">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="RefSpecs">The refs to fetch, for example <c>main</c> or <c>refs/heads/*:refs/remotes/origin/*</c>.</param>
/// <param name="ShallowExcludes">Deepen a shallow clone by excluding the specified revisions.</param>
/// <param name="ServerOptions">The option to transmit to the server, which is passed through to the remote helper.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Remote">The remote repository to fetch from.</param>
/// <param name="All">Fetch from all the remotes.</param>
/// <param name="Multiple">Allow the merging of several remotes in a single fetch.</param>
/// <param name="Append">Append the fetched ref names to the <c>.git/FETCH_HEAD</c> instead of overwriting it.</param>
/// <param name="Atomic">Use an atomic transaction to update the local refs.</param>
/// <param name="Force">Force the overwriting of the local ref when it does not match the remote.</param>
/// <param name="Keep">Keep the downloaded pack.</param>
/// <param name="UpdateHeadOk">Allow the updating of the ref that is named by the <c>HEAD</c>.</param>
/// <param name="Refetch">Re-fetch without negotiating the common commits.</param>
/// <param name="WriteFetchHead">Write the fetched refs to the <c>FETCH_HEAD</c> file.</param>
/// <param name="AutoMaintenance">Run the <c>maintenance --auto</c> after fetching.</param>
/// <param name="AutoGc">A synonym for <c>--auto-maintenance</c>.</param>
/// <param name="ShowForcedUpdates">Check for the forced updates on all the updated branches.</param>
/// <param name="WriteCommitGraph">Write the commit graph after fetching.</param>
/// <param name="Porcelain">Show the output in a machine-readable format.</param>
/// <param name="PruneTags">Prune the local tags that are no longer on the remote.</param>
/// <param name="UploadPack">The path to <c>git-upload-pack</c> on the remote end.</param>
/// <param name="Deepen">Deepen the history of a shallow repository by the specified number of the commits.</param>
/// <param name="NegotiateOnly">Do not fetch a pack file, but print the ancestors of the negotiation tips.</param>
/// <param name="Prefetch">Modify the refspec to place all the refs within the <c>refs/prefetch/</c> namespace.</param>
/// <param name="Filter">The partial clone filter.</param>
/// <param name="Depth">Create a shallow history truncated to the specified number of commits.</param>
/// <param name="ShallowSince">Deepen or shorten the history to include all the reachable commits after the specified time, for example <c>2013-01-02</c> or <c>2 weeks ago</c>.</param>
/// <param name="Jobs">The number of the submodules fetched in parallel.</param>
/// <param name="Prune">Prune the remote-tracking branches that are no longer on the remote.</param>
/// <param name="NoTags">Do not fetch any tags.</param>
/// <param name="TagsSwitch">Fetch all the tags and the associated objects.</param>
/// <param name="SetUpstream">Set the upstream tracking for the branch.</param>
/// <param name="RecurseSubmodules">Control the recursive update of the submodules, for example <c>check</c>, <c>on-demand</c> or <c>no</c>.</param>
/// <param name="UpdateShallow">Accept refs that update the <c>.git/shallow</c> file.</param>
/// <param name="Refmap">Specify the refmap of the remote.</param>
/// <param name="NegotiationTip">Report that only the objects reachable from the specified commit are present.</param>
/// <param name="Progress">Force the progress reporting even when it is not attached to a terminal.</param>
/// <param name="Quiet">Suppress the output.</param>
/// <param name="Verbose">Be more verbose.</param>
/// <param name="Ipv4">Use IPv4 addresses only.</param>
/// <param name="Ipv6">Use IPv6 addresses only.</param>
/// <param name="DryRun">Show what would be done without changing anything.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitFetch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> RefSpecs,
    IEnumerable<string> ShallowExcludes,
    IEnumerable<string> ServerOptions,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Remote = "",
    bool? All = null,
    bool? Multiple = null,
    bool? Append = null,
    bool? Atomic = null,
    bool? Force = null,
    bool? Keep = null,
    bool? UpdateHeadOk = null,
    bool? Refetch = null,
    bool? WriteFetchHead = null,
    bool? AutoMaintenance = null,
    bool? AutoGc = null,
    bool? ShowForcedUpdates = null,
    bool? WriteCommitGraph = null,
    bool? Porcelain = null,
    bool? PruneTags = null,
    string UploadPack = "",
    int? Deepen = null,
    bool? NegotiateOnly = null,
    bool? Prefetch = null,
    string Filter = "",
    int? Depth = null,
    string ShallowSince = "",
    int? Jobs = null,
    bool? Prune = null,
    bool? NoTags = null,
    bool? TagsSwitch = null,
    bool? SetUpstream = null,
    string RecurseSubmodules = "",
    bool? UpdateShallow = null,
    string Refmap = "",
    string NegotiationTip = "",
    bool? Progress = null,
    bool? Quiet = null,
    bool? Verbose = null,
    bool? Ipv4 = null,
    bool? Ipv6 = null,
    bool? DryRun = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitFetch(params string[] args)
        : this(args, [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitFetch()
        : this([], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("fetch");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(ShallowExcludes.ToArgs("--shallow-exclude", ""));
        cmd = cmd.AddArgs(ServerOptions.ToArgs("--server-option", ""));
        cmd = cmd.AddArgs(UploadPack.ToArgs("--upload-pack", ""));
        cmd = cmd.AddArgs(Deepen.ToArgs("--deepen", "="));
        cmd = cmd.AddArgs(Filter.ToArgs("--filter", "="));
        cmd = cmd.AddArgs(Depth.ToArgs("--depth", "="));
        cmd = cmd.AddArgs(ShallowSince.ToArgs("--shallow-since", "="));
        cmd = cmd.AddArgs(Jobs.ToArgs("--jobs", "="));
        cmd = cmd.AddArgs(RecurseSubmodules.ToArgs("--recurse-submodules", "="));
        cmd = cmd.AddArgs(Refmap.ToArgs("--refmap", ""));
        cmd = cmd.AddArgs(NegotiationTip.ToArgs("--negotiation-tip", "="));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--multiple", Multiple),
            ("--append", Append),
            ("--atomic", Atomic),
            ("--force", Force),
            ("--keep", Keep),
            ("--update-head-ok", UpdateHeadOk),
            ("--refetch", Refetch),
            ("--write-fetch-head", WriteFetchHead),
            ("--auto-maintenance", AutoMaintenance),
            ("--auto-gc", AutoGc),
            ("--show-forced-updates", ShowForcedUpdates),
            ("--write-commit-graph", WriteCommitGraph),
            ("--porcelain", Porcelain),
            ("--prune-tags", PruneTags),
            ("--negotiate-only", NegotiateOnly),
            ("--prefetch", Prefetch),
            ("--prune", Prune),
            ("--no-tags", NoTags),
            ("--tags", TagsSwitch),
            ("--set-upstream", SetUpstream),
            ("--update-shallow", UpdateShallow),
            ("--progress", Progress),
            ("--quiet", Quiet),
            ("--verbose", Verbose),
            ("-4", Ipv4),
            ("-6", Ipv6),
            ("--dry-run", DryRun)
        );
        cmd = cmd.AddNotEmptyArgs(Remote.ToArg());
        cmd = cmd.AddNotEmptyArgs(RefSpecs.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Download the objects and the refs from another repository.", ShortName, "fetch");
}

/// <summary>
/// Fetch from and integrate with another repository or a local branch.
/// <p>
/// The <c>git pull</c> command incorporates the changes from a remote repository into the current branch, which is a <c>git fetch</c> followed by a <c>git merge</c> or a <c>git rebase</c>.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-pull">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="RefSpecs">The refs to pull, for example <c>main</c>.</param>
/// <param name="ShallowExcludes">Deepen a shallow clone by excluding the specified revisions.</param>
/// <param name="ServerOptions">The option to transmit to the server, which is passed through to the remote helper.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Remote">The remote repository to pull from.</param>
/// <param name="Rebase">Incorporate the changes by rebasing rather than merging: <c>false</c>, <c>true</c>, <c>merges</c> or <c>interactive</c>.</param>
/// <param name="FastForward">Allow a fast-forward, which is the default.</param>
/// <param name="FastForwardOnly">Abort when a fast-forward is not possible.</param>
/// <param name="NoFastForward">Create a merge commit even when the merge resolves as a fast-forward.</param>
/// <param name="Squash">Create a single commit instead of doing a merge.</param>
/// <param name="Commit">Perform a commit when the merge succeeds, which is the default.</param>
/// <param name="NoCommit">Stop before creating the merge commit.</param>
/// <param name="Edit">Invoke an editor before committing the successful merge.</param>
/// <param name="Log">Add at most the specified number of the shortlog entries to the merge commit message.</param>
/// <param name="Stat">Show a diffstat at the end of the merge.</param>
/// <param name="Autostash">Create a temporary stash before the operation and apply it after the operation.</param>
/// <param name="AllowUnrelatedHistories">Allow the merging of the histories that do not share a common ancestor.</param>
/// <param name="VerifySignatures">Verify that the named commit has a valid GPG signature.</param>
/// <param name="All">Fetch from all the remotes.</param>
/// <param name="Append">Append the fetched ref names to the <c>.git/FETCH_HEAD</c>.</param>
/// <param name="Force">Force the overwriting of the local branch.</param>
/// <param name="Keep">Keep the downloaded pack.</param>
/// <param name="Unshallow">Convert a shallow repository to a complete one.</param>
/// <param name="Deepen">Deepen the history of a shallow repository by the specified number of the commits.</param>
/// <param name="NegotiationTip">Report that only the objects reachable from the specified commit are present.</param>
/// <param name="ShowForcedUpdates">Check for the forced updates on all the updated branches.</param>
/// <param name="Cleanup">How to strip the spaces and the <c>#</c> comments from the message.</param>
/// <param name="Verify">Control the use of the <c>pre-merge-commit</c> and the <c>commit-msg</c> hooks.</param>
/// <param name="GpgSign">GPG-sign the merge commit.</param>
/// <param name="Strategy">The merge strategy to use, for example <c>ort</c>, <c>recursive</c> or <c>subtree</c>.</param>
/// <param name="StrategyOption">An option for the selected merge strategy, for example <c>theirs</c> or <c>ours</c>.</param>
/// <param name="Signoff">Add a <c>Signed-off-by</c> trailer to the commit message.</param>
/// <param name="Depth">Create a shallow history truncated to the specified number of commits.</param>
/// <param name="ShallowSince">Deepen or shorten the history to include all the reachable commits after the specified time, for example <c>2013-01-02</c> or <c>2 weeks ago</c>.</param>
/// <param name="Jobs">The number of the submodules fetched in parallel.</param>
/// <param name="Prune">Prune the remote-tracking branches that are no longer on the remote.</param>
/// <param name="NoTags">Do not fetch any tags.</param>
/// <param name="TagsSwitch">Fetch all the tags and the associated objects.</param>
/// <param name="SetUpstream">Set the upstream tracking for the branch.</param>
/// <param name="RecurseSubmodules">Control the recursive update of the submodules, for example <c>check</c>, <c>on-demand</c> or <c>no</c>.</param>
/// <param name="UpdateShallow">Accept refs that update the <c>.git/shallow</c> file.</param>
/// <param name="Refmap">Specify the refmap of the remote.</param>
/// <param name="Progress">Force the progress reporting even when it is not attached to a terminal.</param>
/// <param name="Quiet">Suppress the output.</param>
/// <param name="Verbose">Be more verbose.</param>
/// <param name="Ipv4">Use IPv4 addresses only.</param>
/// <param name="Ipv6">Use IPv6 addresses only.</param>
/// <param name="DryRun">Show what would be done without changing anything.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitPull(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> RefSpecs,
    IEnumerable<string> ShallowExcludes,
    IEnumerable<string> ServerOptions,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Remote = "",
    string Rebase = "",
    bool? FastForward = null,
    bool? FastForwardOnly = null,
    bool? NoFastForward = null,
    bool? Squash = null,
    bool? Commit = null,
    bool? NoCommit = null,
    bool? Edit = null,
    string Log = "",
    bool? Stat = null,
    bool? Autostash = null,
    bool? AllowUnrelatedHistories = null,
    bool? VerifySignatures = null,
    bool? All = null,
    bool? Append = null,
    bool? Force = null,
    bool? Keep = null,
    bool? Unshallow = null,
    int? Deepen = null,
    string NegotiationTip = "",
    bool? ShowForcedUpdates = null,
    string Cleanup = "",
    bool? Verify = null,
    bool? GpgSign = null,
    string Strategy = "",
    string StrategyOption = "",
    bool? Signoff = null,
    int? Depth = null,
    string ShallowSince = "",
    int? Jobs = null,
    bool? Prune = null,
    bool? NoTags = null,
    bool? TagsSwitch = null,
    bool? SetUpstream = null,
    string RecurseSubmodules = "",
    bool? UpdateShallow = null,
    string Refmap = "",
    bool? Progress = null,
    bool? Quiet = null,
    bool? Verbose = null,
    bool? Ipv4 = null,
    bool? Ipv6 = null,
    bool? DryRun = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitPull(params string[] args)
        : this(args, [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitPull()
        : this([], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("pull");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(ShallowExcludes.ToArgs("--shallow-exclude", ""));
        cmd = cmd.AddArgs(ServerOptions.ToArgs("--server-option", ""));
        cmd = cmd.AddArgs(Rebase.ToArgs("--rebase", "="));
        cmd = cmd.AddArgs(Log.ToArgs("--log", "="));
        cmd = cmd.AddArgs(Deepen.ToArgs("--deepen", "="));
        cmd = cmd.AddArgs(NegotiationTip.ToArgs("--negotiation-tip", "="));
        cmd = cmd.AddArgs(Cleanup.ToArgs("--cleanup", "="));
        cmd = cmd.AddArgs(Strategy.ToArgs("--strategy", "="));
        cmd = cmd.AddArgs(StrategyOption.ToArgs("--strategy-option", "="));
        cmd = cmd.AddArgs(Depth.ToArgs("--depth", "="));
        cmd = cmd.AddArgs(ShallowSince.ToArgs("--shallow-since", "="));
        cmd = cmd.AddArgs(Jobs.ToArgs("--jobs", "="));
        cmd = cmd.AddArgs(RecurseSubmodules.ToArgs("--recurse-submodules", "="));
        cmd = cmd.AddArgs(Refmap.ToArgs("--refmap", ""));
        cmd = cmd.AddBooleanArgs(
            ("--ff", FastForward),
            ("--ff-only", FastForwardOnly),
            ("--no-ff", NoFastForward),
            ("--squash", Squash),
            ("--commit", Commit),
            ("--no-commit", NoCommit),
            ("--edit", Edit),
            ("--stat", Stat),
            ("--autostash", Autostash),
            ("--allow-unrelated-histories", AllowUnrelatedHistories),
            ("--verify-signatures", VerifySignatures),
            ("--all", All),
            ("--append", Append),
            ("--force", Force),
            ("--keep", Keep),
            ("--unshallow", Unshallow),
            ("--show-forced-updates", ShowForcedUpdates),
            ("--verify", Verify),
            ("--gpg-sign", GpgSign),
            ("--signoff", Signoff),
            ("--prune", Prune),
            ("--no-tags", NoTags),
            ("--tags", TagsSwitch),
            ("--set-upstream", SetUpstream),
            ("--update-shallow", UpdateShallow),
            ("--progress", Progress),
            ("--quiet", Quiet),
            ("--verbose", Verbose),
            ("-4", Ipv4),
            ("-6", Ipv6),
            ("--dry-run", DryRun)
        );
        cmd = cmd.AddNotEmptyArgs(Remote.ToArg());
        cmd = cmd.AddNotEmptyArgs(RefSpecs.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Fetch from and integrate with another repository or a local branch.", ShortName, "pull");
}

/// <summary>
/// Update the remote refs along with the associated objects.
/// <p>
/// The <c>git push</c> command updates the remote refs by using the local refs, and sends the objects that are necessary to complete the given refs.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-push">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="RefSpecs">The refs to push, for example <c>main</c> or <c>main:refs/heads/main</c>.</param>
/// <param name="PushOptions">The option to transmit to the server.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Remote">The remote repository to push to, <c>origin</c> by default.</param>
/// <param name="Repo">The repository to push to, which is an alternative to the remote parameter.</param>
/// <param name="All">Push all the branches.</param>
/// <param name="Branches">A synonym for <c>--all</c>.</param>
/// <param name="Mirror">Mirror all the refs.</param>
/// <param name="Delete">Delete the refs from the remote.</param>
/// <param name="TagsSwitch">Push all the tags.</param>
/// <param name="DryRun">Do everything except the actual send.</param>
/// <param name="Porcelain">Produce the machine-readable output.</param>
/// <param name="Force">Allow the updates that do not fast-forward.</param>
/// <param name="ForceWithLease">Require the old value of the ref to be at the expected value.</param>
/// <param name="ForceIfIncludes">Require the remote updates to be integrated locally.</param>
/// <param name="FollowTags">Push the missing but relevant tags.</param>
/// <param name="Signed">GPG-sign the push request, with <c>yes</c>, <c>no</c> or <c>if-asked</c>.</param>
/// <param name="Atomic">Request an atomic transaction on the remote side.</param>
/// <param name="ReceivePack">The program that is used to receive the pack on the remote.</param>
/// <param name="Thin">Use the thin pack, which is the default.</param>
/// <param name="Prune">Remove the remote branches that no longer have a local ref.</param>
/// <param name="SetUpstream">Set the upstream tracking for the branch.</param>
/// <param name="Verify">Allow the <c>pre-push</c> hook to run, which is the default.</param>
/// <param name="NoVerify">Bypass the <c>pre-push</c> hook.</param>
/// <param name="RecurseSubmodules">Control the recursive update of the submodules, for example <c>check</c>, <c>on-demand</c> or <c>no</c>.</param>
/// <param name="Progress">Force the progress reporting even when it is not attached to a terminal.</param>
/// <param name="Quiet">Suppress the output.</param>
/// <param name="Verbose">Be more verbose.</param>
/// <param name="Ipv4">Use IPv4 addresses only.</param>
/// <param name="Ipv6">Use IPv6 addresses only.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitPush(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> RefSpecs,
    IEnumerable<string> PushOptions,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Remote = "",
    string Repo = "",
    bool? All = null,
    bool? Branches = null,
    bool? Mirror = null,
    bool? Delete = null,
    bool? TagsSwitch = null,
    bool? DryRun = null,
    bool? Porcelain = null,
    bool? Force = null,
    string ForceWithLease = "",
    bool? ForceIfIncludes = null,
    bool? FollowTags = null,
    bool? Signed = null,
    bool? Atomic = null,
    string ReceivePack = "",
    bool? Thin = null,
    bool? Prune = null,
    bool? SetUpstream = null,
    bool? Verify = null,
    bool? NoVerify = null,
    string RecurseSubmodules = "",
    bool? Progress = null,
    bool? Quiet = null,
    bool? Verbose = null,
    bool? Ipv4 = null,
    bool? Ipv6 = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitPush(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitPush()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("push");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(PushOptions.ToArgs("--push-option", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(ForceWithLease.ToArgs("--force-with-lease", "="));
        cmd = cmd.AddArgs(ReceivePack.ToArgs("--receive-pack", ""));
        cmd = cmd.AddArgs(RecurseSubmodules.ToArgs("--recurse-submodules", "="));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--branches", Branches),
            ("--mirror", Mirror),
            ("--delete", Delete),
            ("--tags", TagsSwitch),
            ("--dry-run", DryRun),
            ("--porcelain", Porcelain),
            ("--force", Force),
            ("--force-if-includes", ForceIfIncludes),
            ("--follow-tags", FollowTags),
            ("--signed", Signed),
            ("--atomic", Atomic),
            ("--thin", Thin),
            ("--prune", Prune),
            ("--set-upstream", SetUpstream),
            ("--verify", Verify),
            ("--no-verify", NoVerify),
            ("--progress", Progress),
            ("--quiet", Quiet),
            ("--verbose", Verbose),
            ("-4", Ipv4),
            ("-6", Ipv6)
        );
        cmd = cmd.AddNotEmptyArgs(Remote.ToArg());
        cmd = cmd.AddNotEmptyArgs(RefSpecs.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update the remote refs along with the associated objects.", ShortName, "push");
}

/// <summary>
/// Manage the set of the tracked repositories.
/// <p>
/// The <c>git remote</c> command manages the set of the repositories that are tracked in the remote configuration, for example <c>add</c>, <c>remove</c>, <c>rename</c>, <c>show</c>, <c>get-url</c> or <c>prune</c>. The subcommand is passed through the <see cref="Args"/>, for example <c>new GitRemote("get-url", "origin")</c>.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-remote">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Verbose">Be verbose, which must be placed before the subcommand.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitRemote(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Verbose = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitRemote(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitRemote()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("remote");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddBooleanArgs(
            ("--verbose", Verbose)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage the set of the tracked repositories.", ShortName, "remote");
}

/// <summary>
/// Get and set the repository or the global options.
/// <p>
/// The <c>git config</c> command gets and sets the configuration variables in a git repository or globally, and it is used by the tools that need to read the repository settings.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-config">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Name">The name of the variable, for example <c>user.name</c>.</param>
/// <param name="Value">The value to set the variable to.</param>
/// <param name="ValuePattern">The pattern to limit the values to when getting or unsetting them.</param>
/// <param name="Get">Get the value of the variable.</param>
/// <param name="GetAll">Get all the values of the variable.</param>
/// <param name="GetRegexp">Get the values of the variables whose names match the regular expression.</param>
/// <param name="GetUrlmatch">Get the value that is specific for the URL.</param>
/// <param name="List">List all the variables and their values.</param>
/// <param name="Add">Add a new variable without changing the existing ones.</param>
/// <param name="ReplaceAll">Replace all the matching variables.</param>
/// <param name="Unset">Remove the variable.</param>
/// <param name="UnsetAll">Remove all the matches of the variable.</param>
/// <param name="RenameSection">Rename the section, with the old and the new names as the parameters.</param>
/// <param name="RemoveSection">Remove the section.</param>
/// <param name="Edit">Open an editor to edit the configuration.</param>
/// <param name="GetColor">Find the color that is configured for the slot.</param>
/// <param name="GetColorBool">Find the color setting for the slot.</param>
/// <param name="Global">Use the global configuration file.</param>
/// <param name="Local">Use the repository configuration file.</param>
/// <param name="SystemWide">Use the system configuration file.</param>
/// <param name="Worktree">Use the per-worktree configuration file.</param>
/// <param name="File">Use the given configuration file.</param>
/// <param name="Blob">Read the configuration from the given blob object.</param>
/// <param name="Type">Interpret the value as the specified type: <c>bool</c>, <c>int</c>, <c>bool-or-int</c>, <c>bool-or-str</c>, <c>path</c> or <c>expiry-date</c>.</param>
/// <param name="Default">Use the specified default value when the entry is missing, which is used with <c>--get</c>.</param>
/// <param name="FixedValue">Use the string equality when comparing the values to the value pattern.</param>
/// <param name="ShowOrigin">Show the origin of the configuration, such as the file.</param>
/// <param name="ShowScope">Show the scope of the configuration, such as the worktree or the global one.</param>
/// <param name="NameOnly">Show only the variable names.</param>
/// <param name="Includes">Respect the include directives on the lookup.</param>
/// <param name="Null">Terminate the values with the NUL byte.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitConfig(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Name = "",
    string Value = "",
    string ValuePattern = "",
    bool? Get = null,
    bool? GetAll = null,
    bool? GetRegexp = null,
    bool? GetUrlmatch = null,
    bool? List = null,
    bool? Add = null,
    bool? ReplaceAll = null,
    bool? Unset = null,
    bool? UnsetAll = null,
    bool? RenameSection = null,
    bool? RemoveSection = null,
    bool? Edit = null,
    bool? GetColor = null,
    bool? GetColorBool = null,
    bool? Global = null,
    bool? Local = null,
    bool? SystemWide = null,
    bool? Worktree = null,
    string File = "",
    string Blob = "",
    string Type = "",
    string Default = "",
    bool? FixedValue = null,
    bool? ShowOrigin = null,
    bool? ShowScope = null,
    bool? NameOnly = null,
    bool? Includes = null,
    bool? Null = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitConfig(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitConfig()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("config");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(File.ToArgs("--file", ""));
        cmd = cmd.AddArgs(Blob.ToArgs("--blob", "="));
        cmd = cmd.AddArgs(Type.ToArgs("--type", "="));
        cmd = cmd.AddArgs(Default.ToArgs("--default", "="));
        cmd = cmd.AddBooleanArgs(
            ("--get", Get),
            ("--get-all", GetAll),
            ("--get-regexp", GetRegexp),
            ("--get-urlmatch", GetUrlmatch),
            ("--list", List),
            ("--add", Add),
            ("--replace-all", ReplaceAll),
            ("--unset", Unset),
            ("--unset-all", UnsetAll),
            ("--rename-section", RenameSection),
            ("--remove-section", RemoveSection),
            ("--edit", Edit),
            ("--get-color", GetColor),
            ("--get-colorbool", GetColorBool),
            ("--global", Global),
            ("--local", Local),
            ("--system", SystemWide),
            ("--worktree", Worktree),
            ("--fixed-value", FixedValue),
            ("--show-origin", ShowOrigin),
            ("--show-scope", ShowScope),
            ("--name-only", NameOnly),
            ("--includes", Includes),
            ("--null", Null)
        );
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());
        cmd = cmd.AddNotEmptyArgs(Value.ToArg());
        cmd = cmd.AddNotEmptyArgs(ValuePattern.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get and set the repository or the global options.", ShortName, "config");
}

/// <summary>
/// Stash the changes in a dirty working directory away.
/// <p>
/// The <c>git stash</c> command records the current state of the working directory and the index, and reverts them to the <c>HEAD</c> state, so that the work can be temporarily set aside. The subcommand is passed through the <see cref="Args"/>, for example <c>new GitStash("push", "--include-untracked")</c> or <c>new GitStash("list")</c>.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-stash">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Quiet">Suppress the output.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitStash(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitStash(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitStash()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("stash");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Stash the changes in a dirty working directory away.", ShortName, "stash");
}

/// <summary>
/// Manage multiple working trees.
/// <p>
/// The <c>git worktree</c> command manages the multiple working trees that are attached to the same repository, which allows several branches to be checked out at the same time. The subcommand is passed through the <see cref="Args"/>, for example <c>new GitWorktree("add", "../wt", "main")</c>.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-worktree">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Porcelain">Show the output in a machine-readable format, which is used by <c>list</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitWorktree(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Porcelain = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitWorktree(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitWorktree()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("worktree");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddBooleanArgs(
            ("--porcelain", Porcelain)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage multiple working trees.", ShortName, "worktree");
}

/// <summary>
/// Initialize, update or inspect the submodules.
/// <p>
/// The <c>git submodule</c> command initializes, updates and inspects the submodules, which are the repositories that are embedded inside another repository. The subcommand is passed through the <see cref="Args"/>, for example <c>new GitSubmodule("update", "--init", "--recursive")</c>.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-submodule">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Recursive">Recurse through the submodules, which is accepted by <c>status</c>, <c>sync</c> and <c>foreach</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitSubmodule(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Recursive = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitSubmodule(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitSubmodule()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("submodule");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddBooleanArgs(
            ("--recursive", Recursive)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Initialize, update or inspect the submodules.", ShortName, "submodule");
}

/// <summary>
/// Reduce the working tree to a subset of the tracked files.
/// <p>
/// The <c>git sparse-checkout</c> command manages the sparse-checkout patterns, which reduce the working tree to a subset of the tracked files. The subcommand is passed through the <see cref="Args"/>, for example <c>new GitSparseCheckout("set", "src", "tests")</c>.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-sparse-checkout">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Cone">Use the cone mode, which is the default.</param>
/// <param name="NoCone">Use the non-cone mode, which accepts arbitrary patterns.</param>
/// <param name="SparseIndex">Use the sparse index to improve the performance.</param>
/// <param name="Stdin">Read the new patterns from the standard input.</param>
/// <param name="SkipChecks">Skip the checks that ensure that the given patterns are valid.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitSparseCheckout(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Cone = null,
    bool? NoCone = null,
    bool? SparseIndex = null,
    bool? Stdin = null,
    bool? SkipChecks = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitSparseCheckout(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitSparseCheckout()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("sparse-checkout");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddBooleanArgs(
            ("--cone", Cone),
            ("--no-cone", NoCone),
            ("--sparse-index", SparseIndex),
            ("--stdin", Stdin),
            ("--skip-checks", SkipChecks)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Reduce the working tree to a subset of the tracked files.", ShortName, "sparse-checkout");
}

/// <summary>
/// Use the binary search to find the commit that introduced a bug.
/// <p>
/// The <c>git bisect</c> command uses the binary search to find the commit that introduced a bug, which is a reliable way to identify a regression inside a CI pipeline. The subcommand is passed through the <see cref="Args"/>, for example <c>new GitBisect("run", "dotnet", "test")</c>.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-bisect">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitBisect(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    string DirectoryPath = "",
    bool? NoPager = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitBisect(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitBisect()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("bisect");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Use the binary search to find the commit that introduced a bug.", ShortName, "bisect");
}

/// <summary>
/// Add or inspect the object notes.
/// <p>
/// The <c>git notes</c> command adds, inspects and removes the notes, which are the pieces of the metadata that are attached to the objects without changing them. The subcommand is passed through the <see cref="Args"/>, for example <c>new GitNotes("add", "--message", "Built")</c>.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-notes">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Force">Force the operation.</param>
/// <param name="AllowEmpty">Allow an empty note object.</param>
/// <param name="Message">Use the specified note message.</param>
/// <param name="MessageFile">Take the note message from the file.</param>
/// <param name="ReuseMessage">Reuse the note message from the specified object.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitNotes(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    string DirectoryPath = "",
    bool? NoPager = null,
    bool? Force = null,
    bool? AllowEmpty = null,
    string Message = "",
    string MessageFile = "",
    string ReuseMessage = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitNotes(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitNotes()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("notes");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Message.ToArgs("--message", ""));
        cmd = cmd.AddArgs(MessageFile.ToArgs("--file", ""));
        cmd = cmd.AddArgs(ReuseMessage.ToArgs("--reuse-message", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force),
            ("--allow-empty", AllowEmpty)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add or inspect the object notes.", ShortName, "notes");
}

/// <summary>
/// Run the tasks to optimize the git repository data.
/// <p>
/// The <c>git maintenance</c> command runs the maintenance tasks that optimize the git repository data, such as the gc, the commit-graph or the prefetch. The subcommand is passed through the <see cref="Args"/>, for example <c>new GitMaintenance("run", "--task", "gc")</c>.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-maintenance">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ConfigOverrides">The configuration override for the <c>register</c> subcommand, in the format <c>key=value</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Task">The task to run for the <c>run</c> subcommand: <c>gc</c>, <c>commit-graph</c>, <c>prefetch</c>, <c>loose-objects</c>, <c>incremental-repack</c>, <c>pack-refs</c> or <c>reflog-expire</c>.</param>
/// <param name="Schedule">The schedule that is used by <c>start</c>: <c>hourly</c>, <c>daily</c> or <c>weekly</c>.</param>
/// <param name="Force">Force the operation.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitMaintenance(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    IEnumerable<string> ConfigOverrides,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Task = "",
    string Schedule = "",
    bool? Force = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitMaintenance(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitMaintenance()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("maintenance");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(ConfigOverrides.ToArgs("--config", ""));
        cmd = cmd.AddArgs(Task.ToArgs("--task", ""));
        cmd = cmd.AddArgs(Schedule.ToArgs("--schedule", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run the tasks to optimize the git repository data.", ShortName, "maintenance");
}

/// <summary>
/// Move the objects and the refs by archive.
/// <p>
/// The <c>git bundle</c> command creates, verifies and unpacks the bundles, which are the archives that contain the objects and the refs, and it is a way to transfer a repository over a single file. The subcommand is passed through the <see cref="Args"/>, for example <c>new GitBundle("create", "repo.bundle", "--all")</c>.
/// </p>
/// <br/><a href="https://git-scm.com/docs/git-bundle">Git command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed right after the git command, so the subcommand, the options and the revisions that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Configs">Pass a configuration parameter to the command, in the format <c>name=value</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Run as if git was started in the directory instead of the current working directory.</param>
/// <param name="NoPager">Do not pipe the git output into a pager.</param>
/// <param name="Version">The version of the bundle format, either <c>2</c> or <c>3</c>.</param>
/// <param name="Progress">Force the progress reporting even when it is not attached to a terminal.</param>
/// <param name="Quiet">Suppress the output.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitBundle(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Configs,
    string DirectoryPath = "",
    bool? NoPager = null,
    string Version = "",
    bool? Progress = null,
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitBundle(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitBundle()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddArgs(Configs.ToArgs("-c", ""));
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-pager", NoPager)
        );
        cmd = cmd.AddNotEmptyArgs("bundle");
        // The unmodelled arguments, such as a subcommand or a revision range, follow the command word.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddArgs(Version.ToArgs("--version", "="));
        cmd = cmd.AddBooleanArgs(
            ("--progress", Progress),
            ("--quiet", Quiet)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "git" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Move the objects and the refs by archive.", ShortName, "bundle");
}
