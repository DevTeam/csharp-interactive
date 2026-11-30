// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace HostApi;
using Internal.GitLab;

/// <summary>
/// Run any GitLab CLI command.
/// <p>
/// The <c>glab</c> command is the GitLab CLI. The command and its arguments are passed in <c>Args</c>, so any command that has no typed command line, for example <c>new GitLab("repo", "clone", "group/project")</c>, runs through this command line.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLab(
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
    public GitLab(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLab()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run any GitLab CLI command.", ShortName);
}

/// <summary>
/// Create, list, and delete aliases.
/// <p>
/// Create, list, and delete aliases.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/alias">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabAlias(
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
    public GitLabAlias(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabAlias()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("alias");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create, list, and delete aliases.", ShortName, "alias");
}

/// <summary>
/// Delete an alias.
/// <p>
/// Delete an alias.
/// </p>
/// Usage: glab alias delete &lt;alias name&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/alias/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AliasName">The &lt;c&gt;alias name&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabAliasDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string AliasName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabAliasDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabAliasDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("alias", "delete");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(AliasName.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete an alias.", ShortName, "alias", "delete");
}

/// <summary>
/// List aliases.
/// <p>
/// List aliases.
/// </p>
/// Usage: glab alias list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/alias/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabAliasList(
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
    public GitLabAliasList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabAliasList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("alias", "list");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List aliases.", ShortName, "alias", "list");
}

/// <summary>
/// Set an alias for a longer command.
/// <p>
/// Set an alias for a longer command.
/// </p>
/// Usage: glab alias set &lt;alias name&gt; '&lt;command&gt;' [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/alias/set">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Shell">Declare an alias to be passed through a shell interpreter.</param>
/// <param name="AliasName">The &lt;c&gt;alias name&lt;/c&gt; argument.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabAliasSet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Shell = null,
    string AliasName = "",
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabAliasSet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabAliasSet()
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
            ("--shell", Shell)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(AliasName.ToArg());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Set an alias for a longer command.", ShortName, "alias", "set");
}

