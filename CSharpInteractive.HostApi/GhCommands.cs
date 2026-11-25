// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace HostApi;
using Internal.Gh;
using Internal;

/// <summary>
/// Create an agent task (preview).
/// <br/><a href="https://cli.github.com/manual/gh_agent_task_create">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Base">Base branch for the pull request (use default branch if not provided)</param>
/// <param name="CustomAgent">Use a custom agent for the task. e.g., use 'my-agent' for the 'my-agent.md' agent</param>
/// <param name="Follow">Follow agent session logs</param>
/// <param name="FromFile">Read task description from file (use "-" to read from standard input)</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="TaskDescription">The description of the task.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAgentTaskCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Base = "",
    string CustomAgent = "",
    bool? Follow = null,
    string FromFile = "",
    string Repo = "",
    string TaskDescription = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAgentTaskCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAgentTaskCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("agent-task", "create");
        cmd = cmd.AddArgs(Base.ToArgs("--base", ""));
        cmd = cmd.AddArgs(CustomAgent.ToArgs("--custom-agent", ""));
        cmd = cmd.AddArgs(FromFile.ToArgs("--from-file", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--follow", Follow)
        );
        cmd = cmd.AddNotEmptyArgs(TaskDescription.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create an agent task (preview).", ShortName, "agent-task", "create");
}

/// <summary>
/// List agent tasks (preview).
/// <br/><a href="https://cli.github.com/manual/gh_agent_task_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Limit">Maximum number of agent tasks to fetch (default 30)</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Web">Open agent tasks in the browser</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAgentTaskList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Json = "",
    int? Limit = null,
    string Template = "",
    bool? Web = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAgentTaskList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAgentTaskList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("agent-task", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--web", Web)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List agent tasks (preview).", ShortName, "agent-task", "list");
}

/// <summary>
/// View an agent task session.
/// <br/><a href="https://cli.github.com/manual/gh_agent_task_view">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Follow">Follow agent session logs</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Log">Show agent session logs</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Web">Open agent task in the browser</param>
/// <param name="SessionId">The session ID, the pull request number, URL or branch.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAgentTaskView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Follow = null,
    string Jq = "",
    string Json = "",
    bool? Log = null,
    string Repo = "",
    string Template = "",
    bool? Web = null,
    string SessionId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAgentTaskView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAgentTaskView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("agent-task", "view");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--follow", Follow),
            ("--log", Log),
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(SessionId.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View an agent task session.", ShortName, "agent-task", "view");
}

/// <summary>
/// Delete set aliases.
/// <br/><a href="https://cli.github.com/manual/gh_alias_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Delete all aliases</param>
/// <param name="Alias">The alias to delete.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAliasDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    string Alias = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAliasDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAliasDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("alias", "delete");
        cmd = cmd.AddBooleanArgs(
            ("--all", All)
        );
        cmd = cmd.AddNotEmptyArgs(Alias.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete set aliases.", ShortName, "alias", "delete");
}

/// <summary>
/// Import aliases from the contents of a YAML file.
/// <br/><a href="https://cli.github.com/manual/gh_alias_import">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Clobber">Overwrite existing aliases of the same name</param>
/// <param name="Filename">The file to import the aliases from.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAliasImport(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Clobber = null,
    string Filename = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAliasImport(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAliasImport()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("alias", "import");
        cmd = cmd.AddBooleanArgs(
            ("--clobber", Clobber)
        );
        cmd = cmd.AddNotEmptyArgs(Filename.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Import aliases from the contents of a YAML file.", ShortName, "alias", "import");
}

/// <summary>
/// This command prints out all of the aliases gh is configured to use.
/// <br/><a href="https://cli.github.com/manual/gh_alias_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAliasList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAliasList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAliasList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("alias", "list");

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("This command prints out all of the aliases gh is configured to use.", ShortName, "alias", "list");
}

/// <summary>
/// Define a word that will expand to a full gh command when invoked.
/// <br/><a href="https://cli.github.com/manual/gh_alias_set">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Clobber">Overwrite existing aliases of the same name</param>
/// <param name="Shell">Declare an alias to be passed through a shell interpreter</param>
/// <param name="Alias">The alias name.</param>
/// <param name="Expansion">The command the alias expands to.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAliasSet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Clobber = null,
    bool? Shell = null,
    string Alias = "",
    string Expansion = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAliasSet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAliasSet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("alias", "set");
        cmd = cmd.AddBooleanArgs(
            ("--clobber", Clobber),
            ("--shell", Shell)
        );
        cmd = cmd.AddNotEmptyArgs(Alias.ToArg());
        cmd = cmd.AddNotEmptyArgs(Expansion.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Define a word that will expand to a full gh command when invoked.", ShortName, "alias", "set");
}

/// <summary>
/// Makes an authenticated HTTP request to the GitHub API and prints the response.
/// <br/><a href="https://cli.github.com/manual/gh_api">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Preview">Opt into GitHub API previews (names should omit '-preview')</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AllowEscapeSequences">Allow printing terminal escape sequences</param>
/// <param name="Cache">Cache the response, e.g. "3600s", "60m", "1h"</param>
/// <param name="Field">Add a typed parameter in key=value format (use "@&lt;path&gt;" or "@-" to read value from file or stdin)</param>
/// <param name="Header">Add a HTTP request header in key:value format</param>
/// <param name="Hostname">The GitHub hostname for the request (default "github.com")</param>
/// <param name="Include">Include HTTP response status line and headers in the output</param>
/// <param name="Input">The file to use as body for the HTTP request (use "-" to read from standard input)</param>
/// <param name="Jq">Query to select values from the response using jq syntax</param>
/// <param name="Method">The HTTP method for the request (default "GET")</param>
/// <param name="Paginate">Make additional HTTP requests to fetch all pages of results</param>
/// <param name="RawField">Add a string parameter in key=value format</param>
/// <param name="Silent">Do not print the response body</param>
/// <param name="Slurp">Use with "--paginate" to return an array of all pages of either JSON arrays or objects</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Verbose">Include full HTTP request and response in the output</param>
/// <param name="Endpoint">The API endpoint to request.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhApi(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Preview,
    bool? AllowEscapeSequences = null,
    string Cache = "",
    string Field = "",
    string Header = "",
    string Hostname = "",
    bool? Include = null,
    string Input = "",
    string Jq = "",
    string Method = "",
    bool? Paginate = null,
    string RawField = "",
    bool? Silent = null,
    bool? Slurp = null,
    string Template = "",
    bool? Verbose = null,
    string Endpoint = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhApi(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhApi()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("api");
        cmd = cmd.AddArgs(Preview.ToArgs("--preview", ""));
        cmd = cmd.AddArgs(Cache.ToArgs("--cache", ""));
        cmd = cmd.AddArgs(Field.ToArgs("--field", ""));
        cmd = cmd.AddArgs(Header.ToArgs("--header", ""));
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddArgs(Input.ToArgs("--input", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Method.ToArgs("--method", ""));
        cmd = cmd.AddArgs(RawField.ToArgs("--raw-field", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--allow-escape-sequences", AllowEscapeSequences),
            ("--include", Include),
            ("--paginate", Paginate),
            ("--silent", Silent),
            ("--slurp", Slurp),
            ("--verbose", Verbose)
        );
        cmd = cmd.AddNotEmptyArgs(Endpoint.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Makes an authenticated HTTP request to the GitHub API and prints the response.", ShortName, "api");
}

/// <summary>
/// Download an artifact's attestations for offline use.
/// <br/><a href="https://cli.github.com/manual/gh_attestation_download">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DigestAlg">The algorithm used to compute a digest of the artifact: {sha256|sha512} (default "sha256")</param>
/// <param name="Hostname">Configure host to use</param>
/// <param name="Limit">Maximum number of attestations to fetch (default 30)</param>
/// <param name="Owner">GitHub organization to scope attestation lookup by</param>
/// <param name="PredicateType">Filter attestations by provided predicate type</param>
/// <param name="Repo">Repository name in the format &lt;owner&gt;/&lt;repo&gt;</param>
/// <param name="FilePath">The local file path or the OCI image URI.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAttestationDownload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string DigestAlg = "",
    string Hostname = "",
    int? Limit = null,
    string Owner = "",
    string PredicateType = "",
    string Repo = "",
    string FilePath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAttestationDownload(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAttestationDownload()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("attestation", "download");
        cmd = cmd.AddArgs(DigestAlg.ToArgs("--digest-alg", ""));
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(PredicateType.ToArgs("--predicate-type", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(FilePath.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Download an artifact's attestations for offline use.", ShortName, "attestation", "download");
}

/// <summary>
/// Output the contents of a trusted_root.jsonl file, likely for offline verification.
/// <br/><a href="https://cli.github.com/manual/gh_attestation_trusted_root">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Hostname">Configure host to use</param>
/// <param name="TufRoot">Path to the TUF root.json file on disk</param>
/// <param name="TufUrl">URL to the TUF repository mirror</param>
/// <param name="VerifyOnly">Don't output trusted_root.jsonl contents</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAttestationTrustedRoot(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Hostname = "",
    string TufRoot = "",
    string TufUrl = "",
    bool? VerifyOnly = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAttestationTrustedRoot(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAttestationTrustedRoot()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("attestation", "trusted-root");
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddArgs(TufRoot.ToArgs("--tuf-root", ""));
        cmd = cmd.AddArgs(TufUrl.ToArgs("--tuf-url", ""));
        cmd = cmd.AddBooleanArgs(
            ("--verify-only", VerifyOnly)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Output the contents of a trusted_root.jsonl file, likely for offline verification.", ShortName, "attestation", "trusted-root");
}

/// <summary>
/// Verify the integrity and provenance of an artifact using its cryptographically signed attestations.
/// <br/><a href="https://cli.github.com/manual/gh_attestation_verify">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Bundle">Path to bundle on disk, either a single bundle in a JSON file or a JSON lines file with multiple bundles</param>
/// <param name="BundleFromOci">When verifying an OCI image, fetch the attestation bundle from the OCI registry instead of from GitHub</param>
/// <param name="CertIdentity">Enforce that the certificate's SubjectAlternativeName matches the provided value exactly</param>
/// <param name="CertIdentityRegex">Enforce that the certificate's SubjectAlternativeName matches the provided regex</param>
/// <param name="CertOidcIssuer">Enforce that the issuer of the OIDC token matches the provided value (default "https://token.actions.githubusercontent.com")</param>
/// <param name="CustomTrustedRoot">Path to a trusted_root.jsonl file; likely for offline verification</param>
/// <param name="DenySelfHostedRunners">Fail verification for attestations generated on self-hosted runners</param>
/// <param name="DigestAlg">The algorithm used to compute a digest of the artifact: {sha256|sha512} (default "sha256")</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Hostname">Configure host to use</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Limit">Maximum number of attestations to fetch (default 30)</param>
/// <param name="NoPublicGood">Do not verify attestations signed with Sigstore public good instance</param>
/// <param name="Owner">GitHub organization to scope attestation lookup by</param>
/// <param name="PredicateType">Enforce that verified attestations' predicate type matches the provided value (default "https://slsa.dev/provenance/v1")</param>
/// <param name="Repo">Repository name in the format &lt;owner&gt;/&lt;repo&gt;</param>
/// <param name="SignerDigest">Enforce that the digest associated with the signer workflow matches the provided value</param>
/// <param name="SignerRepo">Enforce that the workflow that signed the attestation's repository matches the provided value (&lt;owner&gt;/&lt;repo&gt;)</param>
/// <param name="SignerWorkflow">Enforce that the workflow that signed the attestation matches the provided value ([host/]&lt;owner&gt;/&lt;repo&gt;/&lt;path&gt;/&lt;to&gt;/&lt;workflow&gt;)</param>
/// <param name="SourceDigest">Enforce that the digest associated with the source repository matches the provided value</param>
/// <param name="SourceRef">Enforce that the git ref associated with the source repository matches the provided value</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="FilePath">The local file path or the OCI image URI.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAttestationVerify(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Bundle = "",
    bool? BundleFromOci = null,
    string CertIdentity = "",
    string CertIdentityRegex = "",
    string CertOidcIssuer = "",
    string CustomTrustedRoot = "",
    bool? DenySelfHostedRunners = null,
    string DigestAlg = "",
    string Format = "",
    string Hostname = "",
    string Jq = "",
    int? Limit = null,
    bool? NoPublicGood = null,
    string Owner = "",
    string PredicateType = "",
    string Repo = "",
    string SignerDigest = "",
    string SignerRepo = "",
    string SignerWorkflow = "",
    string SourceDigest = "",
    string SourceRef = "",
    string Template = "",
    string FilePath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAttestationVerify(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAttestationVerify()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("attestation", "verify");
        cmd = cmd.AddArgs(Bundle.ToArgs("--bundle", ""));
        cmd = cmd.AddArgs(CertIdentity.ToArgs("--cert-identity", ""));
        cmd = cmd.AddArgs(CertIdentityRegex.ToArgs("--cert-identity-regex", ""));
        cmd = cmd.AddArgs(CertOidcIssuer.ToArgs("--cert-oidc-issuer", ""));
        cmd = cmd.AddArgs(CustomTrustedRoot.ToArgs("--custom-trusted-root", ""));
        cmd = cmd.AddArgs(DigestAlg.ToArgs("--digest-alg", ""));
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(PredicateType.ToArgs("--predicate-type", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(SignerDigest.ToArgs("--signer-digest", ""));
        cmd = cmd.AddArgs(SignerRepo.ToArgs("--signer-repo", ""));
        cmd = cmd.AddArgs(SignerWorkflow.ToArgs("--signer-workflow", ""));
        cmd = cmd.AddArgs(SourceDigest.ToArgs("--source-digest", ""));
        cmd = cmd.AddArgs(SourceRef.ToArgs("--source-ref", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--bundle-from-oci", BundleFromOci),
            ("--deny-self-hosted-runners", DenySelfHostedRunners),
            ("--no-public-good", NoPublicGood)
        );
        cmd = cmd.AddNotEmptyArgs(FilePath.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Verify the integrity and provenance of an artifact using its cryptographically signed attestations.", ShortName, "attestation", "verify");
}

/// <summary>
/// Authenticate with a GitHub host.
/// <br/><a href="https://cli.github.com/manual/gh_auth_login">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Scopes">Additional authentication scopes to request</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Clipboard">Copy one-time OAuth device code to clipboard</param>
/// <param name="GitProtocol">The protocol to use for git operations on this host: {ssh|https}</param>
/// <param name="Hostname">The hostname of the GitHub instance to authenticate with</param>
/// <param name="InsecureStorage">Save authentication credentials in plain text instead of credential store</param>
/// <param name="SkipSshKey">Skip generate/upload SSH key prompt</param>
/// <param name="Web">Open a browser to authenticate</param>
/// <param name="WithToken">Read token from standard input</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAuthLogin(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Scopes,
    bool? Clipboard = null,
    string GitProtocol = "",
    string Hostname = "",
    bool? InsecureStorage = null,
    bool? SkipSshKey = null,
    bool? Web = null,
    bool? WithToken = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAuthLogin(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAuthLogin()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("auth", "login");
        cmd = cmd.AddArgs(Scopes.ToArgs("--scopes", ""));
        cmd = cmd.AddArgs(GitProtocol.ToArgs("--git-protocol", ""));
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddBooleanArgs(
            ("--clipboard", Clipboard),
            ("--insecure-storage", InsecureStorage),
            ("--skip-ssh-key", SkipSshKey),
            ("--web", Web),
            ("--with-token", WithToken)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Authenticate with a GitHub host.", ShortName, "auth", "login");
}

/// <summary>
/// Remove authentication for a GitHub account.
/// <br/><a href="https://cli.github.com/manual/gh_auth_logout">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Hostname">The hostname of the GitHub instance to log out of</param>
/// <param name="User">The account to log out of</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAuthLogout(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Hostname = "",
    string User = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAuthLogout(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAuthLogout()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("auth", "logout");
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove authentication for a GitHub account.", ShortName, "auth", "logout");
}

/// <summary>
/// Expand or fix the permission scopes for stored credentials for active account.
/// <br/><a href="https://cli.github.com/manual/gh_auth_refresh">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="RemoveScopes">Authentication scopes to remove from gh</param>
/// <param name="Scopes">Additional authentication scopes for gh to have</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Clipboard">Copy one-time OAuth device code to clipboard</param>
/// <param name="Hostname">The GitHub host to use for authentication</param>
/// <param name="InsecureStorage">Save authentication credentials in plain text instead of credential store</param>
/// <param name="ResetScopes">Reset authentication scopes to the default minimum set of scopes</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAuthRefresh(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> RemoveScopes,
    IEnumerable<string> Scopes,
    bool? Clipboard = null,
    string Hostname = "",
    bool? InsecureStorage = null,
    bool? ResetScopes = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAuthRefresh(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAuthRefresh()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("auth", "refresh");
        cmd = cmd.AddArgs(RemoveScopes.ToArgs("--remove-scopes", ""));
        cmd = cmd.AddArgs(Scopes.ToArgs("--scopes", ""));
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddBooleanArgs(
            ("--clipboard", Clipboard),
            ("--insecure-storage", InsecureStorage),
            ("--reset-scopes", ResetScopes)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Expand or fix the permission scopes for stored credentials for active account.", ShortName, "auth", "refresh");
}

/// <summary>
/// This command configures `git` to use GitHub CLI as a credential helper.
/// <br/><a href="https://cli.github.com/manual/gh_auth_setup_git">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Force">Force setup even if the host is not known. Must be used in conjunction with --hostname</param>
/// <param name="Hostname">The hostname to configure git for</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAuthSetupGit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Force = null,
    string Hostname = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAuthSetupGit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAuthSetupGit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("auth", "setup-git");
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("This command configures `git` to use GitHub CLI as a credential helper.", ShortName, "auth", "setup-git");
}

/// <summary>
/// Display active account and authentication state on each known GitHub host.
/// <br/><a href="https://cli.github.com/manual/gh_auth_status">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Active">Display the active account only</param>
/// <param name="Hostname">Check only a specific hostname's auth status</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="ShowToken">Display the auth token</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAuthStatus(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Active = null,
    string Hostname = "",
    string Jq = "",
    string Json = "",
    bool? ShowToken = null,
    string Template = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAuthStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAuthStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("auth", "status");
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--active", Active),
            ("--show-token", ShowToken)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Display active account and authentication state on each known GitHub host.", ShortName, "auth", "status");
}

/// <summary>
/// Switch the active account for a GitHub host.
/// <br/><a href="https://cli.github.com/manual/gh_auth_switch">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Hostname">The hostname of the GitHub instance to switch account for</param>
/// <param name="User">The account to switch to</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAuthSwitch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Hostname = "",
    string User = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAuthSwitch(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAuthSwitch()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("auth", "switch");
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Switch the active account for a GitHub host.", ShortName, "auth", "switch");
}

/// <summary>
/// This command outputs the authentication token for an account on a given GitHub host.
/// <br/><a href="https://cli.github.com/manual/gh_auth_token">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Hostname">The hostname of the GitHub instance authenticated with</param>
/// <param name="User">The account to output the token for</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhAuthToken(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Hostname = "",
    string User = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhAuthToken(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhAuthToken()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("auth", "token");
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("This command outputs the authentication token for an account on a given GitHub host.", ShortName, "auth", "token");
}

/// <summary>
/// Transition from the terminal to the web browser to view and interact with:.
/// <br/><a href="https://cli.github.com/manual/gh_browse">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Actions">Open repository actions</param>
/// <param name="Blame">Open blame view for a file</param>
/// <param name="Branch">Select another branch by passing in the branch name</param>
/// <param name="Commit">Select another commit by passing in the commit SHA, default is the last commit</param>
/// <param name="NoBrowser">Print destination URL instead of opening the browser</param>
/// <param name="Projects">Open repository projects</param>
/// <param name="Releases">Open repository releases</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Settings">Open repository settings</param>
/// <param name="Wiki">Open repository wiki</param>
/// <param name="Target">The issue or pull request number, the file path or the commit SHA.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhBrowse(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Actions = null,
    bool? Blame = null,
    string Branch = "",
    string Commit = "",
    bool? NoBrowser = null,
    bool? Projects = null,
    bool? Releases = null,
    string Repo = "",
    bool? Settings = null,
    bool? Wiki = null,
    string Target = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhBrowse(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhBrowse()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("browse");
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Commit.ToArgs("--commit", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--actions", Actions),
            ("--blame", Blame),
            ("--no-browser", NoBrowser),
            ("--projects", Projects),
            ("--releases", Releases),
            ("--settings", Settings),
            ("--wiki", Wiki)
        );
        cmd = cmd.AddNotEmptyArgs(Target.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Transition from the terminal to the web browser to view and interact with:.", ShortName, "browse");
}

/// <summary>
/// Delete GitHub Actions caches.
/// <br/><a href="https://cli.github.com/manual/gh_cache_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Delete all caches, can be used with --ref to delete all caches for a specific ref</param>
/// <param name="Ref">Delete by cache key and ref, formatted as refs/heads/&lt;branch name&gt; or refs/pull/&lt;number&gt;/merge</param>
/// <param name="SucceedOnNoCaches">Return exit code 0 if no caches found. Must be used in conjunction with --all</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="CacheId">The cache ID or the cache key.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCacheDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    string Ref = "",
    bool? SucceedOnNoCaches = null,
    string Repo = "",
    string CacheId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCacheDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCacheDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("cache", "delete");
        cmd = cmd.AddArgs(Ref.ToArgs("--ref", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--succeed-on-no-caches", SucceedOnNoCaches)
        );
        cmd = cmd.AddNotEmptyArgs(CacheId.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete GitHub Actions caches.", ShortName, "cache", "delete");
}

/// <summary>
/// List GitHub Actions caches.
/// <br/><a href="https://cli.github.com/manual/gh_cache_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Key">Filter by cache key prefix</param>
/// <param name="Limit">Maximum number of caches to fetch (default 30)</param>
/// <param name="Order">Order of caches returned: {asc|desc} (default "desc")</param>
/// <param name="Ref">Filter by ref, formatted as refs/heads/&lt;branch name&gt; or refs/pull/&lt;number&gt;/merge</param>
/// <param name="Sort">Sort fetched caches: {created_at|last_accessed_at|size_in_bytes} (default "last_accessed_at")</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCacheList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Json = "",
    string Key = "",
    int? Limit = null,
    string Order = "",
    string Ref = "",
    string Sort = "",
    string Template = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCacheList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCacheList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("cache", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Key.ToArgs("--key", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Ref.ToArgs("--ref", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List GitHub Actions caches.", ShortName, "cache", "list");
}

/// <summary>
/// Open a codespace in Visual Studio Code.
/// <br/><a href="https://cli.github.com/manual/gh_codespace_code">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Codespace">Name of the codespace</param>
/// <param name="Insiders">Use the insiders version of Visual Studio Code</param>
/// <param name="Repo">Filter codespace selection by repository name (user/repo)</param>
/// <param name="RepoOwner">Filter codespace selection by repository owner (username or org)</param>
/// <param name="Web">Use the web version of Visual Studio Code</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCodespaceCode(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Codespace = "",
    bool? Insiders = null,
    string Repo = "",
    string RepoOwner = "",
    bool? Web = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCodespaceCode(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCodespaceCode()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("codespace", "code");
        cmd = cmd.AddArgs(Codespace.ToArgs("--codespace", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(RepoOwner.ToArgs("--repo-owner", ""));
        cmd = cmd.AddBooleanArgs(
            ("--insiders", Insiders),
            ("--web", Web)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Open a codespace in Visual Studio Code.", ShortName, "codespace", "code");
}

/// <summary>
/// The `cp` command copies files between the local and remote file systems.
/// <br/><a href="https://cli.github.com/manual/gh_codespace_cp">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Sources">The local or the remote paths to copy.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Codespace">Name of the codespace</param>
/// <param name="Expand">Expand remote file names on remote shell</param>
/// <param name="Profile">Name of the SSH profile to use</param>
/// <param name="Recursive">Recursively copy directories</param>
/// <param name="Repo">Filter codespace selection by repository name (user/repo)</param>
/// <param name="RepoOwner">Filter codespace selection by repository owner (username or org)</param>
/// <param name="Dest">The destination path of the copy.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCodespaceCp(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Sources,
    string Codespace = "",
    bool? Expand = null,
    string Profile = "",
    bool? Recursive = null,
    string Repo = "",
    string RepoOwner = "",
    string Dest = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCodespaceCp(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCodespaceCp()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("codespace", "cp");
        cmd = cmd.AddArgs(Codespace.ToArgs("--codespace", ""));
        cmd = cmd.AddArgs(Profile.ToArgs("--profile", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(RepoOwner.ToArgs("--repo-owner", ""));
        cmd = cmd.AddBooleanArgs(
            ("--expand", Expand),
            ("--recursive", Recursive)
        );
        cmd = cmd.AddNotEmptyArgs(Sources.ToArray());
        cmd = cmd.AddNotEmptyArgs(Dest.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The `cp` command copies files between the local and remote file systems.", ShortName, "codespace", "cp");
}

/// <summary>
/// Create a codespace.
/// <br/><a href="https://cli.github.com/manual/gh_codespace_create">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Branch">Repository branch</param>
/// <param name="DefaultPermissions">Do not prompt to accept additional permissions requested by the codespace</param>
/// <param name="DevcontainerPath">Path to the devcontainer.json file to use when creating codespace</param>
/// <param name="DisplayName">Display name for the codespace (48 characters or less)</param>
/// <param name="IdleTimeout">Allowed inactivity before codespace is stopped, e.g. "10m", "1h"</param>
/// <param name="Location">Location: {EastUs|SouthEastAsia|WestEurope|WestUs2} (determined automatically if not provided)</param>
/// <param name="Machine">Hardware specifications for the VM</param>
/// <param name="Repo">Repository name with owner: user/repo</param>
/// <param name="RetentionPeriod">Allowed time after shutting down before the codespace is automatically deleted (maximum 30 days), e.g. "1h", "72h"</param>
/// <param name="Status">Show status of post-create command and dotfiles</param>
/// <param name="Web">Create codespace from browser, cannot be used with --display-name, --idle-timeout, or --retention-period</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCodespaceCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Branch = "",
    bool? DefaultPermissions = null,
    string DevcontainerPath = "",
    string DisplayName = "",
    string IdleTimeout = "",
    string Location = "",
    string Machine = "",
    string Repo = "",
    string RetentionPeriod = "",
    bool? Status = null,
    bool? Web = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCodespaceCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCodespaceCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("codespace", "create");
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(DevcontainerPath.ToArgs("--devcontainer-path", ""));
        cmd = cmd.AddArgs(DisplayName.ToArgs("--display-name", ""));
        cmd = cmd.AddArgs(IdleTimeout.ToArgs("--idle-timeout", ""));
        cmd = cmd.AddArgs(Location.ToArgs("--location", ""));
        cmd = cmd.AddArgs(Machine.ToArgs("--machine", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(RetentionPeriod.ToArgs("--retention-period", ""));
        cmd = cmd.AddBooleanArgs(
            ("--default-permissions", DefaultPermissions),
            ("--status", Status),
            ("--web", Web)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a codespace.", ShortName, "codespace", "create");
}

/// <summary>
/// Delete codespaces based on selection criteria.
/// <br/><a href="https://cli.github.com/manual/gh_codespace_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Delete all codespaces</param>
/// <param name="Codespace">Name of the codespace</param>
/// <param name="Days">Delete codespaces older than N days</param>
/// <param name="Force">Skip confirmation for codespaces that contain unsaved changes</param>
/// <param name="Org">The login handle of the organization (admin-only)</param>
/// <param name="Repo">Filter codespace selection by repository name (user/repo)</param>
/// <param name="RepoOwner">Filter codespace selection by repository owner (username or org)</param>
/// <param name="User">The username to delete codespaces for (used with --org)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCodespaceDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    string Codespace = "",
    int? Days = null,
    bool? Force = null,
    string Org = "",
    string Repo = "",
    string RepoOwner = "",
    string User = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCodespaceDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCodespaceDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("codespace", "delete");
        cmd = cmd.AddArgs(Codespace.ToArgs("--codespace", ""));
        cmd = cmd.AddArgs(Days.ToArgs("--days", ""));
        cmd = cmd.AddArgs(Org.ToArgs("--org", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(RepoOwner.ToArgs("--repo-owner", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--force", Force)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete codespaces based on selection criteria.", ShortName, "codespace", "delete");
}

/// <summary>
/// Edit a codespace.
/// <br/><a href="https://cli.github.com/manual/gh_codespace_edit">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Codespace">Name of the codespace</param>
/// <param name="DisplayName">Set the display name</param>
/// <param name="Machine">Set hardware specifications for the VM</param>
/// <param name="Repo">Filter codespace selection by repository name (user/repo)</param>
/// <param name="RepoOwner">Filter codespace selection by repository owner (username or org)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCodespaceEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Codespace = "",
    string DisplayName = "",
    string Machine = "",
    string Repo = "",
    string RepoOwner = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCodespaceEdit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCodespaceEdit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("codespace", "edit");
        cmd = cmd.AddArgs(Codespace.ToArgs("--codespace", ""));
        cmd = cmd.AddArgs(DisplayName.ToArgs("--display-name", ""));
        cmd = cmd.AddArgs(Machine.ToArgs("--machine", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(RepoOwner.ToArgs("--repo-owner", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Edit a codespace.", ShortName, "codespace", "edit");
}

/// <summary>
/// Open a codespace in JupyterLab.
/// <br/><a href="https://cli.github.com/manual/gh_codespace_jupyter">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Codespace">Name of the codespace</param>
/// <param name="Repo">Filter codespace selection by repository name (user/repo)</param>
/// <param name="RepoOwner">Filter codespace selection by repository owner (username or org)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCodespaceJupyter(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Codespace = "",
    string Repo = "",
    string RepoOwner = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCodespaceJupyter(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCodespaceJupyter()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("codespace", "jupyter");
        cmd = cmd.AddArgs(Codespace.ToArgs("--codespace", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(RepoOwner.ToArgs("--repo-owner", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Open a codespace in JupyterLab.", ShortName, "codespace", "jupyter");
}

/// <summary>
/// List codespaces of the authenticated user.
/// <br/><a href="https://cli.github.com/manual/gh_codespace_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Limit">Maximum number of codespaces to list (default 30)</param>
/// <param name="Org">The login handle of the organization to list codespaces for (admin-only)</param>
/// <param name="Repo">Repository name with owner: user/repo</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="User">The username to list codespaces for (used with --org)</param>
/// <param name="Web">List codespaces in the web browser, cannot be used with --user or --org</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCodespaceList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Json = "",
    int? Limit = null,
    string Org = "",
    string Repo = "",
    string Template = "",
    string User = "",
    bool? Web = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCodespaceList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCodespaceList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("codespace", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Org.ToArgs("--org", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));
        cmd = cmd.AddBooleanArgs(
            ("--web", Web)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List codespaces of the authenticated user.", ShortName, "codespace", "list");
}

/// <summary>
/// Access codespace logs.
/// <br/><a href="https://cli.github.com/manual/gh_codespace_logs">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Codespace">Name of the codespace</param>
/// <param name="Follow">Tail and follow the logs</param>
/// <param name="Repo">Filter codespace selection by repository name (user/repo)</param>
/// <param name="RepoOwner">Filter codespace selection by repository owner (username or org)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCodespaceLogs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Codespace = "",
    bool? Follow = null,
    string Repo = "",
    string RepoOwner = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCodespaceLogs(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCodespaceLogs()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("codespace", "logs");
        cmd = cmd.AddArgs(Codespace.ToArgs("--codespace", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(RepoOwner.ToArgs("--repo-owner", ""));
        cmd = cmd.AddBooleanArgs(
            ("--follow", Follow)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Access codespace logs.", ShortName, "codespace", "logs");
}

/// <summary>
/// Forward ports.
/// <br/><a href="https://cli.github.com/manual/gh_codespace_ports_forward">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Ports">The port pairs to forward, in the &lt;c&gt;remote-port:local-port&lt;/c&gt; format.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Codespace">Name of the codespace</param>
/// <param name="Repo">Filter codespace selection by repository name (user/repo)</param>
/// <param name="RepoOwner">Filter codespace selection by repository owner (username or org)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCodespacePortsForward(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Ports,
    string Codespace = "",
    string Repo = "",
    string RepoOwner = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCodespacePortsForward(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCodespacePortsForward()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("codespace", "ports", "forward");
        cmd = cmd.AddArgs(Codespace.ToArgs("--codespace", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(RepoOwner.ToArgs("--repo-owner", ""));
        cmd = cmd.AddNotEmptyArgs(Ports.ToArray());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Forward ports.", ShortName, "codespace", "ports", "forward");
}

/// <summary>
/// Change the visibility of the forwarded port.
/// <br/><a href="https://cli.github.com/manual/gh_codespace_ports_visibility">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Ports">The ports and their visibility, in the &lt;c&gt;port:visibility&lt;/c&gt; format.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Codespace">Name of the codespace</param>
/// <param name="Repo">Filter codespace selection by repository name (user/repo)</param>
/// <param name="RepoOwner">Filter codespace selection by repository owner (username or org)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCodespacePortsVisibility(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Ports,
    string Codespace = "",
    string Repo = "",
    string RepoOwner = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCodespacePortsVisibility(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCodespacePortsVisibility()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("codespace", "ports", "visibility");
        cmd = cmd.AddArgs(Codespace.ToArgs("--codespace", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(RepoOwner.ToArgs("--repo-owner", ""));
        cmd = cmd.AddNotEmptyArgs(Ports.ToArray());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Change the visibility of the forwarded port.", ShortName, "codespace", "ports", "visibility");
}

/// <summary>
/// Rebuilding recreates your codespace.
/// <br/><a href="https://cli.github.com/manual/gh_codespace_rebuild">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Codespace">Name of the codespace</param>
/// <param name="Full">Perform a full rebuild</param>
/// <param name="Repo">Filter codespace selection by repository name (user/repo)</param>
/// <param name="RepoOwner">Filter codespace selection by repository owner (username or org)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCodespaceRebuild(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Codespace = "",
    bool? Full = null,
    string Repo = "",
    string RepoOwner = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCodespaceRebuild(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCodespaceRebuild()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("codespace", "rebuild");
        cmd = cmd.AddArgs(Codespace.ToArgs("--codespace", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(RepoOwner.ToArgs("--repo-owner", ""));
        cmd = cmd.AddBooleanArgs(
            ("--full", Full)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Rebuilding recreates your codespace.", ShortName, "codespace", "rebuild");
}

/// <summary>
/// Stop a running codespace.
/// <br/><a href="https://cli.github.com/manual/gh_codespace_stop">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Codespace">Name of the codespace</param>
/// <param name="Org">The login handle of the organization (admin-only)</param>
/// <param name="Repo">Filter codespace selection by repository name (user/repo)</param>
/// <param name="RepoOwner">Filter codespace selection by repository owner (username or org)</param>
/// <param name="User">The username to stop codespace for (used with --org)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCodespaceStop(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Codespace = "",
    string Org = "",
    string Repo = "",
    string RepoOwner = "",
    string User = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCodespaceStop(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCodespaceStop()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("codespace", "stop");
        cmd = cmd.AddArgs(Codespace.ToArgs("--codespace", ""));
        cmd = cmd.AddArgs(Org.ToArgs("--org", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(RepoOwner.ToArgs("--repo-owner", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Stop a running codespace.", ShortName, "codespace", "stop");
}

/// <summary>
/// View details about a codespace.
/// <br/><a href="https://cli.github.com/manual/gh_codespace_view">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Codespace">Name of the codespace</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Repo">Filter codespace selection by repository name (user/repo)</param>
/// <param name="RepoOwner">Filter codespace selection by repository owner (username or org)</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCodespaceView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Codespace = "",
    string Jq = "",
    string Json = "",
    string Repo = "",
    string RepoOwner = "",
    string Template = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCodespaceView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCodespaceView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("codespace", "view");
        cmd = cmd.AddArgs(Codespace.ToArgs("--codespace", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(RepoOwner.ToArgs("--repo-owner", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View details about a codespace.", ShortName, "codespace", "view");
}

/// <summary>
/// Generate shell completion scripts for GitHub CLI commands.
/// <br/><a href="https://cli.github.com/manual/gh_completion">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Shell">Shell type: {bash|zsh|fish|powershell}</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCompletion(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Shell = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCompletion(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCompletion()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("completion");
        cmd = cmd.AddArgs(Shell.ToArgs("--shell", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Generate shell completion scripts for GitHub CLI commands.", ShortName, "completion");
}

/// <summary>
/// Clear the cli cache.
/// <br/><a href="https://cli.github.com/manual/gh_config_clear_cache">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhConfigClearCache(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhConfigClearCache(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhConfigClearCache()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("config", "clear-cache");

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Clear the cli cache.", ShortName, "config", "clear-cache");
}

/// <summary>
/// Print the value of a given configuration key.
/// <br/><a href="https://cli.github.com/manual/gh_config_get">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Host">Get per-host setting</param>
/// <param name="Key">The configuration key.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhConfigGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Host = "",
    string Key = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhConfigGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhConfigGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("config", "get");
        cmd = cmd.AddArgs(Host.ToArgs("--host", ""));
        cmd = cmd.AddNotEmptyArgs(Key.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print the value of a given configuration key.", ShortName, "config", "get");
}

/// <summary>
/// Print a list of configuration keys and values.
/// <br/><a href="https://cli.github.com/manual/gh_config_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Host">Get per-host configuration</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhConfigList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Host = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhConfigList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhConfigList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("config", "list");
        cmd = cmd.AddArgs(Host.ToArgs("--host", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print a list of configuration keys and values.", ShortName, "config", "list");
}

/// <summary>
/// Update configuration with a value for the given key.
/// <br/><a href="https://cli.github.com/manual/gh_config_set">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Host">Set per-host setting</param>
/// <param name="Key">The configuration key.</param>
/// <param name="Value">The new value of the configuration key.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhConfigSet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Host = "",
    string Key = "",
    string Value = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhConfigSet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhConfigSet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("config", "set");
        cmd = cmd.AddArgs(Host.ToArgs("--host", ""));
        cmd = cmd.AddNotEmptyArgs(Key.ToArg());
        cmd = cmd.AddNotEmptyArgs(Value.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update configuration with a value for the given key.", ShortName, "config", "set");
}

/// <summary>
/// Runs the GitHub Copilot CLI.
/// <br/><a href="https://cli.github.com/manual/gh_copilot">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Arguments">The arguments to pass.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Remove">Remove the downloaded Copilot CLI</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhCopilot(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Arguments,
    bool? Remove = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhCopilot(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhCopilot()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("copilot");
        cmd = cmd.AddBooleanArgs(
            ("--remove", Remove)
        );
        cmd = cmd.AddNotEmptyArgs(Arguments.ToArray());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Runs the GitHub Copilot CLI.", ShortName, "copilot");
}

/// <summary>
/// Manage comments or replies on a GitHub discussion.
/// <br/><a href="https://cli.github.com/manual/gh_discussion_comment">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Body">Comment body text</param>
/// <param name="BodyFile">Read body text from file (use "-" to read from standard input)</param>
/// <param name="Delete">Delete the specified comment</param>
/// <param name="Edit">Edit the specified comment</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Yes">Skip the delete confirmation prompt</param>
/// <param name="Number">The discussion number or URL, or the comment ID or URL.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhDiscussionComment(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Body = "",
    string BodyFile = "",
    bool? Delete = null,
    bool? Edit = null,
    string Repo = "",
    bool? Yes = null,
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhDiscussionComment(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhDiscussionComment()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("discussion", "comment");
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(BodyFile.ToArgs("--body-file", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--delete", Delete),
            ("--edit", Edit),
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage comments or replies on a GitHub discussion.", ShortName, "discussion", "comment");
}

/// <summary>
/// Create a new GitHub Discussion in a repository.
/// <br/><a href="https://cli.github.com/manual/gh_discussion_create">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Label">Labels to apply to the discussion</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Body">Body for the discussion</param>
/// <param name="BodyFile">Read body text from file (use "-" to read from stdin)</param>
/// <param name="Category">Category name or slug for the discussion</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Title">Title for the discussion</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhDiscussionCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Label,
    string Body = "",
    string BodyFile = "",
    string Category = "",
    string Repo = "",
    string Title = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhDiscussionCreate(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhDiscussionCreate()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("discussion", "create");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(BodyFile.ToArgs("--body-file", ""));
        cmd = cmd.AddArgs(Category.ToArgs("--category", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new GitHub Discussion in a repository.", ShortName, "discussion", "create");
}

/// <summary>
/// Edit a GitHub Discussion.
/// <br/><a href="https://cli.github.com/manual/gh_discussion_edit">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AddLabel">Add labels by name</param>
/// <param name="Body">New body for the discussion</param>
/// <param name="BodyFile">Read body text from file (use "-" to read from standard input)</param>
/// <param name="Category">New category name or slug for the discussion</param>
/// <param name="RemoveLabel">Remove labels by name</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Title">New title for the discussion</param>
/// <param name="Number">The discussion number or URL.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhDiscussionEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string AddLabel = "",
    string Body = "",
    string BodyFile = "",
    string Category = "",
    string RemoveLabel = "",
    string Repo = "",
    string Title = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhDiscussionEdit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhDiscussionEdit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("discussion", "edit");
        cmd = cmd.AddArgs(AddLabel.ToArgs("--add-label", ""));
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(BodyFile.ToArgs("--body-file", ""));
        cmd = cmd.AddArgs(Category.ToArgs("--category", ""));
        cmd = cmd.AddArgs(RemoveLabel.ToArgs("--remove-label", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Edit a GitHub Discussion.", ShortName, "discussion", "edit");
}

/// <summary>
/// List discussions in a GitHub repository. By default, only open discussions are shown.
/// <br/><a href="https://cli.github.com/manual/gh_discussion_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Label">Filter by label</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="After">Cursor for the next page of results</param>
/// <param name="Answered">Filter by answered state</param>
/// <param name="Author">Filter by author</param>
/// <param name="Category">Filter by category name or slug</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Limit">Maximum number of discussions to fetch (default 30)</param>
/// <param name="Order">Order of results: {asc|desc} (default "desc")</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Search">Search discussions with query</param>
/// <param name="Sort">Sort by field: {created|updated} (default "updated")</param>
/// <param name="State">Filter by state: {open|closed|all} (default "open")</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Web">List discussions in the web browser</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhDiscussionList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Label,
    string After = "",
    bool? Answered = null,
    string Author = "",
    string Category = "",
    string Jq = "",
    string Json = "",
    int? Limit = null,
    string Order = "",
    string Repo = "",
    string Search = "",
    string Sort = "",
    string State = "",
    string Template = "",
    bool? Web = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhDiscussionList(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhDiscussionList()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("discussion", "list");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(After.ToArgs("--after", ""));
        cmd = cmd.AddArgs(Author.ToArgs("--author", ""));
        cmd = cmd.AddArgs(Category.ToArgs("--category", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Search.ToArgs("--search", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(State.ToArgs("--state", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--answered", Answered),
            ("--web", Web)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List discussions in a GitHub repository. By default, only open discussions are shown.", ShortName, "discussion", "list");
}

/// <summary>
/// Display the title, body, and other information about a discussion.
/// <br/><a href="https://cli.github.com/manual/gh_discussion_view">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="After">Cursor for the next page</param>
/// <param name="Comments">View discussion comments</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Limit">Maximum number of comments or replies to fetch (default 30)</param>
/// <param name="Order">Order of comments or replies: {oldest|newest} (default "newest")</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Web">Open a discussion in the browser</param>
/// <param name="Number">The discussion number or URL, or the comment ID or URL.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhDiscussionView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string After = "",
    bool? Comments = null,
    string Jq = "",
    string Json = "",
    int? Limit = null,
    string Order = "",
    string Repo = "",
    string Template = "",
    bool? Web = null,
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhDiscussionView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhDiscussionView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("discussion", "view");
        cmd = cmd.AddArgs(After.ToArgs("--after", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--comments", Comments),
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Display the title, body, and other information about a discussion.", ShortName, "discussion", "view");
}

/// <summary>
/// This command will take over your terminal and run a fully interactive interface for browsing, adding, and removing gh extensions. A terminal width greater than 100 columns is recommended.
/// <br/><a href="https://cli.github.com/manual/gh_extension_browse">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Debug">Log to /tmp/extBrowse-*</param>
/// <param name="SingleColumn">Render TUI with only one column of text</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhExtensionBrowse(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Debug = null,
    bool? SingleColumn = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhExtensionBrowse(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhExtensionBrowse()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("extension", "browse");
        cmd = cmd.AddBooleanArgs(
            ("--debug", Debug),
            ("--single-column", SingleColumn)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("This command will take over your terminal and run a fully interactive interface for browsing, adding, and removing gh extensions. A terminal width greater than 100 columns is recommended.", ShortName, "extension", "browse");
}

/// <summary>
/// Create a new extension.
/// <br/><a href="https://cli.github.com/manual/gh_extension_create">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Precompiled">Create a precompiled extension. Possible values: go, other</param>
/// <param name="Name">The name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhExtensionCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Precompiled = "",
    string Name = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhExtensionCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhExtensionCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("extension", "create");
        cmd = cmd.AddArgs(Precompiled.ToArgs("--precompiled", ""));
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new extension.", ShortName, "extension", "create");
}

/// <summary>
/// Install a GitHub CLI extension from a GitHub or local repository.
/// <br/><a href="https://cli.github.com/manual/gh_extension_install">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Force">Force upgrade extension, or ignore if latest already installed</param>
/// <param name="Pin">Pin extension to a release tag or commit ref</param>
/// <param name="Repository">The repository in the &lt;c&gt;[HOST/]OWNER/REPO&lt;/c&gt; format.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhExtensionInstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Force = null,
    string Pin = "",
    string Repository = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhExtensionInstall(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhExtensionInstall()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("extension", "install");
        cmd = cmd.AddArgs(Pin.ToArgs("--pin", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force)
        );
        cmd = cmd.AddNotEmptyArgs(Repository.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install a GitHub CLI extension from a GitHub or local repository.", ShortName, "extension", "install");
}

/// <summary>
/// List installed extension commands.
/// <br/><a href="https://cli.github.com/manual/gh_extension_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhExtensionList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhExtensionList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhExtensionList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("extension", "list");

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List installed extension commands.", ShortName, "extension", "list");
}

/// <summary>
/// Remove an installed extension.
/// <br/><a href="https://cli.github.com/manual/gh_extension_remove">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Name">The name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhExtensionRemove(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Name = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhExtensionRemove(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhExtensionRemove()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("extension", "remove");
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove an installed extension.", ShortName, "extension", "remove");
}

/// <summary>
/// Search for gh extensions.
/// <br/><a href="https://cli.github.com/manual/gh_extension_search">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="License">Filter based on license type</param>
/// <param name="Owner">Filter on owner</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Limit">Maximum number of extensions to fetch (default 30)</param>
/// <param name="Order">Order of repositories returned, ignored unless '--sort' flag is specified: {asc|desc} (default "desc")</param>
/// <param name="Sort">Sort fetched repositories: {forks|help-wanted-issues|stars|updated} (default "best-match")</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Web">Open the search query in the web browser</param>
/// <param name="Query">The search query.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhExtensionSearch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> License,
    IEnumerable<string> Owner,
    string Jq = "",
    string Json = "",
    int? Limit = null,
    string Order = "",
    string Sort = "",
    string Template = "",
    bool? Web = null,
    string Query = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhExtensionSearch(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhExtensionSearch()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("extension", "search");
        cmd = cmd.AddArgs(License.ToArgs("--license", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(Query.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Search for gh extensions.", ShortName, "extension", "search");
}

/// <summary>
/// Upgrade installed extensions.
/// <br/><a href="https://cli.github.com/manual/gh_extension_upgrade">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Upgrade all extensions</param>
/// <param name="DryRun">Only display upgrades</param>
/// <param name="Force">Force upgrade extension</param>
/// <param name="Name">The name of the extension to upgrade.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhExtensionUpgrade(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    bool? DryRun = null,
    bool? Force = null,
    string Name = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhExtensionUpgrade(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhExtensionUpgrade()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("extension", "upgrade");
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--dry-run", DryRun),
            ("--force", Force)
        );
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Upgrade installed extensions.", ShortName, "extension", "upgrade");
}

/// <summary>
/// Clone a GitHub gist locally.
/// <br/><a href="https://cli.github.com/manual/gh_gist_clone">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Gist">The gist ID or URL to clone.</param>
/// <param name="Directory">The directory to clone into.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhGistClone(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Gist = "",
    string Directory = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhGistClone(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhGistClone()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("gist", "clone");
        cmd = cmd.AddNotEmptyArgs(Gist.ToArg());
        cmd = cmd.AddNotEmptyArgs(Directory.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Clone a GitHub gist locally.", ShortName, "gist", "clone");
}

/// <summary>
/// Create a new GitHub gist with given contents.
/// <br/><a href="https://cli.github.com/manual/gh_gist_create">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Filenames">The files, the patterns or the &lt;c&gt;-&lt;/c&gt; to read the content from the standard input.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Desc">A description for this gist</param>
/// <param name="Filename">Provide a filename to be used when reading from standard input</param>
/// <param name="Public">List the gist publicly (default "secret")</param>
/// <param name="Web">Open the web browser with created gist</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhGistCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Filenames,
    string Desc = "",
    string Filename = "",
    bool? Public = null,
    bool? Web = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhGistCreate(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhGistCreate()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("gist", "create");
        cmd = cmd.AddArgs(Desc.ToArgs("--desc", ""));
        cmd = cmd.AddArgs(Filename.ToArgs("--filename", ""));
        cmd = cmd.AddBooleanArgs(
            ("--public", Public),
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(Filenames.ToArray());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new GitHub gist with given contents.", ShortName, "gist", "create");
}

/// <summary>
/// Delete a GitHub gist.
/// <br/><a href="https://cli.github.com/manual/gh_gist_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Confirm deletion without prompting</param>
/// <param name="Id">The gist ID or URL.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhGistDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string Id = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhGistDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhGistDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("gist", "delete");
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a GitHub gist.", ShortName, "gist", "delete");
}

/// <summary>
/// Edit one of your gists.
/// <br/><a href="https://cli.github.com/manual/gh_gist_edit">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Add">Add a new file to the gist</param>
/// <param name="Desc">New description for the gist</param>
/// <param name="Filename">Select a file to edit</param>
/// <param name="Remove">Remove a file from the gist</param>
/// <param name="Id">The gist ID or URL.</param>
/// <param name="FileName">The file in the gist to edit.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhGistEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Add = "",
    string Desc = "",
    string Filename = "",
    string Remove = "",
    string Id = "",
    string FileName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhGistEdit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhGistEdit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("gist", "edit");
        cmd = cmd.AddArgs(Add.ToArgs("--add", ""));
        cmd = cmd.AddArgs(Desc.ToArgs("--desc", ""));
        cmd = cmd.AddArgs(Filename.ToArgs("--filename", ""));
        cmd = cmd.AddArgs(Remove.ToArgs("--remove", ""));
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(FileName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Edit one of your gists.", ShortName, "gist", "edit");
}

/// <summary>
/// List gists from your user account.
/// <br/><a href="https://cli.github.com/manual/gh_gist_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Filter">Filter gists using a regular expression</param>
/// <param name="IncludeContent">Include gists' file content when filtering</param>
/// <param name="Limit">Maximum number of gists to fetch (default 10)</param>
/// <param name="Public">Show only public gists</param>
/// <param name="Secret">Show only secret gists</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhGistList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Filter = "",
    bool? IncludeContent = null,
    int? Limit = null,
    bool? Public = null,
    bool? Secret = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhGistList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhGistList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("gist", "list");
        cmd = cmd.AddArgs(Filter.ToArgs("--filter", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddBooleanArgs(
            ("--include-content", IncludeContent),
            ("--public", Public),
            ("--secret", Secret)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List gists from your user account.", ShortName, "gist", "list");
}

/// <summary>
/// Rename a file in the given gist ID / URL.
/// <br/><a href="https://cli.github.com/manual/gh_gist_rename">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Id">The gist ID or URL.</param>
/// <param name="OldFilename">The current file name.</param>
/// <param name="NewFilename">The new file name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhGistRename(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Id = "",
    string OldFilename = "",
    string NewFilename = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhGistRename(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhGistRename()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("gist", "rename");
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(OldFilename.ToArg());
        cmd = cmd.AddNotEmptyArgs(NewFilename.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Rename a file in the given gist ID / URL.", ShortName, "gist", "rename");
}

/// <summary>
/// View the given gist or select from recent gists.
/// <br/><a href="https://cli.github.com/manual/gh_gist_view">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AllowEscapeSequences">Allow printing terminal escape sequences</param>
/// <param name="Filename">Display a single file from the gist</param>
/// <param name="Files">List file names from the gist</param>
/// <param name="Raw">Print raw instead of rendered gist contents</param>
/// <param name="Web">Open gist in the browser</param>
/// <param name="Id">The gist ID or URL.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhGistView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? AllowEscapeSequences = null,
    string Filename = "",
    bool? Files = null,
    bool? Raw = null,
    bool? Web = null,
    string Id = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhGistView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhGistView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("gist", "view");
        cmd = cmd.AddArgs(Filename.ToArgs("--filename", ""));
        cmd = cmd.AddBooleanArgs(
            ("--allow-escape-sequences", AllowEscapeSequences),
            ("--files", Files),
            ("--raw", Raw),
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View the given gist or select from recent gists.", ShortName, "gist", "view");
}

/// <summary>
/// Add a GPG key to your GitHub account.
/// <br/><a href="https://cli.github.com/manual/gh_gpg_key_add">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Title">Title for the new key</param>
/// <param name="KeyFile">The file with the key.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhGpgKeyAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Title = "",
    string KeyFile = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhGpgKeyAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhGpgKeyAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("gpg-key", "add");
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddNotEmptyArgs(KeyFile.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add a GPG key to your GitHub account.", ShortName, "gpg-key", "add");
}

/// <summary>
/// Delete a GPG key from your GitHub account.
/// <br/><a href="https://cli.github.com/manual/gh_gpg_key_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip the confirmation prompt</param>
/// <param name="KeyId">The ID of the key.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhGpgKeyDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string KeyId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhGpgKeyDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhGpgKeyDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("gpg-key", "delete");
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(KeyId.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a GPG key from your GitHub account.", ShortName, "gpg-key", "delete");
}

/// <summary>
/// Lists GPG keys in your GitHub account.
/// <br/><a href="https://cli.github.com/manual/gh_gpg_key_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhGpgKeyList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhGpgKeyList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhGpgKeyList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("gpg-key", "list");

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Lists GPG keys in your GitHub account.", ShortName, "gpg-key", "list");
}

/// <summary>
/// Close issue.
/// <br/><a href="https://cli.github.com/manual/gh_issue_close">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Comment">Leave a closing comment</param>
/// <param name="DuplicateOf">Mark as duplicate of another issue by number or URL</param>
/// <param name="Reason">Reason for closing: {completed|not planned|duplicate}</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The number or URL of the issue or the pull request.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhIssueClose(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Comment = "",
    string DuplicateOf = "",
    string Reason = "",
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhIssueClose(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhIssueClose()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "close");
        cmd = cmd.AddArgs(Comment.ToArgs("--comment", ""));
        cmd = cmd.AddArgs(DuplicateOf.ToArgs("--duplicate-of", ""));
        cmd = cmd.AddArgs(Reason.ToArgs("--reason", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Close issue.", ShortName, "issue", "close");
}

/// <summary>
/// Add a comment to a GitHub issue.
/// <br/><a href="https://cli.github.com/manual/gh_issue_comment">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Body">The comment body text</param>
/// <param name="BodyFile">Read body text from file (use "-" to read from standard input)</param>
/// <param name="CreateIfNone">Create a new comment if no comments are found. Can be used only with --edit-last</param>
/// <param name="DeleteLast">Delete the last comment of the current user</param>
/// <param name="EditLast">Edit the last comment of the current user</param>
/// <param name="Editor">Skip prompts and open the text editor to write the body in</param>
/// <param name="Web">Open the web browser to write the comment</param>
/// <param name="Yes">Skip the delete confirmation prompt when --delete-last is provided</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The number or URL of the issue or the pull request.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhIssueComment(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Body = "",
    string BodyFile = "",
    bool? CreateIfNone = null,
    bool? DeleteLast = null,
    bool? EditLast = null,
    bool? Editor = null,
    bool? Web = null,
    bool? Yes = null,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhIssueComment(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhIssueComment()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "comment");
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(BodyFile.ToArgs("--body-file", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--create-if-none", CreateIfNone),
            ("--delete-last", DeleteLast),
            ("--edit-last", EditLast),
            ("--editor", Editor),
            ("--web", Web),
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add a comment to a GitHub issue.", ShortName, "issue", "comment");
}

/// <summary>
/// Create an issue on GitHub.
/// <br/><a href="https://cli.github.com/manual/gh_issue_create">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="BlockedBy">Mark the new issue as blocked by these issue numbers or URLs</param>
/// <param name="Blocking">Mark the new issue as blocking these issue numbers or URLs</param>
/// <param name="Label">Add labels by name</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Assignee">Assign people by their login. Use "@me" to self-assign.</param>
/// <param name="Body">Supply a body. Will prompt for one otherwise.</param>
/// <param name="BodyFile">Read body text from file (use "-" to read from standard input)</param>
/// <param name="Editor">Skip prompts and open the text editor to write the title and body in. The first line is the title and the remaining text is the body.</param>
/// <param name="Milestone">Add the issue to a milestone by name</param>
/// <param name="Parent">Add the new issue as a sub-issue of the specified parent number or URL</param>
/// <param name="Project">Add the issue to projects by title</param>
/// <param name="Recover">Recover input from a failed run of create</param>
/// <param name="Template">Template name to use as starting body text</param>
/// <param name="Title">Supply a title. Will prompt for one otherwise.</param>
/// <param name="Type">Set the issue type by name</param>
/// <param name="Web">Open the browser to create an issue</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhIssueCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> BlockedBy,
    IEnumerable<string> Blocking,
    IEnumerable<string> Label,
    string Assignee = "",
    string Body = "",
    string BodyFile = "",
    bool? Editor = null,
    string Milestone = "",
    int? Parent = null,
    string Project = "",
    string Recover = "",
    string Template = "",
    string Title = "",
    string Type = "",
    bool? Web = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhIssueCreate(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhIssueCreate()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "create");
        cmd = cmd.AddArgs(BlockedBy.ToArgs("--blocked-by", ""));
        cmd = cmd.AddArgs(Blocking.ToArgs("--blocking", ""));
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(BodyFile.ToArgs("--body-file", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(Parent.ToArgs("--parent", ""));
        cmd = cmd.AddArgs(Project.ToArgs("--project", ""));
        cmd = cmd.AddArgs(Recover.ToArgs("--recover", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Type.ToArgs("--type", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--editor", Editor),
            ("--web", Web)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create an issue on GitHub.", ShortName, "issue", "create");
}

/// <summary>
/// Delete issue.
/// <br/><a href="https://cli.github.com/manual/gh_issue_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Confirm deletion without prompting</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The number or URL of the issue or the pull request.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhIssueDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhIssueDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhIssueDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "delete");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete issue.", ShortName, "issue", "delete");
}

/// <summary>
/// Manage linked branches for an issue.
/// <br/><a href="https://cli.github.com/manual/gh_issue_develop">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Base">Name of the remote branch you want to make your new branch from</param>
/// <param name="BranchRepo">Name or URL of the repository where you want to create your new branch</param>
/// <param name="Checkout">Checkout the branch after creating it</param>
/// <param name="List">List linked branches for the issue</param>
/// <param name="Name">Name of the branch to create</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The number or URL of the issue or the pull request.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhIssueDevelop(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Base = "",
    string BranchRepo = "",
    bool? Checkout = null,
    bool? List = null,
    string Name = "",
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhIssueDevelop(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhIssueDevelop()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "develop");
        cmd = cmd.AddArgs(Base.ToArgs("--base", ""));
        cmd = cmd.AddArgs(BranchRepo.ToArgs("--branch-repo", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--checkout", Checkout),
            ("--list", List)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage linked branches for an issue.", ShortName, "issue", "develop");
}

/// <summary>
/// Edit one or more issues within the same repository.
/// <br/><a href="https://cli.github.com/manual/gh_issue_edit">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Numbers">The numbers or the URLs of the issues.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AddAssignee">Add assigned users by their login. Use "@me" to assign yourself, or "@copilot" to assign Copilot.</param>
/// <param name="AddBlockedBy">Add 'blocked by' relationships by issue number or URL</param>
/// <param name="AddBlocking">Add 'blocking' relationships by issue number or URL</param>
/// <param name="AddLabel">Add labels by name</param>
/// <param name="AddProject">Add the issue to projects by title</param>
/// <param name="AddSubIssue">Add sub-issues by number or URL</param>
/// <param name="Body">Set the new body.</param>
/// <param name="BodyFile">Read body text from file (use "-" to read from standard input)</param>
/// <param name="Milestone">Edit the milestone the issue belongs to by name</param>
/// <param name="Parent">Set the parent issue by number or URL</param>
/// <param name="RemoveAssignee">Remove assigned users by their login. Use "@me" to unassign yourself, or "@copilot" to unassign Copilot.</param>
/// <param name="RemoveBlockedBy">Remove 'blocked by' relationships by issue number or URL</param>
/// <param name="RemoveBlocking">Remove 'blocking' relationships by issue number or URL</param>
/// <param name="RemoveLabel">Remove labels by name</param>
/// <param name="RemoveMilestone">Remove the milestone association from the issue</param>
/// <param name="RemoveParent">Remove the parent issue</param>
/// <param name="RemoveProject">Remove the issue from projects by title</param>
/// <param name="RemoveSubIssue">Remove sub-issues by number or URL</param>
/// <param name="RemoveType">Remove the issue type from the issue</param>
/// <param name="Title">Set the new title.</param>
/// <param name="Type">Set the issue type by name</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhIssueEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Numbers,
    string AddAssignee = "",
    int? AddBlockedBy = null,
    int? AddBlocking = null,
    string AddLabel = "",
    string AddProject = "",
    int? AddSubIssue = null,
    string Body = "",
    string BodyFile = "",
    string Milestone = "",
    int? Parent = null,
    string RemoveAssignee = "",
    int? RemoveBlockedBy = null,
    int? RemoveBlocking = null,
    string RemoveLabel = "",
    bool? RemoveMilestone = null,
    bool? RemoveParent = null,
    string RemoveProject = "",
    int? RemoveSubIssue = null,
    bool? RemoveType = null,
    string Title = "",
    string Type = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhIssueEdit(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhIssueEdit()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "edit");
        cmd = cmd.AddArgs(AddAssignee.ToArgs("--add-assignee", ""));
        cmd = cmd.AddArgs(AddBlockedBy.ToArgs("--add-blocked-by", ""));
        cmd = cmd.AddArgs(AddBlocking.ToArgs("--add-blocking", ""));
        cmd = cmd.AddArgs(AddLabel.ToArgs("--add-label", ""));
        cmd = cmd.AddArgs(AddProject.ToArgs("--add-project", ""));
        cmd = cmd.AddArgs(AddSubIssue.ToArgs("--add-sub-issue", ""));
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(BodyFile.ToArgs("--body-file", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(Parent.ToArgs("--parent", ""));
        cmd = cmd.AddArgs(RemoveAssignee.ToArgs("--remove-assignee", ""));
        cmd = cmd.AddArgs(RemoveBlockedBy.ToArgs("--remove-blocked-by", ""));
        cmd = cmd.AddArgs(RemoveBlocking.ToArgs("--remove-blocking", ""));
        cmd = cmd.AddArgs(RemoveLabel.ToArgs("--remove-label", ""));
        cmd = cmd.AddArgs(RemoveProject.ToArgs("--remove-project", ""));
        cmd = cmd.AddArgs(RemoveSubIssue.ToArgs("--remove-sub-issue", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Type.ToArgs("--type", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--remove-milestone", RemoveMilestone),
            ("--remove-parent", RemoveParent),
            ("--remove-type", RemoveType)
        );
        cmd = cmd.AddNotEmptyArgs(Numbers.ToArray());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Edit one or more issues within the same repository.", ShortName, "issue", "edit");
}

/// <summary>
/// List issues in a GitHub repository. By default, this only lists open issues.
/// <br/><a href="https://cli.github.com/manual/gh_issue_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Label">Filter by label</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="App">Filter by GitHub App author</param>
/// <param name="Assignee">Filter by assignee</param>
/// <param name="Author">Filter by author (use --app to filter by a GitHub App)</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Limit">Maximum number of issues to fetch (default 30)</param>
/// <param name="Mention">Filter by mention</param>
/// <param name="Milestone">Filter by milestone number or title</param>
/// <param name="Search">Search issues with query</param>
/// <param name="State">Filter by state: {open|closed|all} (default "open")</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Type">Filter by issue type name</param>
/// <param name="Web">List issues in the web browser</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhIssueList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Label,
    string App = "",
    string Assignee = "",
    string Author = "",
    string Jq = "",
    string Json = "",
    int? Limit = null,
    string Mention = "",
    string Milestone = "",
    string Search = "",
    string State = "",
    string Template = "",
    string Type = "",
    bool? Web = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhIssueList(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhIssueList()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "list");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(App.ToArgs("--app", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Author.ToArgs("--author", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Mention.ToArgs("--mention", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(Search.ToArgs("--search", ""));
        cmd = cmd.AddArgs(State.ToArgs("--state", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Type.ToArgs("--type", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--web", Web)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List issues in a GitHub repository. By default, this only lists open issues.", ShortName, "issue", "list");
}

/// <summary>
/// Lock issue conversation.
/// <br/><a href="https://cli.github.com/manual/gh_issue_lock">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Reason">Optional reason for locking conversation (off_topic, resolved, spam, too_heated).</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The number or URL of the issue or the pull request.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhIssueLock(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Reason = "",
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhIssueLock(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhIssueLock()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "lock");
        cmd = cmd.AddArgs(Reason.ToArgs("--reason", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Lock issue conversation.", ShortName, "issue", "lock");
}

/// <summary>
/// Pin an issue to a repository.
/// <br/><a href="https://cli.github.com/manual/gh_issue_pin">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The number or URL of the issue or the pull request.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhIssuePin(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhIssuePin(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhIssuePin()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "pin");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Pin an issue to a repository.", ShortName, "issue", "pin");
}

/// <summary>
/// Reopen issue.
/// <br/><a href="https://cli.github.com/manual/gh_issue_reopen">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Comment">Add a reopening comment</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The number or URL of the issue or the pull request.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhIssueReopen(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Comment = "",
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhIssueReopen(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhIssueReopen()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "reopen");
        cmd = cmd.AddArgs(Comment.ToArgs("--comment", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Reopen issue.", ShortName, "issue", "reopen");
}

/// <summary>
/// Show status of relevant issues.
/// <br/><a href="https://cli.github.com/manual/gh_issue_status">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhIssueStatus(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Json = "",
    string Template = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhIssueStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhIssueStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "status");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show status of relevant issues.", ShortName, "issue", "status");
}

/// <summary>
/// Transfer issue to another repository.
/// <br/><a href="https://cli.github.com/manual/gh_issue_transfer">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The number or URL of the issue.</param>
/// <param name="DestinationRepo">The destination repository.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhIssueTransfer(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Number = "",
    string DestinationRepo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhIssueTransfer(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhIssueTransfer()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "transfer");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());
        cmd = cmd.AddNotEmptyArgs(DestinationRepo.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Transfer issue to another repository.", ShortName, "issue", "transfer");
}

/// <summary>
/// Unlock issue conversation.
/// <br/><a href="https://cli.github.com/manual/gh_issue_unlock">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The number or URL of the issue or the pull request.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhIssueUnlock(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhIssueUnlock(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhIssueUnlock()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "unlock");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Unlock issue conversation.", ShortName, "issue", "unlock");
}

/// <summary>
/// Unpin an issue from a repository.
/// <br/><a href="https://cli.github.com/manual/gh_issue_unpin">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The number or URL of the issue or the pull request.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhIssueUnpin(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhIssueUnpin(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhIssueUnpin()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "unpin");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Unpin an issue from a repository.", ShortName, "issue", "unpin");
}

/// <summary>
/// Display the title, body, and other information about an issue.
/// <br/><a href="https://cli.github.com/manual/gh_issue_view">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Comments">View issue comments</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Web">Open an issue in the browser</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The number or URL of the issue or the pull request.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhIssueView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Comments = null,
    string Jq = "",
    string Json = "",
    string Template = "",
    bool? Web = null,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhIssueView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhIssueView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "view");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--comments", Comments),
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Display the title, body, and other information about an issue.", ShortName, "issue", "view");
}

/// <summary>
/// Clones labels from a source repository to a destination repository on GitHub. By default, the destination repository is the current repository.
/// <br/><a href="https://cli.github.com/manual/gh_label_clone">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Force">Overwrite labels in the destination repository</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="SourceRepository">The repository to clone the labels from.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhLabelClone(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Force = null,
    string Repo = "",
    string SourceRepository = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhLabelClone(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhLabelClone()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("label", "clone");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force)
        );
        cmd = cmd.AddNotEmptyArgs(SourceRepository.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Clones labels from a source repository to a destination repository on GitHub. By default, the destination repository is the current repository.", ShortName, "label", "clone");
}

/// <summary>
/// Create a new label on GitHub, or update an existing one with `--force`.
/// <br/><a href="https://cli.github.com/manual/gh_label_create">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Color">Color of the label</param>
/// <param name="Description">Description of the label</param>
/// <param name="Force">Update the label color and description if label already exists</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="LabelName">The name of the label.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhLabelCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Color = "",
    string Description = "",
    bool? Force = null,
    string Repo = "",
    string LabelName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhLabelCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhLabelCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("label", "create");
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force)
        );
        cmd = cmd.AddNotEmptyArgs(LabelName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new label on GitHub, or update an existing one with `--force`.", ShortName, "label", "create");
}

/// <summary>
/// Delete a label from a repository.
/// <br/><a href="https://cli.github.com/manual/gh_label_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Confirm deletion without prompting</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="LabelName">The name of the label.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhLabelDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string Repo = "",
    string LabelName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhLabelDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhLabelDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("label", "delete");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(LabelName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a label from a repository.", ShortName, "label", "delete");
}

/// <summary>
/// Update a label on GitHub.
/// <br/><a href="https://cli.github.com/manual/gh_label_edit">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Color">Color of the label</param>
/// <param name="Description">Description of the label</param>
/// <param name="Name">New name of the label</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="LabelName">The current name of the label.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhLabelEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Color = "",
    string Description = "",
    string Name = "",
    string Repo = "",
    string LabelName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhLabelEdit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhLabelEdit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("label", "edit");
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(LabelName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update a label on GitHub.", ShortName, "label", "edit");
}

/// <summary>
/// Display labels in a GitHub repository.
/// <br/><a href="https://cli.github.com/manual/gh_label_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Limit">Maximum number of labels to fetch (default 30)</param>
/// <param name="Order">Order of labels returned: {asc|desc} (default "asc")</param>
/// <param name="Search">Search label names and descriptions</param>
/// <param name="Sort">Sort fetched labels: {created|name} (default "created")</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Web">List labels in the web browser</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhLabelList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Json = "",
    int? Limit = null,
    string Order = "",
    string Search = "",
    string Sort = "",
    string Template = "",
    bool? Web = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhLabelList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhLabelList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("label", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Search.ToArgs("--search", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--web", Web)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Display labels in a GitHub repository.", ShortName, "label", "list");
}

/// <summary>
/// View license information for third-party libraries used in this build of the GitHub CLI.
/// <br/><a href="https://cli.github.com/manual/gh_licenses">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhLicenses(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhLicenses(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhLicenses()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("licenses");

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View license information for third-party libraries used in this build of the GitHub CLI.", ShortName, "licenses");
}

/// <summary>
/// List organizations for the authenticated user.
/// <br/><a href="https://cli.github.com/manual/gh_org_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Limit">Maximum number of organizations to list (default 30)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhOrgList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    int? Limit = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhOrgList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhOrgList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("org", "list");
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List organizations for the authenticated user.", ShortName, "org", "list");
}

/// <summary>
/// Check out a pull request in git.
/// <br/><a href="https://cli.github.com/manual/gh_pr_checkout">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Branch">Local branch name to use (default [the name of the head branch])</param>
/// <param name="Detach">Checkout PR with a detached HEAD</param>
/// <param name="Force">Reset the existing local branch to the latest state of the pull request</param>
/// <param name="RecurseSubmodules">Update all submodules after checkout</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The pull request number, URL or branch.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrCheckout(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Branch = "",
    bool? Detach = null,
    bool? Force = null,
    bool? RecurseSubmodules = null,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrCheckout(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrCheckout()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "checkout");
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--detach", Detach),
            ("--force", Force),
            ("--recurse-submodules", RecurseSubmodules)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Check out a pull request in git.", ShortName, "pr", "checkout");
}

/// <summary>
/// Show CI status for a single pull request.
/// <br/><a href="https://cli.github.com/manual/gh_pr_checks">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="FailFast">Exit watch mode on first check failure</param>
/// <param name="Interval">Refresh interval in seconds in watch mode (default 10)</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Required">Only show checks that are required</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Watch">Watch checks until they finish</param>
/// <param name="Web">Open the web browser to show details about checks</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The pull request number, URL or branch.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrChecks(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? FailFast = null,
    int? Interval = null,
    string Jq = "",
    string Json = "",
    bool? Required = null,
    string Template = "",
    bool? Watch = null,
    bool? Web = null,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrChecks(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrChecks()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "checks");
        cmd = cmd.AddArgs(Interval.ToArgs("--interval", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--fail-fast", FailFast),
            ("--required", Required),
            ("--watch", Watch),
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show CI status for a single pull request.", ShortName, "pr", "checks");
}

/// <summary>
/// Close a pull request.
/// <br/><a href="https://cli.github.com/manual/gh_pr_close">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Comment">Leave a closing comment</param>
/// <param name="DeleteBranch">Delete the local and remote branch after close</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The pull request number, URL or branch.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrClose(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Comment = "",
    bool? DeleteBranch = null,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrClose(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrClose()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "close");
        cmd = cmd.AddArgs(Comment.ToArgs("--comment", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--delete-branch", DeleteBranch)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Close a pull request.", ShortName, "pr", "close");
}

/// <summary>
/// Add a comment to a GitHub pull request.
/// <br/><a href="https://cli.github.com/manual/gh_pr_comment">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Body">The comment body text</param>
/// <param name="BodyFile">Read body text from file (use "-" to read from standard input)</param>
/// <param name="CreateIfNone">Create a new comment if no comments are found. Can be used only with --edit-last</param>
/// <param name="DeleteLast">Delete the last comment of the current user</param>
/// <param name="EditLast">Edit the last comment of the current user</param>
/// <param name="Editor">Skip prompts and open the text editor to write the body in</param>
/// <param name="Web">Open the web browser to write the comment</param>
/// <param name="Yes">Skip the delete confirmation prompt when --delete-last is provided</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The pull request number, URL or branch.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrComment(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Body = "",
    string BodyFile = "",
    bool? CreateIfNone = null,
    bool? DeleteLast = null,
    bool? EditLast = null,
    bool? Editor = null,
    bool? Web = null,
    bool? Yes = null,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrComment(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrComment()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "comment");
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(BodyFile.ToArgs("--body-file", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--create-if-none", CreateIfNone),
            ("--delete-last", DeleteLast),
            ("--edit-last", EditLast),
            ("--editor", Editor),
            ("--web", Web),
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add a comment to a GitHub pull request.", ShortName, "pr", "comment");
}

/// <summary>
/// Create a pull request on GitHub.
/// <br/><a href="https://cli.github.com/manual/gh_pr_create">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Label">Add labels by name</param>
/// <param name="Reviewer">Request reviews from people or teams by their handle</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Assignee">Assign people by their login. Use "@me" to self-assign.</param>
/// <param name="Base">The branch into which you want your code merged</param>
/// <param name="Body">Body for the pull request</param>
/// <param name="BodyFile">Read body text from file (use "-" to read from standard input)</param>
/// <param name="Draft">Mark pull request as a draft</param>
/// <param name="DryRun">Print details instead of creating the PR. May still push git changes.</param>
/// <param name="Editor">Skip prompts and open the text editor to write the title and body in. The first line is the title and the remaining text is the body.</param>
/// <param name="Fill">Use commit info for title and body</param>
/// <param name="FillFirst">Use first commit info for title and body</param>
/// <param name="FillVerbose">Use commits msg+body for description</param>
/// <param name="Head">The branch that contains commits for your pull request (default [current branch])</param>
/// <param name="Milestone">Add the pull request to a milestone by name</param>
/// <param name="NoMaintainerEdit">Disable maintainer's ability to modify pull request</param>
/// <param name="Project">Add the pull request to projects by title</param>
/// <param name="Recover">Recover input from a failed run of create</param>
/// <param name="Template">Template file to use as starting body text</param>
/// <param name="Title">Title for the pull request</param>
/// <param name="Web">Open the web browser to create a pull request</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Label,
    IEnumerable<string> Reviewer,
    string Assignee = "",
    string Base = "",
    string Body = "",
    string BodyFile = "",
    bool? Draft = null,
    bool? DryRun = null,
    bool? Editor = null,
    bool? Fill = null,
    bool? FillFirst = null,
    bool? FillVerbose = null,
    string Head = "",
    string Milestone = "",
    bool? NoMaintainerEdit = null,
    string Project = "",
    string Recover = "",
    string Template = "",
    string Title = "",
    bool? Web = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrCreate(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrCreate()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "create");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Reviewer.ToArgs("--reviewer", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Base.ToArgs("--base", ""));
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(BodyFile.ToArgs("--body-file", ""));
        cmd = cmd.AddArgs(Head.ToArgs("--head", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(Project.ToArgs("--project", ""));
        cmd = cmd.AddArgs(Recover.ToArgs("--recover", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--draft", Draft),
            ("--dry-run", DryRun),
            ("--editor", Editor),
            ("--fill", Fill),
            ("--fill-first", FillFirst),
            ("--fill-verbose", FillVerbose),
            ("--no-maintainer-edit", NoMaintainerEdit),
            ("--web", Web)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a pull request on GitHub.", ShortName, "pr", "create");
}

/// <summary>
/// View changes in a pull request.
/// <br/><a href="https://cli.github.com/manual/gh_pr_diff">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Exclude">Exclude files matching glob patterns from the diff</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AllowEscapeSequences">Allow printing terminal escape sequences</param>
/// <param name="Color">Use color in diff output: {always|never|auto} (default "auto")</param>
/// <param name="NameOnly">Display only names of changed files</param>
/// <param name="Patch">Display diff in patch format</param>
/// <param name="Web">Open the pull request diff in the browser</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The pull request number, URL or branch.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrDiff(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Exclude,
    bool? AllowEscapeSequences = null,
    string Color = "",
    bool? NameOnly = null,
    bool? Patch = null,
    bool? Web = null,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrDiff(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrDiff()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "diff");
        cmd = cmd.AddArgs(Exclude.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--allow-escape-sequences", AllowEscapeSequences),
            ("--name-only", NameOnly),
            ("--patch", Patch),
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View changes in a pull request.", ShortName, "pr", "diff");
}

/// <summary>
/// Edit a pull request.
/// <br/><a href="https://cli.github.com/manual/gh_pr_edit">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AddAssignee">Add assigned users by their login. Use "@me" to assign yourself, or "@copilot" to assign Copilot.</param>
/// <param name="AddLabel">Add labels by name</param>
/// <param name="AddProject">Add the pull request to projects by title</param>
/// <param name="AddReviewer">Add or re-request reviewers by their login. Use "@copilot" to request review from Copilot.</param>
/// <param name="Base">Change the base branch for this pull request</param>
/// <param name="Body">Set the new body.</param>
/// <param name="BodyFile">Read body text from file (use "-" to read from standard input)</param>
/// <param name="Milestone">Edit the milestone the pull request belongs to by name</param>
/// <param name="RemoveAssignee">Remove assigned users by their login. Use "@me" to unassign yourself, or "@copilot" to unassign Copilot.</param>
/// <param name="RemoveLabel">Remove labels by name</param>
/// <param name="RemoveMilestone">Remove the milestone association from the pull request</param>
/// <param name="RemoveProject">Remove the pull request from projects by title</param>
/// <param name="RemoveReviewer">Remove reviewers by their login. Use "@copilot" to remove review request from Copilot.</param>
/// <param name="Title">Set the new title.</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The pull request number, URL or branch.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string AddAssignee = "",
    string AddLabel = "",
    string AddProject = "",
    string AddReviewer = "",
    string Base = "",
    string Body = "",
    string BodyFile = "",
    string Milestone = "",
    string RemoveAssignee = "",
    string RemoveLabel = "",
    bool? RemoveMilestone = null,
    string RemoveProject = "",
    string RemoveReviewer = "",
    string Title = "",
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrEdit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrEdit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "edit");
        cmd = cmd.AddArgs(AddAssignee.ToArgs("--add-assignee", ""));
        cmd = cmd.AddArgs(AddLabel.ToArgs("--add-label", ""));
        cmd = cmd.AddArgs(AddProject.ToArgs("--add-project", ""));
        cmd = cmd.AddArgs(AddReviewer.ToArgs("--add-reviewer", ""));
        cmd = cmd.AddArgs(Base.ToArgs("--base", ""));
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(BodyFile.ToArgs("--body-file", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(RemoveAssignee.ToArgs("--remove-assignee", ""));
        cmd = cmd.AddArgs(RemoveLabel.ToArgs("--remove-label", ""));
        cmd = cmd.AddArgs(RemoveProject.ToArgs("--remove-project", ""));
        cmd = cmd.AddArgs(RemoveReviewer.ToArgs("--remove-reviewer", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--remove-milestone", RemoveMilestone)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Edit a pull request.", ShortName, "pr", "edit");
}

/// <summary>
/// List pull requests in a GitHub repository. By default, this only lists open PRs.
/// <br/><a href="https://cli.github.com/manual/gh_pr_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Label">Filter by label</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="App">Filter by GitHub App author</param>
/// <param name="Assignee">Filter by assignee</param>
/// <param name="Author">Filter by author (use --app to filter by a GitHub App)</param>
/// <param name="Base">Filter by base branch</param>
/// <param name="Draft">Filter by draft state</param>
/// <param name="Head">Filter by head branch ("&lt;owner&gt;:&lt;branch&gt;" syntax not supported)</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Limit">Maximum number of items to fetch (default 30)</param>
/// <param name="Search">Search pull requests with query</param>
/// <param name="State">Filter by state: {open|closed|merged|all} (default "open")</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Web">List pull requests in the web browser</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Label,
    string App = "",
    string Assignee = "",
    string Author = "",
    string Base = "",
    bool? Draft = null,
    string Head = "",
    string Jq = "",
    string Json = "",
    int? Limit = null,
    string Search = "",
    string State = "",
    string Template = "",
    bool? Web = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrList(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrList()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "list");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(App.ToArgs("--app", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Author.ToArgs("--author", ""));
        cmd = cmd.AddArgs(Base.ToArgs("--base", ""));
        cmd = cmd.AddArgs(Head.ToArgs("--head", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Search.ToArgs("--search", ""));
        cmd = cmd.AddArgs(State.ToArgs("--state", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--draft", Draft),
            ("--web", Web)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List pull requests in a GitHub repository. By default, this only lists open PRs.", ShortName, "pr", "list");
}

/// <summary>
/// Lock pull request conversation.
/// <br/><a href="https://cli.github.com/manual/gh_pr_lock">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Reason">Optional reason for locking conversation (off_topic, resolved, spam, too_heated).</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The number or URL of the issue or the pull request.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrLock(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Reason = "",
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrLock(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrLock()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "lock");
        cmd = cmd.AddArgs(Reason.ToArgs("--reason", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Lock pull request conversation.", ShortName, "pr", "lock");
}

/// <summary>
/// Merge a pull request on GitHub.
/// <br/><a href="https://cli.github.com/manual/gh_pr_merge">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Admin">Use administrator privileges to merge a pull request that does not meet requirements</param>
/// <param name="AuthorEmail">Email text for merge commit author</param>
/// <param name="Auto">Automatically merge only after necessary requirements are met</param>
/// <param name="Body">Body text for the merge commit</param>
/// <param name="BodyFile">Read body text from file (use "-" to read from standard input)</param>
/// <param name="DeleteBranch">Delete the local and remote branch after merge</param>
/// <param name="DisableAuto">Disable auto-merge for this pull request</param>
/// <param name="MatchHeadCommit">Commit SHA that the pull request head must match to allow merge</param>
/// <param name="Merge">Merge the commits with the base branch</param>
/// <param name="Rebase">Rebase the commits onto the base branch</param>
/// <param name="Squash">Squash the commits into one commit and merge it into the base branch</param>
/// <param name="Subject">Subject text for the merge commit</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The pull request number, URL or branch.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrMerge(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Admin = null,
    string AuthorEmail = "",
    bool? Auto = null,
    string Body = "",
    string BodyFile = "",
    bool? DeleteBranch = null,
    bool? DisableAuto = null,
    string MatchHeadCommit = "",
    bool? Merge = null,
    bool? Rebase = null,
    bool? Squash = null,
    string Subject = "",
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrMerge(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrMerge()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "merge");
        cmd = cmd.AddArgs(AuthorEmail.ToArgs("--author-email", ""));
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(BodyFile.ToArgs("--body-file", ""));
        cmd = cmd.AddArgs(MatchHeadCommit.ToArgs("--match-head-commit", ""));
        cmd = cmd.AddArgs(Subject.ToArgs("--subject", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--admin", Admin),
            ("--auto", Auto),
            ("--delete-branch", DeleteBranch),
            ("--disable-auto", DisableAuto),
            ("--merge", Merge),
            ("--rebase", Rebase),
            ("--squash", Squash)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Merge a pull request on GitHub.", ShortName, "pr", "merge");
}

/// <summary>
/// Mark a pull request as ready for review.
/// <br/><a href="https://cli.github.com/manual/gh_pr_ready">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Undo">Convert a pull request to "draft"</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The pull request number, URL or branch.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrReady(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Undo = null,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrReady(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrReady()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "ready");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--undo", Undo)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Mark a pull request as ready for review.", ShortName, "pr", "ready");
}

/// <summary>
/// Reopen a pull request.
/// <br/><a href="https://cli.github.com/manual/gh_pr_reopen">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Comment">Add a reopening comment</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The pull request number, URL or branch.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrReopen(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Comment = "",
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrReopen(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrReopen()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "reopen");
        cmd = cmd.AddArgs(Comment.ToArgs("--comment", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Reopen a pull request.", ShortName, "pr", "reopen");
}

/// <summary>
/// Revert a pull request.
/// <br/><a href="https://cli.github.com/manual/gh_pr_revert">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Body">Body for the revert pull request</param>
/// <param name="BodyFile">Read body text from file (use "-" to read from standard input)</param>
/// <param name="Draft">Mark revert pull request as a draft</param>
/// <param name="Title">Title for the revert pull request</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The pull request number, URL or branch.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrRevert(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Body = "",
    string BodyFile = "",
    bool? Draft = null,
    string Title = "",
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrRevert(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrRevert()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "revert");
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(BodyFile.ToArgs("--body-file", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--draft", Draft)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Revert a pull request.", ShortName, "pr", "revert");
}

/// <summary>
/// Add a review to a pull request.
/// <br/><a href="https://cli.github.com/manual/gh_pr_review">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Approve">Approve pull request</param>
/// <param name="Body">Specify the body of a review</param>
/// <param name="BodyFile">Read body text from file (use "-" to read from standard input)</param>
/// <param name="Comment">Comment on a pull request</param>
/// <param name="RequestChanges">Request changes on a pull request</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The pull request number, URL or branch.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrReview(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Approve = null,
    string Body = "",
    string BodyFile = "",
    bool? Comment = null,
    bool? RequestChanges = null,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrReview(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrReview()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "review");
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(BodyFile.ToArgs("--body-file", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--approve", Approve),
            ("--comment", Comment),
            ("--request-changes", RequestChanges)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add a review to a pull request.", ShortName, "pr", "review");
}

/// <summary>
/// Show status of relevant pull requests.
/// <br/><a href="https://cli.github.com/manual/gh_pr_status">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ConflictStatus">Display the merge conflict status of each pull request</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrStatus(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? ConflictStatus = null,
    string Jq = "",
    string Json = "",
    string Template = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "status");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--conflict-status", ConflictStatus)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show status of relevant pull requests.", ShortName, "pr", "status");
}

/// <summary>
/// Unlock pull request conversation.
/// <br/><a href="https://cli.github.com/manual/gh_pr_unlock">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The number or URL of the issue or the pull request.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrUnlock(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrUnlock(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrUnlock()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "unlock");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Unlock pull request conversation.", ShortName, "pr", "unlock");
}

/// <summary>
/// Update a pull request branch with latest changes of the base branch.
/// <br/><a href="https://cli.github.com/manual/gh_pr_update_branch">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Rebase">Update PR branch by rebasing on top of latest base branch</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The pull request number, URL or branch.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrUpdateBranch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Rebase = null,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrUpdateBranch(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrUpdateBranch()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "update-branch");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--rebase", Rebase)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update a pull request branch with latest changes of the base branch.", ShortName, "pr", "update-branch");
}

/// <summary>
/// Display the title, body, and other information about a pull request.
/// <br/><a href="https://cli.github.com/manual/gh_pr_view">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Comments">View pull request comments</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Web">Open a pull request in the browser</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Number">The pull request number, URL or branch.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPrView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Comments = null,
    string Jq = "",
    string Json = "",
    string Template = "",
    bool? Web = null,
    string Repo = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPrView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPrView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("pr", "view");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--comments", Comments),
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Display the title, body, and other information about a pull request.", ShortName, "pr", "view");
}

/// <summary>
/// Execute a test program to preview the prompter. Without an argument, all prompts will be run.
/// <br/><a href="https://cli.github.com/manual/gh_preview_prompter">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="PromptType">The type of the prompt to preview.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhPreviewPrompter(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string PromptType = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhPreviewPrompter(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhPreviewPrompter()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("preview", "prompter");
        cmd = cmd.AddNotEmptyArgs(PromptType.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Execute a test program to preview the prompter. Without an argument, all prompts will be run.", ShortName, "preview", "prompter");
}

/// <summary>
/// Close a project.
/// <br/><a href="https://cli.github.com/manual/gh_project_close">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Owner">Login of the owner. Use "@me" for the current user.</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Undo">Reopen a closed project</param>
/// <param name="Number">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectClose(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Format = "",
    string Jq = "",
    string Owner = "",
    string Template = "",
    bool? Undo = null,
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectClose(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectClose()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "close");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--undo", Undo)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Close a project.", ShortName, "project", "close");
}

/// <summary>
/// Copy a project.
/// <br/><a href="https://cli.github.com/manual/gh_project_copy">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Drafts">Include draft issues when copying</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="SourceOwner">Login of the source owner. Use "@me" for the current user.</param>
/// <param name="TargetOwner">Login of the target owner. Use "@me" for the current user.</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Title">Title for the new project</param>
/// <param name="Number">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectCopy(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Drafts = null,
    string Format = "",
    string Jq = "",
    string SourceOwner = "",
    string TargetOwner = "",
    string Template = "",
    string Title = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectCopy(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectCopy()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "copy");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(SourceOwner.ToArgs("--source-owner", ""));
        cmd = cmd.AddArgs(TargetOwner.ToArgs("--target-owner", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddBooleanArgs(
            ("--drafts", Drafts)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Copy a project.", ShortName, "project", "copy");
}

/// <summary>
/// Create a project.
/// <br/><a href="https://cli.github.com/manual/gh_project_create">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Owner">Login of the owner. Use "@me" for the current user.</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Title">Title for the project</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Format = "",
    string Jq = "",
    string Owner = "",
    string Template = "",
    string Title = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "create");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a project.", ShortName, "project", "create");
}

/// <summary>
/// Delete a project.
/// <br/><a href="https://cli.github.com/manual/gh_project_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Owner">Login of the owner. Use "@me" for the current user.</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Number">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Format = "",
    string Jq = "",
    string Owner = "",
    string Template = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "delete");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a project.", ShortName, "project", "delete");
}

/// <summary>
/// Edit a project.
/// <br/><a href="https://cli.github.com/manual/gh_project_edit">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Description">New description of the project</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Owner">Login of the owner. Use "@me" for the current user.</param>
/// <param name="Readme">New readme for the project</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Title">New title for the project</param>
/// <param name="Visibility">Change project visibility: {PUBLIC|PRIVATE}</param>
/// <param name="Number">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Description = "",
    string Format = "",
    string Jq = "",
    string Owner = "",
    string Readme = "",
    string Template = "",
    string Title = "",
    string Visibility = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectEdit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectEdit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "edit");
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Readme.ToArgs("--readme", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Visibility.ToArgs("--visibility", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Edit a project.", ShortName, "project", "edit");
}

/// <summary>
/// Create a field in a project.
/// <br/><a href="https://cli.github.com/manual/gh_project_field_create">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="SingleSelectOptions">Options for SINGLE_SELECT data type</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DataType">DataType of the new field.: {TEXT|SINGLE_SELECT|DATE|NUMBER}</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Name">Name of the new field</param>
/// <param name="Owner">Login of the owner. Use "@me" for the current user.</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Number">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectFieldCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> SingleSelectOptions,
    string DataType = "",
    string Format = "",
    string Jq = "",
    string Name = "",
    string Owner = "",
    string Template = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectFieldCreate(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectFieldCreate()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "field-create");
        cmd = cmd.AddArgs(SingleSelectOptions.ToArgs("--single-select-options", ""));
        cmd = cmd.AddArgs(DataType.ToArgs("--data-type", ""));
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a field in a project.", ShortName, "project", "field-create");
}

/// <summary>
/// Delete a field in a project.
/// <br/><a href="https://cli.github.com/manual/gh_project_field_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Id">ID of the field to delete</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectFieldDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Format = "",
    string Id = "",
    string Jq = "",
    string Template = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectFieldDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectFieldDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "field-delete");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Id.ToArgs("--id", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a field in a project.", ShortName, "project", "field-delete");
}

/// <summary>
/// List the fields in a project.
/// <br/><a href="https://cli.github.com/manual/gh_project_field_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Limit">Maximum number of fields to fetch (default 30)</param>
/// <param name="Owner">Login of the owner. Use "@me" for the current user.</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Number">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectFieldList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Format = "",
    string Jq = "",
    int? Limit = null,
    string Owner = "",
    string Template = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectFieldList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectFieldList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "field-list");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List the fields in a project.", ShortName, "project", "field-list");
}

/// <summary>
/// Add a pull request or an issue to a project.
/// <br/><a href="https://cli.github.com/manual/gh_project_item_add">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Owner">Login of the owner. Use "@me" for the current user.</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Url">URL of the issue or pull request to add to the project</param>
/// <param name="Number">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectItemAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Format = "",
    string Jq = "",
    string Owner = "",
    string Template = "",
    string Url = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectItemAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectItemAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "item-add");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Url.ToArgs("--url", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add a pull request or an issue to a project.", ShortName, "project", "item-add");
}

/// <summary>
/// Archive an item in a project.
/// <br/><a href="https://cli.github.com/manual/gh_project_item_archive">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Id">ID of the item to archive</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Owner">Login of the owner. Use "@me" for the current user.</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Undo">Unarchive an item</param>
/// <param name="Number">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectItemArchive(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Format = "",
    string Id = "",
    string Jq = "",
    string Owner = "",
    string Template = "",
    bool? Undo = null,
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectItemArchive(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectItemArchive()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "item-archive");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Id.ToArgs("--id", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--undo", Undo)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Archive an item in a project.", ShortName, "project", "item-archive");
}

/// <summary>
/// Create a draft issue item in a project.
/// <br/><a href="https://cli.github.com/manual/gh_project_item_create">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Body">Body for the draft issue</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Owner">Login of the owner. Use "@me" for the current user.</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Title">Title for the draft issue</param>
/// <param name="Number">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectItemCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Body = "",
    string Format = "",
    string Jq = "",
    string Owner = "",
    string Template = "",
    string Title = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectItemCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectItemCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "item-create");
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a draft issue item in a project.", ShortName, "project", "item-create");
}

/// <summary>
/// Delete an item from a project by ID.
/// <br/><a href="https://cli.github.com/manual/gh_project_item_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Id">ID of the item to delete</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Owner">Login of the owner. Use "@me" for the current user.</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Number">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectItemDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Format = "",
    string Id = "",
    string Jq = "",
    string Owner = "",
    string Template = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectItemDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectItemDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "item-delete");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Id.ToArgs("--id", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete an item from a project by ID.", ShortName, "project", "item-delete");
}

/// <summary>
/// Edit a draft issue or a project item.
/// <br/><a href="https://cli.github.com/manual/gh_project_item_edit">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Body">Body of the draft issue item</param>
/// <param name="Clear">Remove field value</param>
/// <param name="Date">Date value for the field (YYYY-MM-DD)</param>
/// <param name="Field">Name of the field to update</param>
/// <param name="FieldId">ID of the field to update</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Id">ID of the item to edit</param>
/// <param name="IterationId">ID of the iteration value to set on the field</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Number">Number value for the field</param>
/// <param name="Owner">Login of the owner. Use "@me" for the current user.</param>
/// <param name="ProjectId">ID of the project to which the field belongs to</param>
/// <param name="SingleSelectOptionId">ID of the single select option value to set on the field</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Text">Text value for the field</param>
/// <param name="Title">Title of the draft issue item</param>
/// <param name="Url">URL of the issue or pull request whose project item to edit</param>
/// <param name="Value">Value to set on the field named by --field</param>
/// <param name="ProjectNumber">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectItemEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Body = "",
    bool? Clear = null,
    string Date = "",
    string Field = "",
    string FieldId = "",
    string Format = "",
    string Id = "",
    string IterationId = "",
    string Jq = "",
    double? Number = null,
    string Owner = "",
    string ProjectId = "",
    string SingleSelectOptionId = "",
    string Template = "",
    string Text = "",
    string Title = "",
    string Url = "",
    bool? Value = null,
    string ProjectNumber = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectItemEdit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectItemEdit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "item-edit");
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(Date.ToArgs("--date", ""));
        cmd = cmd.AddArgs(Field.ToArgs("--field", ""));
        cmd = cmd.AddArgs(FieldId.ToArgs("--field-id", ""));
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Id.ToArgs("--id", ""));
        cmd = cmd.AddArgs(IterationId.ToArgs("--iteration-id", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Number.ToArgs("--number", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(ProjectId.ToArgs("--project-id", ""));
        cmd = cmd.AddArgs(SingleSelectOptionId.ToArgs("--single-select-option-id", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Text.ToArgs("--text", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Url.ToArgs("--url", ""));
        cmd = cmd.AddBooleanArgs(
            ("--clear", Clear),
            ("--value", Value)
        );
        cmd = cmd.AddNotEmptyArgs(ProjectNumber.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Edit a draft issue or a project item.", ShortName, "project", "item-edit");
}

/// <summary>
/// List the items in a project.
/// <br/><a href="https://cli.github.com/manual/gh_project_item_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Field">Name of a field to show as an extra column</param>
/// <param name="FieldId">ID of a field to show as an extra column</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Limit">Maximum number of items to fetch (default 30)</param>
/// <param name="Owner">Login of the owner. Use "@me" for the current user</param>
/// <param name="Query">Filter items using the Projects filter syntax, e.g. "assignee:octocat -status:Done"</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Number">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectItemList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Field,
    IEnumerable<string> FieldId,
    string Format = "",
    string Jq = "",
    int? Limit = null,
    string Owner = "",
    string Query = "",
    string Template = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectItemList(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectItemList()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "item-list");
        cmd = cmd.AddArgs(Field.ToArgs("--field", ""));
        cmd = cmd.AddArgs(FieldId.ToArgs("--field-id", ""));
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Query.ToArgs("--query", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List the items in a project.", ShortName, "project", "item-list");
}

/// <summary>
/// Link a project to a repository or a team.
/// <br/><a href="https://cli.github.com/manual/gh_project_link">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Owner">Login of the owner. Use "@me" for the current user.</param>
/// <param name="Repo">The repository to be linked to this project</param>
/// <param name="Team">The team to be linked to this project</param>
/// <param name="Number">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectLink(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Owner = "",
    string Repo = "",
    string Team = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectLink(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectLink()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "link");
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Team.ToArgs("--team", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Link a project to a repository or a team.", ShortName, "project", "link");
}

/// <summary>
/// List the projects for an owner.
/// <br/><a href="https://cli.github.com/manual/gh_project_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Closed">Include closed projects</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Limit">Maximum number of projects to fetch (default 30)</param>
/// <param name="Owner">Login of the owner</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Web">Open projects list in the browser</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Closed = null,
    string Format = "",
    string Jq = "",
    int? Limit = null,
    string Owner = "",
    string Template = "",
    bool? Web = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "list");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--closed", Closed),
            ("--web", Web)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List the projects for an owner.", ShortName, "project", "list");
}

/// <summary>
/// Mark a project as a template.
/// <br/><a href="https://cli.github.com/manual/gh_project_mark_template">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Owner">Login of the org owner.</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Undo">Unmark the project as a template.</param>
/// <param name="Number">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectMarkTemplate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Format = "",
    string Jq = "",
    string Owner = "",
    string Template = "",
    bool? Undo = null,
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectMarkTemplate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectMarkTemplate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "mark-template");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--undo", Undo)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Mark a project as a template.", ShortName, "project", "mark-template");
}

/// <summary>
/// Unlink a project from a repository or a team.
/// <br/><a href="https://cli.github.com/manual/gh_project_unlink">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Owner">Login of the owner. Use "@me" for the current user.</param>
/// <param name="Repo">The repository to be unlinked from this project</param>
/// <param name="Team">The team to be unlinked from this project</param>
/// <param name="Number">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectUnlink(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Owner = "",
    string Repo = "",
    string Team = "",
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectUnlink(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectUnlink()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "unlink");
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Team.ToArgs("--team", ""));
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Unlink a project from a repository or a team.", ShortName, "project", "unlink");
}

/// <summary>
/// View a project.
/// <br/><a href="https://cli.github.com/manual/gh_project_view">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Owner">Login of the owner. Use "@me" for the current user.</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Web">Open a project in the browser</param>
/// <param name="Number">The project number.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhProjectView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Format = "",
    string Jq = "",
    string Owner = "",
    string Template = "",
    bool? Web = null,
    string Number = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhProjectView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhProjectView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("project", "view");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(Number.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View a project.", ShortName, "project", "view");
}

/// <summary>
/// Create a new GitHub Release for a repository.
/// <br/><a href="https://cli.github.com/manual/gh_release_create">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Filenames">The files or the patterns of the assets to upload.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DiscussionCategory">Start a discussion in the specified category</param>
/// <param name="Draft">Save the release as a draft instead of publishing it</param>
/// <param name="FailOnNoCommits">Fail if there are no commits since the last release (no impact on the first release)</param>
/// <param name="GenerateNotes">Automatically generate title and notes for the release via GitHub Release Notes API</param>
/// <param name="Latest">Mark this release as "Latest" (default [automatic based on date and version]). --latest=false to explicitly NOT set as latest</param>
/// <param name="Notes">Release notes</param>
/// <param name="NotesFile">Read release notes from file (use "-" to read from standard input)</param>
/// <param name="NotesFromTag">Fetch notes from the tag annotation or message of commit associated with tag</param>
/// <param name="NotesStartTag">Tag to use as the starting point for generating release notes</param>
/// <param name="Prerelease">Mark the release as a prerelease</param>
/// <param name="Target">Target branch or full commit SHA (default [main branch])</param>
/// <param name="Title">Release title</param>
/// <param name="VerifyTag">Abort in case the git tag doesn't already exist in the remote repository</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="TagName">The tag of the release.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhReleaseCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Filenames,
    string DiscussionCategory = "",
    bool? Draft = null,
    bool? FailOnNoCommits = null,
    bool? GenerateNotes = null,
    bool? Latest = null,
    string Notes = "",
    string NotesFile = "",
    bool? NotesFromTag = null,
    string NotesStartTag = "",
    bool? Prerelease = null,
    string Target = "",
    string Title = "",
    bool? VerifyTag = null,
    string Repo = "",
    string TagName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhReleaseCreate(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhReleaseCreate()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("release", "create");
        cmd = cmd.AddArgs(DiscussionCategory.ToArgs("--discussion-category", ""));
        cmd = cmd.AddArgs(Notes.ToArgs("--notes", ""));
        cmd = cmd.AddArgs(NotesFile.ToArgs("--notes-file", ""));
        cmd = cmd.AddArgs(NotesStartTag.ToArgs("--notes-start-tag", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--draft", Draft),
            ("--fail-on-no-commits", FailOnNoCommits),
            ("--generate-notes", GenerateNotes),
            ("--latest", Latest),
            ("--notes-from-tag", NotesFromTag),
            ("--prerelease", Prerelease),
            ("--verify-tag", VerifyTag)
        );
        cmd = cmd.AddNotEmptyArgs(TagName.ToArg());
        cmd = cmd.AddNotEmptyArgs(Filenames.ToArray());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new GitHub Release for a repository.", ShortName, "release", "create");
}

/// <summary>
/// Delete a release.
/// <br/><a href="https://cli.github.com/manual/gh_release_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CleanupTag">Delete the specified tag in addition to its release</param>
/// <param name="Yes">Skip the confirmation prompt</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="TagName">The tag of the release.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhReleaseDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? CleanupTag = null,
    bool? Yes = null,
    string Repo = "",
    string TagName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhReleaseDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhReleaseDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("release", "delete");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--cleanup-tag", CleanupTag),
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(TagName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a release.", ShortName, "release", "delete");
}

/// <summary>
/// Delete an asset from a release.
/// <br/><a href="https://cli.github.com/manual/gh_release_delete_asset">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip the confirmation prompt</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="TagName">The tag of the release.</param>
/// <param name="AssetName">The name of the asset.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhReleaseDeleteAsset(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string Repo = "",
    string TagName = "",
    string AssetName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhReleaseDeleteAsset(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhReleaseDeleteAsset()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("release", "delete-asset");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(TagName.ToArg());
        cmd = cmd.AddNotEmptyArgs(AssetName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete an asset from a release.", ShortName, "release", "delete-asset");
}

/// <summary>
/// Download assets from a GitHub release.
/// <br/><a href="https://cli.github.com/manual/gh_release_download">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Pattern">Download only assets that match a glob pattern</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AllowEscapeSequences">Allow printing terminal escape sequences when writing an asset to standard output</param>
/// <param name="Archive">Download the source code archive in the specified format (zip or tar.gz)</param>
/// <param name="Clobber">Overwrite existing files of the same name</param>
/// <param name="Dir">The directory to download files into (default ".")</param>
/// <param name="Output">The file to write a single asset to (use "-" to write to standard output)</param>
/// <param name="SkipExisting">Skip downloading when files of the same name exist</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="TagName">The tag of the release.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhReleaseDownload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Pattern,
    bool? AllowEscapeSequences = null,
    string Archive = "",
    bool? Clobber = null,
    string Dir = "",
    string Output = "",
    bool? SkipExisting = null,
    string Repo = "",
    string TagName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhReleaseDownload(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhReleaseDownload()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("release", "download");
        cmd = cmd.AddArgs(Pattern.ToArgs("--pattern", ""));
        cmd = cmd.AddArgs(Archive.ToArgs("--archive", ""));
        cmd = cmd.AddArgs(Dir.ToArgs("--dir", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--allow-escape-sequences", AllowEscapeSequences),
            ("--clobber", Clobber),
            ("--skip-existing", SkipExisting)
        );
        cmd = cmd.AddNotEmptyArgs(TagName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Download assets from a GitHub release.", ShortName, "release", "download");
}

/// <summary>
/// Edit a release.
/// <br/><a href="https://cli.github.com/manual/gh_release_edit">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DiscussionCategory">Start a discussion in the specified category when publishing a draft</param>
/// <param name="Draft">Save the release as a draft instead of publishing it</param>
/// <param name="Latest">Explicitly mark the release as "Latest"</param>
/// <param name="Notes">Release notes</param>
/// <param name="NotesFile">Read release notes from file (use "-" to read from standard input)</param>
/// <param name="Prerelease">Mark the release as a prerelease</param>
/// <param name="Tag">The name of the tag</param>
/// <param name="Target">Target branch or full commit SHA (default [main branch])</param>
/// <param name="Title">Release title</param>
/// <param name="VerifyTag">Abort in case the git tag doesn't already exist in the remote repository</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="TagName">The tag of the release.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhReleaseEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string DiscussionCategory = "",
    bool? Draft = null,
    bool? Latest = null,
    string Notes = "",
    string NotesFile = "",
    bool? Prerelease = null,
    string Tag = "",
    string Target = "",
    string Title = "",
    bool? VerifyTag = null,
    string Repo = "",
    string TagName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhReleaseEdit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhReleaseEdit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("release", "edit");
        cmd = cmd.AddArgs(DiscussionCategory.ToArgs("--discussion-category", ""));
        cmd = cmd.AddArgs(Notes.ToArgs("--notes", ""));
        cmd = cmd.AddArgs(NotesFile.ToArgs("--notes-file", ""));
        cmd = cmd.AddArgs(Tag.ToArgs("--tag", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--draft", Draft),
            ("--latest", Latest),
            ("--prerelease", Prerelease),
            ("--verify-tag", VerifyTag)
        );
        cmd = cmd.AddNotEmptyArgs(TagName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Edit a release.", ShortName, "release", "edit");
}

/// <summary>
/// List releases in a repository.
/// <br/><a href="https://cli.github.com/manual/gh_release_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ExcludeDrafts">Exclude draft releases</param>
/// <param name="ExcludePreReleases">Exclude pre-releases</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Limit">Maximum number of items to fetch (default 30)</param>
/// <param name="Order">Order of releases returned: {asc|desc} (default "desc")</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhReleaseList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? ExcludeDrafts = null,
    bool? ExcludePreReleases = null,
    string Jq = "",
    string Json = "",
    int? Limit = null,
    string Order = "",
    string Template = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhReleaseList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhReleaseList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("release", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--exclude-drafts", ExcludeDrafts),
            ("--exclude-pre-releases", ExcludePreReleases)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List releases in a repository.", ShortName, "release", "list");
}

/// <summary>
/// Upload asset files to a GitHub Release.
/// <br/><a href="https://cli.github.com/manual/gh_release_upload">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Files">The files to upload.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Clobber">Delete and re-upload existing assets of the same name</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="TagName">The tag of the release.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhReleaseUpload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Files,
    bool? Clobber = null,
    string Repo = "",
    string TagName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhReleaseUpload(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhReleaseUpload()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("release", "upload");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--clobber", Clobber)
        );
        cmd = cmd.AddNotEmptyArgs(TagName.ToArg());
        cmd = cmd.AddNotEmptyArgs(Files.ToArray());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Upload asset files to a GitHub Release.", ShortName, "release", "upload");
}

/// <summary>
/// Verify that a GitHub Release is accompanied by a valid cryptographically signed attestation.
/// <br/><a href="https://cli.github.com/manual/gh_release_verify">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="TagName">The tag of the release.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhReleaseVerify(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Format = "",
    string Jq = "",
    string Template = "",
    string Repo = "",
    string TagName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhReleaseVerify(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhReleaseVerify()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("release", "verify");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(TagName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Verify that a GitHub Release is accompanied by a valid cryptographically signed attestation.", ShortName, "release", "verify");
}

/// <summary>
/// Verify that a given asset file originated from a specific GitHub Release using cryptographically signed attestations.
/// <br/><a href="https://cli.github.com/manual/gh_release_verify_asset">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Output format: {json}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="TagName">The tag of the release.</param>
/// <param name="FilePath">The path of the asset file.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhReleaseVerifyAsset(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Format = "",
    string Jq = "",
    string Template = "",
    string Repo = "",
    string TagName = "",
    string FilePath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhReleaseVerifyAsset(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhReleaseVerifyAsset()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("release", "verify-asset");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(TagName.ToArg());
        cmd = cmd.AddNotEmptyArgs(FilePath.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Verify that a given asset file originated from a specific GitHub Release using cryptographically signed attestations.", ShortName, "release", "verify-asset");
}

/// <summary>
/// View information about a GitHub Release.
/// <br/><a href="https://cli.github.com/manual/gh_release_view">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Web">Open the release in the browser</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="TagName">The tag of the release.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhReleaseView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Json = "",
    string Template = "",
    bool? Web = null,
    string Repo = "",
    string TagName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhReleaseView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhReleaseView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("release", "view");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(TagName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View information about a GitHub Release.", ShortName, "release", "view");
}

/// <summary>
/// Archive a GitHub repository.
/// <br/><a href="https://cli.github.com/manual/gh_repo_archive">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip the confirmation prompt</param>
/// <param name="Repository">The repository in the &lt;c&gt;[HOST/]OWNER/REPO&lt;/c&gt; format.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoArchive(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string Repository = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoArchive(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoArchive()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "archive");
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Repository.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Archive a GitHub repository.", ShortName, "repo", "archive");
}

/// <summary>
/// Create a new autolink reference for a repository.
/// <br/><a href="https://cli.github.com/manual/gh_repo_autolink_create">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Numeric">Mark autolink as numeric</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="KeyPrefix">The prefix of the autolink.</param>
/// <param name="UrlTemplate">The URL template of the autolink.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoAutolinkCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Numeric = null,
    string Repo = "",
    string KeyPrefix = "",
    string UrlTemplate = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoAutolinkCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoAutolinkCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "autolink", "create");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--numeric", Numeric)
        );
        cmd = cmd.AddNotEmptyArgs(KeyPrefix.ToArg());
        cmd = cmd.AddNotEmptyArgs(UrlTemplate.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new autolink reference for a repository.", ShortName, "repo", "autolink", "create");
}

/// <summary>
/// Delete an autolink reference for a repository.
/// <br/><a href="https://cli.github.com/manual/gh_repo_autolink_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Confirm deletion without prompting</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Id">The ID of the object.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoAutolinkDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string Repo = "",
    string Id = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoAutolinkDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoAutolinkDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "autolink", "delete");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete an autolink reference for a repository.", ShortName, "repo", "autolink", "delete");
}

/// <summary>
/// Gets all autolink references that are configured for a repository.
/// <br/><a href="https://cli.github.com/manual/gh_repo_autolink_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Web">List autolink references in the web browser</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoAutolinkList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Json = "",
    string Template = "",
    bool? Web = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoAutolinkList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoAutolinkList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "autolink", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--web", Web)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Gets all autolink references that are configured for a repository.", ShortName, "repo", "autolink", "list");
}

/// <summary>
/// View an autolink reference for a repository.
/// <br/><a href="https://cli.github.com/manual/gh_repo_autolink_view">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Id">The ID of the object.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoAutolinkView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Json = "",
    string Template = "",
    string Repo = "",
    string Id = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoAutolinkView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoAutolinkView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "autolink", "view");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View an autolink reference for a repository.", ShortName, "repo", "autolink", "view");
}

/// <summary>
/// Clone a GitHub repository locally. Pass additional `git clone` flags by listing them after `--`.
/// <br/><a href="https://cli.github.com/manual/gh_repo_clone">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="NoUpstream">Do not add an upstream remote when cloning a fork</param>
/// <param name="UpstreamRemoteName">Upstream remote name when cloning a fork (default "upstream")</param>
/// <param name="Repository">The repository in the &lt;c&gt;[HOST/]OWNER/REPO&lt;/c&gt; format.</param>
/// <param name="Directory">The directory to clone into.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoClone(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? NoUpstream = null,
    string UpstreamRemoteName = "",
    string Repository = "",
    string Directory = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoClone(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoClone()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "clone");
        cmd = cmd.AddArgs(UpstreamRemoteName.ToArgs("--upstream-remote-name", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-upstream", NoUpstream)
        );
        cmd = cmd.AddNotEmptyArgs(Repository.ToArg());
        cmd = cmd.AddNotEmptyArgs(Directory.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Clone a GitHub repository locally. Pass additional `git clone` flags by listing them after `--`.", ShortName, "repo", "clone");
}

/// <summary>
/// Create a new GitHub repository.
/// <br/><a href="https://cli.github.com/manual/gh_repo_create">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AddReadme">Add a README file to the new repository</param>
/// <param name="CloneFork">Clone the new repository to the current directory</param>
/// <param name="Description">Description of the repository</param>
/// <param name="DisableIssues">Disable issues in the new repository</param>
/// <param name="DisableWiki">Disable wiki in the new repository</param>
/// <param name="Gitignore">Specify a gitignore template for the repository</param>
/// <param name="Homepage">Repository home page URL</param>
/// <param name="IncludeAllBranches">Include all branches from template repository</param>
/// <param name="Internal">Make the new repository internal</param>
/// <param name="License">Specify an Open Source License for the repository</param>
/// <param name="Private">Make the new repository private</param>
/// <param name="Public">Make the new repository public</param>
/// <param name="Push">Push local commits to the new repository</param>
/// <param name="Remote">Specify remote name for the new repository</param>
/// <param name="Source">Specify path to local repository to use as source</param>
/// <param name="Team">The name of the organization team to be granted access</param>
/// <param name="Template">Make the new repository based on a template repository</param>
/// <param name="Name">The name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? AddReadme = null,
    bool? CloneFork = null,
    string Description = "",
    bool? DisableIssues = null,
    bool? DisableWiki = null,
    string Gitignore = "",
    string Homepage = "",
    bool? IncludeAllBranches = null,
    bool? Internal = null,
    string License = "",
    bool? Private = null,
    bool? Public = null,
    bool? Push = null,
    string Remote = "",
    string Source = "",
    string Team = "",
    string Template = "",
    string Name = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "create");
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Gitignore.ToArgs("--gitignore", ""));
        cmd = cmd.AddArgs(Homepage.ToArgs("--homepage", ""));
        cmd = cmd.AddArgs(License.ToArgs("--license", ""));
        cmd = cmd.AddArgs(Remote.ToArgs("--remote", ""));
        cmd = cmd.AddArgs(Source.ToArgs("--source", ""));
        cmd = cmd.AddArgs(Team.ToArgs("--team", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--add-readme", AddReadme),
            ("--clone", CloneFork),
            ("--disable-issues", DisableIssues),
            ("--disable-wiki", DisableWiki),
            ("--include-all-branches", IncludeAllBranches),
            ("--internal", Internal),
            ("--private", Private),
            ("--public", Public),
            ("--push", Push)
        );
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new GitHub repository.", ShortName, "repo", "create");
}

/// <summary>
/// Delete a GitHub repository.
/// <br/><a href="https://cli.github.com/manual/gh_repo_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Confirm deletion without prompting</param>
/// <param name="Repository">The repository in the &lt;c&gt;[HOST/]OWNER/REPO&lt;/c&gt; format.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string Repository = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "delete");
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Repository.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a GitHub repository.", ShortName, "repo", "delete");
}

/// <summary>
/// Add a deploy key to a GitHub repository.
/// <br/><a href="https://cli.github.com/manual/gh_repo_deploy_key_add">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AllowWrite">Allow write access for the key</param>
/// <param name="Title">Title of the new key</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="KeyFile">The file with the key.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoDeployKeyAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? AllowWrite = null,
    string Title = "",
    string Repo = "",
    string KeyFile = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoDeployKeyAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoDeployKeyAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "deploy-key", "add");
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--allow-write", AllowWrite)
        );
        cmd = cmd.AddNotEmptyArgs(KeyFile.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add a deploy key to a GitHub repository.", ShortName, "repo", "deploy-key", "add");
}

/// <summary>
/// Delete a deploy key from a GitHub repository.
/// <br/><a href="https://cli.github.com/manual/gh_repo_deploy_key_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="KeyId">The ID of the key.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoDeployKeyDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string KeyId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoDeployKeyDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoDeployKeyDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "deploy-key", "delete");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(KeyId.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a deploy key from a GitHub repository.", ShortName, "repo", "deploy-key", "delete");
}

/// <summary>
/// List deploy keys in a GitHub repository.
/// <br/><a href="https://cli.github.com/manual/gh_repo_deploy_key_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoDeployKeyList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Json = "",
    string Template = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoDeployKeyList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoDeployKeyList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "deploy-key", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List deploy keys in a GitHub repository.", ShortName, "repo", "deploy-key", "list");
}

/// <summary>
/// Edit repository settings.
/// <br/><a href="https://cli.github.com/manual/gh_repo_edit">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="AddTopic">Add repository topic</param>
/// <param name="RemoveTopic">Remove repository topic</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AcceptVisibilityChangeConsequences">Accept the consequences of changing the repository visibility</param>
/// <param name="AllowForking">Allow forking of an organization repository</param>
/// <param name="AllowUpdateBranch">Allow a pull request head branch that is behind its base branch to be updated</param>
/// <param name="DefaultBranch">Set the default branch name for the repository</param>
/// <param name="DeleteBranchOnMerge">Delete head branch when pull requests are merged</param>
/// <param name="Description">Description of the repository</param>
/// <param name="EnableAdvancedSecurity">Enable advanced security in the repository</param>
/// <param name="EnableAutoMerge">Enable auto-merge functionality</param>
/// <param name="EnableDiscussions">Enable discussions in the repository</param>
/// <param name="EnableIssues">Enable issues in the repository</param>
/// <param name="EnableMergeCommit">Enable merging pull requests via merge commit</param>
/// <param name="EnableProjects">Enable projects in the repository</param>
/// <param name="EnableRebaseMerge">Enable merging pull requests via rebase</param>
/// <param name="EnableSecretScanning">Enable secret scanning in the repository</param>
/// <param name="EnableSecretScanningPushProtection">Enable secret scanning push protection in the repository. Secret scanning must be enabled first</param>
/// <param name="EnableSquashMerge">Enable merging pull requests via squashed commit</param>
/// <param name="EnableWiki">Enable wiki in the repository</param>
/// <param name="Homepage">Repository home page URL</param>
/// <param name="SquashMergeCommitMessage">The default value for a squash merge commit message: {default|pr-title|pr-title-commits|pr-title-description}</param>
/// <param name="Template">Make the repository available as a template repository</param>
/// <param name="Visibility">Change the visibility of the repository to {public,private,internal}</param>
/// <param name="Repository">The repository in the &lt;c&gt;[HOST/]OWNER/REPO&lt;/c&gt; format.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> AddTopic,
    IEnumerable<string> RemoveTopic,
    bool? AcceptVisibilityChangeConsequences = null,
    bool? AllowForking = null,
    bool? AllowUpdateBranch = null,
    string DefaultBranch = "",
    bool? DeleteBranchOnMerge = null,
    string Description = "",
    bool? EnableAdvancedSecurity = null,
    bool? EnableAutoMerge = null,
    bool? EnableDiscussions = null,
    bool? EnableIssues = null,
    bool? EnableMergeCommit = null,
    bool? EnableProjects = null,
    bool? EnableRebaseMerge = null,
    bool? EnableSecretScanning = null,
    bool? EnableSecretScanningPushProtection = null,
    bool? EnableSquashMerge = null,
    bool? EnableWiki = null,
    string Homepage = "",
    string SquashMergeCommitMessage = "",
    bool? Template = null,
    string Visibility = "",
    string Repository = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoEdit(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoEdit()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "edit");
        cmd = cmd.AddArgs(AddTopic.ToArgs("--add-topic", ""));
        cmd = cmd.AddArgs(RemoveTopic.ToArgs("--remove-topic", ""));
        cmd = cmd.AddArgs(DefaultBranch.ToArgs("--default-branch", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Homepage.ToArgs("--homepage", ""));
        cmd = cmd.AddArgs(SquashMergeCommitMessage.ToArgs("--squash-merge-commit-message", ""));
        cmd = cmd.AddArgs(Visibility.ToArgs("--visibility", ""));
        cmd = cmd.AddBooleanArgs(
            ("--accept-visibility-change-consequences", AcceptVisibilityChangeConsequences),
            ("--allow-forking", AllowForking),
            ("--allow-update-branch", AllowUpdateBranch),
            ("--delete-branch-on-merge", DeleteBranchOnMerge),
            ("--enable-advanced-security", EnableAdvancedSecurity),
            ("--enable-auto-merge", EnableAutoMerge),
            ("--enable-discussions", EnableDiscussions),
            ("--enable-issues", EnableIssues),
            ("--enable-merge-commit", EnableMergeCommit),
            ("--enable-projects", EnableProjects),
            ("--enable-rebase-merge", EnableRebaseMerge),
            ("--enable-secret-scanning", EnableSecretScanning),
            ("--enable-secret-scanning-push-protection", EnableSecretScanningPushProtection),
            ("--enable-squash-merge", EnableSquashMerge),
            ("--enable-wiki", EnableWiki),
            ("--template", Template)
        );
        cmd = cmd.AddNotEmptyArgs(Repository.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Edit repository settings.", ShortName, "repo", "edit");
}

/// <summary>
/// Create a fork of a repository.
/// <br/><a href="https://cli.github.com/manual/gh_repo_fork">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloneFork">Clone the fork</param>
/// <param name="DefaultBranchOnly">Only include the default branch in the fork</param>
/// <param name="ForkName">Rename the forked repository</param>
/// <param name="Org">Create the fork in an organization</param>
/// <param name="Remote">Add a git remote for the fork</param>
/// <param name="RemoteName">Specify the name for the new remote (default "origin")</param>
/// <param name="Repository">The repository in the &lt;c&gt;[HOST/]OWNER/REPO&lt;/c&gt; format.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoFork(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? CloneFork = null,
    bool? DefaultBranchOnly = null,
    string ForkName = "",
    string Org = "",
    bool? Remote = null,
    string RemoteName = "",
    string Repository = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoFork(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoFork()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "fork");
        cmd = cmd.AddArgs(ForkName.ToArgs("--fork-name", ""));
        cmd = cmd.AddArgs(Org.ToArgs("--org", ""));
        cmd = cmd.AddArgs(RemoteName.ToArgs("--remote-name", ""));
        cmd = cmd.AddBooleanArgs(
            ("--clone", CloneFork),
            ("--default-branch-only", DefaultBranchOnly),
            ("--remote", Remote)
        );
        cmd = cmd.AddNotEmptyArgs(Repository.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a fork of a repository.", ShortName, "repo", "fork");
}

/// <summary>
/// List available repository gitignore templates.
/// <br/><a href="https://cli.github.com/manual/gh_repo_gitignore_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoGitignoreList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoGitignoreList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoGitignoreList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "gitignore", "list");

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List available repository gitignore templates.", ShortName, "repo", "gitignore", "list");
}

/// <summary>
/// View an available repository `.gitignore` template.
/// <br/><a href="https://cli.github.com/manual/gh_repo_gitignore_view">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Template">The name of the template.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoGitignoreView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Template = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoGitignoreView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoGitignoreView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "gitignore", "view");
        cmd = cmd.AddNotEmptyArgs(Template.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View an available repository `.gitignore` template.", ShortName, "repo", "gitignore", "view");
}

/// <summary>
/// List common repository licenses.
/// <br/><a href="https://cli.github.com/manual/gh_repo_license_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoLicenseList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoLicenseList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoLicenseList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "license", "list");

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List common repository licenses.", ShortName, "repo", "license", "list");
}

/// <summary>
/// View a specific repository license by license key or SPDX ID.
/// <br/><a href="https://cli.github.com/manual/gh_repo_license_view">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Web">Open https://choosealicense.com/ in the browser</param>
/// <param name="LicenseKey">The license key or the SPDX ID.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoLicenseView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Web = null,
    string LicenseKey = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoLicenseView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoLicenseView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "license", "view");
        cmd = cmd.AddBooleanArgs(
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(LicenseKey.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View a specific repository license by license key or SPDX ID.", ShortName, "repo", "license", "view");
}

/// <summary>
/// List repositories owned by a user or organization.
/// <br/><a href="https://cli.github.com/manual/gh_repo_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Topic">Filter by topic</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Archived">Show only archived repositories</param>
/// <param name="Fork">Show only forks</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Language">Filter by primary coding language</param>
/// <param name="Limit">Maximum number of repositories to list (default 30)</param>
/// <param name="NoArchived">Omit archived repositories</param>
/// <param name="Source">Show only non-forks</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Visibility">Filter by repository visibility: {public|private|internal}</param>
/// <param name="Owner">The owner of the repositories.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Topic,
    bool? Archived = null,
    bool? Fork = null,
    string Jq = "",
    string Json = "",
    string Language = "",
    int? Limit = null,
    bool? NoArchived = null,
    bool? Source = null,
    string Template = "",
    string Visibility = "",
    string Owner = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoList(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoList()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "list");
        cmd = cmd.AddArgs(Topic.ToArgs("--topic", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Language.ToArgs("--language", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Visibility.ToArgs("--visibility", ""));
        cmd = cmd.AddBooleanArgs(
            ("--archived", Archived),
            ("--fork", Fork),
            ("--no-archived", NoArchived),
            ("--source", Source)
        );
        cmd = cmd.AddNotEmptyArgs(Owner.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List repositories owned by a user or organization.", ShortName, "repo", "list");
}

/// <summary>
/// List the contents of a directory in a GitHub repository without cloning it.
/// <br/><a href="https://cli.github.com/manual/gh_repo_read_dir">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Ref">The branch, tag, or commit to list from</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Path">The path in the repository.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoReadDir(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Json = "",
    string Ref = "",
    string Repo = "",
    string Template = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoReadDir(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoReadDir()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "read-dir");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Ref.ToArgs("--ref", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List the contents of a directory in a GitHub repository without cloning it.", ShortName, "repo", "read-dir");
}

/// <summary>
/// Read the contents of a file in a GitHub repository without cloning it.
/// <br/><a href="https://cli.github.com/manual/gh_repo_read_file">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AllowEscapeSequences">Allow printing terminal escape sequences</param>
/// <param name="Clobber">Overwrite the output path if it already exists</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Output">Write the file to a path instead of stdout</param>
/// <param name="Ref">The branch, tag, or commit to read from</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Path">The path in the repository.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoReadFile(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? AllowEscapeSequences = null,
    bool? Clobber = null,
    string Jq = "",
    string Json = "",
    string Output = "",
    string Ref = "",
    string Repo = "",
    string Template = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoReadFile(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoReadFile()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "read-file");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Ref.ToArgs("--ref", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--allow-escape-sequences", AllowEscapeSequences),
            ("--clobber", Clobber)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Read the contents of a file in a GitHub repository without cloning it.", ShortName, "repo", "read-file");
}

/// <summary>
/// Rename a GitHub repository.
/// <br/><a href="https://cli.github.com/manual/gh_repo_rename">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="Yes">Skip the confirmation prompt</param>
/// <param name="NewName">The new repository name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoRename(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    bool? Yes = null,
    string NewName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoRename(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoRename()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "rename");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(NewName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Rename a GitHub repository.", ShortName, "repo", "rename");
}

/// <summary>
/// This command sets the default remote repository to use when querying the GitHub API for the locally cloned repository.
/// <br/><a href="https://cli.github.com/manual/gh_repo_set_default">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Unset">Unset the current default repository</param>
/// <param name="View">View the current default repository</param>
/// <param name="Repository">The repository in the &lt;c&gt;[HOST/]OWNER/REPO&lt;/c&gt; format.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoSetDefault(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Unset = null,
    bool? View = null,
    string Repository = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoSetDefault(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoSetDefault()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "set-default");
        cmd = cmd.AddBooleanArgs(
            ("--unset", Unset),
            ("--view", View)
        );
        cmd = cmd.AddNotEmptyArgs(Repository.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("This command sets the default remote repository to use when querying the GitHub API for the locally cloned repository.", ShortName, "repo", "set-default");
}

/// <summary>
/// Sync destination repository from source repository. Syncing uses the default branch of the source repository to update the matching branch on the destination repository so they are…
/// <br/><a href="https://cli.github.com/manual/gh_repo_sync">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Branch">Branch to sync (default [default branch])</param>
/// <param name="Force">Hard reset the branch of the destination repository to match the source repository</param>
/// <param name="Source">Source repository</param>
/// <param name="DestinationRepository">The destination repository to sync to.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoSync(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Branch = "",
    bool? Force = null,
    string Source = "",
    string DestinationRepository = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoSync(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoSync()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "sync");
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Source.ToArgs("--source", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force)
        );
        cmd = cmd.AddNotEmptyArgs(DestinationRepository.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Sync destination repository from source repository. Syncing uses the default branch of the source repository to update the matching branch on the destination repository so they are…", ShortName, "repo", "sync");
}

/// <summary>
/// Unarchive a GitHub repository.
/// <br/><a href="https://cli.github.com/manual/gh_repo_unarchive">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip the confirmation prompt</param>
/// <param name="Repository">The repository in the &lt;c&gt;[HOST/]OWNER/REPO&lt;/c&gt; format.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoUnarchive(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string Repository = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoUnarchive(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoUnarchive()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "unarchive");
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Repository.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Unarchive a GitHub repository.", ShortName, "repo", "unarchive");
}

/// <summary>
/// Display the description and the README of a GitHub repository.
/// <br/><a href="https://cli.github.com/manual/gh_repo_view">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Branch">View a specific branch of the repository</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Web">Open a repository in the browser</param>
/// <param name="Repository">The repository in the &lt;c&gt;[HOST/]OWNER/REPO&lt;/c&gt; format.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRepoView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Branch = "",
    string Jq = "",
    string Json = "",
    string Template = "",
    bool? Web = null,
    string Repository = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRepoView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRepoView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "view");
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(Repository.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Display the description and the README of a GitHub repository.", ShortName, "repo", "view");
}

/// <summary>
/// View information about GitHub rules that apply to a given branch.
/// <br/><a href="https://cli.github.com/manual/gh_ruleset_check">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Default">Check rules on default branch</param>
/// <param name="Web">Open the branch rules page in a web browser</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="BranchName">The branch to check the rulesets for.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRulesetCheck(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Default = null,
    bool? Web = null,
    string Repo = "",
    string BranchName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRulesetCheck(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRulesetCheck()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ruleset", "check");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--default", Default),
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(BranchName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View information about GitHub rules that apply to a given branch.", ShortName, "ruleset", "check");
}

/// <summary>
/// List GitHub rulesets for a repository or organization.
/// <br/><a href="https://cli.github.com/manual/gh_ruleset_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Limit">Maximum number of rulesets to list (default 30)</param>
/// <param name="Org">List organization-wide rulesets for the provided organization</param>
/// <param name="Parents">Whether to include rulesets configured at higher levels that also apply (default true)</param>
/// <param name="Web">Open the list of rulesets in the web browser</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRulesetList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    int? Limit = null,
    string Org = "",
    bool? Parents = null,
    bool? Web = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRulesetList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRulesetList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ruleset", "list");
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Org.ToArgs("--org", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--parents", Parents),
            ("--web", Web)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List GitHub rulesets for a repository or organization.", ShortName, "ruleset", "list");
}

/// <summary>
/// View information about a GitHub ruleset.
/// <br/><a href="https://cli.github.com/manual/gh_ruleset_view">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Org">Organization name if the provided ID is an organization-level ruleset</param>
/// <param name="Parents">Whether to include rulesets configured at higher levels that also apply (default true)</param>
/// <param name="Web">Open the ruleset in the browser</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="RulesetId">The ID of the ruleset.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRulesetView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Org = "",
    bool? Parents = null,
    bool? Web = null,
    string Repo = "",
    string RulesetId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRulesetView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRulesetView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ruleset", "view");
        cmd = cmd.AddArgs(Org.ToArgs("--org", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--parents", Parents),
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(RulesetId.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View information about a GitHub ruleset.", ShortName, "ruleset", "view");
}

/// <summary>
/// Cancel a workflow run.
/// <br/><a href="https://cli.github.com/manual/gh_run_cancel">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Force">Force cancel a workflow run</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="RunId">The ID of the workflow run.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRunCancel(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Force = null,
    string Repo = "",
    string RunId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRunCancel(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRunCancel()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("run", "cancel");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force)
        );
        cmd = cmd.AddNotEmptyArgs(RunId.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Cancel a workflow run.", ShortName, "run", "cancel");
}

/// <summary>
/// Delete a workflow run.
/// <br/><a href="https://cli.github.com/manual/gh_run_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="RunId">The ID of the workflow run.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRunDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string RunId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRunDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRunDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("run", "delete");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(RunId.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a workflow run.", ShortName, "run", "delete");
}

/// <summary>
/// Download artifacts generated by a GitHub Actions workflow run.
/// <br/><a href="https://cli.github.com/manual/gh_run_download">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Name">Download artifacts that match any of the given names</param>
/// <param name="Pattern">Download artifacts that match a glob pattern</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Dir">The directory to download artifacts into (default ".")</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="RunId">The ID of the workflow run.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRunDownload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Name,
    IEnumerable<string> Pattern,
    string Dir = "",
    string Repo = "",
    string RunId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRunDownload(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRunDownload()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("run", "download");
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Pattern.ToArgs("--pattern", ""));
        cmd = cmd.AddArgs(Dir.ToArgs("--dir", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(RunId.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Download artifacts generated by a GitHub Actions workflow run.", ShortName, "run", "download");
}

/// <summary>
/// List recent workflow runs.
/// <br/><a href="https://cli.github.com/manual/gh_run_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Include disabled workflows</param>
/// <param name="Branch">Filter runs by branch</param>
/// <param name="Commit">Filter runs by the SHA of the commit</param>
/// <param name="Created">Filter runs by the date it was created</param>
/// <param name="Event">Filter runs by which event triggered the run</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Limit">Maximum number of runs to fetch (default 20)</param>
/// <param name="Status">Filter runs by status: {queued|completed|in_progress|requested|waiting|pending|action_required|cancelled|failure|neutral|skipped|stale|startup_failure|success|timed_out}</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="User">Filter runs by user who triggered the run</param>
/// <param name="Workflow">Filter runs by workflow</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRunList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    string Branch = "",
    string Commit = "",
    string Created = "",
    string Event = "",
    string Jq = "",
    string Json = "",
    int? Limit = null,
    string Status = "",
    string Template = "",
    string User = "",
    string Workflow = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRunList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRunList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("run", "list");
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Commit.ToArgs("--commit", ""));
        cmd = cmd.AddArgs(Created.ToArgs("--created", ""));
        cmd = cmd.AddArgs(Event.ToArgs("--event", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Status.ToArgs("--status", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));
        cmd = cmd.AddArgs(Workflow.ToArgs("--workflow", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List recent workflow runs.", ShortName, "run", "list");
}

/// <summary>
/// Rerun an entire run, only failed jobs, or a specific job from a run.
/// <br/><a href="https://cli.github.com/manual/gh_run_rerun">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Debug">Rerun with debug logging</param>
/// <param name="Failed">Rerun only failed jobs, including dependencies</param>
/// <param name="Job">Rerun a specific job ID from a run, including dependencies</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="RunId">The ID of the workflow run.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRunRerun(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Debug = null,
    bool? Failed = null,
    string Job = "",
    string Repo = "",
    string RunId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRunRerun(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRunRerun()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("run", "rerun");
        cmd = cmd.AddArgs(Job.ToArgs("--job", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--debug", Debug),
            ("--failed", Failed)
        );
        cmd = cmd.AddNotEmptyArgs(RunId.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Rerun an entire run, only failed jobs, or a specific job from a run.", ShortName, "run", "rerun");
}

/// <summary>
/// View a summary of a workflow run.
/// <br/><a href="https://cli.github.com/manual/gh_run_view">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Attempt">The attempt number of the workflow run</param>
/// <param name="ExitStatus">Exit with non-zero status if run failed</param>
/// <param name="Job">View a specific job ID from a run</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Log">View full log for either a run or specific job</param>
/// <param name="LogFailed">View the log for any failed steps in a run or specific job</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Verbose">Show job steps</param>
/// <param name="Web">Open run in the browser</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="RunId">The ID of the workflow run.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRunView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    int? Attempt = null,
    bool? ExitStatus = null,
    string Job = "",
    string Jq = "",
    string Json = "",
    bool? Log = null,
    bool? LogFailed = null,
    string Template = "",
    bool? Verbose = null,
    bool? Web = null,
    string Repo = "",
    string RunId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRunView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRunView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("run", "view");
        cmd = cmd.AddArgs(Attempt.ToArgs("--attempt", ""));
        cmd = cmd.AddArgs(Job.ToArgs("--job", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--exit-status", ExitStatus),
            ("--log", Log),
            ("--log-failed", LogFailed),
            ("--verbose", Verbose),
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(RunId.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View a summary of a workflow run.", ShortName, "run", "view");
}

/// <summary>
/// Watch a run until it completes, showing its progress.
/// <br/><a href="https://cli.github.com/manual/gh_run_watch">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Compact">Show only relevant/failed steps</param>
/// <param name="ExitStatus">Exit with non-zero status if run fails</param>
/// <param name="Interval">Refresh interval in seconds (default 3)</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="RunId">The ID of the workflow run.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhRunWatch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Compact = null,
    bool? ExitStatus = null,
    int? Interval = null,
    string Repo = "",
    string RunId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhRunWatch(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhRunWatch()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("run", "watch");
        cmd = cmd.AddArgs(Interval.ToArgs("--interval", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--compact", Compact),
            ("--exit-status", ExitStatus)
        );
        cmd = cmd.AddNotEmptyArgs(RunId.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Watch a run until it completes, showing its progress.", ShortName, "run", "watch");
}

/// <summary>
/// Search within code in GitHub repositories.
/// <br/><a href="https://cli.github.com/manual/gh_search_code">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Match">Restrict search to file contents or file path: {file|path}</param>
/// <param name="Owner">Filter on owner</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Extension">Filter on file extension</param>
/// <param name="Filename">Filter on filename</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Language">Filter results by language</param>
/// <param name="Limit">Maximum number of code results to fetch (default 30)</param>
/// <param name="Repo">Filter on repository, in OWNER/REPO format</param>
/// <param name="Size">Filter on size range, in kilobytes</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Web">Open the search query in the web browser</param>
/// <param name="Query">The search query.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSearchCode(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Match,
    IEnumerable<string> Owner,
    string Extension = "",
    string Filename = "",
    string Jq = "",
    string Json = "",
    string Language = "",
    int? Limit = null,
    string Repo = "",
    string Size = "",
    string Template = "",
    bool? Web = null,
    string Query = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSearchCode(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSearchCode()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("search", "code");
        cmd = cmd.AddArgs(Match.ToArgs("--match", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Extension.ToArgs("--extension", ""));
        cmd = cmd.AddArgs(Filename.ToArgs("--filename", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Language.ToArgs("--language", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Size.ToArgs("--size", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddBooleanArgs(
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(Query.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Search within code in GitHub repositories.", ShortName, "search", "code");
}

/// <summary>
/// Search for commits on GitHub.
/// <br/><a href="https://cli.github.com/manual/gh_search_commits">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Owner">Filter on repository owner</param>
/// <param name="Visibility">Filter based on repository visibility: {public|private|internal}</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Author">Filter by author</param>
/// <param name="AuthorDate">Filter based on authored date</param>
/// <param name="AuthorEmail">Filter on author email</param>
/// <param name="AuthorName">Filter on author name</param>
/// <param name="Committer">Filter by committer</param>
/// <param name="CommitterDate">Filter based on committed date</param>
/// <param name="CommitterEmail">Filter on committer email</param>
/// <param name="CommitterName">Filter on committer name</param>
/// <param name="Hash">Filter by commit hash</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Limit">Maximum number of commits to fetch (default 30)</param>
/// <param name="Merge">Filter on merge commits</param>
/// <param name="Order">Order of commits returned, ignored unless '--sort' flag is specified: {asc|desc} (default "desc")</param>
/// <param name="Parent">Filter by parent hash</param>
/// <param name="Repo">Filter on repository, in OWNER/REPO format</param>
/// <param name="Sort">Sort fetched commits: {author-date|committer-date} (default "best-match")</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Tree">Filter by tree hash</param>
/// <param name="Web">Open the search query in the web browser</param>
/// <param name="Query">The search query.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSearchCommits(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Owner,
    IEnumerable<string> Visibility,
    string Author = "",
    string AuthorDate = "",
    string AuthorEmail = "",
    string AuthorName = "",
    string Committer = "",
    string CommitterDate = "",
    string CommitterEmail = "",
    string CommitterName = "",
    string Hash = "",
    string Jq = "",
    string Json = "",
    int? Limit = null,
    bool? Merge = null,
    string Order = "",
    string Parent = "",
    string Repo = "",
    string Sort = "",
    string Template = "",
    string Tree = "",
    bool? Web = null,
    string Query = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSearchCommits(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSearchCommits()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("search", "commits");
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Visibility.ToArgs("--visibility", ""));
        cmd = cmd.AddArgs(Author.ToArgs("--author", ""));
        cmd = cmd.AddArgs(AuthorDate.ToArgs("--author-date", ""));
        cmd = cmd.AddArgs(AuthorEmail.ToArgs("--author-email", ""));
        cmd = cmd.AddArgs(AuthorName.ToArgs("--author-name", ""));
        cmd = cmd.AddArgs(Committer.ToArgs("--committer", ""));
        cmd = cmd.AddArgs(CommitterDate.ToArgs("--committer-date", ""));
        cmd = cmd.AddArgs(CommitterEmail.ToArgs("--committer-email", ""));
        cmd = cmd.AddArgs(CommitterName.ToArgs("--committer-name", ""));
        cmd = cmd.AddArgs(Hash.ToArgs("--hash", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Parent.ToArgs("--parent", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Tree.ToArgs("--tree", ""));
        cmd = cmd.AddBooleanArgs(
            ("--merge", Merge),
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(Query.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Search for commits on GitHub.", ShortName, "search", "commits");
}

/// <summary>
/// Search for issues on GitHub.
/// <br/><a href="https://cli.github.com/manual/gh_search_issues">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Label">Filter on label</param>
/// <param name="Match">Restrict search to specific field of issue: {title|body|comments}</param>
/// <param name="Owner">Filter on repository owner</param>
/// <param name="Visibility">Filter based on repository visibility: {public|private|internal}</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="App">Filter by GitHub App author</param>
/// <param name="Archived">Filter based on the repository archived state {true|false}</param>
/// <param name="Assignee">Filter by assignee</param>
/// <param name="Author">Filter by author (use --app to filter by a GitHub App)</param>
/// <param name="Closed">Filter on closed at date</param>
/// <param name="Commenter">Filter based on comments by user</param>
/// <param name="Comments">Filter on number of comments</param>
/// <param name="Created">Filter based on created at date</param>
/// <param name="IncludePrs">Include pull requests in results</param>
/// <param name="Interactions">Filter on number of reactions and comments</param>
/// <param name="Involves">Filter based on involvement of user</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Language">Filter based on the coding language</param>
/// <param name="Limit">Maximum number of results to fetch (default 30)</param>
/// <param name="Locked">Filter on locked conversation status</param>
/// <param name="Mentions">Filter based on user mentions</param>
/// <param name="Milestone">Filter by milestone title</param>
/// <param name="NoAssignee">Filter on missing assignee</param>
/// <param name="NoLabel">Filter on missing label</param>
/// <param name="NoMilestone">Filter on missing milestone</param>
/// <param name="NoProject">Filter on missing project</param>
/// <param name="Order">Order of results returned, ignored unless '--sort' flag is specified: {asc|desc} (default "desc")</param>
/// <param name="Project">Filter on project board owner/number</param>
/// <param name="Reactions">Filter on number of reactions</param>
/// <param name="Repo">Filter on repository, in OWNER/REPO format</param>
/// <param name="Sort">Sort fetched results: {comments|created|interactions|reactions|reactions-+1|reactions--1|reactions-heart|reactions-smile|reactions-tada|reactions-thinking_face|updated} (default "best-match")</param>
/// <param name="State">Filter based on state: {open|closed}</param>
/// <param name="TeamMentions">Filter based on team mentions</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Updated">Filter on last updated at date</param>
/// <param name="Web">Open the search query in the web browser</param>
/// <param name="Query">The search query.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSearchIssues(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Label,
    IEnumerable<string> Match,
    IEnumerable<string> Owner,
    IEnumerable<string> Visibility,
    string App = "",
    bool? Archived = null,
    string Assignee = "",
    string Author = "",
    string Closed = "",
    string Commenter = "",
    int? Comments = null,
    string Created = "",
    bool? IncludePrs = null,
    int? Interactions = null,
    string Involves = "",
    string Jq = "",
    string Json = "",
    string Language = "",
    int? Limit = null,
    bool? Locked = null,
    string Mentions = "",
    string Milestone = "",
    bool? NoAssignee = null,
    bool? NoLabel = null,
    bool? NoMilestone = null,
    bool? NoProject = null,
    string Order = "",
    string Project = "",
    int? Reactions = null,
    string Repo = "",
    string Sort = "",
    string State = "",
    string TeamMentions = "",
    string Template = "",
    string Updated = "",
    bool? Web = null,
    string Query = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSearchIssues(params string[] args)
        : this(args, [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSearchIssues()
        : this([], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("search", "issues");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Match.ToArgs("--match", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Visibility.ToArgs("--visibility", ""));
        cmd = cmd.AddArgs(App.ToArgs("--app", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Author.ToArgs("--author", ""));
        cmd = cmd.AddArgs(Closed.ToArgs("--closed", ""));
        cmd = cmd.AddArgs(Commenter.ToArgs("--commenter", ""));
        cmd = cmd.AddArgs(Comments.ToArgs("--comments", ""));
        cmd = cmd.AddArgs(Created.ToArgs("--created", ""));
        cmd = cmd.AddArgs(Interactions.ToArgs("--interactions", ""));
        cmd = cmd.AddArgs(Involves.ToArgs("--involves", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Language.ToArgs("--language", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Mentions.ToArgs("--mentions", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Project.ToArgs("--project", ""));
        cmd = cmd.AddArgs(Reactions.ToArgs("--reactions", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(State.ToArgs("--state", ""));
        cmd = cmd.AddArgs(TeamMentions.ToArgs("--team-mentions", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Updated.ToArgs("--updated", ""));
        cmd = cmd.AddBooleanArgs(
            ("--archived", Archived),
            ("--include-prs", IncludePrs),
            ("--locked", Locked),
            ("--no-assignee", NoAssignee),
            ("--no-label", NoLabel),
            ("--no-milestone", NoMilestone),
            ("--no-project", NoProject),
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(Query.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Search for issues on GitHub.", ShortName, "search", "issues");
}

/// <summary>
/// Search for pull requests on GitHub.
/// <br/><a href="https://cli.github.com/manual/gh_search_prs">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Label">Filter on label</param>
/// <param name="Match">Restrict search to specific field of issue: {title|body|comments}</param>
/// <param name="Owner">Filter on repository owner</param>
/// <param name="Visibility">Filter based on repository visibility: {public|private|internal}</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="App">Filter by GitHub App author</param>
/// <param name="Archived">Filter based on the repository archived state {true|false}</param>
/// <param name="Assignee">Filter by assignee</param>
/// <param name="Author">Filter by author (use --app to filter by a GitHub App)</param>
/// <param name="Base">Filter on base branch name</param>
/// <param name="Checks">Filter based on status of the checks: {pending|success|failure}</param>
/// <param name="Closed">Filter on closed at date</param>
/// <param name="Commenter">Filter based on comments by user</param>
/// <param name="Comments">Filter on number of comments</param>
/// <param name="Created">Filter based on created at date</param>
/// <param name="Draft">Filter based on draft state</param>
/// <param name="Head">Filter on head branch name</param>
/// <param name="Interactions">Filter on number of reactions and comments</param>
/// <param name="Involves">Filter based on involvement of user</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Language">Filter based on the coding language</param>
/// <param name="Limit">Maximum number of results to fetch (default 30)</param>
/// <param name="Locked">Filter on locked conversation status</param>
/// <param name="Mentions">Filter based on user mentions</param>
/// <param name="Merged">Filter based on merged state</param>
/// <param name="MergedAt">Filter on merged at date</param>
/// <param name="Milestone">Filter by milestone title</param>
/// <param name="NoAssignee">Filter on missing assignee</param>
/// <param name="NoLabel">Filter on missing label</param>
/// <param name="NoMilestone">Filter on missing milestone</param>
/// <param name="NoProject">Filter on missing project</param>
/// <param name="Order">Order of results returned, ignored unless '--sort' flag is specified: {asc|desc} (default "desc")</param>
/// <param name="Project">Filter on project board owner/number</param>
/// <param name="Reactions">Filter on number of reactions</param>
/// <param name="Repo">Filter on repository, in OWNER/REPO format</param>
/// <param name="Review">Filter based on review status: {none|required|approved|changes_requested}</param>
/// <param name="ReviewRequested">Filter on user or team requested to review</param>
/// <param name="ReviewedBy">Filter on user who reviewed</param>
/// <param name="Sort">Sort fetched results: {comments|reactions|reactions-+1|reactions--1|reactions-smile|reactions-thinking_face|reactions-heart|reactions-tada|interactions|created|updated} (default "best-match")</param>
/// <param name="State">Filter based on state: {open|closed}</param>
/// <param name="TeamMentions">Filter based on team mentions</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Updated">Filter on last updated at date</param>
/// <param name="Web">Open the search query in the web browser</param>
/// <param name="Query">The search query.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSearchPrs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Label,
    IEnumerable<string> Match,
    IEnumerable<string> Owner,
    IEnumerable<string> Visibility,
    string App = "",
    bool? Archived = null,
    string Assignee = "",
    string Author = "",
    string Base = "",
    string Checks = "",
    string Closed = "",
    string Commenter = "",
    int? Comments = null,
    string Created = "",
    bool? Draft = null,
    string Head = "",
    int? Interactions = null,
    string Involves = "",
    string Jq = "",
    string Json = "",
    string Language = "",
    int? Limit = null,
    bool? Locked = null,
    string Mentions = "",
    bool? Merged = null,
    string MergedAt = "",
    string Milestone = "",
    bool? NoAssignee = null,
    bool? NoLabel = null,
    bool? NoMilestone = null,
    bool? NoProject = null,
    string Order = "",
    string Project = "",
    int? Reactions = null,
    string Repo = "",
    string Review = "",
    string ReviewRequested = "",
    string ReviewedBy = "",
    string Sort = "",
    string State = "",
    string TeamMentions = "",
    string Template = "",
    string Updated = "",
    bool? Web = null,
    string Query = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSearchPrs(params string[] args)
        : this(args, [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSearchPrs()
        : this([], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("search", "prs");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Match.ToArgs("--match", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Visibility.ToArgs("--visibility", ""));
        cmd = cmd.AddArgs(App.ToArgs("--app", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Author.ToArgs("--author", ""));
        cmd = cmd.AddArgs(Base.ToArgs("--base", ""));
        cmd = cmd.AddArgs(Checks.ToArgs("--checks", ""));
        cmd = cmd.AddArgs(Closed.ToArgs("--closed", ""));
        cmd = cmd.AddArgs(Commenter.ToArgs("--commenter", ""));
        cmd = cmd.AddArgs(Comments.ToArgs("--comments", ""));
        cmd = cmd.AddArgs(Created.ToArgs("--created", ""));
        cmd = cmd.AddArgs(Head.ToArgs("--head", ""));
        cmd = cmd.AddArgs(Interactions.ToArgs("--interactions", ""));
        cmd = cmd.AddArgs(Involves.ToArgs("--involves", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Language.ToArgs("--language", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Mentions.ToArgs("--mentions", ""));
        cmd = cmd.AddArgs(MergedAt.ToArgs("--merged-at", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Project.ToArgs("--project", ""));
        cmd = cmd.AddArgs(Reactions.ToArgs("--reactions", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Review.ToArgs("--review", ""));
        cmd = cmd.AddArgs(ReviewRequested.ToArgs("--review-requested", ""));
        cmd = cmd.AddArgs(ReviewedBy.ToArgs("--reviewed-by", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(State.ToArgs("--state", ""));
        cmd = cmd.AddArgs(TeamMentions.ToArgs("--team-mentions", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Updated.ToArgs("--updated", ""));
        cmd = cmd.AddBooleanArgs(
            ("--archived", Archived),
            ("--draft", Draft),
            ("--locked", Locked),
            ("--merged", Merged),
            ("--no-assignee", NoAssignee),
            ("--no-label", NoLabel),
            ("--no-milestone", NoMilestone),
            ("--no-project", NoProject),
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(Query.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Search for pull requests on GitHub.", ShortName, "search", "prs");
}

/// <summary>
/// Search for repositories on GitHub.
/// <br/><a href="https://cli.github.com/manual/gh_search_repos">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="License">Filter based on license type</param>
/// <param name="Match">Restrict search to specific field of repository: {name|description|readme}</param>
/// <param name="Owner">Filter on owner</param>
/// <param name="Topic">Filter on topic</param>
/// <param name="Visibility">Filter based on visibility: {public|private|internal}</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Archived">Filter based on the repository archived state {true|false}</param>
/// <param name="Created">Filter based on created at date</param>
/// <param name="Followers">Filter based on number of followers</param>
/// <param name="Forks">Filter on number of forks</param>
/// <param name="GoodFirstIssues">Filter on number of issues with the 'good first issue' label</param>
/// <param name="HelpWantedIssues">Filter on number of issues with the 'help wanted' label</param>
/// <param name="IncludeForks">Include forks in fetched repositories: {false|true|only}</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Language">Filter based on the coding language</param>
/// <param name="Limit">Maximum number of repositories to fetch (default 30)</param>
/// <param name="NumberTopics">Filter on number of topics</param>
/// <param name="Order">Order of repositories returned, ignored unless '--sort' flag is specified: {asc|desc} (default "desc")</param>
/// <param name="Size">Filter on a size range, in kilobytes</param>
/// <param name="Sort">Sort fetched repositories: {forks|help-wanted-issues|stars|updated} (default "best-match")</param>
/// <param name="Stars">Filter on number of stars</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Updated">Filter on last updated at date</param>
/// <param name="Web">Open the search query in the web browser</param>
/// <param name="Query">The search query.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSearchRepos(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> License,
    IEnumerable<string> Match,
    IEnumerable<string> Owner,
    IEnumerable<string> Topic,
    IEnumerable<string> Visibility,
    bool? Archived = null,
    string Created = "",
    int? Followers = null,
    int? Forks = null,
    int? GoodFirstIssues = null,
    int? HelpWantedIssues = null,
    string IncludeForks = "",
    string Jq = "",
    string Json = "",
    string Language = "",
    int? Limit = null,
    int? NumberTopics = null,
    string Order = "",
    string Size = "",
    string Sort = "",
    int? Stars = null,
    string Template = "",
    string Updated = "",
    bool? Web = null,
    string Query = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSearchRepos(params string[] args)
        : this(args, [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSearchRepos()
        : this([], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("search", "repos");
        cmd = cmd.AddArgs(License.ToArgs("--license", ""));
        cmd = cmd.AddArgs(Match.ToArgs("--match", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Topic.ToArgs("--topic", ""));
        cmd = cmd.AddArgs(Visibility.ToArgs("--visibility", ""));
        cmd = cmd.AddArgs(Created.ToArgs("--created", ""));
        cmd = cmd.AddArgs(Followers.ToArgs("--followers", ""));
        cmd = cmd.AddArgs(Forks.ToArgs("--forks", ""));
        cmd = cmd.AddArgs(GoodFirstIssues.ToArgs("--good-first-issues", ""));
        cmd = cmd.AddArgs(HelpWantedIssues.ToArgs("--help-wanted-issues", ""));
        cmd = cmd.AddArgs(IncludeForks.ToArgs("--include-forks", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Language.ToArgs("--language", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(NumberTopics.ToArgs("--number-topics", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Size.ToArgs("--size", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(Stars.ToArgs("--stars", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Updated.ToArgs("--updated", ""));
        cmd = cmd.AddBooleanArgs(
            ("--archived", Archived),
            ("--web", Web)
        );
        cmd = cmd.AddNotEmptyArgs(Query.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Search for repositories on GitHub.", ShortName, "search", "repos");
}

/// <summary>
/// Delete a secret on one of the following levels:.
/// <br/><a href="https://cli.github.com/manual/gh_secret_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="App">Delete a secret for a specific application: {actions|agents|codespaces|dependabot}</param>
/// <param name="Env">Delete a secret for an environment</param>
/// <param name="Org">Delete a secret for an organization</param>
/// <param name="User">Delete a secret for your user</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="SecretName">The name of the secret.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSecretDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string App = "",
    string Env = "",
    string Org = "",
    bool? User = null,
    string Repo = "",
    string SecretName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSecretDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSecretDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("secret", "delete");
        cmd = cmd.AddArgs(App.ToArgs("--app", ""));
        cmd = cmd.AddArgs(Env.ToArgs("--env", ""));
        cmd = cmd.AddArgs(Org.ToArgs("--org", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--user", User)
        );
        cmd = cmd.AddNotEmptyArgs(SecretName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a secret on one of the following levels:.", ShortName, "secret", "delete");
}

/// <summary>
/// List secrets on one of the following levels:.
/// <br/><a href="https://cli.github.com/manual/gh_secret_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="App">List secrets for a specific application: {actions|agents|codespaces|dependabot}</param>
/// <param name="Env">List secrets for an environment</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Org">List secrets for an organization</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="User">List a secret for your user</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSecretList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string App = "",
    string Env = "",
    string Jq = "",
    string Json = "",
    string Org = "",
    string Template = "",
    bool? User = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSecretList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSecretList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("secret", "list");
        cmd = cmd.AddArgs(App.ToArgs("--app", ""));
        cmd = cmd.AddArgs(Env.ToArgs("--env", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Org.ToArgs("--org", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--user", User)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List secrets on one of the following levels:.", ShortName, "secret", "list");
}

/// <summary>
/// Set a value for a secret on one of the following levels:.
/// <br/><a href="https://cli.github.com/manual/gh_secret_set">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Repos">List of repositories that can access an organization or user secret</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="App">Set the application for a secret: {actions|agents|codespaces|dependabot}</param>
/// <param name="Body">The value for the secret (reads from standard input if not specified)</param>
/// <param name="Env">Set deployment environment secret</param>
/// <param name="EnvFile">Load secret names and values from a dotenv-formatted file</param>
/// <param name="NoReposSelected">No repositories can access the organization secret</param>
/// <param name="NoStore">Print the encrypted, base64-encoded value instead of storing it on GitHub</param>
/// <param name="Org">Set organization secret</param>
/// <param name="User">Set a secret for your user</param>
/// <param name="Visibility">Set visibility for an organization secret: {all|private|selected} (default "private")</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="SecretName">The name of the secret.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSecretSet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Repos,
    string App = "",
    string Body = "",
    string Env = "",
    string EnvFile = "",
    bool? NoReposSelected = null,
    bool? NoStore = null,
    string Org = "",
    bool? User = null,
    string Visibility = "",
    string Repo = "",
    string SecretName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSecretSet(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSecretSet()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("secret", "set");
        cmd = cmd.AddArgs(Repos.ToArgs("--repos", ""));
        cmd = cmd.AddArgs(App.ToArgs("--app", ""));
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(Env.ToArgs("--env", ""));
        cmd = cmd.AddArgs(EnvFile.ToArgs("--env-file", ""));
        cmd = cmd.AddArgs(Org.ToArgs("--org", ""));
        cmd = cmd.AddArgs(Visibility.ToArgs("--visibility", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-repos-selected", NoReposSelected),
            ("--no-store", NoStore),
            ("--user", User)
        );
        cmd = cmd.AddNotEmptyArgs(SecretName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Set a value for a secret on one of the following levels:.", ShortName, "secret", "set");
}

/// <summary>
/// Install agent skills from a GitHub repository or local directory into your local environment.
/// <br/><a href="https://cli.github.com/manual/gh_skill_install">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Agent">Target agent (see supported values above)</param>
/// <param name="All">Install all skills without prompting for skill selection</param>
/// <param name="AllowHiddenDirs">Include skills in hidden directories (e.g. .claude/skills/, .agents/skills/)</param>
/// <param name="Dir">Install to a custom directory (overrides --agent and --scope)</param>
/// <param name="Force">Overwrite existing skills without prompting</param>
/// <param name="FromLocal">Treat the argument as a local directory path instead of a repository</param>
/// <param name="Pin">Pin to a specific git tag or commit SHA</param>
/// <param name="Scope">Installation scope: {project|user} (default "project")</param>
/// <param name="Upstream">Install from the upstream source when a re-published skill is detected</param>
/// <param name="Repository">The repository in the &lt;c&gt;[HOST/]OWNER/REPO&lt;/c&gt; format.</param>
/// <param name="Skill">The skill to install, optionally pinned to a version as &lt;c&gt;skill[@version]&lt;/c&gt;.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSkillInstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Agent = "",
    bool? All = null,
    bool? AllowHiddenDirs = null,
    string Dir = "",
    bool? Force = null,
    bool? FromLocal = null,
    string Pin = "",
    string Scope = "",
    bool? Upstream = null,
    string Repository = "",
    string Skill = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSkillInstall(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSkillInstall()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("skill", "install");
        cmd = cmd.AddArgs(Agent.ToArgs("--agent", ""));
        cmd = cmd.AddArgs(Dir.ToArgs("--dir", ""));
        cmd = cmd.AddArgs(Pin.ToArgs("--pin", ""));
        cmd = cmd.AddArgs(Scope.ToArgs("--scope", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--allow-hidden-dirs", AllowHiddenDirs),
            ("--force", Force),
            ("--from-local", FromLocal),
            ("--upstream", Upstream)
        );
        cmd = cmd.AddNotEmptyArgs(Repository.ToArg());
        cmd = cmd.AddNotEmptyArgs(Skill.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install agent skills from a GitHub repository or local directory into your local environment.", ShortName, "skill", "install");
}

/// <summary>
/// List installed agent skills across known agent host directories.
/// <br/><a href="https://cli.github.com/manual/gh_skill_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Agent">Filter by target agent: {github-copilot|claude-code|cursor|codex|gemini-cli|antigravity|antigravity-cli|antigravity2.0|adal|amp|augment|bob|cline|codebuddy|command-code|continue|cortex|crush|deepagents|devin|droid|firebender|goose|grok|iflow-cli|junie|kilo|kimi-cli|kiro-cli|kode|mcpjam|mistral-vibe|mux|neovate|openclaw|opencode|openhands|pi|pochi|qoder|qwen-code|replit|roo|trae|trae-cn|universal|warp|zencoder}</param>
/// <param name="Dir">Scan a custom directory for installed skills</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Scope">Filter by installation scope: {project|user}</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSkillList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Agent = "",
    string Dir = "",
    string Jq = "",
    string Json = "",
    string Scope = "",
    string Template = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSkillList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSkillList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("skill", "list");
        cmd = cmd.AddArgs(Agent.ToArgs("--agent", ""));
        cmd = cmd.AddArgs(Dir.ToArgs("--dir", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Scope.ToArgs("--scope", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List installed agent skills across known agent host directories.", ShortName, "skill", "list");
}

/// <summary>
/// Render a skill's `SKILL.md` content in the terminal. This fetches the skill file from the repository and displays it using the configured pager, without installing anything.
/// <br/><a href="https://cli.github.com/manual/gh_skill_preview">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AllowHiddenDirs">Include skills in hidden directories (e.g. .claude/skills/, .agents/skills/)</param>
/// <param name="Repository">The repository in the &lt;c&gt;[HOST/]OWNER/REPO&lt;/c&gt; format.</param>
/// <param name="Skill">The skill to preview.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSkillPreview(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? AllowHiddenDirs = null,
    string Repository = "",
    string Skill = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSkillPreview(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSkillPreview()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("skill", "preview");
        cmd = cmd.AddBooleanArgs(
            ("--allow-hidden-dirs", AllowHiddenDirs)
        );
        cmd = cmd.AddNotEmptyArgs(Repository.ToArg());
        cmd = cmd.AddNotEmptyArgs(Skill.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Render a skill's `SKILL.md` content in the terminal. This fetches the skill file from the repository and displays it using the configured pager, without installing anything.", ShortName, "skill", "preview");
}

/// <summary>
/// Validate a local repository's skills against the Agent Skills specification and publish them by creating a GitHub release.
/// <br/><a href="https://cli.github.com/manual/gh_skill_publish">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DryRun">Validate without publishing</param>
/// <param name="Fix">Auto-fix issues where possible without publishing (e.g. strip install metadata)</param>
/// <param name="Tag">Version tag for the release (e.g. v1.0.0)</param>
/// <param name="Directory">The directory with the skills to publish.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSkillPublish(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? DryRun = null,
    bool? Fix = null,
    string Tag = "",
    string Directory = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSkillPublish(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSkillPublish()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("skill", "publish");
        cmd = cmd.AddArgs(Tag.ToArgs("--tag", ""));
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--fix", Fix)
        );
        cmd = cmd.AddNotEmptyArgs(Directory.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Validate a local repository's skills against the Agent Skills specification and publish them by creating a GitHub release.", ShortName, "skill", "publish");
}

/// <summary>
/// Search across all public GitHub repositories for skills matching a keyword.
/// <br/><a href="https://cli.github.com/manual/gh_skill_search">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Limit">Maximum number of results per page (default 15)</param>
/// <param name="Owner">Filter results to a specific GitHub user or organization</param>
/// <param name="Page">Page number of results to fetch (default 1)</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Query">The search query.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSkillSearch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Json = "",
    int? Limit = null,
    string Owner = "",
    int? Page = null,
    string Template = "",
    string Query = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSkillSearch(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSkillSearch()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("skill", "search");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Owner.ToArgs("--owner", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddNotEmptyArgs(Query.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Search across all public GitHub repositories for skills matching a keyword.", ShortName, "skill", "search");
}

/// <summary>
/// Checks installed skills for available updates by comparing the local tree SHA (from `SKILL.md` frontmatter) against the remote repository.
/// <br/><a href="https://cli.github.com/manual/gh_skill_update">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Skills">The skills to update. All the installed skills are updated when nothing is specified.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Update all skills without prompting</param>
/// <param name="Dir">Scan a custom directory for installed skills</param>
/// <param name="DryRun">Report available updates without modifying files</param>
/// <param name="Force">Re-download even if already up to date</param>
/// <param name="Unpin">Clear pinned version and include pinned skills in update</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSkillUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Skills,
    bool? All = null,
    string Dir = "",
    bool? DryRun = null,
    bool? Force = null,
    bool? Unpin = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSkillUpdate(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSkillUpdate()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("skill", "update");
        cmd = cmd.AddArgs(Dir.ToArgs("--dir", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--dry-run", DryRun),
            ("--force", Force),
            ("--unpin", Unpin)
        );
        cmd = cmd.AddNotEmptyArgs(Skills.ToArray());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Checks installed skills for available updates by comparing the local tree SHA (from `SKILL.md` frontmatter) against the remote repository.", ShortName, "skill", "update");
}

/// <summary>
/// Add an SSH key to your GitHub account.
/// <br/><a href="https://cli.github.com/manual/gh_ssh_key_add">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Title">Title for the new key</param>
/// <param name="Type">Type of the ssh key: {authentication|signing} (default "authentication")</param>
/// <param name="KeyFile">The file with the key.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSshKeyAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Title = "",
    string Type = "",
    string KeyFile = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSshKeyAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSshKeyAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ssh-key", "add");
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Type.ToArgs("--type", ""));
        cmd = cmd.AddNotEmptyArgs(KeyFile.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add an SSH key to your GitHub account.", ShortName, "ssh-key", "add");
}

/// <summary>
/// Delete an SSH key from your GitHub account.
/// <br/><a href="https://cli.github.com/manual/gh_ssh_key_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip the confirmation prompt</param>
/// <param name="Id">The ID of the object.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSshKeyDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string Id = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSshKeyDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSshKeyDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ssh-key", "delete");
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete an SSH key from your GitHub account.", ShortName, "ssh-key", "delete");
}

/// <summary>
/// Lists SSH keys in your GitHub account.
/// <br/><a href="https://cli.github.com/manual/gh_ssh_key_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhSshKeyList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhSshKeyList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhSshKeyList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ssh-key", "list");

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Lists SSH keys in your GitHub account.", ShortName, "ssh-key", "list");
}

/// <summary>
/// The status command prints information about your work on GitHub across all the repositories you're subscribed to, including:.
/// <br/><a href="https://cli.github.com/manual/gh_status">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Exclude">Comma separated list of repos to exclude in owner/name format</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Org">Report status within an organization</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhStatus(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Exclude,
    string Org = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhStatus(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhStatus()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("status");
        cmd = cmd.AddArgs(Exclude.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(Org.ToArgs("--org", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The status command prints information about your work on GitHub across all the repositories you're subscribed to, including:.", ShortName, "status");
}

/// <summary>
/// Delete a variable on one of the following levels:.
/// <br/><a href="https://cli.github.com/manual/gh_variable_delete">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Env">Delete a variable for an environment</param>
/// <param name="Org">Delete a variable for an organization</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="VariableName">The name of the variable.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhVariableDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Env = "",
    string Org = "",
    string Repo = "",
    string VariableName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhVariableDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhVariableDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("variable", "delete");
        cmd = cmd.AddArgs(Env.ToArgs("--env", ""));
        cmd = cmd.AddArgs(Org.ToArgs("--org", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(VariableName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a variable on one of the following levels:.", ShortName, "variable", "delete");
}

/// <summary>
/// Get a variable on one of the following levels:.
/// <br/><a href="https://cli.github.com/manual/gh_variable_get">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Env">Get a variable for an environment</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Org">Get a variable for an organization</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="VariableName">The name of the variable.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhVariableGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Env = "",
    string Jq = "",
    string Json = "",
    string Org = "",
    string Template = "",
    string Repo = "",
    string VariableName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhVariableGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhVariableGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("variable", "get");
        cmd = cmd.AddArgs(Env.ToArgs("--env", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Org.ToArgs("--org", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(VariableName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get a variable on one of the following levels:.", ShortName, "variable", "get");
}

/// <summary>
/// List variables on one of the following levels:.
/// <br/><a href="https://cli.github.com/manual/gh_variable_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Env">List variables for an environment</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Org">List variables for an organization</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhVariableList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Env = "",
    string Jq = "",
    string Json = "",
    string Org = "",
    string Template = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhVariableList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhVariableList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("variable", "list");
        cmd = cmd.AddArgs(Env.ToArgs("--env", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Org.ToArgs("--org", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List variables on one of the following levels:.", ShortName, "variable", "list");
}

/// <summary>
/// Set a value for a variable on one of the following levels:.
/// <br/><a href="https://cli.github.com/manual/gh_variable_set">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Repos">List of repositories that can access an organization variable</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Body">The value for the variable (reads from standard input if not specified)</param>
/// <param name="Env">Set deployment environment variable</param>
/// <param name="EnvFile">Load variable names and values from a dotenv-formatted file</param>
/// <param name="Org">Set organization variable</param>
/// <param name="Visibility">Set visibility for an organization variable: {all|private|selected} (default "private")</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="VariableName">The name of the variable.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhVariableSet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Repos,
    string Body = "",
    string Env = "",
    string EnvFile = "",
    string Org = "",
    string Visibility = "",
    string Repo = "",
    string VariableName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhVariableSet(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhVariableSet()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("variable", "set");
        cmd = cmd.AddArgs(Repos.ToArgs("--repos", ""));
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddArgs(Env.ToArgs("--env", ""));
        cmd = cmd.AddArgs(EnvFile.ToArgs("--env-file", ""));
        cmd = cmd.AddArgs(Org.ToArgs("--org", ""));
        cmd = cmd.AddArgs(Visibility.ToArgs("--visibility", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(VariableName.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Set a value for a variable on one of the following levels:.", ShortName, "variable", "set");
}

/// <summary>
/// Disable a workflow, preventing it from running or showing up when listing workflows.
/// <br/><a href="https://cli.github.com/manual/gh_workflow_disable">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="WorkflowId">The workflow ID or name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhWorkflowDisable(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string WorkflowId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhWorkflowDisable(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhWorkflowDisable()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("workflow", "disable");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(WorkflowId.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Disable a workflow, preventing it from running or showing up when listing workflows.", ShortName, "workflow", "disable");
}

/// <summary>
/// Enable a workflow, allowing it to be run and show up when listing workflows.
/// <br/><a href="https://cli.github.com/manual/gh_workflow_enable">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="WorkflowId">The workflow ID or name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhWorkflowEnable(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string WorkflowId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhWorkflowEnable(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhWorkflowEnable()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("workflow", "enable");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddNotEmptyArgs(WorkflowId.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Enable a workflow, allowing it to be run and show up when listing workflows.", ShortName, "workflow", "enable");
}

/// <summary>
/// List workflow files, hiding disabled workflows by default.
/// <br/><a href="https://cli.github.com/manual/gh_workflow_list">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Include disabled workflows</param>
/// <param name="Jq">Filter JSON output using a jq expression</param>
/// <param name="Json">Output JSON with the specified fields</param>
/// <param name="Limit">Maximum number of workflows to fetch (default 50)</param>
/// <param name="Template">Format JSON output using a Go template; see "gh help formatting"</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhWorkflowList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    string Jq = "",
    string Json = "",
    int? Limit = null,
    string Template = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhWorkflowList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhWorkflowList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("workflow", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Json.ToArgs("--json", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All)
        );

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List workflow files, hiding disabled workflows by default.", ShortName, "workflow", "list");
}

/// <summary>
/// Create a `workflow_dispatch` event for a given workflow.
/// <br/><a href="https://cli.github.com/manual/gh_workflow_run">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Field">Add a string parameter in key=value format, respecting @ syntax (see "gh help api").</param>
/// <param name="Json">Read workflow inputs as JSON via STDIN</param>
/// <param name="RawField">Add a string parameter in key=value format</param>
/// <param name="Ref">Branch or tag name which contains the version of the workflow file you'd like to run</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="WorkflowId">The workflow ID or name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhWorkflowRun(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Field = "",
    bool? Json = null,
    string RawField = "",
    string Ref = "",
    string Repo = "",
    string WorkflowId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhWorkflowRun(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhWorkflowRun()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("workflow", "run");
        cmd = cmd.AddArgs(Field.ToArgs("--field", ""));
        cmd = cmd.AddArgs(RawField.ToArgs("--raw-field", ""));
        cmd = cmd.AddArgs(Ref.ToArgs("--ref", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--json", Json)
        );
        cmd = cmd.AddNotEmptyArgs(WorkflowId.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a `workflow_dispatch` event for a given workflow.", ShortName, "workflow", "run");
}

/// <summary>
/// View the summary of a workflow.
/// <br/><a href="https://cli.github.com/manual/gh_workflow_view">GitHub CLI manual</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They follow the options, so the arguments that are not modelled explicitly, and the <c>--</c> separator before the flags of a nested tool, can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Ref">The branch or tag name which contains the version of the workflow file you'd like to view</param>
/// <param name="Web">Open workflow in the browser</param>
/// <param name="Yaml">View the workflow yaml file</param>
/// <param name="Repo">Select another repository using the [HOST/]OWNER/REPO format</param>
/// <param name="WorkflowId">The workflow ID, name or file name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GhWorkflowView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Ref = "",
    bool? Web = null,
    bool? Yaml = null,
    string Repo = "",
    string WorkflowId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GhWorkflowView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GhWorkflowView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("workflow", "view");
        cmd = cmd.AddArgs(Ref.ToArgs("--ref", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--web", Web),
            ("--yaml", Yaml)
        );
        cmd = cmd.AddNotEmptyArgs(WorkflowId.ToArg());

        // The arguments that are not modelled explicitly, including the "--" separator.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "gh" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View the summary of a workflow.", ShortName, "workflow", "view");
}