/// <summary>
/// Make an authenticated request to the GitLab API.
/// <p>
/// Make an authenticated request to the GitLab API.
/// </p>
/// Usage: glab api &lt;endpoint&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/api">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Field">Add a parameter of inferred type. Using this flag changes the default HTTP method to POST.</param>
/// <param name="Form">Add a multipart form field. To upload a file, prefix the value with @ followed by the file path. To read from standard input, use @- (at most once). Using this flag changes the default HTTP method to POST.</param>
/// <param name="Header">Add an additional HTTP request header.</param>
/// <param name="Placeholder">Define a custom placeholder in &lt;name&gt;=&lt;value&gt; format, expanded from :&lt;name&gt;. Repeat the flag to define more than one.</param>
/// <param name="RawField">Add a string parameter.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Hostname">The GitLab hostname for the request. Defaults to gitlab.com, or the authenticated host in the current Git directory.</param>
/// <param name="Include">Include HTTP response headers in the output.</param>
/// <param name="Input">The file to use as the body for the HTTP request. Sent as 'application/json' unless you set another 'Content-Type' with --header.</param>
/// <param name="Method">The HTTP method for the request. (default 'GET')</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Paginate">Make additional HTTP requests to fetch all pages of results.</param>
/// <param name="Silent">Do not print the response body.</param>
/// <param name="Endpoint">The &lt;c&gt;endpoint&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabApi(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Field,
    IEnumerable<string> Form,
    IEnumerable<string> Header,
    IEnumerable<string> Placeholder,
    IEnumerable<string> RawField,
    string Hostname = "",
    bool? Include = null,
    string Input = "",
    string Method = "",
    string Output = "",
    bool? Paginate = null,
    bool? Silent = null,
    string Endpoint = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabApi(params string[] args)
        : this(args, [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabApi()
        : this([], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("api");
        cmd = cmd.AddArgs(Field.ToArgs("--field", ""));
        cmd = cmd.AddArgs(Form.ToArgs("--form", ""));
        cmd = cmd.AddArgs(Header.ToArgs("--header", ""));
        cmd = cmd.AddArgs(Placeholder.ToArgs("--placeholder", ""));
        cmd = cmd.AddArgs(RawField.ToArgs("--raw-field", ""));
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddArgs(Input.ToArgs("--input", ""));
        cmd = cmd.AddArgs(Method.ToArgs("--method", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddBooleanArgs(
            ("--include", Include),
            ("--paginate", Paginate),
            ("--silent", Silent)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Endpoint.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Make an authenticated request to the GitLab API.", ShortName, "api");
}

/// <summary>
/// Authenticate with GitLab Artifact Registry. (EXPERIMENTAL)
/// <p>
/// Authenticate with GitLab Artifact Registry. (EXPERIMENTAL)
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/artifact-registry">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabArtifactRegistry(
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
    public GitLabArtifactRegistry(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabArtifactRegistry()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("artifact-registry");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Authenticate with GitLab Artifact Registry. (EXPERIMENTAL)", ShortName, "artifact-registry");
}

/// <summary>
/// Get a short-lived access token for the GitLab Artifact Registry. (EXPERIMENTAL)
/// <p>
/// Get a short-lived access token for the GitLab Artifact Registry. (EXPERIMENTAL)
/// </p>
/// Usage: glab artifact-registry get-token [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/artifact-registry/get-token">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Duration">How long the token should remain valid. Must be between 1s and 12h0m0s. (default 15m0s)</param>
/// <param name="Hostname">The GitLab hostname for the request. Defaults to gitlab.com, or the authenticated host in the current Git directory.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabArtifactRegistryGetToken(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    int? Duration = null,
    string Hostname = "",
    string Jq = "",
    string Output = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabArtifactRegistryGetToken(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabArtifactRegistryGetToken()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("artifact-registry", "get-token");
        cmd = cmd.AddArgs(Duration.ToArgs("--duration", ""));
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get a short-lived access token for the GitLab Artifact Registry. (EXPERIMENTAL)", ShortName, "artifact-registry", "get-token");
}

/// <summary>
/// Authenticate a package manager against the GitLab Artifact Registry. (EXPERIMENTAL)
/// <p>
/// Authenticate a package manager against the GitLab Artifact Registry. (EXPERIMENTAL)
/// </p>
/// Usage: glab artifact-registry login [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/artifact-registry/login">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ConfigFile">File to write (Maven/sbt only). Defaults to ~/.m2/settings.xml for --maven and the sbt 1.x and 2.x global bases for --sbt, where it replaces every file --sbt writes.</param>
/// <param name="Docker">Configure Docker to authenticate against the registry. Writes to $DOCKER_CONFIG, or ~/.docker when it is unset.</param>
/// <param name="Duration">How long the token should remain valid. Must be between 1s and 12h0m0s. (default 15m0s)</param>
/// <param name="Gradle">Configure Gradle to authenticate against the registry. Writes to ~/.gradle/gradle.properties.</param>
/// <param name="Hostname">The GitLab hostname for the request. Defaults to gitlab.com, or the authenticated host in the current Git directory.</param>
/// <param name="Maven">Configure Maven to authenticate against the registry. Writes to ~/.m2/settings.xml.</param>
/// <param name="Npm">Configure npm to authenticate against the registry. Writes to ~/.npmrc.</param>
/// <param name="Registry">Registry to authenticate against. For --docker, a bare hostname; for others, typically a URL.</param>
/// <param name="RegistryAlias">Alias/ID to register the registry under (Maven/Gradle only). Defaults to a name derived from --registry.</param>
/// <param name="Sbt">Configure sbt to authenticate against the registry. Writes credentials.sbt to the sbt 1.x and 2.x global bases.</param>
/// <param name="Yarn">Configure Yarn 2 or later to authenticate against the registry. Writes to ~/.yarnrc.yml. For Yarn 1, use --npm.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabArtifactRegistryLogin(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ConfigFile = "",
    bool? Docker = null,
    int? Duration = null,
    bool? Gradle = null,
    string Hostname = "",
    bool? Maven = null,
    bool? Npm = null,
    string Registry = "",
    string RegistryAlias = "",
    bool? Sbt = null,
    bool? Yarn = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabArtifactRegistryLogin(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabArtifactRegistryLogin()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("artifact-registry", "login");
        cmd = cmd.AddArgs(ConfigFile.ToArgs("--config-file", ""));
        cmd = cmd.AddArgs(Duration.ToArgs("--duration", ""));
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddArgs(Registry.ToArgs("--registry", ""));
        cmd = cmd.AddArgs(RegistryAlias.ToArgs("--registry-alias", ""));
        cmd = cmd.AddBooleanArgs(
            ("--docker", Docker),
            ("--gradle", Gradle),
            ("--maven", Maven),
            ("--npm", Npm),
            ("--sbt", Sbt),
            ("--yarn", Yarn)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Authenticate a package manager against the GitLab Artifact Registry. (EXPERIMENTAL)", ShortName, "artifact-registry", "login");
}

/// <summary>
/// Check your access to the GitLab Artifact Registry. (EXPERIMENTAL)
/// <p>
/// Check your access to the GitLab Artifact Registry. (EXPERIMENTAL)
/// </p>
/// Usage: glab artifact-registry status [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/artifact-registry/status">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Hostname">The GitLab hostname for the request. Defaults to gitlab.com, or the authenticated host in the current Git directory.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabArtifactRegistryStatus(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Hostname = "",
    string Jq = "",
    string Output = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabArtifactRegistryStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabArtifactRegistryStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("artifact-registry", "status");
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Check your access to the GitLab Artifact Registry. (EXPERIMENTAL)", ShortName, "artifact-registry", "status");
}

/// <summary>
/// Manage software attestations. (EXPERIMENTAL)
/// <p>
/// Manage software attestations. (EXPERIMENTAL)
/// </p>
/// Usage: glab attestation verify gitlab-org/gitlab filename.txt
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/attestation">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabAttestation(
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
    public GitLabAttestation(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabAttestation()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("attestation");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage software attestations. (EXPERIMENTAL)", ShortName, "attestation");
}

/// <summary>
/// Verify the provenance of a specific artifact or file. (EXPERIMENTAL)
/// <p>
/// Verify the provenance of a specific artifact or file. (EXPERIMENTAL)
/// </p>
/// Usage: glab attestation verify &lt;project-id&gt; &lt;artifact-path&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/attestation/verify">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectId">The &lt;c&gt;project-id&lt;/c&gt; argument.</param>
/// <param name="ArtifactPath">The &lt;c&gt;artifact-path&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabAttestationVerify(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectId = "",
    string ArtifactPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabAttestationVerify(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabAttestationVerify()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("attestation", "verify");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(ProjectId.ToArg());
        cmd = cmd.AddNotEmptyArgs(ArtifactPath.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Verify the provenance of a specific artifact or file. (EXPERIMENTAL)", ShortName, "attestation", "verify");
}

/// <summary>
/// Manage authentication for glab.
/// <p>
/// Manage authentication for glab.
/// </p>
/// Usage: glab can authenticate with a personal access token, an OAuth token from
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/auth">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabAuth(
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
    public GitLabAuth(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabAuth()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("auth");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage authentication for glab.", ShortName, "auth");
}

/// <summary>
/// Register glab as a Docker credential helper.
/// <p>
/// Register glab as a Docker credential helper.
/// </p>
/// Usage: glab auth configure-docker [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/auth/configure-docker">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabAuthConfigureDocker(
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
    public GitLabAuthConfigureDocker(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabAuthConfigureDocker()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("auth", "configure-docker");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Register glab as a Docker credential helper.", ShortName, "auth", "configure-docker");
}

/// <summary>
/// A Docker credential helper for GitLab container and artifact registries.
/// <p>
/// A Docker credential helper for GitLab container and artifact registries.
/// </p>
/// Usage: glab auth docker-helper [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/auth/docker-helper">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabAuthDockerHelper(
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
    public GitLabAuthDockerHelper(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabAuthDockerHelper()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("auth", "docker-helper");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("A Docker credential helper for GitLab container and artifact registries.", ShortName, "auth", "docker-helper");
}

/// <summary>
/// Generate a DPoP (demonstrating-proof-of-possession) proof JWT. (EXPERIMENTAL)
/// <p>
/// Generate a DPoP (demonstrating-proof-of-possession) proof JWT. (EXPERIMENTAL)
/// </p>
/// Usage: glab signs the JWT with your SSH private key. The JWT remains valid for five
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/auth/dpop-gen">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Hostname">The GitLab hostname for the request. Defaults to gitlab.com, or the authenticated host in the current Git directory.</param>
/// <param name="Pat">Personal access token (PAT) to generate a DPoP proof for. Defaults to the token set with 'glab auth login'.</param>
/// <param name="PrivateKey">Location of the private SSH key on the local system.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabAuthDpopGen(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Hostname = "",
    string Pat = "",
    string PrivateKey = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabAuthDpopGen(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabAuthDpopGen()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("auth", "dpop-gen");
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddArgs(Pat.ToArgs("--pat", ""));
        cmd = cmd.AddArgs(PrivateKey.ToArgs("--private-key", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Generate a DPoP (demonstrating-proof-of-possession) proof JWT. (EXPERIMENTAL)", ShortName, "auth", "dpop-gen");
}

/// <summary>
/// Authenticate with a GitLab instance.
/// <p>
/// Authenticate with a GitLab instance.
/// </p>
/// Usage: glab uses outside a Git repository. glab does this automatically when the
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/auth/login">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ApiHost">Hostname for the API endpoint, if different from --hostname. Accepts a hostname or hostname:port. Also skips the API hostname prompt in interactive mode.</param>
/// <param name="ApiProtocol">API protocol. Options: https, http.</param>
/// <param name="ContainerRegistryDomains">Container registry and image dependency proxy domains, comma-separated.</param>
/// <param name="Device">Use the OAuth 2.0 device authorization flow. Useful for headless environments where a local browser is not available. Requires GitLab 17.9 or later.</param>
/// <param name="GitProtocol">Git protocol. Options: ssh, https, http.</param>
/// <param name="Hostname">The GitLab hostname for the request. Defaults to gitlab.com, or the authenticated host in the current Git directory.</param>
/// <param name="InsecureStorage">Store the token as plaintext in the configuration file instead of the operating system's keyring.</param>
/// <param name="JobToken">CI job token.</param>
/// <param name="SetupGitCredentialHelper">Configure glab as the Git credential helper for this host without prompting. Use this in non-interactive runs, such as CI/CD jobs.</param>
/// <param name="SshHostname">SSH hostname for instances with a different SSH endpoint. A port is not required; Git uses the port from the remote URL. Also skips the SSH hostname prompt in interactive mode.</param>
/// <param name="Stdin">Read the token from standard input.</param>
/// <param name="Token">Your GitLab access token.</param>
/// <param name="Web">Skip the login type prompt and use web/OAuth login.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabAuthLogin(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ApiHost = "",
    string ApiProtocol = "",
    string ContainerRegistryDomains = "",
    bool? Device = null,
    string GitProtocol = "",
    string Hostname = "",
    bool? InsecureStorage = null,
    string JobToken = "",
    bool? SetupGitCredentialHelper = null,
    string SshHostname = "",
    bool? Stdin = null,
    string Token = "",
    bool? Web = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabAuthLogin(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabAuthLogin()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("auth", "login");
        cmd = cmd.AddArgs(ApiHost.ToArgs("--api-host", ""));
        cmd = cmd.AddArgs(ApiProtocol.ToArgs("--api-protocol", ""));
        cmd = cmd.AddArgs(ContainerRegistryDomains.ToArgs("--container-registry-domains", ""));
        cmd = cmd.AddArgs(GitProtocol.ToArgs("--git-protocol", ""));
        cmd = cmd.AddArgs(Hostname.ToArgs("--hostname", ""));
        cmd = cmd.AddArgs(JobToken.ToArgs("--job-token", ""));
        cmd = cmd.AddArgs(SshHostname.ToArgs("--ssh-hostname", ""));
        cmd = cmd.AddArgs(Token.ToArgs("--token", ""));
        cmd = cmd.AddBooleanArgs(
            ("--device", Device),
            ("--insecure-storage", InsecureStorage),
            ("--setup-git-credential-helper", SetupGitCredentialHelper),
            ("--stdin", Stdin),
            ("--web", Web)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Authenticate with a GitLab instance.", ShortName, "auth", "login");
}

/// <summary>
/// Log out from a GitLab instance.
/// <p>
/// Log out from a GitLab instance.
/// </p>
/// Usage: glab auth logout [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/auth/logout">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Hostname">The GitLab hostname for the request. Defaults to gitlab.com, or the authenticated host in the current Git directory.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabAuthLogout(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Hostname = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabAuthLogout(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabAuthLogout()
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
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Log out from a GitLab instance.", ShortName, "auth", "logout");
}

/// <summary>
/// View authentication status.
/// <p>
/// View authentication status.
/// </p>
/// Usage: glab auth status [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/auth/status">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Check the authentication status of all configured instances.</param>
/// <param name="Hostname">The GitLab hostname for the request. Defaults to gitlab.com, or the authenticated host in the current Git directory.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="ShowToken">Display the authentication token.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabAuthStatus(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    string Hostname = "",
    string Jq = "",
    string Output = "",
    bool? ShowToken = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabAuthStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabAuthStatus()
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
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--show-token", ShowToken)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View authentication status.", ShortName, "auth", "status");
}

/// <summary>
/// Generate changelogs from your project's commit history.
/// <p>
/// Generate changelogs from your project's commit history.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/changelog">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabChangelog(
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
    public GitLabChangelog(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabChangelog()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("changelog");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Generate changelogs from your project's commit history.", ShortName, "changelog");
}

/// <summary>
/// Generate a changelog for the current project.
/// <p>
/// Generate a changelog for the current project.
/// </p>
/// Usage: glab excludes the `--from` commit from the range and includes
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/changelog/generate">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ConfigFile">File to write (Maven/sbt only). Defaults to ~/.m2/settings.xml for --maven and the sbt 1.x and 2.x global bases for --sbt, where it replaces every file --sbt writes.</param>
/// <param name="Date">Date and time of the release, in ISO 8601 format (2016-03-11T03:45:40Z). Defaults to the current time.</param>
/// <param name="From">Start of the range of commits to use when generating the changelog, as a SHA. This commit is not included in the range.</param>
/// <param name="To">End of the range of commits to use when generating the changelog, as a SHA. This commit is included in the range. Defaults to the HEAD of the project's default branch.</param>
/// <param name="Trailer">The Git trailer to use to include commits. Defaults to 'Changelog'.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabChangelogGenerate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ConfigFile = "",
    string Date = "",
    string From = "",
    string To = "",
    string Trailer = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabChangelogGenerate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabChangelogGenerate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("changelog", "generate");
        cmd = cmd.AddArgs(ConfigFile.ToArgs("--config-file", ""));
        cmd = cmd.AddArgs(Date.ToArgs("--date", ""));
        cmd = cmd.AddArgs(From.ToArgs("--from", ""));
        cmd = cmd.AddArgs(To.ToArgs("--to", ""));
        cmd = cmd.AddArgs(Trailer.ToArgs("--trailer", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Generate a changelog for the current project.", ShortName, "changelog", "generate");
}

/// <summary>
/// Check for the latest glab version.
/// <p>
/// Check for the latest glab version.
/// </p>
/// Usage: glab check-update [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/check-update">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCheckUpdate(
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
    public GitLabCheckUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCheckUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("check-update");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Check for the latest glab version.", ShortName, "check-update");
}

/// <summary>
/// Work with GitLab CI/CD pipelines and jobs.
/// <p>
/// Work with GitLab CI/CD pipelines and jobs.
/// </p>
/// Usage: glab ci &lt;command&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ci">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCi(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabCi(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCi()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ci");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Work with GitLab CI/CD pipelines and jobs.", ShortName, "ci");
}

/// <summary>
/// The glab ci artifact command.
/// <p>
/// The glab ci artifact command.
/// </p>
/// Usage: glab ci artifact &lt;refName&gt; &lt;jobName&gt; [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ci/artifact">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Path">Path to download the artifact files. (default './')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="RefName">The &lt;c&gt;refName&lt;/c&gt; argument.</param>
/// <param name="JobName">The &lt;c&gt;jobName&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCiArtifact(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Path = "",
    string Repo = "",
    string RefName = "",
    string JobName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabCiArtifact(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCiArtifact()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ci", "artifact");
        cmd = cmd.AddArgs(Path.ToArgs("--path", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(RefName.ToArg());
        cmd = cmd.AddNotEmptyArgs(JobName.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab ci artifact command.", ShortName, "ci", "artifact");
}

/// <summary>
/// Cancel a running pipeline or job.
/// <p>
/// Cancel a running pipeline or job.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ci/cancel">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCiCancel(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabCiCancel(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCiCancel()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ci", "cancel");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Cancel a running pipeline or job.", ShortName, "ci", "cancel");
}

/// <summary>
/// View and inspect GitLab CI/CD configuration.
/// <p>
/// View and inspect GitLab CI/CD configuration.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ci/config">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCiConfig(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabCiConfig(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCiConfig()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ci", "config");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View and inspect GitLab CI/CD configuration.", ShortName, "ci", "config");
}

/// <summary>
/// Delete CI/CD pipelines.
/// <p>
/// Delete CI/CD pipelines.
/// </p>
/// Usage: glab ci delete &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ci/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DryRun">Simulate process, but do not delete anything.</param>
/// <param name="OlderThan">Filter pipelines older than the given duration. Valid units: h, m, s, ms, us, ns.</param>
/// <param name="Page">Page number.</param>
/// <param name="Paginate">Make additional HTTP requests to fetch all pages of results.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Source">Filter pipelines by source: api, chat, external, external_pull_request_event, merge_request_event, ondemand_dast_scan, ondemand_dast_validation, parent_pipeline, pipeline, push, schedule, security_orchestration_policy, trigger, web, webide.</param>
/// <param name="Status">Delete pipelines by status: running, pending, success, failed, canceled, skipped, created, manual.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCiDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? DryRun = null,
    int? OlderThan = null,
    int? Page = null,
    bool? Paginate = null,
    int? PerPage = null,
    string Source = "",
    string Status = "",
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
    public GitLabCiDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCiDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ci", "delete");
        cmd = cmd.AddArgs(OlderThan.ToArgs("--older-than", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Source.ToArgs("--source", ""));
        cmd = cmd.AddArgs(Status.ToArgs("--status", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--paginate", Paginate)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete CI/CD pipelines.", ShortName, "ci", "delete");
}

/// <summary>
/// Get the details of a CI/CD pipeline.
/// <p>
/// Get the details of a CI/CD pipeline.
/// </p>
/// Usage: glab ci get [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ci/get">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Branch">Get the pipeline for a branch. Defaults to the current branch.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="MergeRequest">Show the pipeline for the given merge request &lt;iid&gt;.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="PipelineId">Get the pipeline with the given &lt;id&gt;.</param>
/// <param name="Status">Delete pipelines by status: running, pending, success, failed, canceled, skipped, created, manual.</param>
/// <param name="WithJobDetails">Show extended job information.</param>
/// <param name="WithVariables">Show variables in pipeline. Requires the Maintainer role.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCiGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Branch = "",
    string Jq = "",
    int? MergeRequest = null,
    string Output = "",
    int? PipelineId = null,
    string Status = "",
    bool? WithJobDetails = null,
    bool? WithVariables = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabCiGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCiGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ci", "get");
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(MergeRequest.ToArgs("--merge-request", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(PipelineId.ToArgs("--pipeline-id", ""));
        cmd = cmd.AddArgs(Status.ToArgs("--status", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--with-job-details", WithJobDetails),
            ("--with-variables", WithVariables)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get the details of a CI/CD pipeline.", ShortName, "ci", "get");
}

/// <summary>
/// Check if your `.gitlab-ci.yml` file is valid.
/// <p>
/// Check if your `.gitlab-ci.yml` file is valid.
/// </p>
/// Usage: glab ci lint [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ci/lint">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DryRun">Simulate process, but do not delete anything.</param>
/// <param name="IncludeJobs">Include the list of jobs that would exist in a static check or pipeline simulation.</param>
/// <param name="Ref">When '--dry-run' is true, sets the branch or tag context for validating the CI/CD YAML configuration.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCiLint(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? DryRun = null,
    bool? IncludeJobs = null,
    string Ref = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabCiLint(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCiLint()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ci", "lint");
        cmd = cmd.AddArgs(Ref.ToArgs("--ref", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--include-jobs", IncludeJobs)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Check if your `.gitlab-ci.yml` file is valid.", ShortName, "ci", "lint");
}

/// <summary>
/// List CI/CD pipelines.
/// <p>
/// List CI/CD pipelines.
/// </p>
/// Usage: glab ci list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ci/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Name">Return only pipelines with the given name.</param>
/// <param name="Order">Order pipelines by this field. Options: id, status, ref, updated_at, user_id. (default 'id')</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Ref">When '--dry-run' is true, sets the branch or tag context for validating the CI/CD YAML configuration.</param>
/// <param name="Scope">Return only pipelines with the given scope. Options: running, pending, finished, branches, tags.</param>
/// <param name="Sha">Return only pipelines with the given SHA.</param>
/// <param name="Sort">Sort direction for '--order': asc or desc. (default 'desc')</param>
/// <param name="Source">Filter pipelines by source: api, chat, external, external_pull_request_event, merge_request_event, ondemand_dast_scan, ondemand_dast_validation, parent_pipeline, pipeline, push, schedule, security_orchestration_policy, trigger, web, webide.</param>
/// <param name="Status">Delete pipelines by status: running, pending, success, failed, canceled, skipped, created, manual.</param>
/// <param name="UpdatedAfter">Return only pipelines updated after the specified date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="UpdatedBefore">Return only pipelines updated before the specified date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="Username">Return only pipelines triggered by the given username.</param>
/// <param name="YamlErrors">Return only pipelines with invalid configurations.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCiList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Name = "",
    string Order = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string Ref = "",
    string Scope = "",
    string Sha = "",
    string Sort = "",
    string Source = "",
    string Status = "",
    string UpdatedAfter = "",
    string UpdatedBefore = "",
    string Username = "",
    bool? YamlErrors = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabCiList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCiList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ci", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Ref.ToArgs("--ref", ""));
        cmd = cmd.AddArgs(Scope.ToArgs("--scope", ""));
        cmd = cmd.AddArgs(Sha.ToArgs("--sha", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(Source.ToArgs("--source", ""));
        cmd = cmd.AddArgs(Status.ToArgs("--status", ""));
        cmd = cmd.AddArgs(UpdatedAfter.ToArgs("--updated-after", ""));
        cmd = cmd.AddArgs(UpdatedBefore.ToArgs("--updated-before", ""));
        cmd = cmd.AddArgs(Username.ToArgs("--username", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yaml-errors", YamlErrors)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List CI/CD pipelines.", ShortName, "ci", "list");
}

/// <summary>
/// Retry a CI/CD job.
/// <p>
/// Retry a CI/CD job.
/// </p>
/// Usage: glab ci retry [&lt;job-id | job-name&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ci/retry">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Branch">Get the pipeline for a branch. Defaults to the current branch.</param>
/// <param name="PipelineId">Get the pipeline with the given &lt;id&gt;.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="JobId">The &lt;c&gt;job-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCiRetry(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Branch = "",
    int? PipelineId = null,
    string Repo = "",
    string JobId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabCiRetry(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCiRetry()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ci", "retry");
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(PipelineId.ToArgs("--pipeline-id", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(JobId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Retry a CI/CD job.", ShortName, "ci", "retry");
}

/// <summary>
/// Create a new CI/CD pipeline.
/// <p>
/// Create a new CI/CD pipeline.
/// </p>
/// Usage: glab ci run [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ci/run">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Variables">Pass variables to pipeline in the format &lt;key&gt;:&lt;value&gt;. Multiple variables can be comma-separated or specified by repeating the flag.</param>
/// <param name="VariablesEnv">Pass variables to the pipeline in the format &lt;key&gt;:&lt;value&gt;. Cannot be used for MR pipelines.</param>
/// <param name="VariablesFile">Pass file contents as a file variable to the pipeline in the format &lt;key&gt;:&lt;filename&gt;. Cannot be used for MR pipelines.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Branch">Get the pipeline for a branch. Defaults to the current branch.</param>
/// <param name="Input">The file to use as the body for the HTTP request. Sent as 'application/json' unless you set another 'Content-Type' with --header.</param>
/// <param name="Mr">Run merge request pipeline instead of branch pipeline.</param>
/// <param name="VariablesFrom">JSON file with variables for pipeline execution. Expects array of hashes, each with at least 'key' and 'value'. Cannot be used for MR pipelines.</param>
/// <param name="Web">Skip the login type prompt and use web/OAuth login.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCiRun(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Variables,
    IEnumerable<string> VariablesEnv,
    IEnumerable<string> VariablesFile,
    string Branch = "",
    string Input = "",
    bool? Mr = null,
    string VariablesFrom = "",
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
    public GitLabCiRun(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCiRun()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ci", "run");
        cmd = cmd.AddArgs(Variables.ToArgs("--variables", ""));
        cmd = cmd.AddArgs(VariablesEnv.ToArgs("--variables-env", ""));
        cmd = cmd.AddArgs(VariablesFile.ToArgs("--variables-file", ""));
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Input.ToArgs("--input", ""));
        cmd = cmd.AddArgs(VariablesFrom.ToArgs("--variables-from", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--mr", Mr),
            ("--web", Web)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new CI/CD pipeline.", ShortName, "ci", "run");
}

/// <summary>
/// Run a CI/CD pipeline trigger.
/// <p>
/// Run a CI/CD pipeline trigger.
/// </p>
/// Usage: glab ci run-trig [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ci/run-trig">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Variables">Pass variables to pipeline in the format &lt;key&gt;:&lt;value&gt;. Multiple variables can be comma-separated or specified by repeating the flag.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Branch">Get the pipeline for a branch. Defaults to the current branch.</param>
/// <param name="Input">The file to use as the body for the HTTP request. Sent as 'application/json' unless you set another 'Content-Type' with --header.</param>
/// <param name="Token">Your GitLab access token.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCiRunTrig(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Variables,
    string Branch = "",
    string Input = "",
    string Token = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabCiRunTrig(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCiRunTrig()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ci", "run-trig");
        cmd = cmd.AddArgs(Variables.ToArgs("--variables", ""));
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Input.ToArgs("--input", ""));
        cmd = cmd.AddArgs(Token.ToArgs("--token", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run a CI/CD pipeline trigger.", ShortName, "ci", "run-trig");
}

/// <summary>
/// View CI/CD pipeline status.
/// <p>
/// View CI/CD pipeline status.
/// </p>
/// Usage: glab ci status [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ci/status">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Branch">Get the pipeline for a branch. Defaults to the current branch.</param>
/// <param name="Compact">Show status in compact format.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Live">Show status in real time until the pipeline ends.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Wait">Wait to return until the pipeline is finished, and provide output without a prompt.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCiStatus(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Branch = "",
    bool? Compact = null,
    string Jq = "",
    bool? Live = null,
    string Output = "",
    bool? Wait = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabCiStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCiStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ci", "status");
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--compact", Compact),
            ("--live", Live),
            ("--wait", Wait)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View CI/CD pipeline status.", ShortName, "ci", "status");
}

/// <summary>
/// Trace a CI/CD job log in real time.
/// <p>
/// Trace a CI/CD job log in real time.
/// </p>
/// Usage: glab ci trace [&lt;job-id&gt;|&lt;job-name&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ci/trace">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Branch">Get the pipeline for a branch. Defaults to the current branch.</param>
/// <param name="PipelineId">Get the pipeline with the given &lt;id&gt;.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="JobId">The &lt;c&gt;job-id&lt;/c&gt; argument.</param>
/// <param name="JobName">The &lt;c&gt;job-name&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCiTrace(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Branch = "",
    int? PipelineId = null,
    string Repo = "",
    string JobId = "",
    string JobName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabCiTrace(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCiTrace()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ci", "trace");
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(PipelineId.ToArgs("--pipeline-id", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(JobId.ToArg());
        cmd = cmd.AddNotEmptyArgs(JobName.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Trace a CI/CD job log in real time.", ShortName, "ci", "trace");
}

/// <summary>
/// Trigger a manual CI/CD job.
/// <p>
/// Trigger a manual CI/CD job.
/// </p>
/// Usage: glab ci trigger [&lt;job-id | job-name&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ci/trigger">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Branch">Get the pipeline for a branch. Defaults to the current branch.</param>
/// <param name="PipelineId">Get the pipeline with the given &lt;id&gt;.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="JobId">The &lt;c&gt;job-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCiTrigger(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Branch = "",
    int? PipelineId = null,
    string Repo = "",
    string JobId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabCiTrigger(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCiTrigger()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ci", "trigger");
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(PipelineId.ToArgs("--pipeline-id", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(JobId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Trigger a manual CI/CD job.", ShortName, "ci", "trigger");
}

/// <summary>
/// View, run, retry, and cancel CI/CD pipeline jobs.
/// <p>
/// View, run, retry, and cancel CI/CD pipeline jobs.
/// </p>
/// Usage: glab ci view [&lt;branch | tag&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ci/view">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Branch">Get the pipeline for a branch. Defaults to the current branch.</param>
/// <param name="Pipelineid">Check pipeline status for a specific pipeline ID.</param>
/// <param name="Web">Skip the login type prompt and use web/OAuth login.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Branch2">The &lt;c&gt;branch&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCiView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Branch = "",
    int? Pipelineid = null,
    bool? Web = null,
    string Repo = "",
    string Branch2 = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabCiView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCiView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ci", "view");
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Pipelineid.ToArgs("--pipelineid", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--web", Web)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Branch2.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View, run, retry, and cancel CI/CD pipeline jobs.", ShortName, "ci", "view");
}

/// <summary>
/// Manage GitLab Agents for Kubernetes and their clusters.
/// <p>
/// Manage GitLab Agents for Kubernetes and their clusters.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/cluster">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCluster(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabCluster(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCluster()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("cluster");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage GitLab Agents for Kubernetes and their clusters.", ShortName, "cluster");
}

/// <summary>
/// Manage GitLab Agents for Kubernetes.
/// <p>
/// Manage GitLab Agents for Kubernetes.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/cluster/agent">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabClusterAgent(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabClusterAgent(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabClusterAgent()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("cluster", "agent");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage GitLab Agents for Kubernetes.", ShortName, "cluster", "agent");
}

/// <summary>
/// Query the Kubernetes object graph using the GitLab Agent for Kubernetes. (EXPERIMENTAL)
/// <p>
/// Query the Kubernetes object graph using the GitLab Agent for Kubernetes. (EXPERIMENTAL)
/// </p>
/// Usage: glab cluster graph [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/cluster/graph">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Namespace">Namespaces to watch. If not specified, all namespaces are watched with label and field selectors filtering.</param>
/// <param name="Resource">Resources to watch. You can see the list of resources your cluster supports by running 'kubectl api-resources'.</param>
/// <param name="RootExpression">CEL expression to select root objects. Requires GitLab and agent version 18.3 or later.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Agent">The numeric agent ID to connect to.</param>
/// <param name="Apps">Watch deployments, replicasets, daemonsets, and statefulsets in the apps/v1 group.</param>
/// <param name="Batch">Watch jobs and cronjobs in the batch/v1 group.</param>
/// <param name="ClusterRbac">Watch clusterroles and clusterrolebindings in the rbac.authorization.k8s.io/v1 group.</param>
/// <param name="Core">Watch pods, secrets, configmaps, and serviceaccounts in the core/v1 group.</param>
/// <param name="Crd">Watch customresourcedefinitions in the apiextensions.k8s.io/v1 group.</param>
/// <param name="IgnoreArcDirection">Ignore arc direction when evaluating root connectivity. Requires GitLab and agent version 18.3 or later.</param>
/// <param name="ListenAddr">Address to listen on. (default 'localhost:0')</param>
/// <param name="ListenNet">Network on which to listen for connections. (default 'tcp')</param>
/// <param name="LogWatchRequest">Log watch request to stdout. Helpful for debugging.</param>
/// <param name="NsExpression">CEL expression to select namespaces. Evaluated before a namespace is watched and on any updates for the namespace object.</param>
/// <param name="NsFieldSelector">Field selector to select namespaces.</param>
/// <param name="NsLabelSelector">Label selector to select namespaces.</param>
/// <param name="Rbac">Watch roles and rolebindings in the rbac.authorization.k8s.io/v1 group.</param>
/// <param name="Stdin">Read the token from standard input.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabClusterGraph(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Namespace,
    IEnumerable<string> Resource,
    IEnumerable<string> RootExpression,
    int? Agent = null,
    bool? Apps = null,
    bool? Batch = null,
    bool? ClusterRbac = null,
    bool? Core = null,
    bool? Crd = null,
    bool? IgnoreArcDirection = null,
    string ListenAddr = "",
    string ListenNet = "",
    bool? LogWatchRequest = null,
    string NsExpression = "",
    string NsFieldSelector = "",
    string NsLabelSelector = "",
    bool? Rbac = null,
    bool? Stdin = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabClusterGraph(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabClusterGraph()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("cluster", "graph");
        cmd = cmd.AddArgs(Namespace.ToArgs("--namespace", ""));
        cmd = cmd.AddArgs(Resource.ToArgs("--resource", ""));
        cmd = cmd.AddArgs(RootExpression.ToArgs("--root-expression", ""));
        cmd = cmd.AddArgs(Agent.ToArgs("--agent", ""));
        cmd = cmd.AddArgs(ListenAddr.ToArgs("--listen-addr", ""));
        cmd = cmd.AddArgs(ListenNet.ToArgs("--listen-net", ""));
        cmd = cmd.AddArgs(NsExpression.ToArgs("--ns-expression", ""));
        cmd = cmd.AddArgs(NsFieldSelector.ToArgs("--ns-field-selector", ""));
        cmd = cmd.AddArgs(NsLabelSelector.ToArgs("--ns-label-selector", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--apps", Apps),
            ("--batch", Batch),
            ("--cluster-rbac", ClusterRbac),
            ("--core", Core),
            ("--crd", Crd),
            ("--ignore-arc-direction", IgnoreArcDirection),
            ("--log-watch-request", LogWatchRequest),
            ("--rbac", Rbac),
            ("--stdin", Stdin)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Query the Kubernetes object graph using the GitLab Agent for Kubernetes. (EXPERIMENTAL)", ShortName, "cluster", "graph");
}

/// <summary>
/// Generate shell completion scripts.
/// <p>
/// Generate shell completion scripts.
/// </p>
/// Usage: glab completion -s bash &gt; /etc/bash_completion.d/glab
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/completion">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="NoDesc">Do not include shell completion description.</param>
/// <param name="Shell">Declare an alias to be passed through a shell interpreter.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabCompletion(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? NoDesc = null,
    bool? Shell = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabCompletion(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabCompletion()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("completion");
        cmd = cmd.AddBooleanArgs(
            ("--no-desc", NoDesc),
            ("--shell", Shell)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Generate shell completion scripts.", ShortName, "completion");
}

/// <summary>
/// Manage glab settings.
/// <p>
/// Manage glab settings.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/config">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Global">Use global config file.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabConfig(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Global = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabConfig(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabConfig()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("config");
        cmd = cmd.AddBooleanArgs(
            ("--global", Global)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage glab settings.", ShortName, "config");
}

/// <summary>
/// Opens the glab configuration file.
/// <p>
/// Opens the glab configuration file.
/// </p>
/// Usage: glab config edit [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/config/edit">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Local">Open '.git/glab-cli/config.yml' file instead of the global '~/.config/glab-cli/config.yml' file.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabConfigEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Local = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabConfigEdit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabConfigEdit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("config", "edit");
        cmd = cmd.AddBooleanArgs(
            ("--local", Local)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Opens the glab configuration file.", ShortName, "config", "edit");
}

/// <summary>
/// Prints the value of a given configuration key.
/// <p>
/// Prints the value of a given configuration key.
/// </p>
/// Usage: glab config get &lt;key&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/config/get">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Global">Use global config file.</param>
/// <param name="Host">Get per-host setting.</param>
/// <param name="Key">The &lt;c&gt;key&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabConfigGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Global = null,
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
    public GitLabConfigGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabConfigGet()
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
        cmd = cmd.AddBooleanArgs(
            ("--global", Global)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Key.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Prints the value of a given configuration key.", ShortName, "config", "get");
}

/// <summary>
/// Print the location of the global configuration file.
/// <p>
/// Print the location of the global configuration file.
/// </p>
/// Usage: glab config path [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/config/path">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Dir">Print the configuration directory instead of the configuration file.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabConfigPath(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Dir = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabConfigPath(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabConfigPath()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("config", "path");
        cmd = cmd.AddBooleanArgs(
            ("--dir", Dir)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print the location of the global configuration file.", ShortName, "config", "path");
}

/// <summary>
/// Updates configuration with the value of a given key.
/// <p>
/// Updates configuration with the value of a given key.
/// </p>
/// Usage: glab config set &lt;key&gt; &lt;value&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/config/set">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Global">Use global config file.</param>
/// <param name="Host">Get per-host setting.</param>
/// <param name="Key">The &lt;c&gt;key&lt;/c&gt; argument.</param>
/// <param name="Value">The &lt;c&gt;value&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabConfigSet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Global = null,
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
    public GitLabConfigSet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabConfigSet()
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
        cmd = cmd.AddBooleanArgs(
            ("--global", Global)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Key.ToArg());
        cmd = cmd.AddNotEmptyArgs(Value.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Updates configuration with the value of a given key.", ShortName, "config", "set");
}

/// <summary>
/// Work with GitLab container registries.
/// <p>
/// Work with GitLab container registries.
/// </p>
/// Usage: glab container-registry repository list
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/container-registry">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabContainerRegistry(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabContainerRegistry(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabContainerRegistry()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("container-registry");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Work with GitLab container registries.", ShortName, "container-registry");
}

/// <summary>
/// Manage container registry repositories.
/// <p>
/// Manage container registry repositories.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/container-registry/repository">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabContainerRegistryRepository(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabContainerRegistryRepository(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabContainerRegistryRepository()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("container-registry", "repository");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage container registry repositories.", ShortName, "container-registry", "repository");
}

/// <summary>
/// Manage container registry tags.
/// <p>
/// Manage container registry tags.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/container-registry/tag">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabContainerRegistryTag(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabContainerRegistryTag(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabContainerRegistryTag()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("container-registry", "tag");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage container registry tags.", ShortName, "container-registry", "tag");
}

/// <summary>
/// Configure and monitor GitLab Dependency Firewall for local package managers. (BETA)
/// <p>
/// Configure and monitor GitLab Dependency Firewall for local package managers. (BETA)
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewall(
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
    public GitLabDependencyFirewall(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewall()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Configure and monitor GitLab Dependency Firewall for local package managers. (BETA)", ShortName, "dependency-firewall");
}

/// <summary>
/// Run Bundler through the GitLab Dependency Firewall. (BETA)
/// <p>
/// Run Bundler through the GitLab Dependency Firewall. (BETA)
/// </p>
/// Usage: glab dependency-firewall bundle &lt;bundle args&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/bundle">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallBundle(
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
    public GitLabDependencyFirewallBundle(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallBundle()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "bundle");
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run Bundler through the GitLab Dependency Firewall. (BETA)", ShortName, "dependency-firewall", "bundle");
}

/// <summary>
/// Run Cargo through the GitLab Dependency Firewall. (BETA)
/// <p>
/// Run Cargo through the GitLab Dependency Firewall. (BETA)
/// </p>
/// Usage: glab dependency-firewall cargo &lt;cargo args&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/cargo">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallCargo(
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
    public GitLabDependencyFirewallCargo(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallCargo()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "cargo");
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run Cargo through the GitLab Dependency Firewall. (BETA)", ShortName, "dependency-firewall", "cargo");
}

/// <summary>
/// Summarize Dependency Firewall activity from the CI log. (BETA)
/// <p>
/// Summarize Dependency Firewall activity from the CI log. (BETA)
/// </p>
/// Usage: glab dependency-firewall ci-summary [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/ci-summary">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallCiSummary(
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
    public GitLabDependencyFirewallCiSummary(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallCiSummary()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "ci-summary");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Summarize Dependency Firewall activity from the CI log. (BETA)", ShortName, "dependency-firewall", "ci-summary");
}

/// <summary>
/// Run gem through the GitLab Dependency Firewall. (BETA)
/// <p>
/// Run gem through the GitLab Dependency Firewall. (BETA)
/// </p>
/// Usage: glab dependency-firewall gem &lt;gem args&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/gem">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallGem(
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
    public GitLabDependencyFirewallGem(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallGem()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "gem");
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run gem through the GitLab Dependency Firewall. (BETA)", ShortName, "dependency-firewall", "gem");
}

/// <summary>
/// Run go through the GitLab Dependency Firewall. (BETA)
/// <p>
/// Run go through the GitLab Dependency Firewall. (BETA)
/// </p>
/// Usage: glab dependency-firewall go &lt;go args&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/go">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallGo(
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
    public GitLabDependencyFirewallGo(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallGo()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "go");
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run go through the GitLab Dependency Firewall. (BETA)", ShortName, "dependency-firewall", "go");
}

/// <summary>
/// Run Gradle through the GitLab Dependency Firewall. (BETA)
/// <p>
/// Run Gradle through the GitLab Dependency Firewall. (BETA)
/// </p>
/// Usage: glab dependency-firewall gradle &lt;gradle args&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/gradle">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallGradle(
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
    public GitLabDependencyFirewallGradle(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallGradle()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "gradle");
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run Gradle through the GitLab Dependency Firewall. (BETA)", ShortName, "dependency-firewall", "gradle");
}

/// <summary>
/// The glab dependency-firewall job command.
/// <p>
/// The glab dependency-firewall job command.
/// </p>
/// Usage: glab dependency-firewall job-proxy &lt;command&gt; [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/job">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallJob(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabDependencyFirewallJob(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallJob()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "job");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab dependency-firewall job command.", ShortName, "dependency-firewall", "job");
}

/// <summary>
/// Run Maven through the GitLab Dependency Firewall. (BETA)
/// <p>
/// Run Maven through the GitLab Dependency Firewall. (BETA)
/// </p>
/// Usage: glab dependency-firewall maven &lt;mvn args&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/maven">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="MvnArgs">The &lt;c&gt;mvn args&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallMaven(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string MvnArgs = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabDependencyFirewallMaven(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallMaven()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "maven");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(MvnArgs.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run Maven through the GitLab Dependency Firewall. (BETA)", ShortName, "dependency-firewall", "maven");
}

/// <summary>
/// Run npm through the GitLab Dependency Firewall. (BETA)
/// <p>
/// Run npm through the GitLab Dependency Firewall. (BETA)
/// </p>
/// Usage: glab dependency-firewall npm &lt;npm args&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/npm">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallNpm(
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
    public GitLabDependencyFirewallNpm(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallNpm()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "npm");
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run npm through the GitLab Dependency Firewall. (BETA)", ShortName, "dependency-firewall", "npm");
}

/// <summary>
/// Check a package against the GitLab Dependency Firewall. (BETA)
/// <p>
/// Check a package against the GitLab Dependency Firewall. (BETA)
/// </p>
/// Usage: glab dependency-firewall package &lt;purl&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/package">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Purl">The &lt;c&gt;purl&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallPackage(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Purl = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabDependencyFirewallPackage(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallPackage()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "package");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Purl.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Check a package against the GitLab Dependency Firewall. (BETA)", ShortName, "dependency-firewall", "package");
}

/// <summary>
/// Run Pip through the GitLab Dependency Firewall. (BETA)
/// <p>
/// Run Pip through the GitLab Dependency Firewall. (BETA)
/// </p>
/// Usage: glab dependency-firewall pip &lt;pip args&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/pip">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallPip(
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
    public GitLabDependencyFirewallPip(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallPip()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "pip");
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run Pip through the GitLab Dependency Firewall. (BETA)", ShortName, "dependency-firewall", "pip");
}

/// <summary>
/// Run Pipenv through the GitLab Dependency Firewall. (BETA)
/// <p>
/// Run Pipenv through the GitLab Dependency Firewall. (BETA)
/// </p>
/// Usage: glab dependency-firewall pipenv &lt;pipenv args&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/pipenv">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallPipenv(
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
    public GitLabDependencyFirewallPipenv(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallPipenv()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "pipenv");
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run Pipenv through the GitLab Dependency Firewall. (BETA)", ShortName, "dependency-firewall", "pipenv");
}

/// <summary>
/// Run pnpm through the GitLab Dependency Firewall. (BETA)
/// <p>
/// Run pnpm through the GitLab Dependency Firewall. (BETA)
/// </p>
/// Usage: glab dependency-firewall pnpm &lt;pnpm args&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/pnpm">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallPnpm(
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
    public GitLabDependencyFirewallPnpm(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallPnpm()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "pnpm");
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run pnpm through the GitLab Dependency Firewall. (BETA)", ShortName, "dependency-firewall", "pnpm");
}

/// <summary>
/// Run Poetry through the GitLab Dependency Firewall. (BETA)
/// <p>
/// Run Poetry through the GitLab Dependency Firewall. (BETA)
/// </p>
/// Usage: glab dependency-firewall poetry &lt;poetry args&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/poetry">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallPoetry(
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
    public GitLabDependencyFirewallPoetry(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallPoetry()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "poetry");
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run Poetry through the GitLab Dependency Firewall. (BETA)", ShortName, "dependency-firewall", "poetry");
}

/// <summary>
/// Run Twine through the GitLab Dependency Firewall. (BETA)
/// <p>
/// Run Twine through the GitLab Dependency Firewall. (BETA)
/// </p>
/// Usage: glab dependency-firewall twine &lt;twine args&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/twine">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallTwine(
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
    public GitLabDependencyFirewallTwine(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallTwine()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "twine");
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run Twine through the GitLab Dependency Firewall. (BETA)", ShortName, "dependency-firewall", "twine");
}

/// <summary>
/// Run uv through the GitLab Dependency Firewall. (BETA)
/// <p>
/// Run uv through the GitLab Dependency Firewall. (BETA)
/// </p>
/// Usage: glab dependency-firewall uv &lt;uv args&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/uv">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallUv(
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
    public GitLabDependencyFirewallUv(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallUv()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "uv");
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run uv through the GitLab Dependency Firewall. (BETA)", ShortName, "dependency-firewall", "uv");
}

/// <summary>
/// Run Yarn through the GitLab Dependency Firewall. (BETA)
/// <p>
/// Run Yarn through the GitLab Dependency Firewall. (BETA)
/// </p>
/// Usage: glab dependency-firewall yarn &lt;yarn args&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/dependency-firewall/yarn">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDependencyFirewallYarn(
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
    public GitLabDependencyFirewallYarn(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDependencyFirewallYarn()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("dependency-firewall", "yarn");
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run Yarn through the GitLab Dependency Firewall. (BETA)", ShortName, "dependency-firewall", "yarn");
}

/// <summary>
/// Manage deploy keys.
/// <p>
/// Manage deploy keys.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/deploy-key">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDeployKey(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabDeployKey(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDeployKey()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("deploy-key");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage deploy keys.", ShortName, "deploy-key");
}

/// <summary>
/// Add a deploy key to a GitLab project.
/// <p>
/// Add a deploy key to a GitLab project.
/// </p>
/// Usage: glab deploy-key add [key-file] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/deploy-key/add">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CanPush">If true, deploy keys can be used for pushing code to the repository.</param>
/// <param name="ExpiresAt">The expiration date of the deploy key, using the ISO-8601 format: YYYY-MM-DDTHH:MM:SSZ.</param>
/// <param name="Title">New deploy key's title.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDeployKeyAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? CanPush = null,
    string ExpiresAt = "",
    string Title = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabDeployKeyAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDeployKeyAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("deploy-key", "add");
        cmd = cmd.AddArgs(ExpiresAt.ToArgs("--expires-at", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--can-push", CanPush)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add a deploy key to a GitLab project.", ShortName, "deploy-key", "add");
}

/// <summary>
/// Deletes a single deploy key specified by the ID.
/// <p>
/// Deletes a single deploy key specified by the ID.
/// </p>
/// Usage: glab deploy-key delete &lt;key-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/deploy-key/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="KeyId">The &lt;c&gt;key-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDeployKeyDelete(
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
    public GitLabDeployKeyDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDeployKeyDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("deploy-key", "delete");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(KeyId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Deletes a single deploy key specified by the ID.", ShortName, "deploy-key", "delete");
}

/// <summary>
/// Returns a single deploy key specified by the ID.
/// <p>
/// Returns a single deploy key specified by the ID.
/// </p>
/// Usage: glab deploy-key get &lt;key-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/deploy-key/get">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="KeyId">The &lt;c&gt;key-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDeployKeyGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Output = "",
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
    public GitLabDeployKeyGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDeployKeyGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("deploy-key", "get");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(KeyId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Returns a single deploy key specified by the ID.", ShortName, "deploy-key", "get");
}

/// <summary>
/// Get a list of deploy keys for the current project.
/// <p>
/// Get a list of deploy keys for the current project.
/// </p>
/// Usage: glab deploy-key list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/deploy-key/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="ShowId">Shows IDs of deploy keys.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDeployKeyList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    bool? ShowId = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabDeployKeyList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDeployKeyList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("deploy-key", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--show-id", ShowId)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get a list of deploy keys for the current project.", ShortName, "deploy-key", "list");
}

/// <summary>
/// Manage deploy tokens.
/// <p>
/// Manage deploy tokens.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/deploy-token">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDeployToken(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabDeployToken(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDeployToken()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("deploy-token");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage deploy tokens.", ShortName, "deploy-token");
}

/// <summary>
/// Create a deploy token.
/// <p>
/// Create a deploy token.
/// </p>
/// Usage: glab deploy-token create &lt;name&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/deploy-token/create">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ExpiresAt">The expiration date of the deploy key, using the ISO-8601 format: YYYY-MM-DDTHH:MM:SSZ.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Scope">Return only pipelines with the given scope. Options: running, pending, finished, branches, tags.</param>
/// <param name="Username">Return only pipelines triggered by the given username.</param>
/// <param name="Name">The &lt;c&gt;name&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDeployTokenCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExpiresAt = "",
    string Group = "",
    string Jq = "",
    string Output = "",
    string Repo = "",
    string Scope = "",
    string Username = "",
    string Name = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabDeployTokenCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDeployTokenCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("deploy-token", "create");
        cmd = cmd.AddArgs(ExpiresAt.ToArgs("--expires-at", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Scope.ToArgs("--scope", ""));
        cmd = cmd.AddArgs(Username.ToArgs("--username", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a deploy token.", ShortName, "deploy-token", "create");
}

/// <summary>
/// Delete a deploy token.
/// <p>
/// Delete a deploy token.
/// </p>
/// Usage: glab deploy-token delete &lt;token-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/deploy-token/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="TokenId">The &lt;c&gt;token-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDeployTokenDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    string Repo = "",
    bool? Yes = null,
    string TokenId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabDeployTokenDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDeployTokenDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("deploy-token", "delete");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(TokenId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a deploy token.", ShortName, "deploy-token", "delete");
}

/// <summary>
/// Get a deploy token.
/// <p>
/// Get a deploy token.
/// </p>
/// Usage: glab deploy-token get &lt;token-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/deploy-token/get">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="TokenId">The &lt;c&gt;token-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDeployTokenGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    string Jq = "",
    string Output = "",
    string Repo = "",
    string TokenId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabDeployTokenGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDeployTokenGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("deploy-token", "get");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(TokenId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get a deploy token.", ShortName, "deploy-token", "get");
}

/// <summary>
/// List deploy tokens.
/// <p>
/// List deploy tokens.
/// </p>
/// Usage: glab deploy-token list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/deploy-token/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Active">List only the tokens that are neither revoked nor expired.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Instance">List every deploy token on the instance instead of a project or group. Requires administrator access.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDeployTokenList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Active = null,
    string Group = "",
    bool? Instance = null,
    string Jq = "",
    string Output = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabDeployTokenList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDeployTokenList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("deploy-token", "list");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--active", Active),
            ("--instance", Instance)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List deploy tokens.", ShortName, "deploy-token", "list");
}

/// <summary>
/// Work with GitLab Duo.
/// <p>
/// Work with GitLab Duo.
/// </p>
/// Usage: glab duo [command] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/duo">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDuo(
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
    public GitLabDuo(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDuo()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("duo");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Work with GitLab Duo.", ShortName, "duo");
}

/// <summary>
/// Run the GitLab Duo CLI.
/// <p>
/// Run the GitLab Duo CLI.
/// </p>
/// Usage: glab duo cli [command] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/duo/cli">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Install">Install the GitLab Duo CLI binary without running it.</param>
/// <param name="Update">Check for and install updates to the binary. Same as the update command.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabDuoCli(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Install = null,
    bool? Update = null,
    bool? Yes = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabDuoCli(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabDuoCli()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("duo", "cli");
        cmd = cmd.AddBooleanArgs(
            ("--install", Install),
            ("--update", Update),
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run the GitLab Duo CLI.", ShortName, "duo", "cli");
}

/// <summary>
/// Manage GPG keys registered with your GitLab account.
/// <p>
/// Manage GPG keys registered with your GitLab account.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/gpg-key">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabGpgKey(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabGpgKey(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabGpgKey()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("gpg-key");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage GPG keys registered with your GitLab account.", ShortName, "gpg-key");
}

/// <summary>
/// Add a GPG key to your GitLab account.
/// <p>
/// Add a GPG key to your GitLab account.
/// </p>
/// Usage: glab gpg-key add [key-file] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/gpg-key/add">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabGpgKeyAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabGpgKeyAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabGpgKeyAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("gpg-key", "add");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add a GPG key to your GitLab account.", ShortName, "gpg-key", "add");
}

/// <summary>
/// Deletes a single GPG key specified by the ID.
/// <p>
/// Deletes a single GPG key specified by the ID.
/// </p>
/// Usage: glab gpg-key delete &lt;key-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/gpg-key/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="KeyId">The &lt;c&gt;key-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabGpgKeyDelete(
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
    public GitLabGpgKeyDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabGpgKeyDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("gpg-key", "delete");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(KeyId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Deletes a single GPG key specified by the ID.", ShortName, "gpg-key", "delete");
}

/// <summary>
/// Returns a single GPG key specified by the ID.
/// <p>
/// Returns a single GPG key specified by the ID.
/// </p>
/// Usage: glab gpg-key get &lt;key-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/gpg-key/get">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="KeyId">The &lt;c&gt;key-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabGpgKeyGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Output = "",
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
    public GitLabGpgKeyGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabGpgKeyGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("gpg-key", "get");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(KeyId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Returns a single GPG key specified by the ID.", ShortName, "gpg-key", "get");
}

/// <summary>
/// Get a list of GPG keys for the currently authenticated user.
/// <p>
/// Get a list of GPG keys for the currently authenticated user.
/// </p>
/// Usage: glab gpg-key list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/gpg-key/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="ShowId">Shows IDs of deploy keys.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabGpgKeyList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Output = "",
    bool? ShowId = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabGpgKeyList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabGpgKeyList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("gpg-key", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--show-id", ShowId)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get a list of GPG keys for the currently authenticated user.", ShortName, "gpg-key", "list");
}

/// <summary>
/// The glab help command.
/// <p>
/// The glab help command.
/// </p>
/// Usage: glab help [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/help">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabHelp(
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
    public GitLabHelp(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabHelp()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("help");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab help command.", ShortName, "help");
}

/// <summary>
/// Work with GitLab incidents.
/// <p>
/// Work with GitLab incidents.
/// </p>
/// Usage: glab incident list
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/incident">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIncident(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabIncident(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIncident()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("incident");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Work with GitLab incidents.", ShortName, "incident");
}

/// <summary>
/// Close an incident.
/// <p>
/// Close an incident.
/// </p>
/// Usage: glab incident close [&lt;id&gt; | &lt;url&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/incident/close">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Url">The &lt;c&gt;url&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIncidentClose(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Id = "",
    string Url = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabIncidentClose(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIncidentClose()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("incident", "close");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Url.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Close an incident.", ShortName, "incident", "close");
}

/// <summary>
/// List project incidents.
/// <p>
/// List project incidents.
/// </p>
/// Usage: glab incident list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/incident/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Label">Filter incident by label &lt;name&gt;. Multiple labels can be comma-separated or specified by repeating the flag.</param>
/// <param name="NotLabel">Filter incident by lack of label &lt;name&gt;. Multiple labels can be comma-separated or specified by repeating the flag.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Check the authentication status of all configured instances.</param>
/// <param name="Assignee">Filter incident by assignee &lt;username&gt;, @me, @none (unassigned), or @any (assigned).</param>
/// <param name="Author">Filter incident by author &lt;username&gt;.</param>
/// <param name="Closed">Get only closed incidents.</param>
/// <param name="Confidential">Filter by confidential incidents.</param>
/// <param name="CreatedAfter">Filter incidents created after a certain date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="CreatedBefore">Filter incidents created before a certain date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="Epic">List issues belonging to a given epic (requires --group, no pagination support).</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="In">Search in: title, description. (default 'title,description')</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Milestone">Filter incident by milestone &lt;title&gt;.</param>
/// <param name="NotAssignee">Filter incident by not being assigned to &lt;username&gt;.</param>
/// <param name="NotAuthor">Filter incident by not being by author(s) &lt;username&gt;.</param>
/// <param name="Order">Order pipelines by this field. Options: id, status, ref, updated_at, user_id. (default 'id')</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="OutputFormat">Options: 'details', 'ids', 'urls'. (default 'details')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Search">Search &lt;string&gt; in the fields defined by '--in'.</param>
/// <param name="Sort">Sort direction for '--order': asc or desc. (default 'desc')</param>
/// <param name="UpdatedAfter">Return only pipelines updated after the specified date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="UpdatedBefore">Return only pipelines updated before the specified date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIncidentList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Label,
    IEnumerable<string> NotLabel,
    bool? All = null,
    string Assignee = "",
    string Author = "",
    bool? Closed = null,
    bool? Confidential = null,
    string CreatedAfter = "",
    string CreatedBefore = "",
    int? Epic = null,
    string Group = "",
    string In = "",
    string Jq = "",
    string Milestone = "",
    string NotAssignee = "",
    string NotAuthor = "",
    string Order = "",
    string Output = "",
    string OutputFormat = "",
    int? Page = null,
    int? PerPage = null,
    string Repo = "",
    string Search = "",
    string Sort = "",
    string UpdatedAfter = "",
    string UpdatedBefore = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabIncidentList(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIncidentList()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("incident", "list");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(NotLabel.ToArgs("--not-label", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Author.ToArgs("--author", ""));
        cmd = cmd.AddArgs(CreatedAfter.ToArgs("--created-after", ""));
        cmd = cmd.AddArgs(CreatedBefore.ToArgs("--created-before", ""));
        cmd = cmd.AddArgs(Epic.ToArgs("--epic", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(In.ToArgs("--in", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(NotAssignee.ToArgs("--not-assignee", ""));
        cmd = cmd.AddArgs(NotAuthor.ToArgs("--not-author", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(OutputFormat.ToArgs("--output-format", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Search.ToArgs("--search", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(UpdatedAfter.ToArgs("--updated-after", ""));
        cmd = cmd.AddArgs(UpdatedBefore.ToArgs("--updated-before", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--closed", Closed),
            ("--confidential", Confidential)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List project incidents.", ShortName, "incident", "list");
}

/// <summary>
/// Comment on an incident in GitLab.
/// <p>
/// Comment on an incident in GitLab.
/// </p>
/// Usage: glab incident note &lt;incident-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/incident/note">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Attach">(EXPERIMENTAL) Upload a file and reference it at the end of the comment. Use '-' to read the file from standard input. Repeat the flag to attach multiple files.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Internal">Create the note as an internal note, visible only to project members.</param>
/// <param name="Message">Message text.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="IncidentId">The &lt;c&gt;incident-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIncidentNote(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Attach,
    bool? Internal = null,
    string Message = "",
    string Repo = "",
    string IncidentId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabIncidentNote(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIncidentNote()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("incident", "note");
        cmd = cmd.AddArgs(Attach.ToArgs("--attach", ""));
        cmd = cmd.AddArgs(Message.ToArgs("--message", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--internal", Internal)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(IncidentId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Comment on an incident in GitLab.", ShortName, "incident", "note");
}

/// <summary>
/// Reopen a resolved incident.
/// <p>
/// Reopen a resolved incident.
/// </p>
/// Usage: glab incident reopen [&lt;id&gt; | &lt;url&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/incident/reopen">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Url">The &lt;c&gt;url&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIncidentReopen(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Id = "",
    string Url = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabIncidentReopen(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIncidentReopen()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("incident", "reopen");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Url.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Reopen a resolved incident.", ShortName, "incident", "reopen");
}

/// <summary>
/// Subscribe to an incident.
/// <p>
/// Subscribe to an incident.
/// </p>
/// Usage: glab incident subscribe &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/incident/subscribe">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIncidentSubscribe(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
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
    public GitLabIncidentSubscribe(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIncidentSubscribe()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("incident", "subscribe");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Subscribe to an incident.", ShortName, "incident", "subscribe");
}

/// <summary>
/// Unsubscribe from an incident.
/// <p>
/// Unsubscribe from an incident.
/// </p>
/// Usage: glab incident unsubscribe &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/incident/unsubscribe">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIncidentUnsubscribe(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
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
    public GitLabIncidentUnsubscribe(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIncidentUnsubscribe()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("incident", "unsubscribe");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Unsubscribe from an incident.", ShortName, "incident", "unsubscribe");
}

/// <summary>
/// Display the title, body, and other information about an incident.
/// <p>
/// Display the title, body, and other information about an incident.
/// </p>
/// Usage: glab incident view &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/incident/view">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Comments">Show incident comments and activities.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="SystemLogs">Show system activities and logs.</param>
/// <param name="Web">Skip the login type prompt and use web/OAuth login.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIncidentView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Comments = null,
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    bool? SystemLogs = null,
    bool? Web = null,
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
    public GitLabIncidentView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIncidentView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("incident", "view");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--comments", Comments),
            ("--system-logs", SystemLogs),
            ("--web", Web)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Display the title, body, and other information about an incident.", ShortName, "incident", "view");
}

/// <summary>
/// Work with GitLab issues.
/// <p>
/// Work with GitLab issues.
/// </p>
/// Usage: glab issue list
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/issue">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIssue(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabIssue(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIssue()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Work with GitLab issues.", ShortName, "issue");
}

/// <summary>
/// Work with GitLab issue boards in the given project.
/// <p>
/// Work with GitLab issue boards in the given project.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/issue/board">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIssueBoard(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabIssueBoard(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIssueBoard()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "board");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Work with GitLab issue boards in the given project.", ShortName, "issue", "board");
}

/// <summary>
/// Close an issue.
/// <p>
/// Close an issue.
/// </p>
/// Usage: glab issue close [&lt;id&gt; | &lt;url&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/issue/close">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Url">The &lt;c&gt;url&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIssueClose(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Id = "",
    string Url = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabIssueClose(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIssueClose()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "close");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Url.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Close an issue.", ShortName, "issue", "close");
}

/// <summary>
/// Create an issue.
/// <p>
/// Create an issue.
/// </p>
/// Usage: glab issue create [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/issue/create">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Attach">(EXPERIMENTAL) Upload a file and reference it at the end of the comment. Use '-' to read the file from standard input. Repeat the flag to attach multiple files.</param>
/// <param name="Label">Filter incident by label &lt;name&gt;. Multiple labels can be comma-separated or specified by repeating the flag.</param>
/// <param name="LinkedIssues">The IIDs of issues that this issue links to. Multiple IIDs can be comma-separated or specified by repeating the flag.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Assignee">Filter incident by assignee &lt;username&gt;, @me, @none (unassigned), or @any (assigned).</param>
/// <param name="Confidential">Filter by confidential incidents.</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="DescriptionFile">Read the issue description from a file. Use '-' to read from standard input.</param>
/// <param name="DueDate">A date in 'YYYY-MM-DD' format.</param>
/// <param name="Epic">List issues belonging to a given epic (requires --group, no pagination support).</param>
/// <param name="LinkType">Type for the issue link. (default 'relates_to')</param>
/// <param name="LinkedMr">The IID of a merge request in which to resolve all issues.</param>
/// <param name="Milestone">Filter incident by milestone &lt;title&gt;.</param>
/// <param name="NoEditor">Don't open editor to enter a description. If set to true, uses prompt.</param>
/// <param name="Recover">Save the options to a file if the issue fails to be created. If the file exists, the options will be loaded from the recovery file. (EXPERIMENTAL)</param>
/// <param name="Template">Template to pre-populate the description. A name is looked up in '.gitlab/issue_templates/' of the local repository or, with --repo, among the templates of that project on its default branch. The '.md' extension is optional. A value that is absolute or contains a path separator is read as a local file path, for example '~/templates/bug.md'.</param>
/// <param name="TimeEstimate">Set time estimate for the issue.</param>
/// <param name="TimeSpent">Set time spent for the issue.</param>
/// <param name="Title">New deploy key's title.</param>
/// <param name="Web">Skip the login type prompt and use web/OAuth login.</param>
/// <param name="Weight">Issue weight. Valid values are greater than or equal to 0.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIssueCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Attach,
    IEnumerable<string> Label,
    IEnumerable<string> LinkedIssues,
    string Assignee = "",
    bool? Confidential = null,
    string Description = "",
    string DescriptionFile = "",
    string DueDate = "",
    int? Epic = null,
    string LinkType = "",
    int? LinkedMr = null,
    string Milestone = "",
    bool? NoEditor = null,
    bool? Recover = null,
    string Template = "",
    string TimeEstimate = "",
    string TimeSpent = "",
    string Title = "",
    bool? Web = null,
    int? Weight = null,
    bool? Yes = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabIssueCreate(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIssueCreate()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "create");
        cmd = cmd.AddArgs(Attach.ToArgs("--attach", ""));
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(LinkedIssues.ToArgs("--linked-issues", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(DescriptionFile.ToArgs("--description-file", ""));
        cmd = cmd.AddArgs(DueDate.ToArgs("--due-date", ""));
        cmd = cmd.AddArgs(Epic.ToArgs("--epic", ""));
        cmd = cmd.AddArgs(LinkType.ToArgs("--link-type", ""));
        cmd = cmd.AddArgs(LinkedMr.ToArgs("--linked-mr", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(TimeEstimate.ToArgs("--time-estimate", ""));
        cmd = cmd.AddArgs(TimeSpent.ToArgs("--time-spent", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Weight.ToArgs("--weight", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--confidential", Confidential),
            ("--no-editor", NoEditor),
            ("--recover", Recover),
            ("--web", Web),
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create an issue.", ShortName, "issue", "create");
}

/// <summary>
/// Delete an issue.
/// <p>
/// Delete an issue.
/// </p>
/// Usage: glab issue delete &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/issue/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIssueDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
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
    public GitLabIssueDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIssueDelete()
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
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete an issue.", ShortName, "issue", "delete");
}

/// <summary>
/// List project issues.
/// <p>
/// List project issues.
/// </p>
/// Usage: glab issue list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/issue/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Label">Filter incident by label &lt;name&gt;. Multiple labels can be comma-separated or specified by repeating the flag.</param>
/// <param name="NotLabel">Filter incident by lack of label &lt;name&gt;. Multiple labels can be comma-separated or specified by repeating the flag.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Check the authentication status of all configured instances.</param>
/// <param name="Assignee">Filter incident by assignee &lt;username&gt;, @me, @none (unassigned), or @any (assigned).</param>
/// <param name="Author">Filter incident by author &lt;username&gt;.</param>
/// <param name="Closed">Get only closed incidents.</param>
/// <param name="Confidential">Filter by confidential incidents.</param>
/// <param name="CreatedAfter">Filter incidents created after a certain date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="CreatedBefore">Filter incidents created before a certain date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="Epic">List issues belonging to a given epic (requires --group, no pagination support).</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="In">Search in: title, description. (default 'title,description')</param>
/// <param name="IssueType">Filter issue by its type. Options: issue, incident, test_case.</param>
/// <param name="Iteration">Filter issue by iteration &lt;id&gt;.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Milestone">Filter incident by milestone &lt;title&gt;.</param>
/// <param name="NotAssignee">Filter incident by not being assigned to &lt;username&gt;.</param>
/// <param name="NotAuthor">Filter incident by not being by author(s) &lt;username&gt;.</param>
/// <param name="Order">Order pipelines by this field. Options: id, status, ref, updated_at, user_id. (default 'id')</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="OutputFormat">Options: 'details', 'ids', 'urls'. (default 'details')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Search">Search &lt;string&gt; in the fields defined by '--in'.</param>
/// <param name="Sort">Sort direction for '--order': asc or desc. (default 'desc')</param>
/// <param name="UpdatedAfter">Return only pipelines updated after the specified date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="UpdatedBefore">Return only pipelines updated before the specified date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIssueList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Label,
    IEnumerable<string> NotLabel,
    bool? All = null,
    string Assignee = "",
    string Author = "",
    bool? Closed = null,
    bool? Confidential = null,
    string CreatedAfter = "",
    string CreatedBefore = "",
    int? Epic = null,
    string Group = "",
    string In = "",
    string IssueType = "",
    int? Iteration = null,
    string Jq = "",
    string Milestone = "",
    string NotAssignee = "",
    string NotAuthor = "",
    string Order = "",
    string Output = "",
    string OutputFormat = "",
    int? Page = null,
    int? PerPage = null,
    string Repo = "",
    string Search = "",
    string Sort = "",
    string UpdatedAfter = "",
    string UpdatedBefore = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabIssueList(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIssueList()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "list");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(NotLabel.ToArgs("--not-label", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Author.ToArgs("--author", ""));
        cmd = cmd.AddArgs(CreatedAfter.ToArgs("--created-after", ""));
        cmd = cmd.AddArgs(CreatedBefore.ToArgs("--created-before", ""));
        cmd = cmd.AddArgs(Epic.ToArgs("--epic", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(In.ToArgs("--in", ""));
        cmd = cmd.AddArgs(IssueType.ToArgs("--issue-type", ""));
        cmd = cmd.AddArgs(Iteration.ToArgs("--iteration", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(NotAssignee.ToArgs("--not-assignee", ""));
        cmd = cmd.AddArgs(NotAuthor.ToArgs("--not-author", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(OutputFormat.ToArgs("--output-format", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Search.ToArgs("--search", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(UpdatedAfter.ToArgs("--updated-after", ""));
        cmd = cmd.AddArgs(UpdatedBefore.ToArgs("--updated-before", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--closed", Closed),
            ("--confidential", Confidential)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List project issues.", ShortName, "issue", "list");
}

/// <summary>
/// Comment on an issue in GitLab.
/// <p>
/// Comment on an issue in GitLab.
/// </p>
/// Usage: glab issue note &lt;issue-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/issue/note">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Attach">(EXPERIMENTAL) Upload a file and reference it at the end of the comment. Use '-' to read the file from standard input. Repeat the flag to attach multiple files.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Internal">Create the note as an internal note, visible only to project members.</param>
/// <param name="Message">Message text.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="IssueId">The &lt;c&gt;issue-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIssueNote(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Attach,
    bool? Internal = null,
    string Message = "",
    string Repo = "",
    string IssueId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabIssueNote(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIssueNote()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "note");
        cmd = cmd.AddArgs(Attach.ToArgs("--attach", ""));
        cmd = cmd.AddArgs(Message.ToArgs("--message", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--internal", Internal)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(IssueId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Comment on an issue in GitLab.", ShortName, "issue", "note");
}

/// <summary>
/// Reopen a closed issue.
/// <p>
/// Reopen a closed issue.
/// </p>
/// Usage: glab issue reopen [&lt;id&gt; | &lt;url&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/issue/reopen">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Url">The &lt;c&gt;url&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIssueReopen(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Id = "",
    string Url = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabIssueReopen(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIssueReopen()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "reopen");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Url.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Reopen a closed issue.", ShortName, "issue", "reopen");
}

/// <summary>
/// Subscribe to an issue.
/// <p>
/// Subscribe to an issue.
/// </p>
/// Usage: glab issue subscribe &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/issue/subscribe">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIssueSubscribe(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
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
    public GitLabIssueSubscribe(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIssueSubscribe()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "subscribe");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Subscribe to an issue.", ShortName, "issue", "subscribe");
}

/// <summary>
/// Unsubscribe from an issue.
/// <p>
/// Unsubscribe from an issue.
/// </p>
/// Usage: glab issue unsubscribe &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/issue/unsubscribe">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIssueUnsubscribe(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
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
    public GitLabIssueUnsubscribe(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIssueUnsubscribe()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "unsubscribe");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Unsubscribe from an issue.", ShortName, "issue", "unsubscribe");
}

/// <summary>
/// Update issue.
/// <p>
/// Update issue.
/// </p>
/// Usage: glab issue update &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/issue/update">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Attach">(EXPERIMENTAL) Upload a file and reference it at the end of the comment. Use '-' to read the file from standard input. Repeat the flag to attach multiple files.</param>
/// <param name="Label">Filter incident by label &lt;name&gt;. Multiple labels can be comma-separated or specified by repeating the flag.</param>
/// <param name="Unlabel">Remove labels.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Assignee">Filter incident by assignee &lt;username&gt;, @me, @none (unassigned), or @any (assigned).</param>
/// <param name="Confidential">Filter by confidential incidents.</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="DescriptionFile">Read the issue description from a file. Use '-' to read from standard input.</param>
/// <param name="DueDate">A date in 'YYYY-MM-DD' format.</param>
/// <param name="Estimate">Set the time estimate for the issue, for example '2d' or '3h30m'.</param>
/// <param name="LockDiscussion">Lock discussion on issue.</param>
/// <param name="Milestone">Filter incident by milestone &lt;title&gt;.</param>
/// <param name="Public">Make issue public.</param>
/// <param name="RemoveEstimate">Remove the time estimate from the issue.</param>
/// <param name="RemoveTimeSpent">Remove all time spent from the issue.</param>
/// <param name="Spend">Add time spent on the issue, for example '1h30m'.</param>
/// <param name="Title">New deploy key's title.</param>
/// <param name="Unassign">Unassign all users.</param>
/// <param name="UnlockDiscussion">Unlock discussion on issue.</param>
/// <param name="Weight">Issue weight. Valid values are greater than or equal to 0.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIssueUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Attach,
    IEnumerable<string> Label,
    IEnumerable<string> Unlabel,
    string Assignee = "",
    bool? Confidential = null,
    string Description = "",
    string DescriptionFile = "",
    string DueDate = "",
    string Estimate = "",
    bool? LockDiscussion = null,
    string Milestone = "",
    bool? Public = null,
    bool? RemoveEstimate = null,
    bool? RemoveTimeSpent = null,
    string Spend = "",
    string Title = "",
    bool? Unassign = null,
    bool? UnlockDiscussion = null,
    int? Weight = null,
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
    public GitLabIssueUpdate(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIssueUpdate()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("issue", "update");
        cmd = cmd.AddArgs(Attach.ToArgs("--attach", ""));
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Unlabel.ToArgs("--unlabel", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(DescriptionFile.ToArgs("--description-file", ""));
        cmd = cmd.AddArgs(DueDate.ToArgs("--due-date", ""));
        cmd = cmd.AddArgs(Estimate.ToArgs("--estimate", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(Spend.ToArgs("--spend", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Weight.ToArgs("--weight", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--confidential", Confidential),
            ("--lock-discussion", LockDiscussion),
            ("--public", Public),
            ("--remove-estimate", RemoveEstimate),
            ("--remove-time-spent", RemoveTimeSpent),
            ("--unassign", Unassign),
            ("--unlock-discussion", UnlockDiscussion)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update issue.", ShortName, "issue", "update");
}

/// <summary>
/// Display the title, body, and other information about an issue.
/// <p>
/// Display the title, body, and other information about an issue.
/// </p>
/// Usage: glab issue view &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/issue/view">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Comments">Show incident comments and activities.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="SystemLogs">Show system activities and logs.</param>
/// <param name="Web">Skip the login type prompt and use web/OAuth login.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIssueView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Comments = null,
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    bool? SystemLogs = null,
    bool? Web = null,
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
    public GitLabIssueView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIssueView()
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
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--comments", Comments),
            ("--system-logs", SystemLogs),
            ("--web", Web)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Display the title, body, and other information about an issue.", ShortName, "issue", "view");
}

/// <summary>
/// Retrieve iteration information.
/// <p>
/// Retrieve iteration information.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/iteration">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIteration(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabIteration(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIteration()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("iteration");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Retrieve iteration information.", ShortName, "iteration");
}

/// <summary>
/// List project iterations.
/// <p>
/// List project iterations.
/// </p>
/// Usage: glab iteration list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/iteration/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabIterationList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabIterationList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabIterationList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("iteration", "list");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List project iterations.", ShortName, "iteration", "list");
}

/// <summary>
/// Work with GitLab CI/CD jobs.
/// <p>
/// Work with GitLab CI/CD jobs.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/job">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabJob(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabJob(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabJob()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("job");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Work with GitLab CI/CD jobs.", ShortName, "job");
}

/// <summary>
/// Download all artifacts from the most recent pipeline.
/// <p>
/// Download all artifacts from the most recent pipeline.
/// </p>
/// Usage: glab job artifact &lt;refName&gt; &lt;jobName&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/job/artifact">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ListPaths">Print the paths of downloaded artifacts.</param>
/// <param name="Path">Path to download the artifact files. (default './')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="RefName">The &lt;c&gt;refName&lt;/c&gt; argument.</param>
/// <param name="JobName">The &lt;c&gt;jobName&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabJobArtifact(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? ListPaths = null,
    string Path = "",
    string Repo = "",
    string RefName = "",
    string JobName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabJobArtifact(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabJobArtifact()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("job", "artifact");
        cmd = cmd.AddArgs(Path.ToArgs("--path", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--list-paths", ListPaths)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(RefName.ToArg());
        cmd = cmd.AddNotEmptyArgs(JobName.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Download all artifacts from the most recent pipeline.", ShortName, "job", "artifact");
}

/// <summary>
/// Manage project and group labels.
/// <p>
/// Manage project and group labels.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/label">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabLabel(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabLabel(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabLabel()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("label");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage project and group labels.", ShortName, "label");
}

/// <summary>
/// Create a label in a project.
/// <p>
/// Create a label in a project.
/// </p>
/// Usage: glab label create [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/label/create">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Color">Color of the label, in plain or HEX code. (default '#428BCA')</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="Name">Return only pipelines with the given name.</param>
/// <param name="Priority">Label priority.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabLabelCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Color = "",
    string Description = "",
    string Name = "",
    int? Priority = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabLabelCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabLabelCreate()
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
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Priority.ToArgs("--priority", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a label in a project.", ShortName, "label", "create");
}

/// <summary>
/// Delete a label from a project.
/// <p>
/// Delete a label from a project.
/// </p>
/// Usage: glab label delete &lt;name&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/label/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Name">The &lt;c&gt;name&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabLabelDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Name = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabLabelDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabLabelDelete()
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
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a label from a project.", ShortName, "label", "delete");
}

/// <summary>
/// Edit a label in a project.
/// <p>
/// Edit a label in a project.
/// </p>
/// Usage: glab label edit [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/label/edit">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Color">Color of the label, in plain or HEX code. (default '#428BCA')</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="LabelId">The label ID we are updating.</param>
/// <param name="NewName">The new name of the label.</param>
/// <param name="Priority">Label priority.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabLabelEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Color = "",
    string Description = "",
    int? LabelId = null,
    string NewName = "",
    int? Priority = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabLabelEdit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabLabelEdit()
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
        cmd = cmd.AddArgs(LabelId.ToArgs("--label-id", ""));
        cmd = cmd.AddArgs(NewName.ToArgs("--new-name", ""));
        cmd = cmd.AddArgs(Priority.ToArgs("--priority", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Edit a label in a project.", ShortName, "label", "edit");
}

/// <summary>
/// Get information about a single label by ID.
/// <p>
/// Get information about a single label by ID.
/// </p>
/// Usage: glab label get &lt;label-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/label/get">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="LabelId">The &lt;c&gt;label-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabLabelGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Output = "",
    string Repo = "",
    string LabelId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabLabelGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabLabelGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("label", "get");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(LabelId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get information about a single label by ID.", ShortName, "label", "get");
}

/// <summary>
/// List labels in a project or group.
/// <p>
/// List labels in a project or group.
/// </p>
/// Usage: glab label list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/label/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabLabelList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabLabelList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabLabelList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("label", "list");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List labels in a project or group.", ShortName, "label", "list");
}

/// <summary>
/// Manage group or project milestones.
/// <p>
/// Manage group or project milestones.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/milestone">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMilestone(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMilestone(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMilestone()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("milestone");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage group or project milestones.", ShortName, "milestone");
}

/// <summary>
/// Create a milestone in a project or group.
/// <p>
/// Create a milestone in a project or group.
/// </p>
/// Usage: glab milestone create [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/milestone/create">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="DueDate">A date in 'YYYY-MM-DD' format.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Project">The ID or URL-encoded path of the project.</param>
/// <param name="StartDate">Start date for the milestone. Expected in ISO 8601 format (2025-04-15T08:00:00Z).</param>
/// <param name="Title">New deploy key's title.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMilestoneCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Description = "",
    string DueDate = "",
    string Group = "",
    string Project = "",
    string StartDate = "",
    string Title = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMilestoneCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMilestoneCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("milestone", "create");
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(DueDate.ToArgs("--due-date", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Project.ToArgs("--project", ""));
        cmd = cmd.AddArgs(StartDate.ToArgs("--start-date", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a milestone in a project or group.", ShortName, "milestone", "create");
}

/// <summary>
/// Delete a milestone from a project or group.
/// <p>
/// Delete a milestone from a project or group.
/// </p>
/// Usage: glab milestone delete &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/milestone/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Project">The ID or URL-encoded path of the project.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMilestoneDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    string Project = "",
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
    public GitLabMilestoneDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMilestoneDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("milestone", "delete");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Project.ToArgs("--project", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a milestone from a project or group.", ShortName, "milestone", "delete");
}

/// <summary>
/// Edit a milestone in a project or group.
/// <p>
/// Edit a milestone in a project or group.
/// </p>
/// Usage: glab milestone edit &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/milestone/edit">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="DueDate">A date in 'YYYY-MM-DD' format.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Project">The ID or URL-encoded path of the project.</param>
/// <param name="StartDate">Start date for the milestone. Expected in ISO 8601 format (2025-04-15T08:00:00Z).</param>
/// <param name="State">State of the milestone. Can be 'activate' or 'close'.</param>
/// <param name="Title">New deploy key's title.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMilestoneEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Description = "",
    string DueDate = "",
    string Group = "",
    string Project = "",
    string StartDate = "",
    string State = "",
    string Title = "",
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
    public GitLabMilestoneEdit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMilestoneEdit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("milestone", "edit");
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(DueDate.ToArgs("--due-date", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Project.ToArgs("--project", ""));
        cmd = cmd.AddArgs(StartDate.ToArgs("--start-date", ""));
        cmd = cmd.AddArgs(State.ToArgs("--state", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Edit a milestone in a project or group.", ShortName, "milestone", "edit");
}

/// <summary>
/// Get a milestone by ID in a project or group.
/// <p>
/// Get a milestone by ID in a project or group.
/// </p>
/// Usage: glab milestone get [&lt;id&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/milestone/get">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Project">The ID or URL-encoded path of the project.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMilestoneGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    string Jq = "",
    string Output = "",
    string Project = "",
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
    public GitLabMilestoneGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMilestoneGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("milestone", "get");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Project.ToArgs("--project", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get a milestone by ID in a project or group.", ShortName, "milestone", "get");
}

/// <summary>
/// List milestones in a project or group.
/// <p>
/// List milestones in a project or group.
/// </p>
/// Usage: glab milestone list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/milestone/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="IncludeAncestors">Include milestones from all parent groups.</param>
/// <param name="IncludeDescendants">Include milestones from all subgroups and descendant projects.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Project">The ID or URL-encoded path of the project.</param>
/// <param name="Search">Search &lt;string&gt; in the fields defined by '--in'.</param>
/// <param name="ShowId">Shows IDs of deploy keys.</param>
/// <param name="State">State of the milestone. Can be 'activate' or 'close'.</param>
/// <param name="Title">New deploy key's title.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMilestoneList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    bool? IncludeAncestors = null,
    bool? IncludeDescendants = null,
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string Project = "",
    string Search = "",
    bool? ShowId = null,
    string State = "",
    string Title = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMilestoneList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMilestoneList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("milestone", "list");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Project.ToArgs("--project", ""));
        cmd = cmd.AddArgs(Search.ToArgs("--search", ""));
        cmd = cmd.AddArgs(State.ToArgs("--state", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--include-ancestors", IncludeAncestors),
            ("--include-descendants", IncludeDescendants),
            ("--show-id", ShowId)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List milestones in a project or group.", ShortName, "milestone", "list");
}

/// <summary>
/// Manage AI governance and run the GitLab Endpoint Agent Platform. (EXPERIMENTAL)
/// <p>
/// Manage AI governance and run the GitLab Endpoint Agent Platform. (EXPERIMENTAL)
/// </p>
/// Usage: glab minder [&lt;command&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/minder">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Install">Install the GitLab Duo CLI binary without running it.</param>
/// <param name="Update">Check for and install updates to the binary. Same as the update command.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMinder(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Install = null,
    bool? Update = null,
    bool? Yes = null,
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMinder(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMinder()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("minder");
        cmd = cmd.AddBooleanArgs(
            ("--install", Install),
            ("--update", Update),
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage AI governance and run the GitLab Endpoint Agent Platform. (EXPERIMENTAL)", ShortName, "minder");
}

/// <summary>
/// The glab minder audit command.
/// <p>
/// The glab minder audit command.
/// </p>
/// Usage: glab minder audit &lt;command&gt; [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/minder/audit">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMinderAudit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMinderAudit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMinderAudit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("minder", "audit");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab minder audit command.", ShortName, "minder", "audit");
}

/// <summary>
/// Diagnose AI governance configuration, authentication, and hook setup. (EXPERIMENTAL)
/// <p>
/// Diagnose AI governance configuration, authentication, and hook setup. (EXPERIMENTAL)
/// </p>
/// Usage: glab minder doctor [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/minder/doctor">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMinderDoctor(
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
    public GitLabMinderDoctor(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMinderDoctor()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("minder", "doctor");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Diagnose AI governance configuration, authentication, and hook setup. (EXPERIMENTAL)", ShortName, "minder", "doctor");
}

/// <summary>
/// Configure this machine to record AI agent sessions. (EXPERIMENTAL)
/// <p>
/// Configure this machine to record AI agent sessions. (EXPERIMENTAL)
/// </p>
/// Usage: glab minder setup [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/minder/setup">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Agents">Agents to sync sessions from: claude-code, opencode, codex, cursor. Added to the agents set up by an earlier run. The OpenCode plugin runs for all your OpenCode sessions. Multiple agents can be comma-separated or specified by repeating the flag.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="IncludeHistory">Also upload the activity from the last 89 days of the agents set up for the first time, including sessions from before setup and the earlier turns of sessions you resume.</param>
/// <param name="NoFallbackSync">Install only the hooks and plugin, without the fallback periodic sync job.</param>
/// <param name="Uninstall">Remove the hooks, the OpenCode plugin, the fallback periodic sync job, and the local session records, and stop syncing Codex and Cursor sessions.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMinderSetup(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Agents,
    bool? IncludeHistory = null,
    bool? NoFallbackSync = null,
    bool? Uninstall = null,
    bool? Yes = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMinderSetup(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMinderSetup()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("minder", "setup");
        cmd = cmd.AddArgs(Agents.ToArgs("--agents", ""));
        cmd = cmd.AddBooleanArgs(
            ("--include-history", IncludeHistory),
            ("--no-fallback-sync", NoFallbackSync),
            ("--uninstall", Uninstall),
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Configure this machine to record AI agent sessions. (EXPERIMENTAL)", ShortName, "minder", "setup");
}

/// <summary>
/// Update the GitLab Endpoint Agent Platform binary to the latest version. (EXPERIMENTAL)
/// <p>
/// Update the GitLab Endpoint Agent Platform binary to the latest version. (EXPERIMENTAL)
/// </p>
/// Usage: glab minder update [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/minder/update">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMinderUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMinderUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMinderUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("minder", "update");
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update the GitLab Endpoint Agent Platform binary to the latest version. (EXPERIMENTAL)", ShortName, "minder", "update");
}

/// <summary>
/// Create, view, and manage merge requests.
/// <p>
/// Create, view, and manage merge requests.
/// </p>
/// Usage: glab mr create --fill --label bugfix
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMr(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMr(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMr()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create, view, and manage merge requests.", ShortName, "mr");
}

/// <summary>
/// Approve merge requests.
/// <p>
/// Approve merge requests.
/// </p>
/// Usage: glab mr approve [&lt;id | branch&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/approve">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Sha">Return only pipelines with the given SHA.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrApprove(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Sha = "",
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
    public GitLabMrApprove(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrApprove()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "approve");
        cmd = cmd.AddArgs(Sha.ToArgs("--sha", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Approve merge requests.", ShortName, "mr", "approve");
}

/// <summary>
/// List eligible approvers for merge requests in any state.
/// <p>
/// List eligible approvers for merge requests in any state.
/// </p>
/// Usage: glab mr approvers [&lt;id&gt; | &lt;branch&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/approvers">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Branch">The &lt;c&gt;branch&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrApprovers(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Output = "",
    string Repo = "",
    string Id = "",
    string Branch = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrApprovers(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrApprovers()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "approvers");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List eligible approvers for merge requests in any state.", ShortName, "mr", "approvers");
}

/// <summary>
/// Check out an open merge request.
/// <p>
/// Check out an open merge request.
/// </p>
/// Usage: glab mr checkout [&lt;id&gt; | &lt;branch&gt; | &lt;url&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/checkout">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Branch">Get the pipeline for a branch. Defaults to the current branch.</param>
/// <param name="Force">Reset local branch to remote when they have diverged. Refuses if working tree has changes that would be lost.</param>
/// <param name="SetUpstreamTo">Set tracking of checked-out branch to [REMOTE/]BRANCH.</param>
/// <param name="Worktree">Check out the merge request into a Git worktree at &lt;path&gt; instead of the current working directory. Re-running updates an existing worktree at that path.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Branch2">The &lt;c&gt;branch&lt;/c&gt; argument.</param>
/// <param name="Url">The &lt;c&gt;url&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrCheckout(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Branch = "",
    bool? Force = null,
    string SetUpstreamTo = "",
    string Worktree = "",
    string Repo = "",
    string Id = "",
    string Branch2 = "",
    string Url = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrCheckout(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrCheckout()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "checkout");
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(SetUpstreamTo.ToArgs("--set-upstream-to", ""));
        cmd = cmd.AddArgs(Worktree.ToArgs("--worktree", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Branch2.ToArg());
        cmd = cmd.AddNotEmptyArgs(Url.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Check out an open merge request.", ShortName, "mr", "checkout");
}

/// <summary>
/// Close a merge request.
/// <p>
/// Close a merge request.
/// </p>
/// Usage: glab mr close [&lt;id&gt; | &lt;branch&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/close">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Branch">The &lt;c&gt;branch&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrClose(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Id = "",
    string Branch = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrClose(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrClose()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "close");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Close a merge request.", ShortName, "mr", "close");
}

/// <summary>
/// Create a new merge request.
/// <p>
/// Create a new merge request.
/// </p>
/// Usage: glab mr create [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/create">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Attach">(EXPERIMENTAL) Upload a file and reference it at the end of the comment. Use '-' to read the file from standard input. Repeat the flag to attach multiple files.</param>
/// <param name="Label">Filter incident by label &lt;name&gt;. Multiple labels can be comma-separated or specified by repeating the flag.</param>
/// <param name="Reviewer">Request review from users by their usernames. Multiple usernames can be comma-separated or specified by repeating the flag.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AllowCollaboration">Allow commits from other members. Set to true/false to override project defaults, or omit to use project settings.</param>
/// <param name="Assignee">Filter incident by assignee &lt;username&gt;, @me, @none (unassigned), or @any (assigned).</param>
/// <param name="AutoMerge">Set the merge request to merge when all merge checks pass.</param>
/// <param name="CopyIssueLabels">Copy labels from issue to the merge request. Used with --related-issue.</param>
/// <param name="CreateSourceBranch">Create a source branch if it does not exist.</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="DescriptionFile">Read the issue description from a file. Use '-' to read from standard input.</param>
/// <param name="Draft">Mark merge request as a draft.</param>
/// <param name="Fill">Do not prompt for title or description, and just use commit info. Pushes the branch unless --push=false is set.</param>
/// <param name="FillCommitBody">Fill description with each commit body when multiple commits. Can only be used with --fill.</param>
/// <param name="Head">Select another head repository using the OWNER/REPO or `GROUP/NAMESPACE/REPO` format, the project ID, or the full URL.</param>
/// <param name="Milestone">Filter incident by milestone &lt;title&gt;.</param>
/// <param name="NoEditor">Don't open editor to enter a description. If set to true, uses prompt.</param>
/// <param name="Push">Push committed changes before creating the merge request. Make sure you have committed changes. Defaults to true with --fill. Use --push=false to skip the push.</param>
/// <param name="Recover">Save the options to a file if the issue fails to be created. If the file exists, the options will be loaded from the recovery file. (EXPERIMENTAL)</param>
/// <param name="RelatedIssue">Create a merge request for an issue. If --title is not provided, uses the issue title.</param>
/// <param name="RemoveSourceBranch">Remove source branch on merge. Set to true/false to override project defaults, or omit to use project settings.</param>
/// <param name="Signoff">Append a DCO signoff to the merge request description.</param>
/// <param name="SourceBranch">Create a merge request from this branch. Default is the current branch.</param>
/// <param name="SquashBeforeMerge">Squash commits into a single commit when merging. Set to true/false to override project defaults, or omit to use project settings.</param>
/// <param name="TargetBranch">The target or base branch into which you want your code merged into.</param>
/// <param name="Template">Template to pre-populate the description. A name is looked up in '.gitlab/issue_templates/' of the local repository or, with --repo, among the templates of that project on its default branch. The '.md' extension is optional. A value that is absolute or contains a path separator is read as a local file path, for example '~/templates/bug.md'.</param>
/// <param name="Title">New deploy key's title.</param>
/// <param name="Web">Skip the login type prompt and use web/OAuth login.</param>
/// <param name="Wip">Alias for --draft.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Attach,
    IEnumerable<string> Label,
    IEnumerable<string> Reviewer,
    bool? AllowCollaboration = null,
    string Assignee = "",
    bool? AutoMerge = null,
    bool? CopyIssueLabels = null,
    bool? CreateSourceBranch = null,
    string Description = "",
    string DescriptionFile = "",
    bool? Draft = null,
    bool? Fill = null,
    bool? FillCommitBody = null,
    string Head = "",
    string Milestone = "",
    bool? NoEditor = null,
    bool? Push = null,
    bool? Recover = null,
    string RelatedIssue = "",
    bool? RemoveSourceBranch = null,
    bool? Signoff = null,
    string SourceBranch = "",
    bool? SquashBeforeMerge = null,
    string TargetBranch = "",
    string Template = "",
    string Title = "",
    bool? Web = null,
    bool? Wip = null,
    bool? Yes = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrCreate(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrCreate()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "create");
        cmd = cmd.AddArgs(Attach.ToArgs("--attach", ""));
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Reviewer.ToArgs("--reviewer", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(DescriptionFile.ToArgs("--description-file", ""));
        cmd = cmd.AddArgs(Head.ToArgs("--head", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(RelatedIssue.ToArgs("--related-issue", ""));
        cmd = cmd.AddArgs(SourceBranch.ToArgs("--source-branch", ""));
        cmd = cmd.AddArgs(TargetBranch.ToArgs("--target-branch", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--allow-collaboration", AllowCollaboration),
            ("--auto-merge", AutoMerge),
            ("--copy-issue-labels", CopyIssueLabels),
            ("--create-source-branch", CreateSourceBranch),
            ("--draft", Draft),
            ("--fill", Fill),
            ("--fill-commit-body", FillCommitBody),
            ("--no-editor", NoEditor),
            ("--push", Push),
            ("--recover", Recover),
            ("--remove-source-branch", RemoveSourceBranch),
            ("--signoff", Signoff),
            ("--squash-before-merge", SquashBeforeMerge),
            ("--web", Web),
            ("--wip", Wip),
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new merge request.", ShortName, "mr", "create");
}

/// <summary>
/// Delete a merge request.
/// <p>
/// Delete a merge request.
/// </p>
/// Usage: glab mr delete [&lt;id&gt; | &lt;branch&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Branch">The &lt;c&gt;branch&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Id = "",
    string Branch = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "delete");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a merge request.", ShortName, "mr", "delete");
}

/// <summary>
/// View changes in a merge request.
/// <p>
/// View changes in a merge request.
/// </p>
/// Usage: glab mr diff [&lt;id&gt; | &lt;branch&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/diff">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Color">Color of the label, in plain or HEX code. (default '#428BCA')</param>
/// <param name="Raw">Use raw diff format that can be piped to commands.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Branch">The &lt;c&gt;branch&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrDiff(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Color = "",
    bool? Raw = null,
    string Repo = "",
    string Id = "",
    string Branch = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrDiff(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrDiff()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "diff");
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--raw", Raw)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View changes in a merge request.", ShortName, "mr", "diff");
}

/// <summary>
/// The glab mr for command.
/// <p>
/// The glab mr for command.
/// </p>
/// Usage: glab mr for [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/for">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Label">Filter incident by label &lt;name&gt;. Multiple labels can be comma-separated or specified by repeating the flag.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AllowCollaboration">Allow commits from other members. Set to true/false to override project defaults, or omit to use project settings.</param>
/// <param name="Assignee">Filter incident by assignee &lt;username&gt;, @me, @none (unassigned), or @any (assigned).</param>
/// <param name="Draft">Mark merge request as a draft.</param>
/// <param name="Milestone">Filter incident by milestone &lt;title&gt;.</param>
/// <param name="RemoveSourceBranch">Remove source branch on merge. Set to true/false to override project defaults, or omit to use project settings.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="TargetBranch">The target or base branch into which you want your code merged into.</param>
/// <param name="Wip">Alias for --draft.</param>
/// <param name="WithLabels">Copy labels from issue to the merge request.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrFor(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Label,
    bool? AllowCollaboration = null,
    string Assignee = "",
    bool? Draft = null,
    string Milestone = "",
    bool? RemoveSourceBranch = null,
    string Repo = "",
    string TargetBranch = "",
    bool? Wip = null,
    bool? WithLabels = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrFor(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrFor()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "for");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(TargetBranch.ToArgs("--target-branch", ""));
        cmd = cmd.AddBooleanArgs(
            ("--allow-collaboration", AllowCollaboration),
            ("--draft", Draft),
            ("--remove-source-branch", RemoveSourceBranch),
            ("--wip", Wip),
            ("--with-labels", WithLabels)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab mr for command.", ShortName, "mr", "for");
}

/// <summary>
/// Get issues that close when a merge request is merged.
/// <p>
/// Get issues that close when a merge request is merged.
/// </p>
/// Usage: glab mr issues [&lt;id&gt; | &lt;branch&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/issues">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Branch">The &lt;c&gt;branch&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrIssues(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Id = "",
    string Branch = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrIssues(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrIssues()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "issues");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get issues that close when a merge request is merged.", ShortName, "mr", "issues");
}

/// <summary>
/// List merge requests.
/// <p>
/// List merge requests.
/// </p>
/// Usage: glab mr list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Label">Filter incident by label &lt;name&gt;. Multiple labels can be comma-separated or specified by repeating the flag.</param>
/// <param name="NotLabel">Filter incident by lack of label &lt;name&gt;. Multiple labels can be comma-separated or specified by repeating the flag.</param>
/// <param name="Reviewer">Request review from users by their usernames. Multiple usernames can be comma-separated or specified by repeating the flag.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Check the authentication status of all configured instances.</param>
/// <param name="Assignee">Filter incident by assignee &lt;username&gt;, @me, @none (unassigned), or @any (assigned).</param>
/// <param name="Author">Filter incident by author &lt;username&gt;.</param>
/// <param name="Closed">Get only closed incidents.</param>
/// <param name="CreatedAfter">Filter incidents created after a certain date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="CreatedBefore">Filter incidents created before a certain date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="DeployedAfter">Filter merge requests deployed after a certain date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="DeployedBefore">Filter merge requests deployed before a certain date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="Draft">Mark merge request as a draft.</param>
/// <param name="Environment">Filter merge requests deployed to the given environment &lt;name&gt;.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Merged">Get only merged merge requests.</param>
/// <param name="Milestone">Filter incident by milestone &lt;title&gt;.</param>
/// <param name="NotDraft">Filter by non-draft merge requests.</param>
/// <param name="Order">Order pipelines by this field. Options: id, status, ref, updated_at, user_id. (default 'id')</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Search">Search &lt;string&gt; in the fields defined by '--in'.</param>
/// <param name="Sort">Sort direction for '--order': asc or desc. (default 'desc')</param>
/// <param name="SourceBranch">Create a merge request from this branch. Default is the current branch.</param>
/// <param name="TargetBranch">The target or base branch into which you want your code merged into.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Label,
    IEnumerable<string> NotLabel,
    IEnumerable<string> Reviewer,
    bool? All = null,
    string Assignee = "",
    string Author = "",
    bool? Closed = null,
    string CreatedAfter = "",
    string CreatedBefore = "",
    string DeployedAfter = "",
    string DeployedBefore = "",
    bool? Draft = null,
    string Environment = "",
    string Group = "",
    string Jq = "",
    bool? Merged = null,
    string Milestone = "",
    bool? NotDraft = null,
    string Order = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string Repo = "",
    string Search = "",
    string Sort = "",
    string SourceBranch = "",
    string TargetBranch = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrList(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrList()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "list");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(NotLabel.ToArgs("--not-label", ""));
        cmd = cmd.AddArgs(Reviewer.ToArgs("--reviewer", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Author.ToArgs("--author", ""));
        cmd = cmd.AddArgs(CreatedAfter.ToArgs("--created-after", ""));
        cmd = cmd.AddArgs(CreatedBefore.ToArgs("--created-before", ""));
        cmd = cmd.AddArgs(DeployedAfter.ToArgs("--deployed-after", ""));
        cmd = cmd.AddArgs(DeployedBefore.ToArgs("--deployed-before", ""));
        cmd = cmd.AddArgs(Environment.ToArgs("--environment", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Search.ToArgs("--search", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(SourceBranch.ToArgs("--source-branch", ""));
        cmd = cmd.AddArgs(TargetBranch.ToArgs("--target-branch", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--closed", Closed),
            ("--draft", Draft),
            ("--merged", Merged),
            ("--not-draft", NotDraft)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List merge requests.", ShortName, "mr", "list");
}

/// <summary>
/// Merge or accept a merge request.
/// <p>
/// Merge or accept a merge request.
/// </p>
/// Usage: glab mr merge [&lt;id | branch&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/merge">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AutoMerge">Set the merge request to merge when all merge checks pass.</param>
/// <param name="Message">Message text.</param>
/// <param name="Rebase">Rebase the commits onto the base branch.</param>
/// <param name="RemoveSourceBranch">Remove source branch on merge. Set to true/false to override project defaults, or omit to use project settings.</param>
/// <param name="Sha">Return only pipelines with the given SHA.</param>
/// <param name="SkipCi">Add [ci skip] to the commit that lands on the target branch.</param>
/// <param name="Squash">Squash commits on merge.</param>
/// <param name="SquashMessage">Custom squash commit message.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrMerge(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? AutoMerge = null,
    string Message = "",
    bool? Rebase = null,
    bool? RemoveSourceBranch = null,
    string Sha = "",
    bool? SkipCi = null,
    bool? Squash = null,
    string SquashMessage = "",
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
    public GitLabMrMerge(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrMerge()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "merge");
        cmd = cmd.AddArgs(Message.ToArgs("--message", ""));
        cmd = cmd.AddArgs(Sha.ToArgs("--sha", ""));
        cmd = cmd.AddArgs(SquashMessage.ToArgs("--squash-message", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--auto-merge", AutoMerge),
            ("--rebase", Rebase),
            ("--remove-source-branch", RemoveSourceBranch),
            ("--skip-ci", SkipCi),
            ("--squash", Squash),
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Merge or accept a merge request.", ShortName, "mr", "merge");
}

/// <summary>
/// Manage comments and discussions on a merge request.
/// <p>
/// Manage comments and discussions on a merge request.
/// </p>
/// Usage: glab mr note [&lt;id&gt; | &lt;branch&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/note">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Branch">The &lt;c&gt;branch&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrNote(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Id = "",
    string Branch = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrNote(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrNote()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "note");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage comments and discussions on a merge request.", ShortName, "mr", "note");
}

/// <summary>
/// Rebase the source branch of a merge request against its target branch.
/// <p>
/// Rebase the source branch of a merge request against its target branch.
/// </p>
/// Usage: glab mr rebase [&lt;id&gt; | &lt;branch&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/rebase">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="SkipCi">Add [ci skip] to the commit that lands on the target branch.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Branch">The &lt;c&gt;branch&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrRebase(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? SkipCi = null,
    string Repo = "",
    string Id = "",
    string Branch = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrRebase(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrRebase()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "rebase");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--skip-ci", SkipCi)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Rebase the source branch of a merge request against its target branch.", ShortName, "mr", "rebase");
}

/// <summary>
/// Reopen a merge request.
/// <p>
/// Reopen a merge request.
/// </p>
/// Usage: glab mr reopen [&lt;id&gt;... | &lt;branch&gt;...] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/reopen">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument. Several values are allowed.</param>
/// <param name="Branch">The &lt;c&gt;branch&lt;/c&gt; argument. Several values are allowed.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrReopen(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Id = "",
    string Branch = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrReopen(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrReopen()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "reopen");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Reopen a merge request.", ShortName, "mr", "reopen");
}

/// <summary>
/// Revoke approval on a merge request.
/// <p>
/// Revoke approval on a merge request.
/// </p>
/// Usage: glab mr revoke [&lt;id&gt; | &lt;branch&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/revoke">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Branch">The &lt;c&gt;branch&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrRevoke(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Id = "",
    string Branch = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrRevoke(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrRevoke()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "revoke");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Revoke approval on a merge request.", ShortName, "mr", "revoke");
}

/// <summary>
/// Subscribe to a merge request.
/// <p>
/// Subscribe to a merge request.
/// </p>
/// Usage: glab mr subscribe [&lt;id&gt; | &lt;branch&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/subscribe">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Branch">The &lt;c&gt;branch&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrSubscribe(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Id = "",
    string Branch = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrSubscribe(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrSubscribe()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "subscribe");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Subscribe to a merge request.", ShortName, "mr", "subscribe");
}

/// <summary>
/// Add a to-do item to a merge request.
/// <p>
/// Add a to-do item to a merge request.
/// </p>
/// Usage: glab mr todo [&lt;id&gt; | &lt;branch&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/todo">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Branch">The &lt;c&gt;branch&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrTodo(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Id = "",
    string Branch = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrTodo(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrTodo()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "todo");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add a to-do item to a merge request.", ShortName, "mr", "todo");
}

/// <summary>
/// Unsubscribe from a merge request.
/// <p>
/// Unsubscribe from a merge request.
/// </p>
/// Usage: glab mr unsubscribe [&lt;id&gt; | &lt;branch&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/unsubscribe">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Branch">The &lt;c&gt;branch&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrUnsubscribe(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Id = "",
    string Branch = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrUnsubscribe(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrUnsubscribe()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "unsubscribe");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Unsubscribe from a merge request.", ShortName, "mr", "unsubscribe");
}

/// <summary>
/// Update a merge request.
/// <p>
/// Update a merge request.
/// </p>
/// Usage: glab mr update [&lt;id&gt; | &lt;branch&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/update">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Attach">(EXPERIMENTAL) Upload a file and reference it at the end of the comment. Use '-' to read the file from standard input. Repeat the flag to attach multiple files.</param>
/// <param name="Label">Filter incident by label &lt;name&gt;. Multiple labels can be comma-separated or specified by repeating the flag.</param>
/// <param name="Reviewer">Request review from users by their usernames. Multiple usernames can be comma-separated or specified by repeating the flag.</param>
/// <param name="Unlabel">Remove labels.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Assignee">Filter incident by assignee &lt;username&gt;, @me, @none (unassigned), or @any (assigned).</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="DescriptionFile">Read the issue description from a file. Use '-' to read from standard input.</param>
/// <param name="Draft">Mark merge request as a draft.</param>
/// <param name="Fill">Do not prompt for title or description, and just use commit info. Pushes the branch unless --push=false is set.</param>
/// <param name="FillCommitBody">Fill description with each commit body when multiple commits. Can only be used with --fill.</param>
/// <param name="FillDescription">Fill only the description from commit info.</param>
/// <param name="FillTitle">Fill only the title from commit info (requires exactly one commit).</param>
/// <param name="LockDiscussion">Lock discussion on issue.</param>
/// <param name="Milestone">Filter incident by milestone &lt;title&gt;.</param>
/// <param name="Ready">Mark merge request as ready to be reviewed and merged.</param>
/// <param name="RemoveSourceBranch">Remove source branch on merge. Set to true/false to override project defaults, or omit to use project settings.</param>
/// <param name="SquashBeforeMerge">Squash commits into a single commit when merging. Set to true/false to override project defaults, or omit to use project settings.</param>
/// <param name="State">State of the milestone. Can be 'activate' or 'close'.</param>
/// <param name="TargetBranch">The target or base branch into which you want your code merged into.</param>
/// <param name="Title">New deploy key's title.</param>
/// <param name="Unassign">Unassign all users.</param>
/// <param name="UnlockDiscussion">Unlock discussion on issue.</param>
/// <param name="Wip">Alias for --draft.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Branch">The &lt;c&gt;branch&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Attach,
    IEnumerable<string> Label,
    IEnumerable<string> Reviewer,
    IEnumerable<string> Unlabel,
    string Assignee = "",
    string Description = "",
    string DescriptionFile = "",
    bool? Draft = null,
    bool? Fill = null,
    bool? FillCommitBody = null,
    bool? FillDescription = null,
    bool? FillTitle = null,
    bool? LockDiscussion = null,
    string Milestone = "",
    bool? Ready = null,
    bool? RemoveSourceBranch = null,
    bool? SquashBeforeMerge = null,
    string State = "",
    string TargetBranch = "",
    string Title = "",
    bool? Unassign = null,
    bool? UnlockDiscussion = null,
    bool? Wip = null,
    bool? Yes = null,
    string Repo = "",
    string Id = "",
    string Branch = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabMrUpdate(params string[] args)
        : this(args, [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrUpdate()
        : this([], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "update");
        cmd = cmd.AddArgs(Attach.ToArgs("--attach", ""));
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Reviewer.ToArgs("--reviewer", ""));
        cmd = cmd.AddArgs(Unlabel.ToArgs("--unlabel", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(DescriptionFile.ToArgs("--description-file", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(State.ToArgs("--state", ""));
        cmd = cmd.AddArgs(TargetBranch.ToArgs("--target-branch", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--draft", Draft),
            ("--fill", Fill),
            ("--fill-commit-body", FillCommitBody),
            ("--fill-description", FillDescription),
            ("--fill-title", FillTitle),
            ("--lock-discussion", LockDiscussion),
            ("--ready", Ready),
            ("--remove-source-branch", RemoveSourceBranch),
            ("--squash-before-merge", SquashBeforeMerge),
            ("--unassign", Unassign),
            ("--unlock-discussion", UnlockDiscussion),
            ("--wip", Wip),
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update a merge request.", ShortName, "mr", "update");
}

/// <summary>
/// Display the title, body, and other information about a merge request.
/// <p>
/// Display the title, body, and other information about a merge request.
/// </p>
/// Usage: glab mr view [&lt;id | branch&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/mr/view">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Comments">Show incident comments and activities.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Resolved">Show only resolved discussions (implies --comments).</param>
/// <param name="SystemLogs">Show system activities and logs.</param>
/// <param name="Unresolved">Show only unresolved discussions (implies --comments).</param>
/// <param name="Web">Skip the login type prompt and use web/OAuth login.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabMrView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Comments = null,
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    bool? Resolved = null,
    bool? SystemLogs = null,
    bool? Unresolved = null,
    bool? Web = null,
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
    public GitLabMrView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabMrView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mr", "view");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--comments", Comments),
            ("--resolved", Resolved),
            ("--system-logs", SystemLogs),
            ("--unresolved", Unresolved),
            ("--web", Web)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Display the title, body, and other information about a merge request.", ShortName, "mr", "view");
}

/// <summary>
/// Work with the OpenTofu or Terraform integration.
/// <p>
/// Work with the OpenTofu or Terraform integration.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/opentofu">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabOpentofu(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabOpentofu(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabOpentofu()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("opentofu");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Work with the OpenTofu or Terraform integration.", ShortName, "opentofu");
}

/// <summary>
/// Initialize OpenTofu or Terraform.
/// <p>
/// Initialize OpenTofu or Terraform.
/// </p>
/// Usage: glab opentofu init &lt;state&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/opentofu/init">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Binary">Name or path of the OpenTofu or Terraform binary to use for the initialization. (default 'tofu')</param>
/// <param name="Directory">Directory of the OpenTofu or Terraform project to initialize. (default '.')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="State">The &lt;c&gt;state&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabOpentofuInit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Binary = "",
    string Directory = "",
    string Repo = "",
    string State = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabOpentofuInit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabOpentofuInit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("opentofu", "init");
        cmd = cmd.AddArgs(Binary.ToArgs("--binary", ""));
        cmd = cmd.AddArgs(Directory.ToArgs("--directory", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(State.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Initialize OpenTofu or Terraform.", ShortName, "opentofu", "init");
}

/// <summary>
/// Work with the OpenTofu or Terraform states.
/// <p>
/// Work with the OpenTofu or Terraform states.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/opentofu/state">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabOpentofuState(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabOpentofuState(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabOpentofuState()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("opentofu", "state");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Work with the OpenTofu or Terraform states.", ShortName, "opentofu", "state");
}

/// <summary>
/// Manage packages in the GitLab package registry.
/// <p>
/// Manage packages in the GitLab package registry.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/packages">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabPackages(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabPackages(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabPackages()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("packages");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage packages in the GitLab package registry.", ShortName, "packages");
}

/// <summary>
/// Delete a package from a project's package registry.
/// <p>
/// Delete a package from a project's package registry.
/// </p>
/// Usage: glab packages delete [&lt;id&gt; | --id &lt;id&gt; | --name &lt;name&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/packages/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Id">ID of the package to remove.</param>
/// <param name="Name">Return only pipelines with the given name.</param>
/// <param name="PackageType">Type of the package to remove, used with --name. One of: cargo, composer, conan, debian, generic, golang, helm, maven, ml_model, npm, nuget, pypi, rpm, rubygems, terraform_module. (default 'generic')</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id2">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Id3">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Name2">The &lt;c&gt;name&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabPackagesDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    int? Id = null,
    string Name = "",
    string PackageType = "",
    bool? Yes = null,
    string Repo = "",
    string Id2 = "",
    string Id3 = "",
    string Name2 = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabPackagesDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabPackagesDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("packages", "delete");
        cmd = cmd.AddArgs(Id.ToArgs("--id", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(PackageType.ToArgs("--package-type", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id2.ToArg());
        cmd = cmd.AddNotEmptyArgs(Id3.ToArg());
        cmd = cmd.AddNotEmptyArgs(Name2.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a package from a project's package registry.", ShortName, "packages", "delete");
}

/// <summary>
/// Download a file from a project's package registry.
/// <p>
/// Download a file from a project's package registry.
/// </p>
/// Usage: glab packages download --name &lt;package&gt; --version &lt;version&gt; --filename &lt;file&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/packages/download">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Filename">Name of the file within the package to download.</param>
/// <param name="Force">Reset local branch to remote when they have diverged. Refuses if working tree has changes that would be lost.</param>
/// <param name="Name">Return only pipelines with the given name.</param>
/// <param name="NoVerify">Do not verify the checksum of the downloaded file. Warning: when enabled, this setting allows the download of files that are corrupt or tampered with.</param>
/// <param name="Path">Path to download the artifact files. (default './')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Package">The &lt;c&gt;package&lt;/c&gt; argument.</param>
/// <param name="Version">The &lt;c&gt;version&lt;/c&gt; argument.</param>
/// <param name="File">The &lt;c&gt;file&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabPackagesDownload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Filename = "",
    bool? Force = null,
    string Name = "",
    bool? NoVerify = null,
    string Path = "",
    string Repo = "",
    string Package = "",
    string Version = "",
    string File = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabPackagesDownload(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabPackagesDownload()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("packages", "download");
        cmd = cmd.AddArgs(Filename.ToArgs("--filename", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Path.ToArgs("--path", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force),
            ("--no-verify", NoVerify)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Package.ToArg());
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());
        cmd = cmd.AddNotEmptyArgs(File.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Download a file from a project's package registry.", ShortName, "packages", "download");
}

/// <summary>
/// List packages in a project's package registry.
/// <p>
/// List packages in a project's package registry.
/// </p>
/// Usage: glab packages list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/packages/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Name">Return only pipelines with the given name.</param>
/// <param name="PackageType">Type of the package to remove, used with --name. One of: cargo, composer, conan, debian, generic, golang, helm, maven, ml_model, npm, nuget, pypi, rpm, rubygems, terraform_module. (default 'generic')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabPackagesList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Name = "",
    string PackageType = "",
    int? Page = null,
    int? PerPage = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabPackagesList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabPackagesList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("packages", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(PackageType.ToArgs("--package-type", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List packages in a project's package registry.", ShortName, "packages", "list");
}

/// <summary>
/// Upload a file to a project's package registry.
/// <p>
/// Upload a file to a project's package registry.
/// </p>
/// Usage: glab packages upload &lt;file&gt; --name &lt;package&gt; --version &lt;version&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/packages/upload">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Filename">Name of the file within the package to download.</param>
/// <param name="Name">Return only pipelines with the given name.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="File">The &lt;c&gt;file&lt;/c&gt; argument.</param>
/// <param name="Package">The &lt;c&gt;package&lt;/c&gt; argument.</param>
/// <param name="Version">The &lt;c&gt;version&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabPackagesUpload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Filename = "",
    string Name = "",
    string Repo = "",
    string File = "",
    string Package = "",
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabPackagesUpload(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabPackagesUpload()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("packages", "upload");
        cmd = cmd.AddArgs(Filename.ToArgs("--filename", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(File.ToArg());
        cmd = cmd.AddNotEmptyArgs(Package.ToArg());
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Upload a file to a project's package registry.", ShortName, "packages", "upload");
}

/// <summary>
/// Manage GitLab releases.
/// <p>
/// Manage GitLab releases.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/release">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRelease(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRelease(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRelease()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("release");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage GitLab releases.", ShortName, "release");
}

/// <summary>
/// Create a new GitLab release, or update an existing one.
/// <p>
/// Create a new GitLab release, or update an existing one.
/// </p>
/// Usage: glab release create &lt;tag&gt; [&lt;files&gt;...] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/release/create">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AssetsLinks">JSON string representation of assets links. See Examples for usage.</param>
/// <param name="Milestone">Filter incident by milestone &lt;title&gt;.</param>
/// <param name="Name">Return only pipelines with the given name.</param>
/// <param name="NoCloseMilestone">Prevent closing milestones after creating the release.</param>
/// <param name="NoUpdate">Prevent updating the existing release.</param>
/// <param name="Notes">The release notes or description. Accepts Markdown.</param>
/// <param name="NotesFile">Read release notes 'file'. To read from stdin, use '-'. If both --notes and --notes-file are set, --notes takes precedence.</param>
/// <param name="PackageName">The package name, when uploading assets to the generic package release with --use-package-registry. (default 'release-assets')</param>
/// <param name="PublishToCatalog">(EXPERIMENTAL) Publish the release to the GitLab CI/CD catalog.</param>
/// <param name="Ref">When '--dry-run' is true, sets the branch or tag context for validating the CI/CD YAML configuration.</param>
/// <param name="ReleasedAt">ISO 8601 datetime when the release was ready. Defaults to the current datetime.</param>
/// <param name="TagMessage">Message to use if creating a new annotated tag.</param>
/// <param name="UsePackageRegistry">Upload release assets to the generic package registry of the project. Overrides the GITLAB_RELEASE_ASSETS_USE_PACKAGE_REGISTRY environment variable.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Tag">The &lt;c&gt;tag&lt;/c&gt; argument.</param>
/// <param name="Files">The &lt;c&gt;files&lt;/c&gt; argument. Several values are allowed.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabReleaseCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string AssetsLinks = "",
    string Milestone = "",
    string Name = "",
    bool? NoCloseMilestone = null,
    bool? NoUpdate = null,
    string Notes = "",
    string NotesFile = "",
    string PackageName = "",
    bool? PublishToCatalog = null,
    string Ref = "",
    string ReleasedAt = "",
    string TagMessage = "",
    bool? UsePackageRegistry = null,
    string Repo = "",
    string Tag = "",
    string Files = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabReleaseCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabReleaseCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("release", "create");
        cmd = cmd.AddArgs(AssetsLinks.ToArgs("--assets-links", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Notes.ToArgs("--notes", ""));
        cmd = cmd.AddArgs(NotesFile.ToArgs("--notes-file", ""));
        cmd = cmd.AddArgs(PackageName.ToArgs("--package-name", ""));
        cmd = cmd.AddArgs(Ref.ToArgs("--ref", ""));
        cmd = cmd.AddArgs(ReleasedAt.ToArgs("--released-at", ""));
        cmd = cmd.AddArgs(TagMessage.ToArgs("--tag-message", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-close-milestone", NoCloseMilestone),
            ("--no-update", NoUpdate),
            ("--publish-to-catalog", PublishToCatalog),
            ("--use-package-registry", UsePackageRegistry)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Tag.ToArg());
        cmd = cmd.AddNotEmptyArgs(Files.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new GitLab release, or update an existing one.", ShortName, "release", "create");
}

/// <summary>
/// Delete a GitLab release.
/// <p>
/// Delete a GitLab release.
/// </p>
/// Usage: glab release delete &lt;tag&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/release/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="WithTag">Delete the associated tag.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Tag">The &lt;c&gt;tag&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabReleaseDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? WithTag = null,
    bool? Yes = null,
    string Repo = "",
    string Tag = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabReleaseDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabReleaseDelete()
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
            ("--with-tag", WithTag),
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Tag.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a GitLab release.", ShortName, "release", "delete");
}

/// <summary>
/// Download asset files from a GitLab release.
/// <p>
/// Download asset files from a GitLab release.
/// </p>
/// Usage: glab release download [&lt;tag&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/release/download">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="AssetName">Download only assets that match the name or a glob pattern.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Clobber">Overwrite files that already exist in the download directory.</param>
/// <param name="Dir">Print the configuration directory instead of the configuration file.</param>
/// <param name="SkipExisting">Keep files that already exist in the download directory, and download only the missing assets.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Tag">The &lt;c&gt;tag&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabReleaseDownload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> AssetName,
    bool? Clobber = null,
    bool? Dir = null,
    bool? SkipExisting = null,
    string Repo = "",
    string Tag = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabReleaseDownload(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabReleaseDownload()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("release", "download");
        cmd = cmd.AddArgs(AssetName.ToArgs("--asset-name", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--clobber", Clobber),
            ("--dir", Dir),
            ("--skip-existing", SkipExisting)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Tag.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Download asset files from a GitLab release.", ShortName, "release", "download");
}

/// <summary>
/// List releases in a repository.
/// <p>
/// List releases in a repository.
/// </p>
/// Usage: glab release list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/release/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabReleaseList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabReleaseList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabReleaseList()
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
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List releases in a repository.", ShortName, "release", "list");
}

/// <summary>
/// Upload release asset files or links to a GitLab release.
/// <p>
/// Upload release asset files or links to a GitLab release.
/// </p>
/// Usage: glab release upload &lt;tag&gt; [&lt;files&gt;...] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/release/upload">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AssetsLinks">JSON string representation of assets links. See Examples for usage.</param>
/// <param name="PackageName">The package name, when uploading assets to the generic package release with --use-package-registry. (default 'release-assets')</param>
/// <param name="UsePackageRegistry">Upload release assets to the generic package registry of the project. Overrides the GITLAB_RELEASE_ASSETS_USE_PACKAGE_REGISTRY environment variable.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Tag">The &lt;c&gt;tag&lt;/c&gt; argument.</param>
/// <param name="Files">The &lt;c&gt;files&lt;/c&gt; argument. Several values are allowed.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabReleaseUpload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string AssetsLinks = "",
    string PackageName = "",
    bool? UsePackageRegistry = null,
    string Repo = "",
    string Tag = "",
    string Files = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabReleaseUpload(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabReleaseUpload()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("release", "upload");
        cmd = cmd.AddArgs(AssetsLinks.ToArgs("--assets-links", ""));
        cmd = cmd.AddArgs(PackageName.ToArgs("--package-name", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--use-package-registry", UsePackageRegistry)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Tag.ToArg());
        cmd = cmd.AddNotEmptyArgs(Files.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Upload release asset files or links to a GitLab release.", ShortName, "release", "upload");
}

/// <summary>
/// View information about a GitLab release.
/// <p>
/// View information about a GitLab release.
/// </p>
/// Usage: glab release view [&lt;tag&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/release/view">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Web">Skip the login type prompt and use web/OAuth login.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Tag">The &lt;c&gt;tag&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabReleaseView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Output = "",
    bool? Web = null,
    string Repo = "",
    string Tag = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabReleaseView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabReleaseView()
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
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--web", Web)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Tag.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View information about a GitLab release.", ShortName, "release", "view");
}

/// <summary>
/// The glab repo command.
/// <p>
/// The glab repo command.
/// </p>
/// Usage: glab repo &lt;command&gt; [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepo(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepo(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepo()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab repo command.", ShortName, "repo");
}

/// <summary>
/// Get an archive of the repository.
/// <p>
/// Get an archive of the repository.
/// </p>
/// Usage: glab repo archive [&lt;repo&gt;] [&lt;dir&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/archive">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Optional. Specify format if you want a downloaded archive: tar.gz, tar.bz2, tbz, tbz2, tb2, bz2, tar, zip. (default 'zip')</param>
/// <param name="Sha">Return only pipelines with the given SHA.</param>
/// <param name="Repo">The &lt;c&gt;repo&lt;/c&gt; argument.</param>
/// <param name="Dir">The &lt;c&gt;dir&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoArchive(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Format = "",
    string Sha = "",
    string Repo = "",
    string Dir = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoArchive(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoArchive()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "archive");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Sha.ToArgs("--sha", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Repo.ToArg());
        cmd = cmd.AddNotEmptyArgs(Dir.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get an archive of the repository.", ShortName, "repo", "archive");
}

/// <summary>
/// Clone a GitLab repository or project.
/// <p>
/// Clone a GitLab repository or project.
/// </p>
/// Usage: glab repo clone [&lt;repo&gt; | -g &lt;group&gt;] [&lt;dir&gt;] [flags] [-- &lt;gitflags&gt;...]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/clone">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExcludeSubgroup">Skip projects in this subgroup, as a path relative to the group, not a numeric ID. Repeat the flag, or separate values with commas, to skip more than one. Projects shared from other namespaces are not affected. Used with the --group flag.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="PreserveNamespace">Clone the repository in a subdirectory based on namespace.</param>
/// <param name="LeafGroup">Clone into a directory named after the selected group instead of its full namespace path. Shared projects outside the group keep their full namespace. Requires --group and --preserve-namespace.</param>
/// <param name="Active">List only the tokens that are neither revoked nor expired.</param>
/// <param name="Archived">Limit by archived status. Use with '-a=false' to exclude archived repositories. Used with the --group flag.</param>
/// <param name="IncludeSubgroups">Include projects in subgroups of this group. Default is true. Used with the --group flag. (default true)</param>
/// <param name="Mine">Limit by projects in the group owned by the current authenticated user. Used with the --group flag.</param>
/// <param name="Visibility">Limit by visibility: public, internal, private. Used with the --group flag.</param>
/// <param name="WithIssuesEnabled">Limit by projects with the issues feature enabled. Default is false. Used with the --group flag.</param>
/// <param name="WithMrEnabled">Limit by projects with the merge request feature enabled. Default is false. Used with the --group flag.</param>
/// <param name="WithShared">Include projects shared to this group. Default is true. Used with the --group flag. (default true)</param>
/// <param name="Paginate">Make additional HTTP requests to fetch all pages of results.</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Wiki">Clone the project's wiki repository.</param>
/// <param name="Repo">The &lt;c&gt;repo&lt;/c&gt; argument.</param>
/// <param name="Group2">The &lt;c&gt;group&lt;/c&gt; argument.</param>
/// <param name="Dir">The &lt;c&gt;dir&lt;/c&gt; argument.</param>
/// <param name="Gitflags">The &lt;c&gt;gitflags&lt;/c&gt; argument. Several values are allowed.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoClone(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> ExcludeSubgroup,
    string Group = "",
    bool? PreserveNamespace = null,
    bool? LeafGroup = null,
    bool? Active = null,
    bool? Archived = null,
    bool? IncludeSubgroups = null,
    bool? Mine = null,
    string Visibility = "",
    bool? WithIssuesEnabled = null,
    bool? WithMrEnabled = null,
    bool? WithShared = null,
    bool? Paginate = null,
    int? Page = null,
    int? PerPage = null,
    bool? Wiki = null,
    string Repo = "",
    string Group2 = "",
    string Dir = "",
    string Gitflags = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoClone(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoClone()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "clone");
        cmd = cmd.AddArgs(ExcludeSubgroup.ToArgs("--exclude-subgroup", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Visibility.ToArgs("--visibility", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddBooleanArgs(
            ("--preserve-namespace", PreserveNamespace),
            ("--leaf-group", LeafGroup),
            ("--active", Active),
            ("--archived", Archived),
            ("--include-subgroups", IncludeSubgroups),
            ("--mine", Mine),
            ("--with-issues-enabled", WithIssuesEnabled),
            ("--with-mr-enabled", WithMrEnabled),
            ("--with-shared", WithShared),
            ("--paginate", Paginate),
            ("--wiki", Wiki)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Repo.ToArg());
        cmd = cmd.AddNotEmptyArgs(Group2.ToArg());
        cmd = cmd.AddNotEmptyArgs(Dir.ToArg());
        cmd = cmd.AddNotEmptyArgs(Gitflags.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Clone a GitLab repository or project.", ShortName, "repo", "clone");
}

/// <summary>
/// Get repository contributors list.
/// <p>
/// Get repository contributors list.
/// </p>
/// Usage: glab repo contributors [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/contributors">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Order">Order pipelines by this field. Options: id, status, ref, updated_at, user_id. (default 'id')</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Sort">Sort direction for '--order': asc or desc. (default 'desc')</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoContributors(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Order = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string Repo = "",
    string Sort = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoContributors(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoContributors()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "contributors");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get repository contributors list.", ShortName, "repo", "contributors");
}

/// <summary>
/// Create a new GitLab project/repository.
/// <p>
/// Create a new GitLab project/repository.
/// </p>
/// Usage: glab repo create [path] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/create">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Tag">The list of topics for the project.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DefaultBranch">Branch name for the new project, overriding both the GitLab instance default and your local git configuration.</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Internal">Create the note as an internal note, visible only to project members.</param>
/// <param name="Name">Return only pipelines with the given name.</param>
/// <param name="Private">Make project private: visible only to project members.</param>
/// <param name="Public">Make issue public.</param>
/// <param name="Readme">Initialize project with README.md. The repository is cloned locally after creation to ensure the local branch matches the remote.</param>
/// <param name="RemoteName">Remote name for the Git repository you're in. Defaults to origin if not provided. (default 'origin')</param>
/// <param name="SkipGitInit">Skip local repository setup (skips both 'git init' and cloning).</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Tag,
    string DefaultBranch = "",
    string Description = "",
    string Group = "",
    bool? Internal = null,
    string Name = "",
    bool? Private = null,
    bool? Public = null,
    string Readme = "",
    string RemoteName = "",
    bool? SkipGitInit = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoCreate(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoCreate()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "create");
        cmd = cmd.AddArgs(Tag.ToArgs("--tag", ""));
        cmd = cmd.AddArgs(DefaultBranch.ToArgs("--defaultBranch", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Readme.ToArgs("--readme", ""));
        cmd = cmd.AddArgs(RemoteName.ToArgs("--remoteName", ""));
        cmd = cmd.AddBooleanArgs(
            ("--internal", Internal),
            ("--private", Private),
            ("--public", Public),
            ("--skipGitInit", SkipGitInit)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new GitLab project/repository.", ShortName, "repo", "create");
}

/// <summary>
/// Delete an existing project on GitLab.
/// <p>
/// Delete an existing project on GitLab.
/// </p>
/// Usage: glab repo delete [[&lt;NAMESPACE&gt;/]&lt;NAME&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="NAMESPACE">The &lt;c&gt;NAMESPACE&lt;/c&gt; argument.</param>
/// <param name="NAME">The &lt;c&gt;NAME&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string NAMESPACE = "",
    string NAME = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoDelete()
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
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(NAMESPACE.ToArg());
        cmd = cmd.AddNotEmptyArgs(NAME.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete an existing project on GitLab.", ShortName, "repo", "delete");
}

/// <summary>
/// Fork a GitLab repository.
/// <p>
/// Fork a GitLab repository.
/// </p>
/// Usage: glab repo fork [&lt;repo&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/fork">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloneRepository">Clone the fork. Options: true, false.</param>
/// <param name="Name">Return only pipelines with the given name.</param>
/// <param name="Path">Path to download the artifact files. (default './')</param>
/// <param name="Remote">Add a remote for the fork. Options: true, false.</param>
/// <param name="Repo">The &lt;c&gt;repo&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoFork(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? CloneRepository = null,
    string Name = "",
    string Path = "",
    bool? Remote = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoFork(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoFork()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "fork");
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Path.ToArgs("--path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--clone", CloneRepository),
            ("--remote", Remote)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Repo.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Fork a GitLab repository.", ShortName, "repo", "fork");
}

/// <summary>
/// Get list of repositories.
/// <p>
/// Get list of repositories.
/// </p>
/// Usage: glab repo list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Check the authentication status of all configured instances.</param>
/// <param name="Archived">Limit by archived status. Use with '-a=false' to exclude archived repositories. Used with the --group flag.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="IncludeSubgroups">Include projects in subgroups of this group. Default is true. Used with the --group flag. (default true)</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Member">List only projects of which you are a member.</param>
/// <param name="Mine">Limit by projects in the group owned by the current authenticated user. Used with the --group flag.</param>
/// <param name="Order">Order pipelines by this field. Options: id, status, ref, updated_at, user_id. (default 'id')</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Sort">Sort direction for '--order': asc or desc. (default 'desc')</param>
/// <param name="Starred">List only starred projects.</param>
/// <param name="User">List user projects.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    bool? Archived = null,
    string Group = "",
    bool? IncludeSubgroups = null,
    string Jq = "",
    bool? Member = null,
    bool? Mine = null,
    string Order = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string Sort = "",
    bool? Starred = null,
    string User = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "list");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--archived", Archived),
            ("--include-subgroups", IncludeSubgroups),
            ("--member", Member),
            ("--mine", Mine),
            ("--starred", Starred)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get list of repositories.", ShortName, "repo", "list");
}

/// <summary>
/// The glab repo members command.
/// <p>
/// The glab repo members command.
/// </p>
/// Usage: glab repo members &lt;command&gt; [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/members">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoMembers(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoMembers(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoMembers()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "members");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab repo members command.", ShortName, "repo", "members");
}

/// <summary>
/// Configure mirroring on an existing project to sync with a remote repository.
/// <p>
/// Configure mirroring on an existing project to sync with a remote repository.
/// </p>
/// Usage: glab repo mirror [&lt;id | url | path&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/mirror">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AllowDivergence">Determines if divergent refs are skipped.</param>
/// <param name="Direction">Mirror direction. Options: pull, push. (default 'pull')</param>
/// <param name="Enabled">Determines if the mirror is enabled. (default true)</param>
/// <param name="ProtectedBranchesOnly">Determines if only protected branches are mirrored.</param>
/// <param name="Url">The target URL to which the repository is mirrored.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoMirror(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? AllowDivergence = null,
    string Direction = "",
    bool? Enabled = null,
    bool? ProtectedBranchesOnly = null,
    string Url = "",
    string Id = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoMirror(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoMirror()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "mirror");
        cmd = cmd.AddArgs(Direction.ToArgs("--direction", ""));
        cmd = cmd.AddArgs(Url.ToArgs("--url", ""));
        cmd = cmd.AddBooleanArgs(
            ("--allow-divergence", AllowDivergence),
            ("--enabled", Enabled),
            ("--protected-branches-only", ProtectedBranchesOnly)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Configure mirroring on an existing project to sync with a remote repository.", ShortName, "repo", "mirror");
}

/// <summary>
/// Delete local Git branches whose merge request has been merged.
/// <p>
/// Delete local Git branches whose merge request has been merged.
/// </p>
/// Usage: glab repo prune [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/prune">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Exclude">Branch name or glob pattern to exclude. Comma-separated or repeated.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DryRun">Simulate process, but do not delete anything.</param>
/// <param name="Merged">Get only merged merge requests.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoPrune(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Exclude,
    bool? DryRun = null,
    bool? Merged = null,
    bool? Yes = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoPrune(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoPrune()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "prune");
        cmd = cmd.AddArgs(Exclude.ToArgs("--exclude", ""));
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--merged", Merged),
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete local Git branches whose merge request has been merged.", ShortName, "repo", "prune");
}

/// <summary>
/// The glab repo publish command.
/// <p>
/// The glab repo publish command.
/// </p>
/// Usage: glab repo publish &lt;command&gt; [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/publish">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoPublish(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoPublish(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoPublish()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "publish");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab repo publish command.", ShortName, "repo", "publish");
}

/// <summary>
/// The glab repo remote command.
/// <p>
/// The glab repo remote command.
/// </p>
/// Usage: glab repo remote &lt;subcommand&gt; [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/remote">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Subcommand">The &lt;c&gt;subcommand&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoRemote(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Subcommand = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoRemote(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoRemote()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "remote");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Subcommand.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab repo remote command.", ShortName, "repo", "remote");
}

/// <summary>
/// Search for GitLab repositories and projects by name.
/// <p>
/// Search for GitLab repositories and projects by name.
/// </p>
/// Usage: glab repo search [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/search">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Search">Search &lt;string&gt; in the fields defined by '--in'.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoSearch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string Search = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoSearch(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoSearch()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "search");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Search.ToArgs("--search", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Search for GitLab repositories and projects by name.", ShortName, "repo", "search");
}

/// <summary>
/// Transfer a repository to a new namespace.
/// <p>
/// Transfer a repository to a new namespace.
/// </p>
/// Usage: glab repo transfer [repo] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/transfer">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="TargetNamespace">The namespace where your project should be transferred to.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoTransfer(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string TargetNamespace = "",
    bool? Yes = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoTransfer(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoTransfer()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "transfer");
        cmd = cmd.AddArgs(TargetNamespace.ToArgs("--target-namespace", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Transfer a repository to a new namespace.", ShortName, "repo", "transfer");
}

/// <summary>
/// Update an existing GitLab project or repository.
/// <p>
/// Update an existing GitLab project or repository.
/// </p>
/// Usage: glab repo update [path] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/update">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Archive">Whether the project should be archived.</param>
/// <param name="DefaultBranch">Branch name for the new project, overriding both the GitLab instance default and your local git configuration.</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Archive = null,
    string DefaultBranch = "",
    string Description = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("repo", "update");
        cmd = cmd.AddArgs(DefaultBranch.ToArgs("--defaultBranch", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddBooleanArgs(
            ("--archive", Archive)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update an existing GitLab project or repository.", ShortName, "repo", "update");
}

/// <summary>
/// View a project or repository.
/// <p>
/// View a project or repository.
/// </p>
/// Usage: glab repo view [repository] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/repo/view">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Branch">Get the pipeline for a branch. Defaults to the current branch.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Web">Skip the login type prompt and use web/OAuth login.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRepoView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Branch = "",
    string Jq = "",
    string Output = "",
    bool? Web = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRepoView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRepoView()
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
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddBooleanArgs(
            ("--web", Web)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View a project or repository.", ShortName, "repo", "view");
}

/// <summary>
/// The glab runner command.
/// <p>
/// The glab runner command.
/// </p>
/// Usage: glab runner &lt;command&gt; [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunner(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunner(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunner()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab runner command.", ShortName, "runner");
}

/// <summary>
/// Assign a runner to a project.
/// <p>
/// Assign a runner to a project.
/// </p>
/// Usage: glab runner assign &lt;runner-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner/assign">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="RunnerId">The &lt;c&gt;runner-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunnerAssign(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string RunnerId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunnerAssign(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunnerAssign()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner", "assign");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(RunnerId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Assign a runner to a project.", ShortName, "runner", "assign");
}

/// <summary>
/// Delete a runner.
/// <p>
/// Delete a runner.
/// </p>
/// Usage: glab runner delete &lt;runner-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Force">Reset local branch to remote when they have diverged. Refuses if working tree has changes that would be lost.</param>
/// <param name="RunnerId">The &lt;c&gt;runner-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunnerDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Force = null,
    string RunnerId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunnerDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunnerDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner", "delete");
        cmd = cmd.AddBooleanArgs(
            ("--force", Force)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(RunnerId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a runner.", ShortName, "runner", "delete");
}

/// <summary>
/// List jobs processed by a runner.
/// <p>
/// List jobs processed by a runner.
/// </p>
/// Usage: glab runner jobs &lt;runner-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner/jobs">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="OrderBy">Order jobs by: id. (default 'id')</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Sort">Sort direction for '--order': asc or desc. (default 'desc')</param>
/// <param name="Status">Delete pipelines by status: running, pending, success, failed, canceled, skipped, created, manual.</param>
/// <param name="RunnerId">The &lt;c&gt;runner-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunnerJobs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string OrderBy = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string Repo = "",
    string Sort = "",
    string Status = "",
    string RunnerId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunnerJobs(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunnerJobs()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner", "jobs");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(OrderBy.ToArgs("--order-by", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(Status.ToArgs("--status", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(RunnerId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List jobs processed by a runner.", ShortName, "runner", "jobs");
}

/// <summary>
/// List runners.
/// <p>
/// List runners.
/// </p>
/// Usage: glab runner list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Instance">List every deploy token on the instance instead of a project or group. Requires administrator access.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunnerList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    bool? Instance = null,
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunnerList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunnerList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner", "list");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--instance", Instance)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List runners.", ShortName, "runner", "list");
}

/// <summary>
/// List runner managers.
/// <p>
/// List runner managers.
/// </p>
/// Usage: glab runner managers &lt;runner-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner/managers">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="RunnerId">The &lt;c&gt;runner-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunnerManagers(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Output = "",
    string Repo = "",
    string RunnerId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunnerManagers(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunnerManagers()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner", "managers");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(RunnerId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List runner managers.", ShortName, "runner", "managers");
}

/// <summary>
/// Unassign a runner from a project.
/// <p>
/// Unassign a runner from a project.
/// </p>
/// Usage: glab runner unassign &lt;runner-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner/unassign">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="RunnerId">The &lt;c&gt;runner-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunnerUnassign(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string RunnerId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunnerUnassign(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunnerUnassign()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner", "unassign");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(RunnerId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Unassign a runner from a project.", ShortName, "runner", "unassign");
}

/// <summary>
/// Update a runner.
/// <p>
/// Update a runner.
/// </p>
/// Usage: glab runner update &lt;runner-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner/update">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Pause">Pause the runner.</param>
/// <param name="Unpause">Resume a paused runner.</param>
/// <param name="RunnerId">The &lt;c&gt;runner-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunnerUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Pause = null,
    bool? Unpause = null,
    string RunnerId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunnerUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunnerUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner", "update");
        cmd = cmd.AddBooleanArgs(
            ("--pause", Pause),
            ("--unpause", Unpause)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(RunnerId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update a runner.", ShortName, "runner", "update");
}

/// <summary>
/// The glab runner-controller command.
/// <p>
/// The glab runner-controller command.
/// </p>
/// Usage: glab runner-controller &lt;command&gt; [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner-controller">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunnerController(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunnerController(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunnerController()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner-controller");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab runner-controller command.", ShortName, "runner-controller");
}

/// <summary>
/// Create a runner controller. (EXPERIMENTAL)
/// <p>
/// Create a runner controller. (EXPERIMENTAL)
/// </p>
/// Usage: glab runner-controller create [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner-controller/create">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="State">State of the milestone. Can be 'activate' or 'close'.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunnerControllerCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Description = "",
    string Jq = "",
    string Output = "",
    string State = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunnerControllerCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunnerControllerCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner-controller", "create");
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(State.ToArgs("--state", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a runner controller. (EXPERIMENTAL)", ShortName, "runner-controller", "create");
}

/// <summary>
/// Delete a runner controller. (EXPERIMENTAL)
/// <p>
/// Delete a runner controller. (EXPERIMENTAL)
/// </p>
/// Usage: glab runner-controller delete &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner-controller/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Force">Reset local branch to remote when they have diverged. Refuses if working tree has changes that would be lost.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunnerControllerDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Force = null,
    string Id = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunnerControllerDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunnerControllerDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner-controller", "delete");
        cmd = cmd.AddBooleanArgs(
            ("--force", Force)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a runner controller. (EXPERIMENTAL)", ShortName, "runner-controller", "delete");
}

/// <summary>
/// Get details of a runner controller. (EXPERIMENTAL)
/// <p>
/// Get details of a runner controller. (EXPERIMENTAL)
/// </p>
/// Usage: glab runner-controller get &lt;controller-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner-controller/get">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="ControllerId">The &lt;c&gt;controller-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunnerControllerGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Output = "",
    string ControllerId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunnerControllerGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunnerControllerGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner-controller", "get");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(ControllerId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get details of a runner controller. (EXPERIMENTAL)", ShortName, "runner-controller", "get");
}

/// <summary>
/// List runner controllers. (EXPERIMENTAL)
/// <p>
/// List runner controllers. (EXPERIMENTAL)
/// </p>
/// Usage: glab runner-controller list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner-controller/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunnerControllerList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunnerControllerList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunnerControllerList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner-controller", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List runner controllers. (EXPERIMENTAL)", ShortName, "runner-controller", "list");
}

/// <summary>
/// The glab runner-controller scope command.
/// <p>
/// The glab runner-controller scope command.
/// </p>
/// Usage: glab runner-controller scope &lt;command&gt; [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner-controller/scope">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunnerControllerScope(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunnerControllerScope(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunnerControllerScope()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner-controller", "scope");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab runner-controller scope command.", ShortName, "runner-controller", "scope");
}

/// <summary>
/// The glab runner-controller token command.
/// <p>
/// The glab runner-controller token command.
/// </p>
/// Usage: glab runner-controller token &lt;command&gt; [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner-controller/token">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunnerControllerToken(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunnerControllerToken(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunnerControllerToken()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner-controller", "token");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab runner-controller token command.", ShortName, "runner-controller", "token");
}

/// <summary>
/// Update a runner controller. (EXPERIMENTAL)
/// <p>
/// Update a runner controller. (EXPERIMENTAL)
/// </p>
/// Usage: glab runner-controller update &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/runner-controller/update">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="State">State of the milestone. Can be 'activate' or 'close'.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabRunnerControllerUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Description = "",
    string Jq = "",
    string Output = "",
    string State = "",
    string Id = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabRunnerControllerUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabRunnerControllerUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("runner-controller", "update");
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(State.ToArgs("--state", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update a runner controller. (EXPERIMENTAL)", ShortName, "runner-controller", "update");
}

/// <summary>
/// Work with GitLab CI/CD schedules.
/// <p>
/// Work with GitLab CI/CD schedules.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/schedule">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSchedule(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSchedule(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSchedule()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("schedule");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Work with GitLab CI/CD schedules.", ShortName, "schedule");
}

/// <summary>
/// Create a new pipeline schedule.
/// <p>
/// Create a new pipeline schedule.
/// </p>
/// Usage: glab schedule create [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/schedule/create">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Variable">Pass variables to schedule in the format &lt;key&gt;:&lt;value&gt;. Repeat flag for multiple variables.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Active">List only the tokens that are neither revoked nor expired.</param>
/// <param name="Cron">Cron interval pattern.</param>
/// <param name="CronTimeZone">Cron timezone. (default 'UTC')</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="Ref">When '--dry-run' is true, sets the branch or tag context for validating the CI/CD YAML configuration.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabScheduleCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Variable,
    bool? Active = null,
    string Cron = "",
    string CronTimeZone = "",
    string Description = "",
    string Ref = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabScheduleCreate(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabScheduleCreate()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("schedule", "create");
        cmd = cmd.AddArgs(Variable.ToArgs("--variable", ""));
        cmd = cmd.AddArgs(Cron.ToArgs("--cron", ""));
        cmd = cmd.AddArgs(CronTimeZone.ToArgs("--cronTimeZone", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Ref.ToArgs("--ref", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--active", Active)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new pipeline schedule.", ShortName, "schedule", "create");
}

/// <summary>
/// Delete a pipeline schedule by ID.
/// <p>
/// Delete a pipeline schedule by ID.
/// </p>
/// Usage: glab schedule delete &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/schedule/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabScheduleDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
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
    public GitLabScheduleDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabScheduleDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("schedule", "delete");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a pipeline schedule by ID.", ShortName, "schedule", "delete");
}

/// <summary>
/// List pipeline schedules in a project.
/// <p>
/// List pipeline schedules in a project.
/// </p>
/// Usage: glab schedule list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/schedule/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabScheduleList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabScheduleList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabScheduleList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("schedule", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List pipeline schedules in a project.", ShortName, "schedule", "list");
}

/// <summary>
/// Trigger a pipeline schedule to run immediately.
/// <p>
/// Trigger a pipeline schedule to run immediately.
/// </p>
/// Usage: glab schedule run &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/schedule/run">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabScheduleRun(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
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
    public GitLabScheduleRun(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabScheduleRun()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("schedule", "run");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Trigger a pipeline schedule to run immediately.", ShortName, "schedule", "run");
}

/// <summary>
/// Update a pipeline schedule.
/// <p>
/// Update a pipeline schedule.
/// </p>
/// Usage: glab schedule update &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/schedule/update">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="CreateVariable">Pass new variables to schedule in format &lt;key&gt;:&lt;value&gt;.</param>
/// <param name="DeleteVariable">Pass variables you want to delete from schedule in format &lt;key&gt;.</param>
/// <param name="UpdateVariable">Pass updated variables to schedule in format &lt;key&gt;:&lt;value&gt;.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Active">List only the tokens that are neither revoked nor expired.</param>
/// <param name="Cron">Cron interval pattern.</param>
/// <param name="CronTimeZone">Cron timezone. (default 'UTC')</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="Ref">When '--dry-run' is true, sets the branch or tag context for validating the CI/CD YAML configuration.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabScheduleUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> CreateVariable,
    IEnumerable<string> DeleteVariable,
    IEnumerable<string> UpdateVariable,
    bool? Active = null,
    string Cron = "",
    string CronTimeZone = "",
    string Description = "",
    string Ref = "",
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
    public GitLabScheduleUpdate(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabScheduleUpdate()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("schedule", "update");
        cmd = cmd.AddArgs(CreateVariable.ToArgs("--create-variable", ""));
        cmd = cmd.AddArgs(DeleteVariable.ToArgs("--delete-variable", ""));
        cmd = cmd.AddArgs(UpdateVariable.ToArgs("--update-variable", ""));
        cmd = cmd.AddArgs(Cron.ToArgs("--cron", ""));
        cmd = cmd.AddArgs(CronTimeZone.ToArgs("--cronTimeZone", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Ref.ToArgs("--ref", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--active", Active)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update a pipeline schedule.", ShortName, "schedule", "update");
}

/// <summary>
/// Search for code and resources in a GitLab project. (BETA)
/// <p>
/// Search for code and resources in a GitLab project. (BETA)
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/search">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSearch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSearch(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSearch()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("search");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Search for code and resources in a GitLab project. (BETA)", ShortName, "search");
}

/// <summary>
/// Search project code using natural language.
/// <p>
/// Search project code using natural language.
/// </p>
/// Usage: glab search semantic [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/search/semantic">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DirectoryPath">Restrict search to files under this path (e.g. app/services/).</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Knn">Nearest neighbours to retrieve (1–100). Defaults to 64 server-side.</param>
/// <param name="Limit">Maximum number of results (1–100). Defaults to 20 server-side.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Query">Natural language search query.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSearchSemantic(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string DirectoryPath = "",
    string Jq = "",
    int? Knn = null,
    int? Limit = null,
    string Output = "",
    string Query = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSearchSemantic(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSearchSemantic()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("search", "semantic");
        cmd = cmd.AddArgs(DirectoryPath.ToArgs("--directory-path", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Knn.ToArgs("--knn", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Query.ToArgs("--query", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Search project code using natural language.", ShortName, "search", "semantic");
}

/// <summary>
/// Manage secure files for a project.
/// <p>
/// Manage secure files for a project.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/securefile">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSecurefile(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSecurefile(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSecurefile()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("securefile");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage secure files for a project.", ShortName, "securefile");
}

/// <summary>
/// Upload a new secure file to a project.
/// <p>
/// Upload a new secure file to a project.
/// </p>
/// Usage: glab securefile create &lt;name&gt; &lt;path&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/securefile/create">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Name">The &lt;c&gt;name&lt;/c&gt; argument.</param>
/// <param name="Path">The &lt;c&gt;path&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSecurefileCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string Name = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSecurefileCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSecurefileCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("securefile", "create");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Upload a new secure file to a project.", ShortName, "securefile", "create");
}

/// <summary>
/// Download one or more secure files from a project.
/// <p>
/// Download one or more secure files from a project.
/// </p>
/// Usage: glab securefile download [&lt;id&gt; | --id &lt;id&gt; | --name &lt;name&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/securefile/download">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Check the authentication status of all configured instances.</param>
/// <param name="ForceDownload">Force download file(s) even if checksum verification fails. Warning: when enabled, this setting allows the download of files that are corrupt or tampered with.</param>
/// <param name="Id">ID of the package to remove.</param>
/// <param name="Name">Return only pipelines with the given name.</param>
/// <param name="NoVerify">Do not verify the checksum of the downloaded file. Warning: when enabled, this setting allows the download of files that are corrupt or tampered with.</param>
/// <param name="OutputDir">Output directory for files downloaded with --all. (default '.')</param>
/// <param name="Path">Path to download the artifact files. (default './')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id2">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Id3">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Name2">The &lt;c&gt;name&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSecurefileDownload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    bool? ForceDownload = null,
    int? Id = null,
    string Name = "",
    bool? NoVerify = null,
    string OutputDir = "",
    string Path = "",
    string Repo = "",
    string Id2 = "",
    string Id3 = "",
    string Name2 = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSecurefileDownload(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSecurefileDownload()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("securefile", "download");
        cmd = cmd.AddArgs(Id.ToArgs("--id", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(OutputDir.ToArgs("--output-dir", ""));
        cmd = cmd.AddArgs(Path.ToArgs("--path", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--force-download", ForceDownload),
            ("--no-verify", NoVerify)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id2.ToArg());
        cmd = cmd.AddNotEmptyArgs(Id3.ToArg());
        cmd = cmd.AddNotEmptyArgs(Name2.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Download one or more secure files from a project.", ShortName, "securefile", "download");
}

/// <summary>
/// Get details of a secure file by ID.
/// <p>
/// Get details of a secure file by ID.
/// </p>
/// Usage: glab securefile get &lt;id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/securefile/get">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSecurefileGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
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
    public GitLabSecurefileGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSecurefileGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("securefile", "get");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get details of a secure file by ID.", ShortName, "securefile", "get");
}

/// <summary>
/// List secure files in a project.
/// <p>
/// List secure files in a project.
/// </p>
/// Usage: glab securefile list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/securefile/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSecurefileList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    int? Page = null,
    int? PerPage = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSecurefileList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSecurefileList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("securefile", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List secure files in a project.", ShortName, "securefile", "list");
}

/// <summary>
/// Remove a secure file from a project.
/// <p>
/// Remove a secure file from a project.
/// </p>
/// Usage: glab securefile remove [&lt;id&gt; | --id &lt;id&gt; | --name &lt;name&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/securefile/remove">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Id">ID of the package to remove.</param>
/// <param name="Name">Return only pipelines with the given name.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id2">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Id3">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="Name2">The &lt;c&gt;name&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSecurefileRemove(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    int? Id = null,
    string Name = "",
    bool? Yes = null,
    string Repo = "",
    string Id2 = "",
    string Id3 = "",
    string Name2 = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSecurefileRemove(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSecurefileRemove()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("securefile", "remove");
        cmd = cmd.AddArgs(Id.ToArgs("--id", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id2.ToArg());
        cmd = cmd.AddNotEmptyArgs(Id3.ToArg());
        cmd = cmd.AddNotEmptyArgs(Name2.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove a secure file from a project.", ShortName, "securefile", "remove");
}

/// <summary>
/// Update a secure file in a project.
/// <p>
/// Update a secure file in a project.
/// </p>
/// Usage: glab securefile update &lt;name&gt; &lt;path&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/securefile/update">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Name">The &lt;c&gt;name&lt;/c&gt; argument.</param>
/// <param name="Path">The &lt;c&gt;path&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSecurefileUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string Repo = "",
    string Name = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSecurefileUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSecurefileUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("securefile", "update");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update a secure file in a project.", ShortName, "securefile", "update");
}

/// <summary>
/// Manage GitLab security scan profiles for a project. (EXPERIMENTAL)
/// <p>
/// Manage GitLab security scan profiles for a project. (EXPERIMENTAL)
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/security">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSecurity(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSecurity(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSecurity()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("security");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage GitLab security scan profiles for a project. (EXPERIMENTAL)", ShortName, "security");
}

/// <summary>
/// Configure security scan profiles for a project. (EXPERIMENTAL)
/// <p>
/// Configure security scan profiles for a project. (EXPERIMENTAL)
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/security/config">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSecurityConfig(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSecurityConfig(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSecurityConfig()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("security", "config");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Configure security scan profiles for a project. (EXPERIMENTAL)", ShortName, "security", "config");
}

/// <summary>
/// Manage service accounts.
/// <p>
/// Manage service accounts.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/service-account">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabServiceAccount(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabServiceAccount(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabServiceAccount()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("service-account");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage service accounts.", ShortName, "service-account");
}

/// <summary>
/// Create a service account.
/// <p>
/// Create a service account.
/// </p>
/// Usage: glab service-account create [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/service-account/create">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Email">Email address of the service account.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Name">Return only pipelines with the given name.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Username">Return only pipelines triggered by the given username.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabServiceAccountCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Email = "",
    string Group = "",
    string Jq = "",
    string Name = "",
    string Output = "",
    string Repo = "",
    string Username = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabServiceAccountCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabServiceAccountCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("service-account", "create");
        cmd = cmd.AddArgs(Email.ToArgs("--email", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Username.ToArgs("--username", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a service account.", ShortName, "service-account", "create");
}

/// <summary>
/// Delete a service account.
/// <p>
/// Delete a service account.
/// </p>
/// Usage: glab service-account delete &lt;id | username&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/service-account/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabServiceAccountDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    string Repo = "",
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
    public GitLabServiceAccountDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabServiceAccountDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("service-account", "delete");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a service account.", ShortName, "service-account", "delete");
}

/// <summary>
/// Get a service account.
/// <p>
/// Get a service account.
/// </p>
/// Usage: glab service-account get &lt;id | username&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/service-account/get">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabServiceAccountGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    string Jq = "",
    string Output = "",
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
    public GitLabServiceAccountGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabServiceAccountGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("service-account", "get");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get a service account.", ShortName, "service-account", "get");
}

/// <summary>
/// List service accounts.
/// <p>
/// List service accounts.
/// </p>
/// Usage: glab service-account list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/service-account/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabServiceAccountList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    string Jq = "",
    string Output = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabServiceAccountList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabServiceAccountList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("service-account", "list");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List service accounts.", ShortName, "service-account", "list");
}

/// <summary>
/// Manage the tokens of a service account.
/// <p>
/// Manage the tokens of a service account.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/service-account/token">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabServiceAccountToken(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabServiceAccountToken(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabServiceAccountToken()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("service-account", "token");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage the tokens of a service account.", ShortName, "service-account", "token");
}

/// <summary>
/// Update a service account.
/// <p>
/// Update a service account.
/// </p>
/// Usage: glab service-account update &lt;id | username&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/service-account/update">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Email">Email address of the service account.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Name">Return only pipelines with the given name.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Username">Return only pipelines triggered by the given username.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabServiceAccountUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Email = "",
    string Group = "",
    string Jq = "",
    string Name = "",
    string Output = "",
    string Repo = "",
    string Username = "",
    string Id = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabServiceAccountUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabServiceAccountUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("service-account", "update");
        cmd = cmd.AddArgs(Email.ToArgs("--email", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Username.ToArgs("--username", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update a service account.", ShortName, "service-account", "update");
}

/// <summary>
/// The glab skills command.
/// <p>
/// The glab skills command.
/// </p>
/// Usage: glab skills &lt;command&gt; [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/skills">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSkills(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSkills(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSkills()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("skills");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab skills command.", ShortName, "skills");
}

/// <summary>
/// Print a bundled agent skill file. (EXPERIMENTAL)
/// <p>
/// Print a bundled agent skill file. (EXPERIMENTAL)
/// </p>
/// Usage: glab skills get &lt;name&gt; [&lt;path&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/skills/get">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Name">The &lt;c&gt;name&lt;/c&gt; argument.</param>
/// <param name="Path">The &lt;c&gt;path&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSkillsGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Name = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSkillsGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSkillsGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("skills", "get");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print a bundled agent skill file. (EXPERIMENTAL)", ShortName, "skills", "get");
}

/// <summary>
/// Install glab's bundled agent skills. (EXPERIMENTAL)
/// <p>
/// Install glab's bundled agent skills. (EXPERIMENTAL)
/// </p>
/// Usage: glab skills install [name] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/skills/install">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Force">Reset local branch to remote when they have diverged. Refuses if working tree has changes that would be lost.</param>
/// <param name="Global">Use global config file.</param>
/// <param name="Path">Path to download the artifact files. (default './')</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSkillsInstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Force = null,
    bool? Global = null,
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSkillsInstall(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSkillsInstall()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("skills", "install");
        cmd = cmd.AddArgs(Path.ToArgs("--path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force),
            ("--global", Global)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install glab's bundled agent skills. (EXPERIMENTAL)", ShortName, "skills", "install");
}

/// <summary>
/// List the available bundled agent skills. (EXPERIMENTAL)
/// <p>
/// List the available bundled agent skills. (EXPERIMENTAL)
/// </p>
/// Usage: glab skills list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/skills/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSkillsList(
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
    public GitLabSkillsList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSkillsList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("skills", "list");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List the available bundled agent skills. (EXPERIMENTAL)", ShortName, "skills", "list");
}

/// <summary>
/// Update installed agent skills to the current shipped version. (EXPERIMENTAL)
/// <p>
/// Update installed agent skills to the current shipped version. (EXPERIMENTAL)
/// </p>
/// Usage: glab binary, or the curated remote registry) and overwrite the on-disk
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/skills/update">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Check the authentication status of all configured instances.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSkillsUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSkillsUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSkillsUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("skills", "update");
        cmd = cmd.AddBooleanArgs(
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
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update installed agent skills to the current shipped version. (EXPERIMENTAL)", ShortName, "skills", "update");
}

/// <summary>
/// Create snippets.
/// <p>
/// Create snippets.
/// </p>
/// Usage: glab snippet create --title 'Title of the snippet' --filename 'main.go'
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/snippet">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSnippet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSnippet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSnippet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("snippet");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create snippets.", ShortName, "snippet");
}

/// <summary>
/// Create a new snippet.
/// <p>
/// Create a new snippet.
/// </p>
/// Usage: glab snippet create -t &lt;title&gt; &lt;file1&gt; [&lt;file2&gt;...] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/snippet/create">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="Filename">Name of the file within the package to download.</param>
/// <param name="Personal">Create a personal snippet.</param>
/// <param name="Title">New deploy key's title.</param>
/// <param name="Visibility">Limit by visibility: public, internal, private. Used with the --group flag.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Title2">The &lt;c&gt;title&lt;/c&gt; argument.</param>
/// <param name="File1">The &lt;c&gt;file1&lt;/c&gt; argument.</param>
/// <param name="File2">The &lt;c&gt;file2&lt;/c&gt; argument. Several values are allowed.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSnippetCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Description = "",
    string Filename = "",
    bool? Personal = null,
    string Title = "",
    string Visibility = "",
    string Repo = "",
    string Title2 = "",
    string File1 = "",
    string File2 = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSnippetCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSnippetCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("snippet", "create");
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Filename.ToArgs("--filename", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Visibility.ToArgs("--visibility", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--personal", Personal)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Title2.ToArg());
        cmd = cmd.AddNotEmptyArgs(File1.ToArg());
        cmd = cmd.AddNotEmptyArgs(File2.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new snippet.", ShortName, "snippet", "create");
}

/// <summary>
/// Manage SSH keys registered with your GitLab account.
/// <p>
/// Manage SSH keys registered with your GitLab account.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ssh-key">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSshKey(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSshKey(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSshKey()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ssh-key");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage SSH keys registered with your GitLab account.", ShortName, "ssh-key");
}

/// <summary>
/// Add an SSH key to your GitLab account.
/// <p>
/// Add an SSH key to your GitLab account.
/// </p>
/// Usage: glab ssh-key add [key-file] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ssh-key/add">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ExpiresAt">The expiration date of the deploy key, using the ISO-8601 format: YYYY-MM-DDTHH:MM:SSZ.</param>
/// <param name="Replace">Delete an existing key with the same fingerprint, such as an expired key, before adding this one.</param>
/// <param name="Title">New deploy key's title.</param>
/// <param name="UsageType">Usage scope for the key. Possible values: 'auth', 'signing' or 'auth_and_signing'. Default value: 'auth_and_signing'. (default 'auth_and_signing')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSshKeyAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExpiresAt = "",
    bool? Replace = null,
    string Title = "",
    string UsageType = "",
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSshKeyAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSshKeyAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ssh-key", "add");
        cmd = cmd.AddArgs(ExpiresAt.ToArgs("--expires-at", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(UsageType.ToArgs("--usage-type", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--replace", Replace)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add an SSH key to your GitLab account.", ShortName, "ssh-key", "add");
}

/// <summary>
/// Deletes a single SSH key specified by the ID.
/// <p>
/// Deletes a single SSH key specified by the ID.
/// </p>
/// Usage: glab ssh-key delete [&lt;key-id&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ssh-key/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="KeyId">The &lt;c&gt;key-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSshKeyDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    int? Page = null,
    int? PerPage = null,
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
    public GitLabSshKeyDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSshKeyDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ssh-key", "delete");
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(KeyId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Deletes a single SSH key specified by the ID.", ShortName, "ssh-key", "delete");
}

/// <summary>
/// Returns a single SSH key specified by the ID.
/// <p>
/// Returns a single SSH key specified by the ID.
/// </p>
/// Usage: glab ssh-key get [&lt;key-id&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ssh-key/get">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="KeyId">The &lt;c&gt;key-id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSshKeyGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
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
    public GitLabSshKeyGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSshKeyGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ssh-key", "get");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(KeyId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Returns a single SSH key specified by the ID.", ShortName, "ssh-key", "get");
}

/// <summary>
/// Get a list of SSH keys for the currently authenticated user.
/// <p>
/// Get a list of SSH keys for the currently authenticated user.
/// </p>
/// Usage: glab ssh-key list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/ssh-key/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="ShowId">Shows IDs of deploy keys.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabSshKeyList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    bool? ShowId = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabSshKeyList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabSshKeyList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("ssh-key", "list");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--show-id", ShowId)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get a list of SSH keys for the currently authenticated user.", ShortName, "ssh-key", "list");
}

/// <summary>
/// Create, manage, and work with stacked diffs. (EXPERIMENTAL)
/// <p>
/// Create, manage, and work with stacked diffs. (EXPERIMENTAL)
/// </p>
/// Usage: glab stack create cool-new-feature
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/stack">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabStack(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabStack(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabStack()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("stack");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create, manage, and work with stacked diffs. (EXPERIMENTAL)", ShortName, "stack");
}

/// <summary>
/// Save your changes to an existing diff. (EXPERIMENTAL)
/// <p>
/// Save your changes to an existing diff. (EXPERIMENTAL)
/// </p>
/// Usage: glab stack amend [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/stack/amend">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Check the authentication status of all configured instances.</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="Message">Message text.</param>
/// <param name="NoVerify">Do not verify the checksum of the downloaded file. Warning: when enabled, this setting allows the download of files that are corrupt or tampered with.</param>
/// <param name="Reword">Only update the commit message without staging any files.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabStackAmend(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    string Description = "",
    string Message = "",
    bool? NoVerify = null,
    bool? Reword = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabStackAmend(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabStackAmend()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("stack", "amend");
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Message.ToArgs("--message", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--no-verify", NoVerify),
            ("--reword", Reword)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Save your changes to an existing diff. (EXPERIMENTAL)", ShortName, "stack", "amend");
}

/// <summary>
/// Create a new stack. (EXPERIMENTAL)
/// <p>
/// Create a new stack. (EXPERIMENTAL)
/// </p>
/// Usage: glab stack create [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/stack/create">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabStackCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabStackCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabStackCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("stack", "create");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new stack. (EXPERIMENTAL)", ShortName, "stack", "create");
}

/// <summary>
/// Delete a stack. (EXPERIMENTAL)
/// <p>
/// Delete a stack. (EXPERIMENTAL)
/// </p>
/// Usage: glab stack delete [&lt;stack-name&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/stack/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip the confirmation prompt.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="StackName">The &lt;c&gt;stack-name&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabStackDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string Repo = "",
    string StackName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabStackDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabStackDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("stack", "delete");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(StackName.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a stack. (EXPERIMENTAL)", ShortName, "stack", "delete");
}

/// <summary>
/// Move to the first diff in the stack. (EXPERIMENTAL)
/// <p>
/// Move to the first diff in the stack. (EXPERIMENTAL)
/// </p>
/// Usage: glab stack first [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/stack/first">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabStackFirst(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabStackFirst(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabStackFirst()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("stack", "first");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Move to the first diff in the stack. (EXPERIMENTAL)", ShortName, "stack", "first");
}

/// <summary>
/// Add diffs to a stack based on a range of commits. (EXPERIMENTAL)
/// <p>
/// Add diffs to a stack based on a range of commits. (EXPERIMENTAL)
/// </p>
/// Usage: glab stack infer &lt;revision-range&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/stack/infer">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Check the authentication status of all configured instances.</param>
/// <param name="Name">Return only pipelines with the given name.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="RevisionRange">The &lt;c&gt;revision-range&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabStackInfer(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    string Name = "",
    string Repo = "",
    string RevisionRange = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabStackInfer(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabStackInfer()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("stack", "infer");
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(RevisionRange.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add diffs to a stack based on a range of commits. (EXPERIMENTAL)", ShortName, "stack", "infer");
}

/// <summary>
/// Move to the last diff in the stack. (EXPERIMENTAL)
/// <p>
/// Move to the last diff in the stack. (EXPERIMENTAL)
/// </p>
/// Usage: glab stack last [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/stack/last">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabStackLast(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabStackLast(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabStackLast()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("stack", "last");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Move to the last diff in the stack. (EXPERIMENTAL)", ShortName, "stack", "last");
}

/// <summary>
/// List all diffs in the stack. (EXPERIMENTAL)
/// <p>
/// List all diffs in the stack. (EXPERIMENTAL)
/// </p>
/// Usage: glab stack list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/stack/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabStackList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabStackList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabStackList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("stack", "list");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List all diffs in the stack. (EXPERIMENTAL)", ShortName, "stack", "list");
}

/// <summary>
/// Move to a specific diff in the stack. (EXPERIMENTAL)
/// <p>
/// Move to a specific diff in the stack. (EXPERIMENTAL)
/// </p>
/// Usage: glab stack move [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/stack/move">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabStackMove(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabStackMove(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabStackMove()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("stack", "move");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Move to a specific diff in the stack. (EXPERIMENTAL)", ShortName, "stack", "move");
}

/// <summary>
/// Move to the next diff in the stack. (EXPERIMENTAL)
/// <p>
/// Move to the next diff in the stack. (EXPERIMENTAL)
/// </p>
/// Usage: glab stack next [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/stack/next">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabStackNext(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabStackNext(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabStackNext()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("stack", "next");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Move to the next diff in the stack. (EXPERIMENTAL)", ShortName, "stack", "next");
}

/// <summary>
/// Move to the previous diff in the stack. (EXPERIMENTAL)
/// <p>
/// Move to the previous diff in the stack. (EXPERIMENTAL)
/// </p>
/// Usage: glab stack prev [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/stack/prev">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabStackPrev(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabStackPrev(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabStackPrev()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("stack", "prev");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Move to the previous diff in the stack. (EXPERIMENTAL)", ShortName, "stack", "prev");
}

/// <summary>
/// Reorder a stack of diffs. (EXPERIMENTAL)
/// <p>
/// Reorder a stack of diffs. (EXPERIMENTAL)
/// </p>
/// Usage: glab stack reorder [&lt;branch&gt;...] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/stack/reorder">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Abort">Abort a reorder and restore original branch state.</param>
/// <param name="Continue">Continue a reorder after resolving conflicts.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Branch">The &lt;c&gt;branch&lt;/c&gt; argument. Several values are allowed.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabStackReorder(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Abort = null,
    bool? Continue = null,
    string Repo = "",
    string Branch = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabStackReorder(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabStackReorder()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("stack", "reorder");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--abort", Abort),
            ("--continue", Continue)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Reorder a stack of diffs. (EXPERIMENTAL)", ShortName, "stack", "reorder");
}

/// <summary>
/// Save your changes as a new diff. (EXPERIMENTAL)
/// <p>
/// Save your changes as a new diff. (EXPERIMENTAL)
/// </p>
/// Usage: glab stack save [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/stack/save">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Check the authentication status of all configured instances.</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="Message">Message text.</param>
/// <param name="NoVerify">Do not verify the checksum of the downloaded file. Warning: when enabled, this setting allows the download of files that are corrupt or tampered with.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabStackSave(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    string Description = "",
    string Message = "",
    bool? NoVerify = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabStackSave(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabStackSave()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("stack", "save");
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Message.ToArgs("--message", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--no-verify", NoVerify)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Save your changes as a new diff. (EXPERIMENTAL)", ShortName, "stack", "save");
}

/// <summary>
/// Switch between stacks. (EXPERIMENTAL)
/// <p>
/// Switch between stacks. (EXPERIMENTAL)
/// </p>
/// Usage: glab stack switch [stack-name] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/stack/switch">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabStackSwitch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabStackSwitch(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabStackSwitch()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("stack", "switch");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Switch between stacks. (EXPERIMENTAL)", ShortName, "stack", "switch");
}

/// <summary>
/// Push the stack to GitLab, and create or update its merge requests. (EXPERIMENTAL)
/// <p>
/// Push the stack to GitLab, and create or update its merge requests. (EXPERIMENTAL)
/// </p>
/// Usage: glab stack sync [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/stack/sync">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Label">Filter incident by label &lt;name&gt;. Multiple labels can be comma-separated or specified by repeating the flag.</param>
/// <param name="Reviewer">Request review from users by their usernames. Multiple usernames can be comma-separated or specified by repeating the flag.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Assignee">Filter incident by assignee &lt;username&gt;, @me, @none (unassigned), or @any (assigned).</param>
/// <param name="NoVerify">Do not verify the checksum of the downloaded file. Warning: when enabled, this setting allows the download of files that are corrupt or tampered with.</param>
/// <param name="SkipMrCreation">Skip creating merge requests for branches that don't have one yet.</param>
/// <param name="SkipPush">Rebase the stack locally without pushing branches or creating merge requests. Still fetches from the remote and calls the GitLab API.</param>
/// <param name="Template">Template to pre-populate the description. A name is looked up in '.gitlab/issue_templates/' of the local repository or, with --repo, among the templates of that project on its default branch. The '.md' extension is optional. A value that is absolute or contains a path separator is read as a local file path, for example '~/templates/bug.md'.</param>
/// <param name="UpdateBase">Rebase the stack onto the latest version of the base branch.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabStackSync(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Label,
    IEnumerable<string> Reviewer,
    string Assignee = "",
    bool? NoVerify = null,
    bool? SkipMrCreation = null,
    bool? SkipPush = null,
    string Template = "",
    bool? UpdateBase = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabStackSync(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabStackSync()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("stack", "sync");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Reviewer.ToArgs("--reviewer", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-verify", NoVerify),
            ("--skip-mr-creation", SkipMrCreation),
            ("--skip-push", SkipPush),
            ("--update-base", UpdateBase)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Push the stack to GitLab, and create or update its merge requests. (EXPERIMENTAL)", ShortName, "stack", "sync");
}

/// <summary>
/// The glab timelog command.
/// <p>
/// The glab timelog command.
/// </p>
/// Usage: glab timelog &lt;command&gt; [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/timelog">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabTimelog(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabTimelog(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabTimelog()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("timelog");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab timelog command.", ShortName, "timelog");
}

/// <summary>
/// List time logged on issues and merge requests.
/// <p>
/// List time logged on issues and merge requests.
/// </p>
/// Usage: glab timelog list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/timelog/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="EndDate">List time logged on or before this date, in YYYY-MM-DD format.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="StartDate">Start date for the milestone. Expected in ISO 8601 format (2025-04-15T08:00:00Z).</param>
/// <param name="User">List user projects.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabTimelogList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string EndDate = "",
    string Group = "",
    string Jq = "",
    string Output = "",
    string Repo = "",
    string StartDate = "",
    string User = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabTimelogList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabTimelogList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("timelog", "list");
        cmd = cmd.AddArgs(EndDate.ToArgs("--end-date", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(StartDate.ToArgs("--start-date", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List time logged on issues and merge requests.", ShortName, "timelog", "list");
}

/// <summary>
/// The glab todo command.
/// <p>
/// The glab todo command.
/// </p>
/// Usage: glab todo &lt;command&gt; [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/todo">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabTodo(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabTodo(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabTodo()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("todo");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab todo command.", ShortName, "todo");
}

/// <summary>
/// Mark a to-do item as done.
/// <p>
/// Mark a to-do item as done.
/// </p>
/// Usage: glab todo done [&lt;id&gt;] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/todo/done">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Check the authentication status of all configured instances.</param>
/// <param name="Id">The &lt;c&gt;id&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabTodoDone(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    string Id = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabTodoDone(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabTodoDone()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("todo", "done");
        cmd = cmd.AddBooleanArgs(
            ("--all", All)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Mark a to-do item as done.", ShortName, "todo", "done");
}

/// <summary>
/// List your to-do items.
/// <p>
/// List your to-do items.
/// </p>
/// Usage: glab todo list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/todo/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Action">Filter by action: assigned, mentioned, build_failed, marked, approval_required, directly_addressed.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="State">State of the milestone. Can be 'activate' or 'close'.</param>
/// <param name="Type">Filter by target type: Issue, MergeRequest.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabTodoList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Action = "",
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string State = "",
    string Type = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabTodoList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabTodoList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("todo", "list");
        cmd = cmd.AddArgs(Action.ToArgs("--action", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(State.ToArgs("--state", ""));
        cmd = cmd.AddArgs(Type.ToArgs("--type", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List your to-do items.", ShortName, "todo", "list");
}

/// <summary>
/// Manage personal, project, or group tokens.
/// <p>
/// Manage personal, project, or group tokens.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/token">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabToken(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabToken(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabToken()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("token");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage personal, project, or group tokens.", ShortName, "token");
}

/// <summary>
/// Creates user, group, or project access tokens.
/// <p>
/// Creates user, group, or project access tokens.
/// </p>
/// Usage: glab token create &lt;name&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/token/create">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AccessLevel">Access level of the token. Options: guest, reporter, developer, maintainer, owner. (default no)</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="Duration">How long the token should remain valid. Must be between 1s and 12h0m0s. (default 15m0s)</param>
/// <param name="ExpiresAt">The expiration date of the deploy key, using the ISO-8601 format: YYYY-MM-DDTHH:MM:SSZ.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Scope">Return only pipelines with the given scope. Options: running, pending, finished, branches, tags.</param>
/// <param name="User">List user projects.</param>
/// <param name="Name">The &lt;c&gt;name&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabTokenCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string AccessLevel = "",
    string Description = "",
    int? Duration = null,
    string ExpiresAt = "",
    string Group = "",
    string Jq = "",
    string Output = "",
    string Repo = "",
    string Scope = "",
    string User = "",
    string Name = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabTokenCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabTokenCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("token", "create");
        cmd = cmd.AddArgs(AccessLevel.ToArgs("--access-level", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Duration.ToArgs("--duration", ""));
        cmd = cmd.AddArgs(ExpiresAt.ToArgs("--expires-at", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Scope.ToArgs("--scope", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Creates user, group, or project access tokens.", ShortName, "token", "create");
}

/// <summary>
/// List user, group, or project access tokens.
/// <p>
/// List user, group, or project access tokens.
/// </p>
/// Usage: glab token list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/token/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Active">List only the tokens that are neither revoked nor expired.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="User">List user projects.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabTokenList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Active = null,
    string Group = "",
    string Jq = "",
    string Output = "",
    string Repo = "",
    string User = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabTokenList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabTokenList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("token", "list");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));
        cmd = cmd.AddBooleanArgs(
            ("--active", Active)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List user, group, or project access tokens.", ShortName, "token", "list");
}

/// <summary>
/// Revoke user, group, or project access tokens.
/// <p>
/// Revoke user, group, or project access tokens.
/// </p>
/// Usage: glab token revoke &lt;token-name|token-id&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/token/revoke">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="User">List user projects.</param>
/// <param name="TokenName">The &lt;c&gt;token-name&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabTokenRevoke(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    string Jq = "",
    string Output = "",
    string Repo = "",
    string User = "",
    string TokenName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabTokenRevoke(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabTokenRevoke()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("token", "revoke");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(TokenName.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Revoke user, group, or project access tokens.", ShortName, "token", "revoke");
}

/// <summary>
/// Rotate user, group, or project access tokens.
/// <p>
/// Rotate user, group, or project access tokens.
/// </p>
/// Usage: glab replaces the stored copy of that token for the host, in the keyring or the config file, so your next command keeps working. A token from an environment variable can't be updated, so glab warns on stderr and you must export the new value.
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/token/rotate">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Duration">How long the token should remain valid. Must be between 1s and 12h0m0s. (default 15m0s)</param>
/// <param name="ExpiresAt">The expiration date of the deploy key, using the ISO-8601 format: YYYY-MM-DDTHH:MM:SSZ.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Self">Rotate the access token currently used for authentication.</param>
/// <param name="User">List user projects.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabTokenRotate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    int? Duration = null,
    string ExpiresAt = "",
    string Group = "",
    string Jq = "",
    string Output = "",
    string Repo = "",
    bool? Self = null,
    string User = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabTokenRotate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabTokenRotate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("token", "rotate");
        cmd = cmd.AddArgs(Duration.ToArgs("--duration", ""));
        cmd = cmd.AddArgs(ExpiresAt.ToArgs("--expires-at", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));
        cmd = cmd.AddBooleanArgs(
            ("--self", Self)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Rotate user, group, or project access tokens.", ShortName, "token", "rotate");
}

/// <summary>
/// The glab user command.
/// <p>
/// The glab user command.
/// </p>
/// Usage: glab user &lt;command&gt; [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/user">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabUser(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabUser(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabUser()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("user");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab user command.", ShortName, "user");
}

/// <summary>
/// View user events.
/// <p>
/// View user events.
/// </p>
/// Usage: glab user events [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/user/events">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Check the authentication status of all configured instances.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabUserEvents(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabUserEvents(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabUserEvents()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("user", "events");
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddBooleanArgs(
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
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View user events.", ShortName, "user", "events");
}

/// <summary>
/// Manage variables for a GitLab project or group.
/// <p>
/// Manage variables for a GitLab project or group.
/// </p>
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/variable">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabVariable(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabVariable(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabVariable()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("variable");
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage variables for a GitLab project or group.", ShortName, "variable");
}

/// <summary>
/// Delete a variable for a project or group.
/// <p>
/// Delete a variable for a project or group.
/// </p>
/// Usage: glab variable delete &lt;key&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/variable/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Scope">Return only pipelines with the given scope. Options: running, pending, finished, branches, tags.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Key">The &lt;c&gt;key&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabVariableDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    string Scope = "",
    string Repo = "",
    string Key = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabVariableDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabVariableDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("variable", "delete");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Scope.ToArgs("--scope", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Key.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a variable for a project or group.", ShortName, "variable", "delete");
}

/// <summary>
/// Export variables from a project or group.
/// <p>
/// Export variables from a project or group.
/// </p>
/// Usage: glab variable export [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/variable/export">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Scope">Return only pipelines with the given scope. Options: running, pending, finished, branches, tags.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabVariableExport(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string Repo = "",
    string Scope = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabVariableExport(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabVariableExport()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("variable", "export");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Scope.ToArgs("--scope", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Export variables from a project or group.", ShortName, "variable", "export");
}

/// <summary>
/// Get a variable for a project or group.
/// <p>
/// Get a variable for a project or group.
/// </p>
/// Usage: glab variable get &lt;key&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/variable/get">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Inherited">If the key is not defined at the selected level, look in the groups above it, then in instance variables.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Scope">Return only pipelines with the given scope. Options: running, pending, finished, branches, tags.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Key">The &lt;c&gt;key&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabVariableGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    bool? Inherited = null,
    string Jq = "",
    string Output = "",
    string Scope = "",
    string Repo = "",
    string Key = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabVariableGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabVariableGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("variable", "get");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Scope.ToArgs("--scope", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--inherited", Inherited)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Key.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get a variable for a project or group.", ShortName, "variable", "get");
}

/// <summary>
/// Import variables from a JSON file or standard input.
/// <p>
/// Import variables from a JSON file or standard input.
/// </p>
/// Usage: glab variable import [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/variable/import">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="InputFile">Read the variables JSON from this file instead of standard input.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="SkipExisting">Keep files that already exist in the download directory, and download only the missing assets.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabVariableImport(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    string InputFile = "",
    string Repo = "",
    bool? SkipExisting = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabVariableImport(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabVariableImport()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("variable", "import");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(InputFile.ToArgs("--input-file", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--skip-existing", SkipExisting)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Import variables from a JSON file or standard input.", ShortName, "variable", "import");
}

/// <summary>
/// List variables for a project or group.
/// <p>
/// List variables for a project or group.
/// </p>
/// Usage: glab variable list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/variable/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Instance">List every deploy token on the instance instead of a project or group. Requires administrator access.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Page">Page number.</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabVariableList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    bool? Instance = null,
    string Jq = "",
    string Output = "",
    int? Page = null,
    int? PerPage = null,
    string Repo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabVariableList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabVariableList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("variable", "list");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--instance", Instance)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List variables for a project or group.", ShortName, "variable", "list");
}

/// <summary>
/// Create a new variable for a project or group.
/// <p>
/// Create a new variable for a project or group.
/// </p>
/// Usage: glab variable set &lt;key&gt; &lt;value&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/variable/set">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Hidden">Whether the variable is hidden.</param>
/// <param name="Masked">Whether the variable is masked.</param>
/// <param name="Protected">Whether the variable is protected.</param>
/// <param name="Raw">Use raw diff format that can be piped to commands.</param>
/// <param name="Scope">Return only pipelines with the given scope. Options: running, pending, finished, branches, tags.</param>
/// <param name="Type">Filter by target type: Issue, MergeRequest.</param>
/// <param name="Value">The value of a variable.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Key">The &lt;c&gt;key&lt;/c&gt; argument.</param>
/// <param name="Value2">The &lt;c&gt;value&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabVariableSet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Description = "",
    string Group = "",
    bool? Hidden = null,
    bool? Masked = null,
    bool? Protected = null,
    bool? Raw = null,
    string Scope = "",
    string Type = "",
    string Value = "",
    string Repo = "",
    string Key = "",
    string Value2 = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabVariableSet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabVariableSet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("variable", "set");
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Scope.ToArgs("--scope", ""));
        cmd = cmd.AddArgs(Type.ToArgs("--type", ""));
        cmd = cmd.AddArgs(Value.ToArgs("--value", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--hidden", Hidden),
            ("--masked", Masked),
            ("--protected", Protected),
            ("--raw", Raw)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Key.ToArg());
        cmd = cmd.AddNotEmptyArgs(Value2.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new variable for a project or group.", ShortName, "variable", "set");
}

/// <summary>
/// Update an existing variable for a project or group.
/// <p>
/// Update an existing variable for a project or group.
/// </p>
/// Usage: glab variable update &lt;key&gt; &lt;value&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/variable/update">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Masked">Whether the variable is masked.</param>
/// <param name="Protected">Whether the variable is protected.</param>
/// <param name="Raw">Use raw diff format that can be piped to commands.</param>
/// <param name="Scope">Return only pipelines with the given scope. Options: running, pending, finished, branches, tags.</param>
/// <param name="Type">Filter by target type: Issue, MergeRequest.</param>
/// <param name="Value">The value of a variable.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Key">The &lt;c&gt;key&lt;/c&gt; argument.</param>
/// <param name="Value2">The &lt;c&gt;value&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabVariableUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Description = "",
    string Group = "",
    bool? Masked = null,
    bool? Protected = null,
    bool? Raw = null,
    string Scope = "",
    string Type = "",
    string Value = "",
    string Repo = "",
    string Key = "",
    string Value2 = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabVariableUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabVariableUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("variable", "update");
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Scope.ToArgs("--scope", ""));
        cmd = cmd.AddArgs(Type.ToArgs("--type", ""));
        cmd = cmd.AddArgs(Value.ToArgs("--value", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddBooleanArgs(
            ("--masked", Masked),
            ("--protected", Protected),
            ("--raw", Raw)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Key.ToArg());
        cmd = cmd.AddNotEmptyArgs(Value2.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update an existing variable for a project or group.", ShortName, "variable", "update");
}

/// <summary>
/// The glab version command.
/// <p>
/// The glab version command.
/// </p>
/// Usage: glab version [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/version">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabVersion(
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
    public GitLabVersion(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabVersion()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("version");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab version command.", ShortName, "version");
}

/// <summary>
/// Show release notes for new versions of glab.
/// <p>
/// Show release notes for new versions of glab.
/// </p>
/// Usage: glab whatsnew [version] [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/whatsnew">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Latest">Show release notes for the latest published release only.</param>
/// <param name="Since">Show release notes for every release newer than this version.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabWhatsnew(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Latest = null,
    string Since = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabWhatsnew(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabWhatsnew()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("whatsnew");
        cmd = cmd.AddArgs(Since.ToArgs("--since", ""));
        cmd = cmd.AddBooleanArgs(
            ("--latest", Latest)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show release notes for new versions of glab.", ShortName, "whatsnew");
}

/// <summary>
/// The glab work-items command.
/// <p>
/// The glab work-items command.
/// </p>
/// Usage: glab work-items &lt;command&gt; [command] [--flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/work-items">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Command">The &lt;c&gt;command&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabWorkItems(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabWorkItems(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabWorkItems()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("work-items");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The glab work-items command.", ShortName, "work-items");
}

/// <summary>
/// Create work items in a project or group. (EXPERIMENTAL)
/// <p>
/// Create work items in a project or group. (EXPERIMENTAL)
/// </p>
/// Usage: glab work-items create [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/work-items/create">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Attach">(EXPERIMENTAL) Upload a file and reference it at the end of the comment. Use '-' to read the file from standard input. Repeat the flag to attach multiple files.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Confidential">Filter by confidential incidents.</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="DescriptionFile">Read the issue description from a file. Use '-' to read from standard input.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Iteration">Filter issue by iteration &lt;id&gt;.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Parent">Set the parent work item by &lt;id&gt;, reference, or URL.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Title">New deploy key's title.</param>
/// <param name="Type">Filter by target type: Issue, MergeRequest.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabWorkItemsCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Attach,
    bool? Confidential = null,
    string Description = "",
    string DescriptionFile = "",
    string Group = "",
    int? Iteration = null,
    string Jq = "",
    string Output = "",
    string Parent = "",
    string Repo = "",
    string Title = "",
    string Type = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabWorkItemsCreate(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabWorkItemsCreate()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("work-items", "create");
        cmd = cmd.AddArgs(Attach.ToArgs("--attach", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(DescriptionFile.ToArgs("--description-file", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Iteration.ToArgs("--iteration", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Parent.ToArgs("--parent", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Type.ToArgs("--type", ""));
        cmd = cmd.AddBooleanArgs(
            ("--confidential", Confidential)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create work items in a project or group. (EXPERIMENTAL)", ShortName, "work-items", "create");
}

/// <summary>
/// Delete a work item in a project or group. (EXPERIMENTAL)
/// <p>
/// Delete a work item in a project or group. (EXPERIMENTAL)
/// </p>
/// Usage: glab work-items delete &lt;iid&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/work-items/delete">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Iid">The &lt;c&gt;iid&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabWorkItemsDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Group = "",
    string Jq = "",
    string Output = "",
    string Repo = "",
    string Iid = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabWorkItemsDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabWorkItemsDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("work-items", "delete");
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Iid.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a work item in a project or group. (EXPERIMENTAL)", ShortName, "work-items", "delete");
}

/// <summary>
/// List work items in a project or group. (EXPERIMENTAL)
/// <p>
/// List work items in a project or group. (EXPERIMENTAL)
/// </p>
/// Usage: glab work-items list [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/work-items/list">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="After">Fetch items after this cursor (for pagination)</param>
/// <param name="ClosedAfter">Show work items closed on or after &lt;date&gt;. Implies --state closed unless --state is set. Use YYYY-MM-DD, an RFC 3339 timestamp, or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="ClosedBefore">Show work items closed before &lt;date&gt;. Implies --state closed unless --state is set. Use YYYY-MM-DD, an RFC 3339 timestamp, or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="CreatedAfter">Filter incidents created after a certain date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="CreatedBefore">Filter incidents created before a certain date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="DueAfter">Show work items due on or after &lt;date&gt;. Use YYYY-MM-DD, an RFC 3339 timestamp, or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="DueBefore">Show work items due before &lt;date&gt;. Use YYYY-MM-DD, an RFC 3339 timestamp, or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="PerPage">Number of items to list per page.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="State">State of the milestone. Can be 'activate' or 'close'.</param>
/// <param name="Type">Filter by target type: Issue, MergeRequest.</param>
/// <param name="UpdatedAfter">Return only pipelines updated after the specified date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="UpdatedBefore">Return only pipelines updated before the specified date. Use YYYY-MM-DD, an RFC 3339 timestamp (2026-10-01T08:00:00Z), or a relative date such as -7d, 2w, -1m, or 1y.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabWorkItemsList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string After = "",
    string ClosedAfter = "",
    string ClosedBefore = "",
    string CreatedAfter = "",
    string CreatedBefore = "",
    string DueAfter = "",
    string DueBefore = "",
    string Group = "",
    string Jq = "",
    string Output = "",
    int? PerPage = null,
    string Repo = "",
    string State = "",
    string Type = "",
    string UpdatedAfter = "",
    string UpdatedBefore = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabWorkItemsList(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabWorkItemsList()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("work-items", "list");
        cmd = cmd.AddArgs(After.ToArgs("--after", ""));
        cmd = cmd.AddArgs(ClosedAfter.ToArgs("--closed-after", ""));
        cmd = cmd.AddArgs(ClosedBefore.ToArgs("--closed-before", ""));
        cmd = cmd.AddArgs(CreatedAfter.ToArgs("--created-after", ""));
        cmd = cmd.AddArgs(CreatedBefore.ToArgs("--created-before", ""));
        cmd = cmd.AddArgs(DueAfter.ToArgs("--due-after", ""));
        cmd = cmd.AddArgs(DueBefore.ToArgs("--due-before", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(PerPage.ToArgs("--per-page", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(State.ToArgs("--state", ""));
        cmd = cmd.AddArgs(Type.ToArgs("--type", ""));
        cmd = cmd.AddArgs(UpdatedAfter.ToArgs("--updated-after", ""));
        cmd = cmd.AddArgs(UpdatedBefore.ToArgs("--updated-before", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List work items in a project or group. (EXPERIMENTAL)", ShortName, "work-items", "list");
}

/// <summary>
/// Update work items in a project or group. (EXPERIMENTAL)
/// <p>
/// Update work items in a project or group. (EXPERIMENTAL)
/// </p>
/// Usage: glab work-items update &lt;iid&gt; [flags]
/// <br/><a href="https://gitlab.com/gitlab-org/cli/-/tree/main/docs/source/work-items/update">GitLab CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Attach">(EXPERIMENTAL) Upload a file and reference it at the end of the comment. Use '-' to read the file from standard input. Repeat the flag to attach multiple files.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Assignee">Filter incident by assignee &lt;username&gt;, @me, @none (unassigned), or @any (assigned).</param>
/// <param name="Description">Issue description. Set to '-' to open an editor.</param>
/// <param name="DescriptionFile">Read the issue description from a file. Use '-' to read from standard input.</param>
/// <param name="Duedate">Update the due date for the work item.</param>
/// <param name="Group">Create a deploy token for a group instead of a project. Accepts a group ID or full path.</param>
/// <param name="Iteration">Filter issue by iteration &lt;id&gt;.</param>
/// <param name="Jq">Filter JSON output with a jq expression.</param>
/// <param name="Milestone">Filter incident by milestone &lt;title&gt;.</param>
/// <param name="Output">Format output as: json, ndjson. (default 'json')</param>
/// <param name="Parent">Set the parent work item by &lt;id&gt;, reference, or URL.</param>
/// <param name="Repo">Select another repository. You can use either OWNER/REPO or GROUP/NAMESPACE/REPO. The full URL or Git URL is also accepted.</param>
/// <param name="Startdate">Update the start date for the work item.</param>
/// <param name="Status">Delete pipelines by status: running, pending, success, failed, canceled, skipped, created, manual.</param>
/// <param name="Title">New deploy key's title.</param>
/// <param name="Weight">Issue weight. Valid values are greater than or equal to 0.</param>
/// <param name="Iid">The &lt;c&gt;iid&lt;/c&gt; argument.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GitLabWorkItemsUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Attach,
    string Assignee = "",
    string Description = "",
    string DescriptionFile = "",
    string Duedate = "",
    string Group = "",
    int? Iteration = null,
    string Jq = "",
    string Milestone = "",
    string Output = "",
    string Parent = "",
    string Repo = "",
    string Startdate = "",
    string Status = "",
    string Title = "",
    int? Weight = null,
    string Iid = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GitLabWorkItemsUpdate(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GitLabWorkItemsUpdate()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("work-items", "update");
        cmd = cmd.AddArgs(Attach.ToArgs("--attach", ""));
        cmd = cmd.AddArgs(Assignee.ToArgs("--assignee", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(DescriptionFile.ToArgs("--description-file", ""));
        cmd = cmd.AddArgs(Duedate.ToArgs("--duedate", ""));
        cmd = cmd.AddArgs(Group.ToArgs("--group", ""));
        cmd = cmd.AddArgs(Iteration.ToArgs("--iteration", ""));
        cmd = cmd.AddArgs(Jq.ToArgs("--jq", ""));
        cmd = cmd.AddArgs(Milestone.ToArgs("--milestone", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Parent.ToArgs("--parent", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Startdate.ToArgs("--startdate", ""));
        cmd = cmd.AddArgs(Status.ToArgs("--status", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Weight.ToArgs("--weight", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Iid.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "glab" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update work items in a project or group. (EXPERIMENTAL)", ShortName, "work-items", "update");
}
