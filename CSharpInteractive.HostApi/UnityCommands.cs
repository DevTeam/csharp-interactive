// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace HostApi;
using Internal.Unity;
using Internal;

/// <summary>
/// Enable usage data collection.
/// <p>
/// Enable usage data collection.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAnalyticsOptIn(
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
    public UnityAnalyticsOptIn(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAnalyticsOptIn()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("analytics", "opt-in");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Enable usage data collection.", ShortName, "analytics", "opt-in");
}

/// <summary>
/// Disable usage data collection.
/// <p>
/// Disable usage data collection.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAnalyticsOptOut(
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
    public UnityAnalyticsOptOut(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAnalyticsOptOut()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("analytics", "opt-out");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Disable usage data collection.", ShortName, "analytics", "opt-out");
}

/// <summary>
/// Show current analytics consent status.
/// <p>
/// Show current analytics consent status.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAnalyticsStatus(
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
    public UnityAnalyticsStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAnalyticsStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("analytics", "status");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show current analytics consent status.", ShortName, "analytics", "status");
}

/// <summary>
/// List the contents of a .unitypackage without importing it.
/// <p>
/// List the contents of a .unitypackage without importing it.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="File">Path to the .unitypackage file to inspect.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAssetsInspect(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string File = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityAssetsInspect(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAssetsInspect()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("assets", "inspect");
        cmd = cmd.AddNotEmptyArgs(File.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List the contents of a .unitypackage without importing it.", ShortName, "assets", "inspect", File.ToArg());
}

/// <summary>
/// Export project assets to a .unitypackage.
/// <p>
/// Export project assets to a .unitypackage.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="AssetPath">Asset or folder paths to export, relative to the project (for example Assets/Art)</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Output">Output path for the build. Forwarded as -buildOutput with --execute-method (your method is responsible for honoring it); otherwise the built-in build's destination, and required.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="NoDependencies">Export only the paths you name, and leave out the assets they depend on.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="NoSign">Export the package without signing it.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAssetsExport(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> AssetPath,
    string Output = "",
    string ProjectPath = "",
    bool? NoDependencies = null,
    string CloudOrg = "",
    bool? NoSign = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityAssetsExport(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAssetsExport()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("assets", "export");
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-dependencies", NoDependencies),
            ("--no-sign", NoSign)
        );
        cmd = cmd.AddNotEmptyArgs(AssetPath.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Export project assets to a .unitypackage.", ShortName, "assets", "export", string.Join(" ", AssetPath));
}

/// <summary>
/// Import a .unitypackage into a project using the Editor in batch mode.
/// <p>
/// Import a .unitypackage into a project using the Editor in batch mode.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Include">Import only the entries whose path matches this glob, and everything under a matching folder (repeatable; * and ? stay inside one folder, ** spans folders)</param>
/// <param name="RequireSigned">Refuse a package that has no signature (the signature is not verified)</param>
/// <param name="File">Path to the .unitypackage file to import.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAssetsImport(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Include = "",
    bool? RequireSigned = null,
    string File = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityAssetsImport(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAssetsImport()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("assets", "import");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Include.ToArgs("--include", ""));
        cmd = cmd.AddBooleanArgs(
            ("--require-signed", RequireSigned)
        );
        cmd = cmd.AddNotEmptyArgs(File.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Import a .unitypackage into a project using the Editor in batch mode.", ShortName, "assets", "import", File.ToArg());
}

/// <summary>
/// Sign in to your Unity account.
/// <p>
/// Sign in to your Unity account (opens browser, or pass --client-id/--client-secret for a service account)
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ClientId">Service-account key ID, created in the Unity Dashboard (not a Unity ID email or password). Service-account sessions cannot activate licenses.</param>
/// <param name="ClientSecret">Service-account secret key, created in the Unity Dashboard (not a Unity ID password). Prefer --secret-from-stdin in shared shells.</param>
/// <param name="SecretFromStdin">Read the service-account secret from stdin (keeps it out of argv / ps)</param>
/// <param name="NoStore">Do not persist credentials to the keyring (mint in-process only)</param>
/// <param name="InsecureStorage">Save credentials to a plain file when no system credential store is available.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAuthLogin(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ClientId = "",
    string ClientSecret = "",
    bool? SecretFromStdin = null,
    bool? NoStore = null,
    bool? InsecureStorage = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityAuthLogin(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAuthLogin()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("auth", "login");
        cmd = cmd.AddArgs(ClientId.ToArgs("--client-id", ""));
        cmd = cmd.AddArgs(ClientSecret.ToArgs("--client-secret", ""));
        cmd = cmd.AddBooleanArgs(
            ("--secret-from-stdin", SecretFromStdin),
            ("--no-store", NoStore),
            ("--insecure-storage", InsecureStorage)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Sign in to your Unity account.", ShortName, "auth", "login");
}

/// <summary>
/// Show whether you are signed in.
/// <p>
/// Show whether you are signed in.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAuthStatus(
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
    public UnityAuthStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAuthStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("auth", "status");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show whether you are signed in.", ShortName, "auth", "status");
}

/// <summary>
/// List stored accounts and show which one is active.
/// <p>
/// List stored accounts and show which one is active.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAuthAccounts(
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
    public UnityAuthAccounts(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAuthAccounts()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("auth", "accounts");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List stored accounts and show which one is active.", ShortName, "auth", "accounts");
}

/// <summary>
/// Make a stored account the active account.
/// <p>
/// Make a stored account the active account.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Account">Account email or id.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAuthSwitch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Account = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityAuthSwitch(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAuthSwitch()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("auth", "switch");
        cmd = cmd.AddNotEmptyArgs(Account.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Make a stored account the active account.", ShortName, "auth", "switch", Account.ToArg());
}

/// <summary>
/// Show or set the default account for a Unity project.
/// <p>
/// Show or set the default account for a Unity project.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Clear">Remove the project's default account.</param>
/// <param name="Account">Account email or id to use for this project.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAuthDefault(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    bool? Clear = null,
    string Account = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityAuthDefault(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAuthDefault()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("auth", "default");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--clear", Clear)
        );
        cmd = cmd.AddNotEmptyArgs(Account.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show or set the default account for a Unity project.", ShortName, "auth", "default", Account.ToArg());
}

/// <summary>
/// Sign out and clear stored credentials, or sign out one stored account.
/// <p>
/// Sign out and clear stored credentials, or sign out one stored account.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Account">Account email or id to sign out (other accounts stay signed in)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAuthLogout(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string Account = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityAuthLogout(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAuthLogout()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("auth", "logout");
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Account.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Sign out and clear stored credentials, or sign out one stored account.", ShortName, "auth", "logout", Account.ToArg());
}

/// <summary>
/// List the applications that have used your sign-in.
/// <p>
/// List the applications that have used your sign-in.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAuthConsumers(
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
    public UnityAuthConsumers(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAuthConsumers()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("auth", "consumers");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List the applications that have used your sign-in.", ShortName, "auth", "consumers");
}

/// <summary>
/// Stop an application from using your sign-in.
/// <p>
/// Stop an application from using your sign-in.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Restore">Restore a previously revoked application.</param>
/// <param name="Application">Application identifier to revoke.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAuthRevoke(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Restore = null,
    string Application = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityAuthRevoke(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAuthRevoke()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("auth", "revoke");
        cmd = cmd.AddBooleanArgs(
            ("--restore", Restore)
        );
        cmd = cmd.AddNotEmptyArgs(Application.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Stop an application from using your sign-in.", ShortName, "auth", "revoke", Application.ToArg());
}

/// <summary>
/// Print an access token for scripts and other tools.
/// <p>
/// Print an access token for scripts and other tools.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Audience">Service the token is for (not yet supported by the token service)</param>
/// <param name="Scope">Scope to narrow the token to (not yet supported by the token service)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAuthToken(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Audience = "",
    string Scope = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityAuthToken(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAuthToken()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("auth", "token");
        cmd = cmd.AddArgs(Audience.ToArgs("--audience", ""));
        cmd = cmd.AddArgs(Scope.ToArgs("--scope", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print an access token for scripts and other tools.", ShortName, "auth", "token");
}

/// <summary>
/// Start the sign-in service if it isn't running.
/// <p>
/// Start the sign-in service if it isn't running.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityAuthBrokerEnsure(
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
    public UnityAuthBrokerEnsure(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityAuthBrokerEnsure()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("auth", "broker", "ensure");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Start the sign-in service if it isn't running.", ShortName, "auth", "broker", "ensure");
}

/// <summary>
/// Report a bug directly to the Unity bug reporter.
/// <p>
/// Report a bug directly to the Unity bug reporter (requires you to be signed in)
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Steps">Steps to reproduce; repeat values to add lines.</param>
/// <param name="Attachments">Files to attach to the report; repeat to add multiple.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Email">Contact email for the report (defaults to your Unity account email; overrides the contact address only, it does not replace signing in)</param>
/// <param name="Title">One-line summary of the bug (at least 3 characters)</param>
/// <param name="Description">Short description of the template.</param>
/// <param name="Reproducibility">How often the bug reproduces.</param>
/// <param name="Area">Which part of Unity the issue is in: the CLI itself, the connection to the Editor or the Pipeline package, the Editor or your project, or licensing and signing in. Leave it out if you're not sure.</param>
/// <param name="ShareProject">Attach a copy of the Unity project at this path (use . for the current project). Regenerable caches (Library caches, Temp, Build) are excluded.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityBug(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Steps,
    IEnumerable<string> Attachments,
    string Email = "",
    string Title = "",
    string Description = "",
    string Reproducibility = "",
    string Area = "",
    string ShareProject = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityBug(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityBug()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("bug");
        cmd = cmd.AddArgs(Steps.ToArgs("--steps", ""));
        cmd = cmd.AddArgs(Attachments.ToArgs("--attachments", ""));
        cmd = cmd.AddArgs(Email.ToArgs("--email", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Reproducibility.ToArgs("--reproducibility", ""));
        cmd = cmd.AddArgs(Area.ToArgs("--area", ""));
        cmd = cmd.AddArgs(ShareProject.ToArgs("--share-project", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Report a bug directly to the Unity bug reporter.", ShortName, "bug");
}

/// <summary>
/// Add the Issue Tracker MCP server config for an AI assistant client.
/// <p>
/// Add the Issue Tracker MCP server config for an AI assistant client.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="List">List all supported clients and their config paths.</param>
/// <param name="Local">Write project-local config (for clients that support it, e.g. cursor, vscode)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Client">Client to configure (claude, cursor, vscode, windsurf, тАж)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityBugMcp(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? List = null,
    bool? Local = null,
    bool? Yes = null,
    bool? DryRun = null,
    string Client = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityBugMcp(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityBugMcp()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("bug", "mcp");
        cmd = cmd.AddBooleanArgs(
            ("--list", List),
            ("--local", Local),
            ("--yes", Yes),
            ("--dry-run", DryRun)
        );
        cmd = cmd.AddNotEmptyArgs(Client.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add the Issue Tracker MCP server config for an AI assistant client.", ShortName, "bug", "mcp", Client.ToArg());
}

/// <summary>
/// Build a Unity project from the command line.
/// <p>
/// Build a Unity project from the command line. Spawns the editor in batch mode and forwards conventional CI flags.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Target">Build target (e.g. StandaloneWindows64, Android, iOS, WebGL). Required unless --profile is used.</param>
/// <param name="ListTargets">List every valid --target value, then exit.</param>
/// <param name="ExecuteMethod">Static C# method to invoke (e.g. Builder.PerformBuild). Optional: without it, the CLI uses Unity's built-in build тАФ a build profile on Unity 6+, or the legacy desktop player flags.</param>
/// <param name="Profile">Build profile to build with: a path to a .asset file, or a profile name in Assets/Settings/Build Profiles (Unity 6+ only; the profile defines the target). This is the supported way to build partner or package-provided platforms, like Meta Quest, that aren't in --target's list.</param>
/// <param name="CreateProfile">Create a build profile for a target (e.g. WebGL, Android), then exit тАФ no build happens. Requires Unity 6+. Build with it afterward using --profile.</param>
/// <param name="ListProfiles">List a project's build profile assets, then exit. Build profiles are the supported way to build partner or package-provided platforms, like Meta Quest, that aren't in --target's list.</param>
/// <param name="BuildTargetGroup">Pass -buildTargetGroup to Unity.</param>
/// <param name="Output">Output path for the build. Forwarded as -buildOutput with --execute-method (your method is responsible for honoring it); otherwise the built-in build's destination, and required.</param>
/// <param name="LogFile">Log file path (default: &lt;project&gt;/Logs/build-&lt;target&gt;-&lt;timestamp&gt;.log). The log also streams to the console by default; --no-tail disables it.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="EditorPath">Path to a specific editor binary.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="EditorArgs">Extra arguments passed to Unity.</param>
/// <param name="NoTail">Do not stream the log to the console in real time.</param>
/// <param name="AllowInstall">Install the project's editor version if it is not already installed.</param>
/// <param name="AndroidExportType">Android export type: apk, aab, or android-studio-project (Android targets only)</param>
/// <param name="AndroidKeystoreBase64">Base64-encoded keystore file contents тАФ decoded to a temp file before the build and deleted after (Android targets only; warning: CLI args may appear in shell history and CI logs)</param>
/// <param name="AndroidKeystorePassword">Password for the keystore (Android targets only, required with --android-keystore-base64; warning: CLI args may appear in shell history and CI logs)</param>
/// <param name="AndroidKeyAlias">Key alias inside the keystore (Android targets only, required with --android-keystore-base64)</param>
/// <param name="AndroidKeyAliasPassword">Password for the key alias (Android targets only, defaults to --android-keystore-password; warning: CLI args may appear in shell history and CI logs)</param>
/// <param name="AndroidTargetSdkVersion">Android SDK target version integer, e.g. 34 (Android targets only)</param>
/// <param name="AndroidSymbolType">Debug symbol export type: none, public, or debugging (Android targets only)</param>
/// <param name="AndroidVersionCode">Explicit Android versionCode integer (Android targets only)</param>
/// <param name="VersioningStrategy">Versioning strategy to apply to the build (semantic, tag, custom, none)</param>
/// <param name="BuildVersion">Explicit version string to stamp on the build. Only used when --versioning-strategy is 'custom'; ignored for all other strategies.</param>
/// <param name="AllowDirtyBuild">Skip the uncommitted-changes guard.</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="ProvenancePath">Where to write the build provenance manifest (default: beside the build output, or beside the log file when --output is not set)</param>
/// <param name="NoProvenance">Do not write the build provenance manifest.</param>
/// <param name="Accelerator">Unity Accelerator endpoint for this invocation. A bare host defaults to port 10080.</param>
/// <param name="NoAccelerator">Ignore any configured Unity Accelerator for this invocation.</param>
/// <param name="Project">Project path or name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityBuild(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Target = "",
    bool? ListTargets = null,
    string ExecuteMethod = "",
    string Profile = "",
    string CreateProfile = "",
    bool? ListProfiles = null,
    string BuildTargetGroup = "",
    string Output = "",
    string LogFile = "",
    string EditorVersion = "",
    string EditorPath = "",
    string Architecture = "",
    string EditorArgs = "",
    bool? NoTail = null,
    bool? AllowInstall = null,
    string AndroidExportType = "",
    string AndroidKeystoreBase64 = "",
    string AndroidKeystorePassword = "",
    string AndroidKeyAlias = "",
    string AndroidKeyAliasPassword = "",
    string AndroidTargetSdkVersion = "",
    string AndroidSymbolType = "",
    string AndroidVersionCode = "",
    string VersioningStrategy = "",
    string BuildVersion = "",
    bool? AllowDirtyBuild = null,
    string Timeout = "",
    string ProvenancePath = "",
    bool? NoProvenance = null,
    string Accelerator = "",
    bool? NoAccelerator = null,
    string Project = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityBuild(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityBuild()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("build");
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(ExecuteMethod.ToArgs("--execute-method", ""));
        cmd = cmd.AddArgs(Profile.ToArgs("--profile", ""));
        cmd = cmd.AddArgs(CreateProfile.ToArgs("--create-profile", ""));
        cmd = cmd.AddArgs(BuildTargetGroup.ToArgs("--build-target-group", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(EditorPath.ToArgs("--editor-path", ""));
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddArgs(EditorArgs.ToArgs("--args", ""));
        cmd = cmd.AddArgs(AndroidExportType.ToArgs("--android-export-type", ""));
        cmd = cmd.AddArgs(AndroidKeystoreBase64.ToArgs("--android-keystore-base64", ""));
        cmd = cmd.AddArgs(AndroidKeystorePassword.ToArgs("--android-keystore-password", ""));
        cmd = cmd.AddArgs(AndroidKeyAlias.ToArgs("--android-key-alias", ""));
        cmd = cmd.AddArgs(AndroidKeyAliasPassword.ToArgs("--android-key-alias-password", ""));
        cmd = cmd.AddArgs(AndroidTargetSdkVersion.ToArgs("--android-target-sdk-version", ""));
        cmd = cmd.AddArgs(AndroidSymbolType.ToArgs("--android-symbol-type", ""));
        cmd = cmd.AddArgs(AndroidVersionCode.ToArgs("--android-version-code", ""));
        cmd = cmd.AddArgs(VersioningStrategy.ToArgs("--versioning-strategy", ""));
        cmd = cmd.AddArgs(BuildVersion.ToArgs("--build-version", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(ProvenancePath.ToArgs("--provenance-path", ""));
        cmd = cmd.AddArgs(Accelerator.ToArgs("--accelerator", ""));
        cmd = cmd.AddBooleanArgs(
            ("--list-targets", ListTargets),
            ("--list-profiles", ListProfiles),
            ("--no-tail", NoTail),
            ("--allow-install", AllowInstall),
            ("--allow-dirty-build", AllowDirtyBuild),
            ("--no-provenance", NoProvenance),
            ("--no-accelerator", NoAccelerator)
        );
        cmd = cmd.AddNotEmptyArgs(Project.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Build a Unity project from the command line.", ShortName, "build", Project.ToArg());
}

/// <summary>
/// Launch the project's most recent successful build without rebuilding.
/// <p>
/// Launch the project's most recent successful build without rebuilding. Standalone players launch natively; WebGL builds are served from a local static server.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="BuildPath">Launch this build output instead of the recorded last build.</param>
/// <param name="Project">Project path or name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityBuildRun(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string BuildPath = "",
    string Project = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityBuildRun(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityBuildRun()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("build", "run");
        cmd = cmd.AddArgs(BuildPath.ToArgs("--build-path", ""));
        cmd = cmd.AddNotEmptyArgs(Project.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Launch the project's most recent successful build without rebuilding.", ShortName, "build", "run", Project.ToArg());
}

/// <summary>
/// Show download cache location and size.
/// <p>
/// Show download cache location and size.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCacheInfo(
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
    public UnityCacheInfo(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCacheInfo()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("cache", "info");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show download cache location and size.", ShortName, "cache", "info");
}

/// <summary>
/// Remove all files from the download cache.
/// <p>
/// Remove all files from the download cache.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCacheClean(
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
    public UnityCacheClean(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCacheClean()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("cache", "clean");
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove all files from the download cache.", ShortName, "cache", "clean");
}

/// <summary>
/// Print a deterministic cache key for CI cache steps.
/// <p>
/// Print a deterministic cache key for CI cache steps.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Target">Build target (e.g. StandaloneWindows64, Android, iOS, WebGL). Required unless --profile is used.</param>
/// <param name="Component">Print only one component of the key: editor, packages, or target.</param>
/// <param name="Path">Project path (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCacheKey(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Target = "",
    string Component = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCacheKey(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCacheKey()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("cache", "key");
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(Component.ToArgs("--component", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print a deterministic cache key for CI cache steps.", ShortName, "cache", "key", Path.ToArg());
}

/// <summary>
/// Show release notes for the installed CLI.
/// <p>
/// Show release notes for the installed CLI.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Target">Build target (e.g. StandaloneWindows64, Android, iOS, WebGL). Required unless --profile is used.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityChangelog(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Target = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityChangelog(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityChangelog()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("changelog");
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show release notes for the installed CLI.", ShortName, "changelog");
}

/// <summary>
/// Write a CI workflow that installs the CLI, restores the caches, installs the editor, activates a license, tests, and builds.
/// <p>
/// Write a CI workflow that installs the CLI, restores the caches, installs the editor, activates a license, tests, and builds.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Provider">CI provider to generate a workflow for.</param>
/// <param name="Target">Build target (e.g. StandaloneWindows64, Android, iOS, WebGL). Required unless --profile is used.</param>
/// <param name="Shards">Split the tests across this many parallel jobs (omit for a single job)</param>
/// <param name="Overwrite">Replace an existing template archive without error.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCiInit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Provider = "",
    string Target = "",
    string Shards = "",
    bool? Overwrite = null,
    bool? DryRun = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCiInit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCiInit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("ci", "init");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Provider.ToArgs("--provider", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(Shards.ToArgs("--shards", ""));
        cmd = cmd.AddBooleanArgs(
            ("--overwrite", Overwrite),
            ("--dry-run", DryRun)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Write a CI workflow that installs the CLI, restores the caches, installs the editor, activates a license, tests, and builds.", ShortName, "ci", "init");
}

/// <summary>
/// Show cloud sign-in state and active organization.
/// <p>
/// Show cloud sign-in state and active organization.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCloudStatus(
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
    public UnityCloudStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCloudStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("cloud", "status");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show cloud sign-in state and active organization.", ShortName, "cloud", "status");
}

/// <summary>
/// Print the active default organization id.
/// <p>
/// Print the active default organization id.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCloudOrgCurrent(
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
    public UnityCloudOrgCurrent(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCloudOrgCurrent()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("cloud", "org", "current");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print the active default organization id.", ShortName, "cloud", "org", "current");
}

/// <summary>
/// Create a Unity Cloud organization.
/// <p>
/// Create a Unity Cloud organization.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Type">The kind of repository. plastic is Unity Version Control, and uses your Unity sign-in.</param>
/// <param name="CompanyName">Company name, for a company organization.</param>
/// <param name="FirstName">Your first name, for an individual organization.</param>
/// <param name="LastName">Your last name, for an individual organization.</param>
/// <param name="Country">Two-letter ISO 3166-1 code of the country the organization is based in.</param>
/// <param name="Region">State or province code, required for organizations in the US, Canada, and Mexico.</param>
/// <param name="SetDefault">Make the installed editor the default once the install succeeds.</param>
/// <param name="Name">Name for the new organization.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCloudOrgCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Type = "",
    string CompanyName = "",
    string FirstName = "",
    string LastName = "",
    string Country = "",
    string Region = "",
    bool? SetDefault = null,
    string Name = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCloudOrgCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCloudOrgCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("cloud", "org", "create");
        cmd = cmd.AddArgs(Type.ToArgs("--type", ""));
        cmd = cmd.AddArgs(CompanyName.ToArgs("--company-name", ""));
        cmd = cmd.AddArgs(FirstName.ToArgs("--first-name", ""));
        cmd = cmd.AddArgs(LastName.ToArgs("--last-name", ""));
        cmd = cmd.AddArgs(Country.ToArgs("--country", ""));
        cmd = cmd.AddArgs(Region.ToArgs("--region", ""));
        cmd = cmd.AddBooleanArgs(
            ("--set-default", SetDefault)
        );
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a Unity Cloud organization.", ShortName, "cloud", "org", "create", Name.ToArg());
}

/// <summary>
/// Set the active default organization.
/// <p>
/// Set the active default organization.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="IdOrName">Organization id or exact name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCloudOrgSetDefault(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string IdOrName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCloudOrgSetDefault(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCloudOrgSetDefault()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("cloud", "org", "set-default");
        cmd = cmd.AddNotEmptyArgs(IdOrName.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Set the active default organization.", ShortName, "cloud", "org", "set-default", IdOrName.ToArg());
}

/// <summary>
/// Clear the active default organization.
/// <p>
/// Clear the active default organization (revert to 'All Organizations')
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCloudOrgClearDefault(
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
    public UnityCloudOrgClearDefault(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCloudOrgClearDefault()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("cloud", "org", "clear-default");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Clear the active default organization.", ShortName, "cloud", "org", "clear-default");
}

/// <summary>
/// Manage Unity Cloud projects.
/// <p>
/// Manage Unity Cloud projects.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="Search">Filter projects by name (server-side substring match)</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="Offset">Single-page offset. Supplying --offset or --limit switches off the default drain-all behavior.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCloudProject(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudOrg = "",
    string Search = "",
    string Limit = "",
    string Offset = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCloudProject(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCloudProject()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("cloud", "project");
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(Search.ToArgs("--search", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Offset.ToArgs("--offset", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage Unity Cloud projects.", ShortName, "cloud", "project");
}

/// <summary>
/// Print the active default project id for the active organization.
/// <p>
/// Print the active default project id for the active organization.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCloudProjectCurrent(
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
    public UnityCloudProjectCurrent(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCloudProjectCurrent()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("cloud", "project", "current");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print the active default project id for the active organization.", ShortName, "cloud", "project", "current");
}

/// <summary>
/// Set the active default project for the active organization.
/// <p>
/// Set the active default project for the active organization.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="IdOrName">Project id, Genesis id, or exact name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCloudProjectSetDefault(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string IdOrName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCloudProjectSetDefault(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCloudProjectSetDefault()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("cloud", "project", "set-default");
        cmd = cmd.AddNotEmptyArgs(IdOrName.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Set the active default project for the active organization.", ShortName, "cloud", "project", "set-default", IdOrName.ToArg());
}

/// <summary>
/// Clear the active default project for the active organization.
/// <p>
/// Clear the active default project for the active organization.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCloudProjectClearDefault(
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
    public UnityCloudProjectClearDefault(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCloudProjectClearDefault()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("cloud", "project", "clear-default");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Clear the active default project for the active organization.", ShortName, "cloud", "project", "clear-default");
}

/// <summary>
/// Manage Unity Collaboration annotations.
/// <p>
/// Manage Unity Collaboration annotations.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Query">Search the built-in commands, plugins and Pipeline commands of the connected Editor for a term; with another listing option, filter the Editor listing by substring on name, description, or tag.</param>
/// <param name="Next">Pagination cursor from a previous response.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="All">Add all available modules.</param>
/// <param name="Sort">Sort order: Ascending or Descending (default Ascending)</param>
/// <param name="SortField">Field to sort by: annotationId or latestReply (default annotationId)</param>
/// <param name="IncludeFields">Comma-separated fields the server should populate (omitted by default): replyUserIds, replyCount, latestReply, attachments, threadAttachmentsCount, replyLastReadTimestamp, replyUnreadCount.</param>
/// <param name="Fields">Comma-separated list of fields to display, or 'all' for every field (table output only)</param>
/// <param name="Full">Show annotation text without truncation (whitespace, including line breaks, is still collapsed to one line)</param>
/// <param name="ResolveUsers">Replace user IDs with display names.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAnnotations(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string Query = "",
    string Next = "",
    string Limit = "",
    bool? All = null,
    string Sort = "",
    string SortField = "",
    string IncludeFields = "",
    string Fields = "",
    bool? Full = null,
    bool? ResolveUsers = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAnnotations(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAnnotations()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "annotations");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Query.ToArgs("--query", ""));
        cmd = cmd.AddArgs(Next.ToArgs("--next", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(SortField.ToArgs("--sort-field", ""));
        cmd = cmd.AddArgs(IncludeFields.ToArgs("--include-fields", ""));
        cmd = cmd.AddArgs(Fields.ToArgs("--fields", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--full", Full),
            ("--resolve-users", ResolveUsers)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage Unity Collaboration annotations.", ShortName, "collaboration", "annotations");
}

/// <summary>
/// Count annotation threads for a target.
/// <p>
/// Count annotation threads for a target.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Grouped">Group counts by target path (returns per-target breakdown instead of a total)</param>
/// <param name="Offset">Single-page offset. Supplying --offset or --limit switches off the default drain-all behavior.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="Target">Target path to count threads for (glob wildcard ** supported at end)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAnnotationsCount(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    bool? Grouped = null,
    string Offset = "",
    string Limit = "",
    string Target = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAnnotationsCount(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAnnotationsCount()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "annotations", "count");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Offset.ToArgs("--offset", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddBooleanArgs(
            ("--grouped", Grouped)
        );
        cmd = cmd.AddNotEmptyArgs(Target.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Count annotation threads for a target.", ShortName, "collaboration", "annotations", "count", Target.ToArg());
}

/// <summary>
/// Create a new annotation on a target.
/// <p>
/// Create a new annotation on a target.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Text">Updated annotation text body.</param>
/// <param name="ReplyTo">Parent annotation id to reply to (creates a reply, not a thread)</param>
/// <param name="Status">Only reviews in this state.</param>
/// <param name="Metadata">Metadata as key=value pairs (repeat the flag)</param>
/// <param name="TargetContext">Target context as key=value pairs (repeat the flag)</param>
/// <param name="Camera">Camera state as a JSON object (position, rotation required)</param>
/// <param name="Local">Local-space anchor as a JSON object (parentId, position, cameraPosition)</param>
/// <param name="Time">Playback time as a JSON object (timeScale, timeStamp)</param>
/// <param name="Attachments">Attachments as a JSON array of attachment objects.</param>
/// <param name="UnresolveRootAnnotation">When replying, unresolve the root annotation's thread.</param>
/// <param name="Target">Annotation target path (e.g. unity/projects/&lt;projectId&gt;/assets/&lt;assetId&gt;)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAnnotationsCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string Text = "",
    string ReplyTo = "",
    string Status = "",
    string Metadata = "",
    string TargetContext = "",
    string Camera = "",
    string Local = "",
    string Time = "",
    string Attachments = "",
    bool? UnresolveRootAnnotation = null,
    string Target = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAnnotationsCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAnnotationsCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "annotations", "create");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Text.ToArgs("--text", ""));
        cmd = cmd.AddArgs(ReplyTo.ToArgs("--reply-to", ""));
        cmd = cmd.AddArgs(Status.ToArgs("--status", ""));
        cmd = cmd.AddArgs(Metadata.ToArgs("--metadata", ""));
        cmd = cmd.AddArgs(TargetContext.ToArgs("--target-context", ""));
        cmd = cmd.AddArgs(Camera.ToArgs("--camera", ""));
        cmd = cmd.AddArgs(Local.ToArgs("--local", ""));
        cmd = cmd.AddArgs(Time.ToArgs("--time", ""));
        cmd = cmd.AddArgs(Attachments.ToArgs("--attachments", ""));
        cmd = cmd.AddBooleanArgs(
            ("--unresolve-root-annotation", UnresolveRootAnnotation)
        );
        cmd = cmd.AddNotEmptyArgs(Target.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new annotation on a target.", ShortName, "collaboration", "annotations", "create", Target.ToArg());
}

/// <summary>
/// Delete an annotation.
/// <p>
/// Delete an annotation.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation to delete.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAnnotationsDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAnnotationsDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAnnotationsDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "annotations", "delete");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete an annotation.", ShortName, "collaboration", "annotations", "delete", AnnotationId.ToArg());
}

/// <summary>
/// Remove one or more metadata fields from an annotation.
/// <p>
/// Remove one or more metadata fields from an annotation.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Field">Metadata field name(s) to remove.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation to remove fields from.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAnnotationsDeleteFields(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Field,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAnnotationsDeleteFields(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAnnotationsDeleteFields()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "annotations", "delete-fields");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());
        cmd = cmd.AddNotEmptyArgs(Field.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove one or more metadata fields from an annotation.", ShortName, "collaboration", "annotations", "delete-fields", AnnotationId.ToArg(), string.Join(" ", Field));
}

/// <summary>
/// Export all annotations on a project as JSON.
/// <p>
/// Export all annotations on a project as JSON.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Target">Build target (e.g. StandaloneWindows64, Android, iOS, WebGL). Required unless --profile is used.</param>
/// <param name="Output">Output path for the build. Forwarded as -buildOutput with --execute-method (your method is responsible for honoring it); otherwise the built-in build's destination, and required.</param>
/// <param name="ResolveUsers">Replace user IDs with display names.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAnnotationsExport(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string Target = "",
    string Output = "",
    bool? ResolveUsers = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAnnotationsExport(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAnnotationsExport()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "annotations", "export");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddBooleanArgs(
            ("--resolve-users", ResolveUsers)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Export all annotations on a project as JSON.", ShortName, "collaboration", "annotations", "export");
}

/// <summary>
/// Get a single annotation by ID.
/// <p>
/// Get a single annotation by ID.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Fields">Comma-separated list of fields to display, or 'all' for every field (table output only)</param>
/// <param name="ResolveUsers">Replace user IDs with display names.</param>
/// <param name="AnnotationId">ID of the annotation to get.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAnnotationsGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string Fields = "",
    bool? ResolveUsers = null,
    string AnnotationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAnnotationsGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAnnotationsGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "annotations", "get");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Fields.ToArgs("--fields", ""));
        cmd = cmd.AddBooleanArgs(
            ("--resolve-users", ResolveUsers)
        );
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get a single annotation by ID.", ShortName, "collaboration", "annotations", "get", AnnotationId.ToArg());
}

/// <summary>
/// Update an existing annotation.
/// <p>
/// Update an existing annotation.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Text">Updated annotation text body.</param>
/// <param name="Metadata">Metadata as key=value pairs (repeat the flag)</param>
/// <param name="Camera">Camera state as a JSON object (position, rotation required)</param>
/// <param name="Local">Local-space anchor as a JSON object (parentId, position, cameraPosition)</param>
/// <param name="Time">Playback time as a JSON object (timeScale, timeStamp)</param>
/// <param name="AnnotationId">ID of the annotation to update.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAnnotationsUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string Text = "",
    string Metadata = "",
    string Camera = "",
    string Local = "",
    string Time = "",
    string AnnotationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAnnotationsUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAnnotationsUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "annotations", "update");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Text.ToArgs("--text", ""));
        cmd = cmd.AddArgs(Metadata.ToArgs("--metadata", ""));
        cmd = cmd.AddArgs(Camera.ToArgs("--camera", ""));
        cmd = cmd.AddArgs(Local.ToArgs("--local", ""));
        cmd = cmd.AddArgs(Time.ToArgs("--time", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update an existing annotation.", ShortName, "collaboration", "annotations", "update", AnnotationId.ToArg());
}

/// <summary>
/// List replies for a root annotation.
/// <p>
/// List replies for a root annotation.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Next">Pagination cursor from a previous response.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="All">Add all available modules.</param>
/// <param name="Sort">Sort order: Ascending or Descending (default Ascending)</param>
/// <param name="StatusFilter">Filter by status: All, Active, Sending, Draft (repeat flag for multiple: --status-filter Active --status-filter Draft)</param>
/// <param name="Fields">Comma-separated list of fields to display, or 'all' for every field (table output only)</param>
/// <param name="ResolveUsers">Replace user IDs with display names.</param>
/// <param name="Full">Show annotation text without truncation (whitespace, including line breaks, is still collapsed to one line)</param>
/// <param name="AnnotationId">ID of the root annotation to read replies for.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAnnotationsReplies(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string Next = "",
    string Limit = "",
    bool? All = null,
    string Sort = "",
    string StatusFilter = "",
    string Fields = "",
    bool? ResolveUsers = null,
    bool? Full = null,
    string AnnotationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAnnotationsReplies(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAnnotationsReplies()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "annotations", "replies");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Next.ToArgs("--next", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(StatusFilter.ToArgs("--status-filter", ""));
        cmd = cmd.AddArgs(Fields.ToArgs("--fields", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--resolve-users", ResolveUsers),
            ("--full", Full)
        );
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List replies for a root annotation.", ShortName, "collaboration", "annotations", "replies", AnnotationId.ToArg());
}

/// <summary>
/// Mark an annotation thread as resolved.
/// <p>
/// Mark an annotation thread as resolved.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation to resolve.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAnnotationsResolve(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAnnotationsResolve(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAnnotationsResolve()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "annotations", "resolve");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Mark an annotation thread as resolved.", ShortName, "collaboration", "annotations", "resolve", AnnotationId.ToArg());
}

/// <summary>
/// Transition an annotation to a new status.
/// <p>
/// Transition an annotation to a new status (Draft тЖТ Sending тЖТ Active)
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation to update.</param>
/// <param name="Status">Target status: Active, Sending, or Draft.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAnnotationsStatus(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string Status = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAnnotationsStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAnnotationsStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "annotations", "status");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());
        cmd = cmd.AddNotEmptyArgs(Status.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Transition an annotation to a new status.", ShortName, "collaboration", "annotations", "status", AnnotationId.ToArg(), Status.ToArg());
}

/// <summary>
/// Mark an annotation thread as unresolved.
/// <p>
/// Mark an annotation thread as unresolved.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation to unresolve.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAnnotationsUnresolve(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAnnotationsUnresolve(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAnnotationsUnresolve()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "annotations", "unresolve");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Mark an annotation thread as unresolved.", ShortName, "collaboration", "annotations", "unresolve", AnnotationId.ToArg());
}

/// <summary>
/// Manage annotation attachments.
/// <p>
/// Manage annotation attachments.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ResolveUsers">Replace user IDs with display names.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation to list attachments for.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAttachments(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? ResolveUsers = null,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAttachments(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAttachments()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "attachments");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--resolve-users", ResolveUsers)
        );
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage annotation attachments.", ShortName, "collaboration", "attachments", AnnotationId.ToArg());
}

/// <summary>
/// Delete an attachment from an annotation.
/// <p>
/// Delete an attachment from an annotation.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation that owns the attachment.</param>
/// <param name="AttachmentId">ID of the attachment to delete.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAttachmentsDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string AttachmentId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAttachmentsDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAttachmentsDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "attachments", "delete");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());
        cmd = cmd.AddNotEmptyArgs(AttachmentId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete an attachment from an annotation.", ShortName, "collaboration", "attachments", "delete", AnnotationId.ToArg(), AttachmentId.ToArg());
}

/// <summary>
/// Update a file attachment.
/// <p>
/// Update a file attachment.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ContentType">Override content-type (defaults to type inferred from file extension)</param>
/// <param name="Metadata">Metadata as key=value pairs (repeat the flag)</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation that owns the attachment.</param>
/// <param name="AttachmentId">ID of the attachment to update.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAttachmentsUpdateFile(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ContentType = "",
    string Metadata = "",
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string AttachmentId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAttachmentsUpdateFile(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAttachmentsUpdateFile()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "attachments", "update", "file");
        cmd = cmd.AddArgs(ContentType.ToArgs("--content-type", ""));
        cmd = cmd.AddArgs(Metadata.ToArgs("--metadata", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());
        cmd = cmd.AddNotEmptyArgs(AttachmentId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update a file attachment.", ShortName, "collaboration", "attachments", "update", "file", AnnotationId.ToArg(), AttachmentId.ToArg());
}

/// <summary>
/// Update a sketch attachment.
/// <p>
/// Update a sketch attachment.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="SketchData">Sketch data as a JSON string.</param>
/// <param name="Camera">Camera state as a JSON object (position, rotation required)</param>
/// <param name="Time">Playback time as a JSON object (timeScale, timeStamp)</param>
/// <param name="Metadata">Metadata as key=value pairs (repeat the flag)</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation that owns the attachment.</param>
/// <param name="AttachmentId">ID of the attachment to update.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAttachmentsUpdateSketch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string SketchData = "",
    string Camera = "",
    string Time = "",
    string Metadata = "",
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string AttachmentId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAttachmentsUpdateSketch(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAttachmentsUpdateSketch()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "attachments", "update", "sketch");
        cmd = cmd.AddArgs(SketchData.ToArgs("--sketch-data", ""));
        cmd = cmd.AddArgs(Camera.ToArgs("--camera", ""));
        cmd = cmd.AddArgs(Time.ToArgs("--time", ""));
        cmd = cmd.AddArgs(Metadata.ToArgs("--metadata", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());
        cmd = cmd.AddNotEmptyArgs(AttachmentId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update a sketch attachment.", ShortName, "collaboration", "attachments", "update", "sketch", AnnotationId.ToArg(), AttachmentId.ToArg());
}

/// <summary>
/// Update a spatial-3d attachment.
/// <p>
/// Update a spatial-3d attachment.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Label">A name for the credentials.</param>
/// <param name="Position">Anchor position as a JSON object (x, y, z)</param>
/// <param name="Camera">Camera state as a JSON object (position, rotation required)</param>
/// <param name="Time">Playback time as a JSON object (timeScale, timeStamp)</param>
/// <param name="Local">Local-space anchor as a JSON object (parentId, position, cameraPosition)</param>
/// <param name="Metadata">Metadata as key=value pairs (repeat the flag)</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation that owns the attachment.</param>
/// <param name="AttachmentId">ID of the attachment to update.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAttachmentsUpdateSpatial(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Label = "",
    string Position = "",
    string Camera = "",
    string Time = "",
    string Local = "",
    string Metadata = "",
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string AttachmentId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAttachmentsUpdateSpatial(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAttachmentsUpdateSpatial()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "attachments", "update", "spatial");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Position.ToArgs("--position", ""));
        cmd = cmd.AddArgs(Camera.ToArgs("--camera", ""));
        cmd = cmd.AddArgs(Time.ToArgs("--time", ""));
        cmd = cmd.AddArgs(Local.ToArgs("--local", ""));
        cmd = cmd.AddArgs(Metadata.ToArgs("--metadata", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());
        cmd = cmd.AddNotEmptyArgs(AttachmentId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update a spatial-3d attachment.", ShortName, "collaboration", "attachments", "update", "spatial", AnnotationId.ToArg(), AttachmentId.ToArg());
}

/// <summary>
/// Upload a file as an attachment on an annotation.
/// <p>
/// Upload a file as an attachment on an annotation.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Name">Template package name (e.g. com.myorg.template.mytemplate)</param>
/// <param name="ContentType">Override content-type (defaults to type inferred from file extension)</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation to attach the file to.</param>
/// <param name="File">Path to the file to upload.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAttachmentsUpload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Name = "",
    string ContentType = "",
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string File = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAttachmentsUpload(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAttachmentsUpload()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "attachments", "upload");
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(ContentType.ToArgs("--content-type", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());
        cmd = cmd.AddNotEmptyArgs(File.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Upload a file as an attachment on an annotation.", ShortName, "collaboration", "attachments", "upload", AnnotationId.ToArg(), File.ToArg());
}

/// <summary>
/// Download an attachment to disk.
/// <p>
/// Download an attachment to disk.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Output">Output path for the build. Forwarded as -buildOutput with --execute-method (your method is responsible for honoring it); otherwise the built-in build's destination, and required.</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="Width">Resize image to this width (px) before download.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation that owns the attachment.</param>
/// <param name="AttachmentId">ID of the attachment to download.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAttachmentsDownload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Output = "",
    bool? Force = null,
    string Width = "",
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string AttachmentId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAttachmentsDownload(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAttachmentsDownload()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "attachments", "download");
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Width.ToArgs("--width", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force)
        );
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());
        cmd = cmd.AddNotEmptyArgs(AttachmentId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Download an attachment to disk.", ShortName, "collaboration", "attachments", "download", AnnotationId.ToArg(), AttachmentId.ToArg());
}

/// <summary>
/// Add a file attachment to an annotation.
/// <p>
/// Add a file attachment to an annotation.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Name">Template package name (e.g. com.myorg.template.mytemplate)</param>
/// <param name="ContentType">Override content-type (defaults to type inferred from file extension)</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation to attach to.</param>
/// <param name="File">Path to the file to upload.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAttachmentsAddFile(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Name = "",
    string ContentType = "",
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string File = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAttachmentsAddFile(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAttachmentsAddFile()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "attachments", "add", "file");
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(ContentType.ToArgs("--content-type", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());
        cmd = cmd.AddNotEmptyArgs(File.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add a file attachment to an annotation.", ShortName, "collaboration", "attachments", "add", "file", AnnotationId.ToArg(), File.ToArg());
}

/// <summary>
/// Add a sketch attachment to an annotation.
/// <p>
/// Add a sketch attachment to an annotation.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="SketchData">Sketch data as a JSON string.</param>
/// <param name="Camera">Camera state as a JSON object (position, rotation required)</param>
/// <param name="Time">Playback time as a JSON object (timeScale, timeStamp)</param>
/// <param name="Preview">Path to a preview image file.</param>
/// <param name="SketchImage">Path to a rendered sketch image file.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation to attach to.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAttachmentsAddSketch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string SketchData = "",
    string Camera = "",
    string Time = "",
    string Preview = "",
    string SketchImage = "",
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAttachmentsAddSketch(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAttachmentsAddSketch()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "attachments", "add", "sketch");
        cmd = cmd.AddArgs(SketchData.ToArgs("--sketch-data", ""));
        cmd = cmd.AddArgs(Camera.ToArgs("--camera", ""));
        cmd = cmd.AddArgs(Time.ToArgs("--time", ""));
        cmd = cmd.AddArgs(Preview.ToArgs("--preview", ""));
        cmd = cmd.AddArgs(SketchImage.ToArgs("--sketch-image", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add a sketch attachment to an annotation.", ShortName, "collaboration", "attachments", "add", "sketch", AnnotationId.ToArg());
}

/// <summary>
/// Add a spatial-3d attachment to an annotation.
/// <p>
/// Add a spatial-3d attachment to an annotation.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Label">A name for the credentials.</param>
/// <param name="Position">Anchor position as a JSON object (x, y, z)</param>
/// <param name="Camera">Camera state as a JSON object (position, rotation required)</param>
/// <param name="Time">Playback time as a JSON object (timeScale, timeStamp)</param>
/// <param name="Local">Local-space anchor as a JSON object (parentId, position, cameraPosition)</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation to attach to.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationAttachmentsAddSpatial(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Label = "",
    string Position = "",
    string Camera = "",
    string Time = "",
    string Local = "",
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationAttachmentsAddSpatial(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationAttachmentsAddSpatial()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "attachments", "add", "spatial");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Position.ToArgs("--position", ""));
        cmd = cmd.AddArgs(Camera.ToArgs("--camera", ""));
        cmd = cmd.AddArgs(Time.ToArgs("--time", ""));
        cmd = cmd.AddArgs(Local.ToArgs("--local", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add a spatial-3d attachment to an annotation.", ShortName, "collaboration", "attachments", "add", "spatial", AnnotationId.ToArg());
}

/// <summary>
/// Add a new Jira server configuration.
/// <p>
/// Add a new Jira server configuration.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="Url">URL of the Jira server (e.g. https://jira.example.com)</param>
/// <param name="Username">Username for Jira authentication.</param>
/// <param name="Key">API key for Jira authentication. Visible in the process list and CI logs, so prefer --key-from-stdin.</param>
/// <param name="KeyFromStdin">Read the API key from stdin instead of --key, keeping it out of the process list and CI logs.</param>
/// <param name="Name">Template package name (e.g. com.myorg.template.mytemplate)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraServerAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudOrg = "",
    string Url = "",
    string Username = "",
    string Key = "",
    bool? KeyFromStdin = null,
    string Name = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraServerAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraServerAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "server", "add");
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(Url.ToArgs("--url", ""));
        cmd = cmd.AddArgs(Username.ToArgs("--username", ""));
        cmd = cmd.AddArgs(Key.ToArgs("--key", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddBooleanArgs(
            ("--key-from-stdin", KeyFromStdin)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add a new Jira server configuration.", ShortName, "collaboration", "jira", "server", "add");
}

/// <summary>
/// Delete a Jira server configuration.
/// <p>
/// Delete a Jira server configuration.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ServerConfigId">ID of the Jira server configuration to delete.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraServerDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudOrg = "",
    string ServerConfigId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraServerDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraServerDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "server", "delete");
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddNotEmptyArgs(ServerConfigId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a Jira server configuration.", ShortName, "collaboration", "jira", "server", "delete", ServerConfigId.ToArg());
}

/// <summary>
/// Update a Jira server configuration.
/// <p>
/// Update a Jira server configuration.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="Url">URL of the Jira server (e.g. https://jira.example.com)</param>
/// <param name="Username">Username for Jira authentication.</param>
/// <param name="Key">API key for Jira authentication. Visible in the process list and CI logs, so prefer --key-from-stdin.</param>
/// <param name="KeyFromStdin">Read the API key from stdin instead of --key, keeping it out of the process list and CI logs.</param>
/// <param name="Name">Template package name (e.g. com.myorg.template.mytemplate)</param>
/// <param name="ServerConfigId">ID of the Jira server configuration to update.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraServerUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudOrg = "",
    string Url = "",
    string Username = "",
    string Key = "",
    bool? KeyFromStdin = null,
    string Name = "",
    string ServerConfigId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraServerUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraServerUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "server", "update");
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(Url.ToArgs("--url", ""));
        cmd = cmd.AddArgs(Username.ToArgs("--username", ""));
        cmd = cmd.AddArgs(Key.ToArgs("--key", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddBooleanArgs(
            ("--key-from-stdin", KeyFromStdin)
        );
        cmd = cmd.AddNotEmptyArgs(ServerConfigId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update a Jira server configuration.", ShortName, "collaboration", "jira", "server", "update", ServerConfigId.ToArg());
}

/// <summary>
/// Test connection to a Jira server.
/// <p>
/// Test connection to a Jira server.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="Url">URL of the Jira server (e.g. https://jira.example.com)</param>
/// <param name="Username">Username for Jira authentication.</param>
/// <param name="Key">API key for Jira authentication. Visible in the process list and CI logs, so prefer --key-from-stdin.</param>
/// <param name="KeyFromStdin">Read the API key from stdin instead of --key, keeping it out of the process list and CI logs.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraServerTest(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudOrg = "",
    string Url = "",
    string Username = "",
    string Key = "",
    bool? KeyFromStdin = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraServerTest(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraServerTest()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "server", "test");
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(Url.ToArgs("--url", ""));
        cmd = cmd.AddArgs(Username.ToArgs("--username", ""));
        cmd = cmd.AddArgs(Key.ToArgs("--key", ""));
        cmd = cmd.AddBooleanArgs(
            ("--key-from-stdin", KeyFromStdin)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Test connection to a Jira server.", ShortName, "collaboration", "jira", "server", "test");
}

/// <summary>
/// Search users in a Jira server configuration.
/// <p>
/// Search users in a Jira server configuration.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="Query">Search the built-in commands, plugins and Pipeline commands of the connected Editor for a term; with another listing option, filter the Editor listing by substring on name, description, or tag.</param>
/// <param name="ServerConfigId">Jira server configuration ID.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraServerUsers(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudOrg = "",
    string Query = "",
    string ServerConfigId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraServerUsers(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraServerUsers()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "server", "users");
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(Query.ToArgs("--query", ""));
        cmd = cmd.AddNotEmptyArgs(ServerConfigId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Search users in a Jira server configuration.", ShortName, "collaboration", "jira", "server", "users", ServerConfigId.ToArg());
}

/// <summary>
/// List Jira projects for a server configuration.
/// <p>
/// List Jira projects for a server configuration.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ServerConfigId">Jira server configuration ID.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraServerProjects(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudOrg = "",
    string ServerConfigId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraServerProjects(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraServerProjects()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "server", "projects");
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddNotEmptyArgs(ServerConfigId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List Jira projects for a server configuration.", ShortName, "collaboration", "jira", "server", "projects", ServerConfigId.ToArg());
}

/// <summary>
/// Check required Jira permissions for a server configuration.
/// <p>
/// Check required Jira permissions for a server configuration.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="JiraProjectId">Jira project ID to check permissions in.</param>
/// <param name="ServerConfigId">Jira server configuration ID.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraServerPermissions(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudOrg = "",
    string JiraProjectId = "",
    string ServerConfigId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraServerPermissions(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraServerPermissions()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "server", "permissions");
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(JiraProjectId.ToArgs("--jira-project-id", ""));
        cmd = cmd.AddNotEmptyArgs(ServerConfigId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Check required Jira permissions for a server configuration.", ShortName, "collaboration", "jira", "server", "permissions", ServerConfigId.ToArg());
}

/// <summary>
/// Add a Jira project configuration under a server.
/// <p>
/// Add a Jira project configuration under a server.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="JiraProjectId">Jira project ID to check permissions in.</param>
/// <param name="DefaultReporterId">Jira account ID used as the fallback reporter when an annotation author can't be matched to a Jira user.</param>
/// <param name="ServerConfigId">The Jira server configuration ID to create the project config under.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraProjectAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudOrg = "",
    string JiraProjectId = "",
    string DefaultReporterId = "",
    string ServerConfigId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraProjectAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraProjectAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "project", "add");
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(JiraProjectId.ToArgs("--jira-project-id", ""));
        cmd = cmd.AddArgs(DefaultReporterId.ToArgs("--default-reporter-id", ""));
        cmd = cmd.AddNotEmptyArgs(ServerConfigId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add a Jira project configuration under a server.", ShortName, "collaboration", "jira", "project", "add", ServerConfigId.ToArg());
}

/// <summary>
/// Delete a Jira project configuration.
/// <p>
/// Delete a Jira project configuration.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectConfigId">The Jira project configuration ID to delete.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraProjectDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudOrg = "",
    string ProjectConfigId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraProjectDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraProjectDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "project", "delete");
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddNotEmptyArgs(ProjectConfigId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a Jira project configuration.", ShortName, "collaboration", "jira", "project", "delete", ProjectConfigId.ToArg());
}

/// <summary>
/// Link a Unity project to a Jira project configuration.
/// <p>
/// Link a Unity project to a Jira project configuration.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="UnityProjectId">The Unity project ID to link.</param>
/// <param name="ProjectConfigId">The Jira project configuration ID.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraProjectLink(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string UnityProjectId = "",
    string ProjectConfigId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraProjectLink(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraProjectLink()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "project", "link");
        cmd = cmd.AddNotEmptyArgs(UnityProjectId.ToArg());
        cmd = cmd.AddNotEmptyArgs(ProjectConfigId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Link a Unity project to a Jira project configuration.", ShortName, "collaboration", "jira", "project", "link", UnityProjectId.ToArg(), ProjectConfigId.ToArg());
}

/// <summary>
/// Unlink a Unity project from a Jira project configuration.
/// <p>
/// Unlink a Unity project from a Jira project configuration.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="UnityProjectId">The Unity project ID to unlink.</param>
/// <param name="ProjectConfigId">The Jira project configuration ID.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraProjectUnlink(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string UnityProjectId = "",
    string ProjectConfigId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraProjectUnlink(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraProjectUnlink()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "project", "unlink");
        cmd = cmd.AddNotEmptyArgs(UnityProjectId.ToArg());
        cmd = cmd.AddNotEmptyArgs(ProjectConfigId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Unlink a Unity project from a Jira project configuration.", ShortName, "collaboration", "jira", "project", "unlink", UnityProjectId.ToArg(), ProjectConfigId.ToArg());
}

/// <summary>
/// Update a Jira project configuration.
/// <p>
/// Update a Jira project configuration.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="DefaultReporterId">Jira account ID used as the fallback reporter when an annotation author can't be matched to a Jira user.</param>
/// <param name="LinkedUnityProjectId">Unity project ID to link (repeatable; replaces the existing linked list)</param>
/// <param name="ClearLinkedUnityProjects">Remove all linked Unity projects (sends an empty list; cannot be combined with --linked-unity-project-id)</param>
/// <param name="ProjectConfigId">The Jira project configuration ID to update.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraProjectUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudOrg = "",
    string DefaultReporterId = "",
    string LinkedUnityProjectId = "",
    bool? ClearLinkedUnityProjects = null,
    string ProjectConfigId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraProjectUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraProjectUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "project", "update");
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(DefaultReporterId.ToArgs("--default-reporter-id", ""));
        cmd = cmd.AddArgs(LinkedUnityProjectId.ToArgs("--linked-unity-project-id", ""));
        cmd = cmd.AddBooleanArgs(
            ("--clear-linked-unity-projects", ClearLinkedUnityProjects)
        );
        cmd = cmd.AddNotEmptyArgs(ProjectConfigId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update a Jira project configuration.", ShortName, "collaboration", "jira", "project", "update", ProjectConfigId.ToArg());
}

/// <summary>
/// Manage Jira issues linked to annotations.
/// <p>
/// Manage Jira issues linked to annotations.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="Profile">Build profile to build with: a path to a .asset file, or a profile name in Assets/Settings/Build Profiles (Unity 6+ only; the profile defines the target). This is the supported way to build partner or package-provided platforms, like Meta Quest, that aren't in --target's list.</param>
/// <param name="Next">Pagination cursor from a previous response.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="All">Add all available modules.</param>
/// <param name="Sort">Sort order: Ascending or Descending (default Ascending)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraIssues(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudOrg = "",
    string Profile = "",
    string Next = "",
    string Limit = "",
    bool? All = null,
    string Sort = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraIssues(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraIssues()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "issues");
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(Profile.ToArgs("--profile", ""));
        cmd = cmd.AddArgs(Next.ToArgs("--next", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage Jira issues linked to annotations.", ShortName, "collaboration", "jira", "issues");
}

/// <summary>
/// Create a Jira issue linked to an annotation.
/// <p>
/// Create a Jira issue linked to an annotation.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="JiraProjectConfigId">The Jira project configuration ID the issue belongs to.</param>
/// <param name="Summary">Summary line for the Jira issue.</param>
/// <param name="Type">The kind of repository. plastic is Unity Version Control, and uses your Unity sign-in.</param>
/// <param name="Description">Short description of the template.</param>
/// <param name="AssigneeUserId">Jira account ID to assign the issue to.</param>
/// <param name="ReporterUserId">Jira account ID to set as the reporter.</param>
/// <param name="ParentIssueId">Jira ID of the parent issue when creating a sub-task.</param>
/// <param name="AnnotationId">The annotation ID to create the Jira issue from.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraIssuesCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string JiraProjectConfigId = "",
    string Summary = "",
    string Type = "",
    string Description = "",
    string AssigneeUserId = "",
    string ReporterUserId = "",
    string ParentIssueId = "",
    string AnnotationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraIssuesCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraIssuesCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "issues", "create");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(JiraProjectConfigId.ToArgs("--jira-project-config-id", ""));
        cmd = cmd.AddArgs(Summary.ToArgs("--summary", ""));
        cmd = cmd.AddArgs(Type.ToArgs("--type", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(AssigneeUserId.ToArgs("--assignee-user-id", ""));
        cmd = cmd.AddArgs(ReporterUserId.ToArgs("--reporter-user-id", ""));
        cmd = cmd.AddArgs(ParentIssueId.ToArgs("--parent-issue-id", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a Jira issue linked to an annotation.", ShortName, "collaboration", "jira", "issues", "create", AnnotationId.ToArg());
}

/// <summary>
/// Show details of a Jira issue.
/// <p>
/// Show details of a Jira issue.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="JiraProjectConfigId">The Jira project configuration ID the issue belongs to.</param>
/// <param name="JiraIssueId">The Jira issue ID or key to fetch.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraIssuesGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string JiraProjectConfigId = "",
    string JiraIssueId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraIssuesGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraIssuesGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "issues", "get");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(JiraProjectConfigId.ToArgs("--jira-project-config-id", ""));
        cmd = cmd.AddNotEmptyArgs(JiraIssueId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show details of a Jira issue.", ShortName, "collaboration", "jira", "issues", "get", JiraIssueId.ToArg());
}

/// <summary>
/// Link an existing Jira issue to an annotation.
/// <p>
/// Link an existing Jira issue to an annotation.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="JiraProjectConfigId">The Jira project configuration ID the issue belongs to.</param>
/// <param name="AnnotationId">The annotation ID to link the Jira issue to.</param>
/// <param name="JiraIssueId">The Jira issue ID or key to link.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraIssuesLink(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string JiraProjectConfigId = "",
    string AnnotationId = "",
    string JiraIssueId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraIssuesLink(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraIssuesLink()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "issues", "link");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(JiraProjectConfigId.ToArgs("--jira-project-config-id", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());
        cmd = cmd.AddNotEmptyArgs(JiraIssueId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Link an existing Jira issue to an annotation.", ShortName, "collaboration", "jira", "issues", "link", AnnotationId.ToArg(), JiraIssueId.ToArg());
}

/// <summary>
/// Search Jira issues in a project configuration.
/// <p>
/// Search Jira issues in a project configuration.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="JiraProjectConfigId">The Jira project configuration ID the issue belongs to.</param>
/// <param name="Query">Search the built-in commands, plugins and Pipeline commands of the connected Editor for a term; with another listing option, filter the Editor listing by substring on name, description, or tag.</param>
/// <param name="IncludeSubtasks">Include sub-tasks in the results.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraIssuesSearch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string JiraProjectConfigId = "",
    string Query = "",
    bool? IncludeSubtasks = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraIssuesSearch(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraIssuesSearch()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "issues", "search");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(JiraProjectConfigId.ToArgs("--jira-project-config-id", ""));
        cmd = cmd.AddArgs(Query.ToArgs("--query", ""));
        cmd = cmd.AddBooleanArgs(
            ("--include-subtasks", IncludeSubtasks)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Search Jira issues in a project configuration.", ShortName, "collaboration", "jira", "issues", "search");
}

/// <summary>
/// List Jira issue types for a project configuration.
/// <p>
/// List Jira issue types for a project configuration.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="JiraProjectConfigId">The Jira project configuration ID the issue belongs to.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraIssuesTypes(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string JiraProjectConfigId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraIssuesTypes(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraIssuesTypes()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "issues", "types");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(JiraProjectConfigId.ToArgs("--jira-project-config-id", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List Jira issue types for a project configuration.", ShortName, "collaboration", "jira", "issues", "types");
}

/// <summary>
/// Unlink a Jira issue from an annotation.
/// <p>
/// Unlink a Jira issue from an annotation.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">The annotation ID to unlink the Jira issue from.</param>
/// <param name="JiraIssueId">The Jira issue ID to unlink.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraIssuesUnlink(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string JiraIssueId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraIssuesUnlink(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraIssuesUnlink()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "issues", "unlink");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());
        cmd = cmd.AddNotEmptyArgs(JiraIssueId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Unlink a Jira issue from an annotation.", ShortName, "collaboration", "jira", "issues", "unlink", AnnotationId.ToArg(), JiraIssueId.ToArg());
}

/// <summary>
/// Read Jira configurations.
/// <p>
/// Read Jira configurations. Provide exactly one of --cloud-org or --cloud-project.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationJiraConfigs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudOrg = "",
    string CloudProject = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationJiraConfigs(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationJiraConfigs()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "jira", "configs");
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Read Jira configurations.", ShortName, "collaboration", "jira", "configs");
}

/// <summary>
/// Add an emoji reaction to an annotation thread.
/// <p>
/// Add an emoji reaction to an annotation thread.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation to react to.</param>
/// <param name="Emoji">Emoji reaction to add (a single Unicode emoji, e.g. 👍)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationReactionsAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string Emoji = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationReactionsAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationReactionsAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "reactions", "add");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());
        cmd = cmd.AddNotEmptyArgs(Emoji.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add an emoji reaction to an annotation thread.", ShortName, "collaboration", "reactions", "add", AnnotationId.ToArg(), Emoji.ToArg());
}

/// <summary>
/// Remove an emoji reaction from an annotation thread.
/// <p>
/// Remove an emoji reaction from an annotation thread.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation to remove a reaction from.</param>
/// <param name="Emoji">Emoji reaction to remove (a single Unicode emoji, e.g. 👍)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationReactionsRemove(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string Emoji = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationReactionsRemove(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationReactionsRemove()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "reactions", "remove");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());
        cmd = cmd.AddNotEmptyArgs(Emoji.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove an emoji reaction from an annotation thread.", ShortName, "collaboration", "reactions", "remove", AnnotationId.ToArg(), Emoji.ToArg());
}

/// <summary>
/// Mark an annotation thread as read.
/// <p>
/// Mark an annotation thread as read.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Timestamp">Mark as read up to this ISO 8601 timestamp (defaults to now)</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation thread to mark as read.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationRead(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Timestamp = "",
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationRead(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationRead()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "read");
        cmd = cmd.AddArgs(Timestamp.ToArgs("--timestamp", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Mark an annotation thread as read.", ShortName, "collaboration", "read", AnnotationId.ToArg());
}

/// <summary>
/// Subscribe to notifications for an annotation thread.
/// <p>
/// Subscribe to notifications for an annotation thread.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation thread to subscribe to.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationSubscribe(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationSubscribe(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationSubscribe()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "subscribe");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Subscribe to notifications for an annotation thread.", ShortName, "collaboration", "subscribe", AnnotationId.ToArg());
}

/// <summary>
/// Upload a thumbnail for an annotation.
/// <p>
/// Upload a thumbnail for an annotation.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation to upload the thumbnail for.</param>
/// <param name="File">Path to the image file to upload as the thumbnail.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationThumbnailUpload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string File = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationThumbnailUpload(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationThumbnailUpload()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "thumbnail", "upload");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());
        cmd = cmd.AddNotEmptyArgs(File.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Upload a thumbnail for an annotation.", ShortName, "collaboration", "thumbnail", "upload", AnnotationId.ToArg(), File.ToArg());
}

/// <summary>
/// Download the thumbnail for an annotation.
/// <p>
/// Download the thumbnail for an annotation.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Output">Output path for the build. Forwarded as -buildOutput with --execute-method (your method is responsible for honoring it); otherwise the built-in build's destination, and required.</param>
/// <param name="Width">Resize image to this width (px) before download.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation to download the thumbnail for.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationThumbnailDownload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Output = "",
    string Width = "",
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationThumbnailDownload(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationThumbnailDownload()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "thumbnail", "download");
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Width.ToArgs("--width", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Download the thumbnail for an annotation.", ShortName, "collaboration", "thumbnail", "download", AnnotationId.ToArg());
}

/// <summary>
/// Unsubscribe from notifications for an annotation thread.
/// <p>
/// Unsubscribe from notifications for an annotation thread.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="AnnotationId">ID of the annotation thread to unsubscribe from.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCollaborationUnsubscribe(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudProject = "",
    string CloudOrg = "",
    string ProjectPath = "",
    string AnnotationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCollaborationUnsubscribe(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCollaborationUnsubscribe()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("collaboration", "unsubscribe");
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(AnnotationId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Unsubscribe from notifications for an annotation thread.", ShortName, "collaboration", "unsubscribe", AnnotationId.ToArg());
}

/// <summary>
/// Print a shell completion script.
/// <p>
/// Print a shell completion script.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Shell">Shell type (bash, zsh, fish, powershell)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCompletion(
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
    public UnityCompletion(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCompletion()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("completion");
        cmd = cmd.AddNotEmptyArgs(Shell.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print a shell completion script.", ShortName, "completion", Shell.ToArg());
}

/// <summary>
/// View or change the configured proxy server.
/// <p>
/// View or change the configured proxy server.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Unset">Remove the persisted Unity Accelerator configuration.</param>
/// <param name="Bypass">Comma-separated list of hosts that bypass the proxy.</param>
/// <param name="Url">Proxy URL (http://, https://, socks://, socks4://, socks4a://, socks5://, socks5h://, pac+http://, pac+https://, pac+file://)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityConfigProxy(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Unset = null,
    string Bypass = "",
    string Url = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityConfigProxy(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityConfigProxy()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("config", "proxy");
        cmd = cmd.AddArgs(Bypass.ToArgs("--bypass", ""));
        cmd = cmd.AddBooleanArgs(
            ("--unset", Unset)
        );
        cmd = cmd.AddNotEmptyArgs(Url.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View or change the configured proxy server.", ShortName, "config", "proxy", Url.ToArg());
}

/// <summary>
/// Enable or disable the background check for CLI updates.
/// <p>
/// Enable or disable the background check for CLI updates.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="State">Either on or off. Omit to show the current setting.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityConfigUpdateCheck(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string State = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityConfigUpdateCheck(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityConfigUpdateCheck()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("config", "update-check");
        cmd = cmd.AddNotEmptyArgs(State.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Enable or disable the background check for CLI updates.", ShortName, "config", "update-check", State.ToArg());
}

/// <summary>
/// View or change the configured Unity Accelerator.
/// <p>
/// View or change the configured Unity Accelerator.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Unset">Remove the persisted Unity Accelerator configuration.</param>
/// <param name="Endpoint">Unity Accelerator endpoint as host:port. A bare host defaults to port 10080.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityConfigAccelerator(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Unset = null,
    string Endpoint = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityConfigAccelerator(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityConfigAccelerator()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("config", "accelerator");
        cmd = cmd.AddBooleanArgs(
            ("--unset", Unset)
        );
        cmd = cmd.AddNotEmptyArgs(Endpoint.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View or change the configured Unity Accelerator.", ShortName, "config", "accelerator", Endpoint.ToArg());
}

/// <summary>
/// Show the value of a configuration key.
/// <p>
/// Show the value of a configuration key.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Key">The configuration key to read.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityConfigGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Key = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityConfigGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityConfigGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("config", "get");
        cmd = cmd.AddNotEmptyArgs(Key.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show the value of a configuration key.", ShortName, "config", "get", Key.ToArg());
}

/// <summary>
/// Set the value of a configuration key.
/// <p>
/// Set the value of a configuration key.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Key">The configuration key to set.</param>
/// <param name="Value">The value to store.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityConfigSet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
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
    public UnityConfigSet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityConfigSet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("config", "set");
        cmd = cmd.AddNotEmptyArgs(Key.ToArg());
        cmd = cmd.AddNotEmptyArgs(Value.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Set the value of a configuration key.", ShortName, "config", "set", Key.ToArg(), Value.ToArg());
}

/// <summary>
/// Clear a configuration key.
/// <p>
/// Clear a configuration key.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Key">The configuration key to clear.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityConfigUnset(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Key = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityConfigUnset(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityConfigUnset()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("config", "unset");
        cmd = cmd.AddNotEmptyArgs(Key.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Clear a configuration key.", ShortName, "config", "unset", Key.ToArg());
}

/// <summary>
/// Show a build/test default's resolved value and which layer supplied it.
/// <p>
/// Show a build/test default's resolved value and which layer supplied it.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Key">The build/test default key to resolve (e.g. build.target, test.mode).</param>
/// <param name="Project">Project path to resolve the project config from (defaults to the current directory).</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityConfigResolve(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Key = "",
    string Project = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityConfigResolve(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityConfigResolve()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("config", "resolve");
        cmd = cmd.AddNotEmptyArgs(Key.ToArg());
        cmd = cmd.AddNotEmptyArgs(Project.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show a build/test default's resolved value and which layer supplied it.", ShortName, "config", "resolve", Key.ToArg(), Project.ToArg());
}

/// <summary>
/// Show where the CLI keeps its configuration.
/// <p>
/// Show where the CLI keeps its configuration.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityConfigPath(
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
    public UnityConfigPath(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityConfigPath()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("config", "path");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show where the CLI keeps its configuration.", ShortName, "config", "path");
}

/// <summary>
/// Show the active context and the settings it pins.
/// <p>
/// Show the active context and the settings it pins.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityContextCurrent(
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
    public UnityContextCurrent(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityContextCurrent()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("context", "current");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show the active context and the settings it pins.", ShortName, "context", "current");
}

/// <summary>
/// Save your current settings as a named context.
/// <p>
/// Save your current settings as a named context.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Name">Context name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityContextSave(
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
    public UnityContextSave(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityContextSave()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("context", "save");
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Save your current settings as a named context.", ShortName, "context", "save", Name.ToArg());
}

/// <summary>
/// Apply a saved context.
/// <p>
/// Apply a saved context.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Name">Context name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityContextUse(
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
    public UnityContextUse(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityContextUse()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("context", "use");
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Apply a saved context.", ShortName, "context", "use", Name.ToArg());
}

/// <summary>
/// Delete a saved context.
/// <p>
/// Delete a saved context.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Name">Context name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityContextDelete(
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
    public UnityContextDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityContextDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("context", "delete");
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a saved context.", ShortName, "context", "delete", Name.ToArg());
}

/// <summary>
/// Print a redacted proxy diagnostic report and write a copy to the logs directory.
/// <p>
/// Print a redacted proxy diagnostic report and write a copy to the logs directory.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityDiagnoseProxy(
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
    public UnityDiagnoseProxy(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityDiagnoseProxy()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("diagnose", "proxy");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print a redacted proxy diagnostic report and write a copy to the logs directory.", ShortName, "diagnose", "proxy");
}

/// <summary>
/// Show why this install is or is not updating.
/// <p>
/// Show why this install is or is not updating.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityDiagnoseUpdate(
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
    public UnityDiagnoseUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityDiagnoseUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("diagnose", "update");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show why this install is or is not updating.", ShortName, "diagnose", "update");
}

/// <summary>
/// Show the resolved Unity Accelerator endpoint, the project cache server settings, and whether the endpoint answers.
/// <p>
/// Show the resolved Unity Accelerator endpoint, the project cache server settings, and whether the endpoint answers.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityDiagnoseAccelerator(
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
    public UnityDiagnoseAccelerator(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityDiagnoseAccelerator()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("diagnose", "accelerator");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show the resolved Unity Accelerator endpoint, the project cache server settings, and whether the endpoint answers.", ShortName, "diagnose", "accelerator");
}

/// <summary>
/// Open Unity documentation for a class or topic, matched to your project's editor version.
/// <p>
/// Open Unity documentation for a class or topic, matched to your project's editor version.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="Manual">Search the manual instead of the scripting API reference. unity docs toc --manual lists the manual's pages.</param>
/// <param name="Cli">Look the topic up in the Unity CLI documentation.</param>
/// <param name="Hub">Look the topic up in the Unity Hub documentation.</param>
/// <param name="Cloud">Upgrading to Unity 6.7 or later: link the project to a new Unity Cloud project.</param>
/// <param name="Package">Open the manual for a package, at the version your project uses, for example com.unity.2d.sprite.</param>
/// <param name="Search">Open the documentation search results for the topic.</param>
/// <param name="Online">Open the page on docs.unity.com even when the Editor's Documentation module has it.</param>
/// <param name="Url">Print the URL instead of opening it in your browser.</param>
/// <param name="Content">Print the page's Markdown instead of opening it in your browser.</param>
/// <param name="Topic">Class name or topic to look up, for example GameObject.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityDocs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string EditorVersion = "",
    bool? Manual = null,
    bool? Cli = null,
    bool? Hub = null,
    bool? Cloud = null,
    string Package = "",
    bool? Search = null,
    bool? Online = null,
    bool? Url = null,
    bool? Content = null,
    string Topic = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityDocs(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityDocs()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("docs");
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddBooleanArgs(
            ("--manual", Manual),
            ("--cli", Cli),
            ("--hub", Hub),
            ("--cloud", Cloud),
            ("--search", Search),
            ("--online", Online),
            ("--url", Url),
            ("--content", Content)
        );
        cmd = cmd.AddNotEmptyArgs(Topic.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Open Unity documentation for a class or topic, matched to your project's editor version.", ShortName, "docs", Topic.ToArg());
}

/// <summary>
/// List the documentation pages for your project's editor version.
/// <p>
/// List the documentation pages for your project's editor version.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="Manual">Search the manual instead of the scripting API reference. unity docs toc --manual lists the manual's pages.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityDocsToc(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string EditorVersion = "",
    bool? Manual = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityDocsToc(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityDocsToc()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("docs", "toc");
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddBooleanArgs(
            ("--manual", Manual)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List the documentation pages for your project's editor version.", ShortName, "docs", "toc");
}

/// <summary>
/// Download a version's documentation pages for offline use.
/// <p>
/// Download a version's documentation pages for offline use.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="Api">Also download the scripting API reference (about 96,000 pages)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityDocsCacheAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string EditorVersion = "",
    bool? Api = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityDocsCacheAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityDocsCacheAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("docs", "cache", "add");
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddBooleanArgs(
            ("--api", Api)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Download a version's documentation pages for offline use.", ShortName, "docs", "cache", "add");
}

/// <summary>
/// Delete cached documentation, every version or one.
/// <p>
/// Delete cached documentation, every version or one.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityDocsCacheClear(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string EditorVersion = "",
    bool? Yes = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityDocsCacheClear(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityDocsCacheClear()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("docs", "cache", "clear");
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete cached documentation, every version or one.", ShortName, "docs", "cache", "clear");
}

/// <summary>
/// Print diagnostic info about your Unity CLI environment.
/// <p>
/// Print diagnostic info about your Unity CLI environment.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Ci">Run preflight checks and exit non-zero when the environment cannot build or test.</param>
/// <param name="SkipLicense">Skip the license check in the preflight report, for runners that get a license another way.</param>
/// <param name="Tail">Number of recent log entries to show (0 = show all)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityDoctor(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Ci = null,
    bool? SkipLicense = null,
    string Tail = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityDoctor(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityDoctor()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("doctor");
        cmd = cmd.AddArgs(Tail.ToArgs("--tail", ""));
        cmd = cmd.AddBooleanArgs(
            ("--ci", Ci),
            ("--skip-license", SkipLicense)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print diagnostic info about your Unity CLI environment.", ShortName, "doctor");
}

/// <summary>
/// Add an existing Unity editor to the Hub.
/// <p>
/// Add an existing Unity editor to the Hub.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="NoFetchModules">Skip fetching the module list from Unity Cloud.</param>
/// <param name="SkipSignatureCheck">Skip code-signature and bundle-ID checks (use for development builds)</param>
/// <param name="Path">Path to the Unity Editor installation to register.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? NoFetchModules = null,
    bool? SkipSignatureCheck = null,
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editor", "add");
        cmd = cmd.AddBooleanArgs(
            ("--no-fetch-modules", NoFetchModules),
            ("--skip-signature-check", SkipSignatureCheck)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add an existing Unity editor to the Hub.", ShortName, "editor", "add", Path.ToArg());
}

/// <summary>
/// Manage modules for an installed editor.
/// <p>
/// Manage modules for an installed editor.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="Version">Editor version to list modules for.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorModule(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Architecture = "",
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorModule(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorModule()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editor", "module");
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage modules for an installed editor.", ShortName, "editor", "module", Version.ToArg());
}

/// <summary>
/// Add modules to an installed editor.
/// <p>
/// Add modules to an installed editor.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Module">Module IDs to install alongside editor.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Add all available modules.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="ChildModules">Install all child modules automatically.</param>
/// <param name="NoChildModules">Do not install child modules automatically.</param>
/// <param name="AcceptEula">Accept all module license agreements automatically.</param>
/// <param name="Version">Editor version to add modules to.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorModuleAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Module,
    bool? All = null,
    string Architecture = "",
    bool? ChildModules = null,
    bool? NoChildModules = null,
    bool? AcceptEula = null,
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorModuleAdd(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorModuleAdd()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editor", "module", "add");
        cmd = cmd.AddArgs(Module.ToArgs("--module", ""));
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--child-modules", ChildModules),
            ("--no-child-modules", NoChildModules),
            ("--accept-eula", AcceptEula)
        );
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add modules to an installed editor.", ShortName, "editor", "module", "add", Version.ToArg());
}

/// <summary>
/// Re-fetch the module list for a located editor.
/// <p>
/// Re-fetch the module list for a located editor.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="Version">Editor version to refresh modules for.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorModuleRefresh(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Architecture = "",
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorModuleRefresh(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorModuleRefresh()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editor", "module", "refresh");
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Re-fetch the module list for a located editor.", ShortName, "editor", "module", "refresh", Version.ToArg());
}

/// <summary>
/// Remove installed modules from an editor.
/// <p>
/// Remove installed modules from an editor.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Module">Module IDs to install alongside editor.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Version">Editor version to remove modules from.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorModuleRemove(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Module,
    string Architecture = "",
    bool? Yes = null,
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorModuleRemove(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorModuleRemove()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editor", "module", "remove");
        cmd = cmd.AddArgs(Module.ToArgs("--module", ""));
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove installed modules from an editor.", ShortName, "editor", "module", "remove", Version.ToArg());
}

/// <summary>
/// Manage Unity editors.
/// <p>
/// Manage Unity editors.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Releases">List available Unity releases for download.</param>
/// <param name="Installed">Show only locally installed templates.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="Long">Show all columns (name, path, version, modified, cloud, pipeline)</param>
/// <param name="Watch">Watch for project list changes and refresh output (Ctrl-C to stop)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditors(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Releases = null,
    bool? Installed = null,
    string Architecture = "",
    bool? Long = null,
    bool? Watch = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditors(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditors()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editors");
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddBooleanArgs(
            ("--releases", Releases),
            ("--installed", Installed),
            ("--long", Long),
            ("--watch", Watch)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage Unity editors.", ShortName, "editors");
}

/// <summary>
/// Add an existing Unity editor to the Hub.
/// <p>
/// Add an existing Unity editor to the Hub.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Path">Path.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="SkipSignatureCheck">Skip code-signature and bundle-ID checks (use for development builds)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorsAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Path,
    bool? SkipSignatureCheck = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorsAdd(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorsAdd()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editors", "add");
        cmd = cmd.AddBooleanArgs(
            ("--skip-signature-check", SkipSignatureCheck)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add an existing Unity editor to the Hub.", ShortName, "editors", "add", string.Join(" ", Path));
}

/// <summary>
/// Show or set the default editor version used when no version is specified.
/// <p>
/// Show or set the default editor version used when no version is specified.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Unset">Remove the persisted Unity Accelerator configuration.</param>
/// <param name="Version">Version.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorsDefault(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Unset = null,
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorsDefault(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorsDefault()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editors", "default");
        cmd = cmd.AddBooleanArgs(
            ("--unset", Unset)
        );
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show or set the default editor version used when no version is specified.", ShortName, "editors", "default", Version.ToArg());
}

/// <summary>
/// List running Unity editors and the project each has open.
/// <p>
/// List running Unity editors and the project each has open.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorsRunning(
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
    public UnityEditorsRunning(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorsRunning()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editors", "running");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List running Unity editors and the project each has open.", ShortName, "editors", "running");
}

/// <summary>
/// Find editors no registered project uses, and optionally uninstall them.
/// <p>
/// Find editors no registered project uses, and optionally uninstall them.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Remove">Uninstall the unused editors (default is report-only)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="RemoveMissing">Remove registered editors whose install path no longer exists (nothing is deleted from disk)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorsPrune(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Remove = null,
    bool? Yes = null,
    bool? Force = null,
    bool? RemoveMissing = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorsPrune(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorsPrune()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editors", "prune");
        cmd = cmd.AddBooleanArgs(
            ("--remove", Remove),
            ("--yes", Yes),
            ("--force", Force),
            ("--remove-missing", RemoveMissing)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Find editors no registered project uses, and optionally uninstall them.", ShortName, "editors", "prune");
}

/// <summary>
/// Structurally verify an installed editor тАФ check its files and modules are present on disk.
/// <p>
/// Structurally verify an installed editor тАФ check its files and modules are present on disk.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Version">Version.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorsVerify(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorsVerify(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorsVerify()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editors", "verify");
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Structurally verify an installed editor тАФ check its files and modules are present on disk.", ShortName, "editors", "verify", Version.ToArg());
}

/// <summary>
/// Show release details for a Unity editor version.
/// <p>
/// Show release details for a Unity editor version.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Version">Unity editor version (e.g. 6000.0.26f1)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorsInfo(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorsInfo(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorsInfo()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editors", "info");
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show release details for a Unity editor version.", ShortName, "editors", "info", Version.ToArg());
}

/// <summary>
/// Manage modules for an installed editor.
/// <p>
/// Manage modules for an installed editor.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="Version">Editor version to list modules for.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorsModule(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Architecture = "",
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorsModule(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorsModule()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editors", "module");
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage modules for an installed editor.", ShortName, "editors", "module", Version.ToArg());
}

/// <summary>
/// Add modules to an installed editor.
/// <p>
/// Add modules to an installed editor.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Module">Module IDs to install alongside editor.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Add all available modules.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="ChildModules">Install all child modules automatically.</param>
/// <param name="NoChildModules">Do not install child modules automatically.</param>
/// <param name="AcceptEula">Accept all module license agreements automatically.</param>
/// <param name="Version">Editor version to add modules to.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorsModuleAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Module,
    bool? All = null,
    string Architecture = "",
    bool? ChildModules = null,
    bool? NoChildModules = null,
    bool? AcceptEula = null,
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorsModuleAdd(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorsModuleAdd()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editors", "module", "add");
        cmd = cmd.AddArgs(Module.ToArgs("--module", ""));
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--child-modules", ChildModules),
            ("--no-child-modules", NoChildModules),
            ("--accept-eula", AcceptEula)
        );
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add modules to an installed editor.", ShortName, "editors", "module", "add", Version.ToArg());
}

/// <summary>
/// Re-fetch the module list for a located editor.
/// <p>
/// Re-fetch the module list for a located editor.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="Version">Editor version to refresh modules for.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorsModuleRefresh(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Architecture = "",
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorsModuleRefresh(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorsModuleRefresh()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editors", "module", "refresh");
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Re-fetch the module list for a located editor.", ShortName, "editors", "module", "refresh", Version.ToArg());
}

/// <summary>
/// Remove installed modules from an editor.
/// <p>
/// Remove installed modules from an editor.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Module">Module IDs to install alongside editor.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Version">Editor version to remove modules from.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorsModuleRemove(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Module,
    string Architecture = "",
    bool? Yes = null,
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorsModuleRemove(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorsModuleRemove()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editors", "module", "remove");
        cmd = cmd.AddArgs(Module.ToArgs("--module", ""));
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove installed modules from an editor.", ShortName, "editors", "module", "remove", Version.ToArg());
}

/// <summary>
/// Show or change the global editor install path.
/// <p>
/// Show or change the global editor install path.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Set">Set the display language (e.g. en, fr, de)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorsInstallPath(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Set = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorsInstallPath(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorsInstallPath()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editors", "install-path");
        cmd = cmd.AddArgs(Set.ToArgs("--set", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show or change the global editor install path.", ShortName, "editors", "install-path");
}

/// <summary>
/// Print the install directory of an installed Unity editor version.
/// <p>
/// Print the install directory of an installed Unity editor version.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Version">Unity editor version (e.g. 6000.0.26f1, latest, lts)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorsPath(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorsPath(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorsPath()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editors", "path");
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print the install directory of an installed Unity editor version.", ShortName, "editors", "path", Version.ToArg());
}

/// <summary>
/// Upgrade an installed editor to the newest patch in its release line.
/// <p>
/// Upgrade an installed editor to the newest patch in its release line.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Module">Module IDs to install alongside editor.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Add all available modules.</param>
/// <param name="Replace">Replace the project's current Unity Cloud link instead of refusing, in ProjectSettings.asset and the Hub's project list. The project comes from --cloud-project, UNITY_CLOUD_PROJECT or the saved default; never creates one.</param>
/// <param name="RemoveOld">Alias for --replace.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="NoModules">Skip carrying over the current editorтАЩs modules.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="AcceptEula">Accept all module license agreements automatically.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Check">Report what needs setting up and write nothing. Exits 4 when work remains.</param>
/// <param name="Editor">Installed editor to upgrade (version, line like 2022.3, or latest/lts/default)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEditorsUpgrade(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Module,
    bool? All = null,
    bool? Replace = null,
    bool? RemoveOld = null,
    string Architecture = "",
    bool? NoModules = null,
    bool? Yes = null,
    bool? AcceptEula = null,
    bool? DryRun = null,
    bool? Check = null,
    string Editor = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityEditorsUpgrade(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEditorsUpgrade()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("editors", "upgrade");
        cmd = cmd.AddArgs(Module.ToArgs("--module", ""));
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--replace", Replace),
            ("--remove-old", RemoveOld),
            ("--no-modules", NoModules),
            ("--yes", Yes),
            ("--accept-eula", AcceptEula),
            ("--dry-run", DryRun),
            ("--check", Check)
        );
        cmd = cmd.AddNotEmptyArgs(Editor.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Upgrade an installed editor to the newest patch in its release line.", ShortName, "editors", "upgrade", Editor.ToArg());
}

/// <summary>
/// Print Unity Hub environment paths and version.
/// <p>
/// Print Unity Hub environment paths and version.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityEnv(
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
    public UnityEnv(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityEnv()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("env");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print Unity Hub environment paths and version.", ShortName, "env");
}

/// <summary>
/// Install the Unity Hub.
/// <p>
/// Install the Unity Hub.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="Headless">Run the installer silently without a graphical interface (Windows only)</param>
/// <param name="SkipSignatureCheck">Skip code-signature and bundle-ID checks (use for development builds)</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="Version">Template version (e.g. 1.0.0)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityHubInstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Force = null,
    bool? Headless = null,
    bool? SkipSignatureCheck = null,
    string Architecture = "",
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityHubInstall(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityHubInstall()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("hub", "install");
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddArgs(Version.ToArgs("--version", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force),
            ("--headless", Headless),
            ("--skip-signature-check", SkipSignatureCheck)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install the Unity Hub.", ShortName, "hub", "install");
}

/// <summary>
/// Install a Unity editor.
/// <p>
/// Install a Unity editor.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Module">Module IDs to install alongside editor.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="OperatingSystem">Operating system to plan for: windows, macos or linux (default: this computer's). Another system only works with a download-only run or a dry run.</param>
/// <param name="Changeset">The changeset the comment was applied in (required)</param>
/// <param name="Cm">Install all child modules automatically.</param>
/// <param name="NoCm">Do not install child modules automatically.</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="AcceptEula">Accept all module license agreements automatically.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Resume">Resume interrupted downloads from cache.</param>
/// <param name="DownloadDirectory">Install the Editor into this folder without registering it or changing the install path.</param>
/// <param name="NoElevate">Skip the elevated (UAC) install helper on Windows; the Editor installer still asks for elevation if Windows requires it.</param>
/// <param name="ListModules">List the editor's modules with the Hub id and accepted aliases, then exit.</param>
/// <param name="SetDefault">Make the installed editor the default once the install succeeds.</param>
/// <param name="DownloadOnly">Download and verify the Editor and modules into the download folder without installing them. Works with another operating system.</param>
/// <param name="Headless">Run the installer silently without a graphical interface (Windows only)</param>
/// <param name="NoWait">Fail at once instead of waiting when another install (from the Hub or the CLI) is running.</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="Version">Version of the editor to install (interactive selection if omitted)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityInstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Module,
    string Architecture = "",
    string OperatingSystem = "",
    string Changeset = "",
    bool? Cm = null,
    bool? NoCm = null,
    bool? Force = null,
    bool? Yes = null,
    bool? AcceptEula = null,
    bool? DryRun = null,
    bool? Resume = null,
    string DownloadDirectory = "",
    bool? NoElevate = null,
    bool? ListModules = null,
    bool? SetDefault = null,
    bool? DownloadOnly = null,
    bool? Headless = null,
    bool? NoWait = null,
    string Timeout = "",
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityInstall(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityInstall()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("install");
        cmd = cmd.AddArgs(Module.ToArgs("--module", ""));
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddArgs(OperatingSystem.ToArgs("--operating-system", ""));
        cmd = cmd.AddArgs(Changeset.ToArgs("--changeset", ""));
        cmd = cmd.AddArgs(DownloadDirectory.ToArgs("--download-directory", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddBooleanArgs(
            ("--cm", Cm),
            ("--no-cm", NoCm),
            ("--force", Force),
            ("--yes", Yes),
            ("--accept-eula", AcceptEula),
            ("--dry-run", DryRun),
            ("--resume", Resume),
            ("--no-elevate", NoElevate),
            ("--list-modules", ListModules),
            ("--set-default", SetDefault),
            ("--download-only", DownloadOnly),
            ("--headless", Headless),
            ("--no-wait", NoWait)
        );
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install a Unity editor.", ShortName, "install", Version.ToArg());
}

/// <summary>
/// Show a detached job's state, progress, and result.
/// <p>
/// Show a detached job's state, progress, and result.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Runtime">Connect to a Unity Player runtime instance (search by process name)</param>
/// <param name="RuntimePath">Connect to a Unity Player by path to port file.</param>
/// <param name="Port">Connect to the Unity Editor whose Pipeline server listens on this port.</param>
/// <param name="Pid">Connect to the Unity Editor with this process ID.</param>
/// <param name="Instance">Connect to the Multiplayer Play Mode instance with this name or virtual player ID.</param>
/// <param name="JobId">Job ID returned by --detach.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityJobStatus(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Runtime = "",
    string RuntimePath = "",
    string Port = "",
    string Pid = "",
    string Instance = "",
    string JobId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityJobStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityJobStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("job", "status");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Runtime.ToArgs("--runtime", ""));
        cmd = cmd.AddArgs(RuntimePath.ToArgs("--runtime-path", ""));
        cmd = cmd.AddArgs(Port.ToArgs("--port", ""));
        cmd = cmd.AddArgs(Pid.ToArgs("--pid", ""));
        cmd = cmd.AddArgs(Instance.ToArgs("--instance", ""));
        cmd = cmd.AddNotEmptyArgs(JobId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show a detached job's state, progress, and result.", ShortName, "job", "status", JobId.ToArg());
}

/// <summary>
/// Wait for a detached job to finish and print its result.
/// <p>
/// Wait for a detached job to finish and print its result.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="PollInterval">Polling interval in milliseconds (default: 500)</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Runtime">Connect to a Unity Player runtime instance (search by process name)</param>
/// <param name="RuntimePath">Connect to a Unity Player by path to port file.</param>
/// <param name="Port">Connect to the Unity Editor whose Pipeline server listens on this port.</param>
/// <param name="Pid">Connect to the Unity Editor with this process ID.</param>
/// <param name="Instance">Connect to the Multiplayer Play Mode instance with this name or virtual player ID.</param>
/// <param name="JobId">Job ID returned by --detach.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityJobWait(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string PollInterval = "",
    string Timeout = "",
    string ProjectPath = "",
    string Runtime = "",
    string RuntimePath = "",
    string Port = "",
    string Pid = "",
    string Instance = "",
    string JobId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityJobWait(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityJobWait()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("job", "wait");
        cmd = cmd.AddArgs(PollInterval.ToArgs("--poll-interval", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Runtime.ToArgs("--runtime", ""));
        cmd = cmd.AddArgs(RuntimePath.ToArgs("--runtime-path", ""));
        cmd = cmd.AddArgs(Port.ToArgs("--port", ""));
        cmd = cmd.AddArgs(Pid.ToArgs("--pid", ""));
        cmd = cmd.AddArgs(Instance.ToArgs("--instance", ""));
        cmd = cmd.AddNotEmptyArgs(JobId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Wait for a detached job to finish and print its result.", ShortName, "job", "wait", JobId.ToArg());
}

/// <summary>
/// Request cancellation of a detached job.
/// <p>
/// Request cancellation of a detached job.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Runtime">Connect to a Unity Player runtime instance (search by process name)</param>
/// <param name="RuntimePath">Connect to a Unity Player by path to port file.</param>
/// <param name="Port">Connect to the Unity Editor whose Pipeline server listens on this port.</param>
/// <param name="Pid">Connect to the Unity Editor with this process ID.</param>
/// <param name="Instance">Connect to the Multiplayer Play Mode instance with this name or virtual player ID.</param>
/// <param name="JobId">Job ID returned by --detach.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityJobCancel(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Runtime = "",
    string RuntimePath = "",
    string Port = "",
    string Pid = "",
    string Instance = "",
    string JobId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityJobCancel(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityJobCancel()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("job", "cancel");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Runtime.ToArgs("--runtime", ""));
        cmd = cmd.AddArgs(RuntimePath.ToArgs("--runtime-path", ""));
        cmd = cmd.AddArgs(Port.ToArgs("--port", ""));
        cmd = cmd.AddArgs(Pid.ToArgs("--pid", ""));
        cmd = cmd.AddArgs(Instance.ToArgs("--instance", ""));
        cmd = cmd.AddNotEmptyArgs(JobId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Request cancellation of a detached job.", ShortName, "job", "cancel", JobId.ToArg());
}

/// <summary>
/// Install or list modules for an installed editor.
/// <p>
/// Install or list modules for an installed editor (fully interactive when no arguments provided)
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Module">Module IDs to install alongside editor.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="List">List all supported clients and their config paths.</param>
/// <param name="All">Add all available modules.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="Cm">Install all child modules automatically.</param>
/// <param name="NoCm">Do not install child modules automatically.</param>
/// <param name="AcceptEula">Accept all module license agreements automatically.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Reinstall">Reinstall modules that are already installed (repair)</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="NoElevate">Skip the elevated (UAC) install helper on Windows; the Editor installer still asks for elevation if Windows requires it.</param>
/// <param name="Retries">Re-run failing tests up to this many extra times (0-10), and report any that pass on a retry as flaky (default: 0)</param>
/// <param name="DownloadDirectory">Install the Editor into this folder without registering it or changing the install path.</param>
/// <param name="NoWait">Fail at once instead of waiting when another install (from the Hub or the CLI) is running.</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityInstallModules(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Module,
    string EditorVersion = "",
    bool? List = null,
    bool? All = null,
    string Architecture = "",
    bool? Cm = null,
    bool? NoCm = null,
    bool? AcceptEula = null,
    bool? DryRun = null,
    bool? Yes = null,
    bool? Reinstall = null,
    bool? Force = null,
    bool? NoElevate = null,
    string Retries = "",
    string DownloadDirectory = "",
    bool? NoWait = null,
    string Timeout = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityInstallModules(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityInstallModules()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("install-modules");
        cmd = cmd.AddArgs(Module.ToArgs("--module", ""));
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddArgs(Retries.ToArgs("--retries", ""));
        cmd = cmd.AddArgs(DownloadDirectory.ToArgs("--download-directory", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddBooleanArgs(
            ("--list", List),
            ("--all", All),
            ("--cm", Cm),
            ("--no-cm", NoCm),
            ("--accept-eula", AcceptEula),
            ("--dry-run", DryRun),
            ("--yes", Yes),
            ("--reinstall", Reinstall),
            ("--force", Force),
            ("--no-elevate", NoElevate),
            ("--no-wait", NoWait)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install or list modules for an installed editor.", ShortName, "install-modules");
}

/// <summary>
/// Set or get the editor install path.
/// <p>
/// Set or get the editor install path.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Set">Set the display language (e.g. en, fr, de)</param>
/// <param name="Get">Get the current install path.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityInstallPath(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Set = "",
    bool? Get = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityInstallPath(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityInstallPath()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("install-path");
        cmd = cmd.AddArgs(Set.ToArgs("--set", ""));
        cmd = cmd.AddBooleanArgs(
            ("--get", Get)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Set or get the editor install path.", ShortName, "install-path");
}

/// <summary>
/// Show or change the CLI display language.
/// <p>
/// Show or change the CLI display language.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Set">Set the display language (e.g. en, fr, de)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityLanguage(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Set = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityLanguage(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityLanguage()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("language");
        cmd = cmd.AddArgs(Set.ToArgs("--set", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show or change the CLI display language.", ShortName, "language");
}

/// <summary>
/// Show the current Unity license state.
/// <p>
/// Show the current Unity license state.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityLicenseStatus(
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
    public UnityLicenseStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityLicenseStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("license", "status");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show the current Unity license state.", ShortName, "license", "status");
}

/// <summary>
/// Activate a Unity license.
/// <p>
/// Activate a Unity license.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Serial">Activate with a license serial number.</param>
/// <param name="Personal">Activate the free Unity Personal license.</param>
/// <param name="Floating">Acquire a license from the configured floating license server.</param>
/// <param name="File">Read the build target as JSON from a file, or from stdin with -. Options override its fields.</param>
/// <param name="GenerateRequest">Save an offline activation request (.alf) to the given path.</param>
/// <param name="AcceptEula">Accept all module license agreements automatically.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityLicenseActivate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Serial = "",
    bool? Personal = null,
    bool? Floating = null,
    string File = "",
    string GenerateRequest = "",
    bool? AcceptEula = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityLicenseActivate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityLicenseActivate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("license", "activate");
        cmd = cmd.AddArgs(Serial.ToArgs("--serial", ""));
        cmd = cmd.AddArgs(File.ToArgs("--file", ""));
        cmd = cmd.AddArgs(GenerateRequest.ToArgs("--generate-request", ""));
        cmd = cmd.AddBooleanArgs(
            ("--personal", Personal),
            ("--floating", Floating),
            ("--accept-eula", AcceptEula)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Activate a Unity license.", ShortName, "license", "activate");
}

/// <summary>
/// Return the active Unity licenses.
/// <p>
/// Return the active Unity licenses.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityLicenseReturn(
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
    public UnityLicenseReturn(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityLicenseReturn()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("license", "return");
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Return the active Unity licenses.", ShortName, "license", "return");
}

/// <summary>
/// Show the floating license server status and available seats.
/// <p>
/// Show the floating license server status and available seats.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityLicenseServerStatus(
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
    public UnityLicenseServerStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityLicenseServerStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("license", "server", "status");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show the floating license server status and available seats.", ShortName, "license", "server", "status");
}

/// <summary>
/// Check the floating license server's health.
/// <p>
/// Check the floating license server's health.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityLicenseServerHealth(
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
    public UnityLicenseServerHealth(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityLicenseServerHealth()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("license", "server", "health");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Check the floating license server's health.", ShortName, "license", "server", "health");
}

/// <summary>
/// Read and tail the Hub log file.
/// <p>
/// Read and tail the Hub log file.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Tail">Number of recent log entries to show (0 = show all)</param>
/// <param name="Follow">Keep printing the step's new lines until its log ends (needs --step)</param>
/// <param name="Level">Minimum log level to show (trace, debug, info, warn, error, fatal)</param>
/// <param name="Console">Read the running Editor's console, Burst diagnostics included, instead of the CLI log.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityLogs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Tail = "",
    bool? Follow = null,
    string Level = "",
    bool? Console = null,
    string ProjectPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityLogs(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityLogs()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("logs");
        cmd = cmd.AddArgs(Tail.ToArgs("--tail", ""));
        cmd = cmd.AddArgs(Level.ToArgs("--level", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--follow", Follow),
            ("--console", Console)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Read and tail the Hub log file.", ShortName, "logs");
}

/// <summary>
/// MCP server and client configuration for Unity Editor.
/// <p>
/// MCP server and client configuration for Unity Editor.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Runtime">Connect to a Unity Player runtime instance (search by process name)</param>
/// <param name="RuntimePath">Connect to a Unity Player by path to port file.</param>
/// <param name="Port">Connect to the Unity Editor whose Pipeline server listens on this port.</param>
/// <param name="Pid">Connect to the Unity Editor with this process ID.</param>
/// <param name="Instance">Connect to the Multiplayer Play Mode instance with this name or virtual player ID.</param>
/// <param name="Tools">Only expose the tools whose names match this comma-separated list (* matches any characters)</param>
/// <param name="ExcludeTools">Hide the tools whose names match this comma-separated list, applied after --tools.</param>
/// <param name="CliTools">Also list read-only CLI tools (status, installed editors, projects, releases, doctor) that work with no Editor running.</param>
/// <param name="ExcludeAnnotations">Hide the Editor commands whose MCP annotations include any of this comma-separated list (read-only, destructive, idempotent, open-world)</param>
/// <param name="ExcludeToolGroups">Hide whole Editor command groups, every command in them, whose names match this comma-separated list (* matches any characters)</param>
/// <param name="ToolGroups">List one tool per Editor command group instead of one tool per command.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityMcp(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Runtime = "",
    string RuntimePath = "",
    string Port = "",
    string Pid = "",
    string Instance = "",
    string Tools = "",
    string ExcludeTools = "",
    bool? CliTools = null,
    string ExcludeAnnotations = "",
    string ExcludeToolGroups = "",
    bool? ToolGroups = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityMcp(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityMcp()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("mcp");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Runtime.ToArgs("--runtime", ""));
        cmd = cmd.AddArgs(RuntimePath.ToArgs("--runtime-path", ""));
        cmd = cmd.AddArgs(Port.ToArgs("--port", ""));
        cmd = cmd.AddArgs(Pid.ToArgs("--pid", ""));
        cmd = cmd.AddArgs(Instance.ToArgs("--instance", ""));
        cmd = cmd.AddArgs(Tools.ToArgs("--tools", ""));
        cmd = cmd.AddArgs(ExcludeTools.ToArgs("--exclude-tools", ""));
        cmd = cmd.AddArgs(ExcludeAnnotations.ToArgs("--exclude-annotations", ""));
        cmd = cmd.AddArgs(ExcludeToolGroups.ToArgs("--exclude-tool-groups", ""));
        cmd = cmd.AddBooleanArgs(
            ("--cli-tools", CliTools),
            ("--tool-groups", ToolGroups)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("MCP server and client configuration for Unity Editor.", ShortName, "mcp");
}

/// <summary>
/// Write MCP server config for an AI agent client.
/// <p>
/// Write MCP server config for an AI agent client.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="List">List all supported clients and their config paths.</param>
/// <param name="Local">Write project-local config (for clients that support it, e.g. cursor, vscode)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="ReplaceLegacy">Remove entries left by the deprecated Unity MCP server (AI Assistant package) without asking.</param>
/// <param name="Server">Which Unity MCP server to target (default: editor)</param>
/// <param name="Client">Client to configure (claude, cursor, vscode, windsurf, тАж)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityMcpConfigure(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? List = null,
    bool? Local = null,
    bool? Yes = null,
    bool? DryRun = null,
    bool? ReplaceLegacy = null,
    string Server = "",
    string Client = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityMcpConfigure(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityMcpConfigure()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("mcp", "configure");
        cmd = cmd.AddArgs(Server.ToArgs("--server", ""));
        cmd = cmd.AddBooleanArgs(
            ("--list", List),
            ("--local", Local),
            ("--yes", Yes),
            ("--dry-run", DryRun),
            ("--replace-legacy", ReplaceLegacy)
        );
        cmd = cmd.AddNotEmptyArgs(Client.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Write MCP server config for an AI agent client.", ShortName, "mcp", "configure", Client.ToArg());
}

/// <summary>
/// List and manage Unity editor modules.
/// <p>
/// List and manage Unity editor modules.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="Version">Editor version to query (e.g. 2023.1.0f1)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityModules(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Architecture = "",
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityModules(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityModules()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("modules");
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List and manage Unity editor modules.", ShortName, "modules", Version.ToArg());
}

/// <summary>
/// Install the Unity Pipeline package to a Unity project.
/// <p>
/// Install the Unity Pipeline package to a Unity project.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="Version">Template version (e.g. 1.0.0)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineInstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    bool? Force = null,
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineInstall(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineInstall()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "install");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Version.ToArgs("--version", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install the Unity Pipeline package to a Unity project.", ShortName, "pipeline", "install");
}

/// <summary>
/// Upgrade the Unity Pipeline package to the latest version if a newer one is available.
/// <p>
/// Upgrade the Unity Pipeline package to the latest version if a newer one is available.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineUpgrade(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineUpgrade(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineUpgrade()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "upgrade");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Upgrade the Unity Pipeline package to the latest version if a newer one is available.", ShortName, "pipeline", "upgrade");
}

/// <summary>
/// List all Unity Editor instances and their Pipeline package status.
/// <p>
/// List all Unity Editor instances and their Pipeline package status.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineEditors(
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
    public UnityPipelineEditors(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineEditors()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "editors");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List all Unity Editor instances and their Pipeline package status.", ShortName, "pipeline", "editors");
}

/// <summary>
/// List all available versions of the Unity Pipeline package.
/// <p>
/// List all available versions of the Unity Pipeline package.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineListVersions(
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
    public UnityPipelineListVersions(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineListVersions()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "list-versions");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List all available versions of the Unity Pipeline package.", ShortName, "pipeline", "list-versions");
}

/// <summary>
/// Run builds and inspect Unity Build Automation targets, builds, the project and its tooling.
/// <p>
/// Run builds and inspect Unity Build Automation targets, builds, the project and its tooling.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuild(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudOrg = "",
    string CloudProject = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuild(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuild()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build");
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run builds and inspect Unity Build Automation targets, builds, the project and its tooling.", ShortName, "pipeline", "cloud-build");
}

/// <summary>
/// Inspect Build Automation build targets.
/// <p>
/// Inspect Build Automation build targets.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Page">The page of results to return, starting at 1. Defaults to 1.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="Platform">Show only entries for this platform.</param>
/// <param name="BuildTargetName">Filter by build target name.</param>
/// <param name="Search">Filter projects by name (server-side substring match)</param>
/// <param name="Branch">The branch to build.</param>
/// <param name="OperatingSystem">Operating system to plan for: windows, macos or linux (default: this computer's). Another system only works with a download-only run or a dry run.</param>
/// <param name="OsVersion">Filter by operating system version.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="LastBuiltUnityVersion">Filter by the Unity version used for the last build.</param>
/// <param name="XcodeVersion">The Xcode version to build with, as tooling xcode lists it.</param>
/// <param name="AndroidVersion">Filter by Android version.</param>
/// <param name="CreatedBy">Filter by creation source.</param>
/// <param name="GroupName">Filter by group name within the API page. Short or empty pages can have matches on later pages.</param>
/// <param name="FilterForCacheCopy">Filter by cache-copy eligibility. Requires an explicit boolean; omit to leave the filter unset.</param>
/// <param name="SortBy">Sort by a field. Repeat in priority order; prefix a field with minus for descending order.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildTargets(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Page = "",
    string Limit = "",
    string Platform = "",
    string BuildTargetName = "",
    string Search = "",
    string Branch = "",
    string OperatingSystem = "",
    string OsVersion = "",
    string EditorVersion = "",
    string LastBuiltUnityVersion = "",
    string XcodeVersion = "",
    string AndroidVersion = "",
    string CreatedBy = "",
    string GroupName = "",
    string FilterForCacheCopy = "",
    string SortBy = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildTargets(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildTargets()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "targets");
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Platform.ToArgs("--platform", ""));
        cmd = cmd.AddArgs(BuildTargetName.ToArgs("--build-target-name", ""));
        cmd = cmd.AddArgs(Search.ToArgs("--search", ""));
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(OperatingSystem.ToArgs("--operating-system", ""));
        cmd = cmd.AddArgs(OsVersion.ToArgs("--os-version", ""));
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(LastBuiltUnityVersion.ToArgs("--last-built-unity-version", ""));
        cmd = cmd.AddArgs(XcodeVersion.ToArgs("--xcode-version", ""));
        cmd = cmd.AddArgs(AndroidVersion.ToArgs("--android-version", ""));
        cmd = cmd.AddArgs(CreatedBy.ToArgs("--created-by", ""));
        cmd = cmd.AddArgs(GroupName.ToArgs("--group-name", ""));
        cmd = cmd.AddArgs(FilterForCacheCopy.ToArgs("--filter-for-cache-copy", ""));
        cmd = cmd.AddArgs(SortBy.ToArgs("--sort-by", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Inspect Build Automation build targets.", ShortName, "pipeline", "cloud-build", "targets");
}

/// <summary>
/// Show one Build Automation build target.
/// <p>
/// Show one Build Automation build target.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="TargetId">The ID of the build target to inspect.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildTargetsGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string TargetId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildTargetsGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildTargetsGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "targets", "get");
        cmd = cmd.AddNotEmptyArgs(TargetId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show one Build Automation build target.", ShortName, "pipeline", "cloud-build", "targets", "get", TargetId.ToArg());
}

/// <summary>
/// Create a Build Automation build target.
/// <p>
/// Create a Build Automation build target.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="File">Read the build target as JSON from a file, or from stdin with -. Options override its fields.</param>
/// <param name="Name">Template package name (e.g. com.myorg.template.mytemplate)</param>
/// <param name="Platform">Show only entries for this platform.</param>
/// <param name="Connection">The source control connection to build from. Defaults to the project's default connection.</param>
/// <param name="Branch">The branch to build.</param>
/// <param name="Repo">The Unity Version Control repository to build. The service builds main when it isn't set.</param>
/// <param name="Subdirectory">The project's folder in the repository.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="ExecutableName">The name of the built executable.</param>
/// <param name="BuildProfilePath">The build profile to build with (Unity 6 and later)</param>
/// <param name="BundleId">The app's bundle ID.</param>
/// <param name="XcodeVersion">The Xcode version to build with, as tooling xcode lists it.</param>
/// <param name="PreExportMethod">A static method to run before the export, as Namespace.Class.Method.</param>
/// <param name="PostExportMethod">A static method to run after the export, as Namespace.Class.Method.</param>
/// <param name="RemoteCacheStrategy">What the build cache keeps between builds.</param>
/// <param name="ArtifactCompressionLevel">The compression level of the build's artifacts.</param>
/// <param name="MachineType">The build machine type, as tooling machine-types lists it.</param>
/// <param name="BuilderOs">The operating system of the build machine.</param>
/// <param name="BuilderOsVersion">The operating system version of the build machine.</param>
/// <param name="Credential">The signing credentials to sign with.</param>
/// <param name="ScheduleStart">When the schedule starts, as an ISO 8601 date.</param>
/// <param name="ScheduleCron">The schedule as a five-field cron expression, with --schedule cron.</param>
/// <param name="ScheduleTimezone">The time zone of the schedule. Defaults to UTC.</param>
/// <param name="Scene">A scene to include, in build order. Repeat for each scene.</param>
/// <param name="Schedule">How often to build on a schedule. none turns the schedule off.</param>
/// <param name="DevelopmentBuild">Make a development build.</param>
/// <param name="NoDevelopmentBuild">Make a release build.</param>
/// <param name="AutoDetectEditorVersion">Build with the Editor version the project uses.</param>
/// <param name="NoAutoDetectEditorVersion">Turn the option above off.</param>
/// <param name="BuildAddressables">Build Addressables content with the player.</param>
/// <param name="NoBuildAddressables">Turn the option above off.</param>
/// <param name="RunUnitTests">Run the project's tests before the build.</param>
/// <param name="NoRunUnitTests">Turn the option above off.</param>
/// <param name="RunEditModeTests">Run Edit Mode tests (needs --run-unit-tests)</param>
/// <param name="NoRunEditModeTests">Turn the option above off.</param>
/// <param name="RunPlayModeTests">Run Play Mode tests (needs --run-unit-tests)</param>
/// <param name="NoRunPlayModeTests">Turn the option above off.</param>
/// <param name="AppBundle">Build an Android App Bundle (AAB) instead of an APK.</param>
/// <param name="NoAppBundle">Turn the option above off.</param>
/// <param name="AutoBuild">Build on every commit to the branch.</param>
/// <param name="NoAutoBuild">Turn the option above off.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildTargetsCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string File = "",
    string Name = "",
    string Platform = "",
    string Connection = "",
    string Branch = "",
    string Repo = "",
    string Subdirectory = "",
    string EditorVersion = "",
    string ExecutableName = "",
    string BuildProfilePath = "",
    string BundleId = "",
    string XcodeVersion = "",
    string PreExportMethod = "",
    string PostExportMethod = "",
    string RemoteCacheStrategy = "",
    string ArtifactCompressionLevel = "",
    string MachineType = "",
    string BuilderOs = "",
    string BuilderOsVersion = "",
    string Credential = "",
    string ScheduleStart = "",
    string ScheduleCron = "",
    string ScheduleTimezone = "",
    string Scene = "",
    string Schedule = "",
    bool? DevelopmentBuild = null,
    bool? NoDevelopmentBuild = null,
    bool? AutoDetectEditorVersion = null,
    bool? NoAutoDetectEditorVersion = null,
    bool? BuildAddressables = null,
    bool? NoBuildAddressables = null,
    bool? RunUnitTests = null,
    bool? NoRunUnitTests = null,
    bool? RunEditModeTests = null,
    bool? NoRunEditModeTests = null,
    bool? RunPlayModeTests = null,
    bool? NoRunPlayModeTests = null,
    bool? AppBundle = null,
    bool? NoAppBundle = null,
    bool? AutoBuild = null,
    bool? NoAutoBuild = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildTargetsCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildTargetsCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "targets", "create");
        cmd = cmd.AddArgs(File.ToArgs("--file", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Platform.ToArgs("--platform", ""));
        cmd = cmd.AddArgs(Connection.ToArgs("--connection", ""));
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Subdirectory.ToArgs("--subdirectory", ""));
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(ExecutableName.ToArgs("--executable-name", ""));
        cmd = cmd.AddArgs(BuildProfilePath.ToArgs("--build-profile-path", ""));
        cmd = cmd.AddArgs(BundleId.ToArgs("--bundle-id", ""));
        cmd = cmd.AddArgs(XcodeVersion.ToArgs("--xcode-version", ""));
        cmd = cmd.AddArgs(PreExportMethod.ToArgs("--pre-export-method", ""));
        cmd = cmd.AddArgs(PostExportMethod.ToArgs("--post-export-method", ""));
        cmd = cmd.AddArgs(RemoteCacheStrategy.ToArgs("--remote-cache-strategy", ""));
        cmd = cmd.AddArgs(ArtifactCompressionLevel.ToArgs("--artifact-compression-level", ""));
        cmd = cmd.AddArgs(MachineType.ToArgs("--machine-type", ""));
        cmd = cmd.AddArgs(BuilderOs.ToArgs("--builder-os", ""));
        cmd = cmd.AddArgs(BuilderOsVersion.ToArgs("--builder-os-version", ""));
        cmd = cmd.AddArgs(Credential.ToArgs("--credential", ""));
        cmd = cmd.AddArgs(ScheduleStart.ToArgs("--schedule-start", ""));
        cmd = cmd.AddArgs(ScheduleCron.ToArgs("--schedule-cron", ""));
        cmd = cmd.AddArgs(ScheduleTimezone.ToArgs("--schedule-timezone", ""));
        cmd = cmd.AddArgs(Scene.ToArgs("--scene", ""));
        cmd = cmd.AddArgs(Schedule.ToArgs("--schedule", ""));
        cmd = cmd.AddBooleanArgs(
            ("--development-build", DevelopmentBuild),
            ("--no-development-build", NoDevelopmentBuild),
            ("--auto-detect-editor-version", AutoDetectEditorVersion),
            ("--no-auto-detect-editor-version", NoAutoDetectEditorVersion),
            ("--build-addressables", BuildAddressables),
            ("--no-build-addressables", NoBuildAddressables),
            ("--run-unit-tests", RunUnitTests),
            ("--no-run-unit-tests", NoRunUnitTests),
            ("--run-edit-mode-tests", RunEditModeTests),
            ("--no-run-edit-mode-tests", NoRunEditModeTests),
            ("--run-play-mode-tests", RunPlayModeTests),
            ("--no-run-play-mode-tests", NoRunPlayModeTests),
            ("--app-bundle", AppBundle),
            ("--no-app-bundle", NoAppBundle),
            ("--auto-build", AutoBuild),
            ("--no-auto-build", NoAutoBuild)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a Build Automation build target.", ShortName, "pipeline", "cloud-build", "targets", "create");
}

/// <summary>
/// Change a Build Automation build target.
/// <p>
/// Change a Build Automation build target.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="File">Read the build target as JSON from a file, or from stdin with -. Options override its fields.</param>
/// <param name="Name">Template package name (e.g. com.myorg.template.mytemplate)</param>
/// <param name="Platform">Show only entries for this platform.</param>
/// <param name="Connection">The source control connection to build from. Defaults to the project's default connection.</param>
/// <param name="Branch">The branch to build.</param>
/// <param name="Repo">The Unity Version Control repository to build. The service builds main when it isn't set.</param>
/// <param name="Subdirectory">The project's folder in the repository.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="ExecutableName">The name of the built executable.</param>
/// <param name="BuildProfilePath">The build profile to build with (Unity 6 and later)</param>
/// <param name="BundleId">The app's bundle ID.</param>
/// <param name="XcodeVersion">The Xcode version to build with, as tooling xcode lists it.</param>
/// <param name="PreExportMethod">A static method to run before the export, as Namespace.Class.Method.</param>
/// <param name="PostExportMethod">A static method to run after the export, as Namespace.Class.Method.</param>
/// <param name="RemoteCacheStrategy">What the build cache keeps between builds.</param>
/// <param name="ArtifactCompressionLevel">The compression level of the build's artifacts.</param>
/// <param name="MachineType">The build machine type, as tooling machine-types lists it.</param>
/// <param name="BuilderOs">The operating system of the build machine.</param>
/// <param name="BuilderOsVersion">The operating system version of the build machine.</param>
/// <param name="Credential">The signing credentials to sign with.</param>
/// <param name="ScheduleStart">When the schedule starts, as an ISO 8601 date.</param>
/// <param name="ScheduleCron">The schedule as a five-field cron expression, with --schedule cron.</param>
/// <param name="ScheduleTimezone">The time zone of the schedule. Defaults to UTC.</param>
/// <param name="Scene">A scene to include, in build order. Repeat for each scene.</param>
/// <param name="Schedule">How often to build on a schedule. none turns the schedule off.</param>
/// <param name="DevelopmentBuild">Make a development build.</param>
/// <param name="NoDevelopmentBuild">Make a release build.</param>
/// <param name="AutoDetectEditorVersion">Build with the Editor version the project uses.</param>
/// <param name="NoAutoDetectEditorVersion">Turn the option above off.</param>
/// <param name="BuildAddressables">Build Addressables content with the player.</param>
/// <param name="NoBuildAddressables">Turn the option above off.</param>
/// <param name="RunUnitTests">Run the project's tests before the build.</param>
/// <param name="NoRunUnitTests">Turn the option above off.</param>
/// <param name="RunEditModeTests">Run Edit Mode tests (needs --run-unit-tests)</param>
/// <param name="NoRunEditModeTests">Turn the option above off.</param>
/// <param name="RunPlayModeTests">Run Play Mode tests (needs --run-unit-tests)</param>
/// <param name="NoRunPlayModeTests">Turn the option above off.</param>
/// <param name="AppBundle">Build an Android App Bundle (AAB) instead of an APK.</param>
/// <param name="NoAppBundle">Turn the option above off.</param>
/// <param name="AutoBuild">Build on every commit to the branch.</param>
/// <param name="NoAutoBuild">Turn the option above off.</param>
/// <param name="TargetId">The build target to change, by GUID or slug.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildTargetsUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string File = "",
    string Name = "",
    string Platform = "",
    string Connection = "",
    string Branch = "",
    string Repo = "",
    string Subdirectory = "",
    string EditorVersion = "",
    string ExecutableName = "",
    string BuildProfilePath = "",
    string BundleId = "",
    string XcodeVersion = "",
    string PreExportMethod = "",
    string PostExportMethod = "",
    string RemoteCacheStrategy = "",
    string ArtifactCompressionLevel = "",
    string MachineType = "",
    string BuilderOs = "",
    string BuilderOsVersion = "",
    string Credential = "",
    string ScheduleStart = "",
    string ScheduleCron = "",
    string ScheduleTimezone = "",
    string Scene = "",
    string Schedule = "",
    bool? DevelopmentBuild = null,
    bool? NoDevelopmentBuild = null,
    bool? AutoDetectEditorVersion = null,
    bool? NoAutoDetectEditorVersion = null,
    bool? BuildAddressables = null,
    bool? NoBuildAddressables = null,
    bool? RunUnitTests = null,
    bool? NoRunUnitTests = null,
    bool? RunEditModeTests = null,
    bool? NoRunEditModeTests = null,
    bool? RunPlayModeTests = null,
    bool? NoRunPlayModeTests = null,
    bool? AppBundle = null,
    bool? NoAppBundle = null,
    bool? AutoBuild = null,
    bool? NoAutoBuild = null,
    string TargetId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildTargetsUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildTargetsUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "targets", "update");
        cmd = cmd.AddArgs(File.ToArgs("--file", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Platform.ToArgs("--platform", ""));
        cmd = cmd.AddArgs(Connection.ToArgs("--connection", ""));
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Repo.ToArgs("--repo", ""));
        cmd = cmd.AddArgs(Subdirectory.ToArgs("--subdirectory", ""));
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(ExecutableName.ToArgs("--executable-name", ""));
        cmd = cmd.AddArgs(BuildProfilePath.ToArgs("--build-profile-path", ""));
        cmd = cmd.AddArgs(BundleId.ToArgs("--bundle-id", ""));
        cmd = cmd.AddArgs(XcodeVersion.ToArgs("--xcode-version", ""));
        cmd = cmd.AddArgs(PreExportMethod.ToArgs("--pre-export-method", ""));
        cmd = cmd.AddArgs(PostExportMethod.ToArgs("--post-export-method", ""));
        cmd = cmd.AddArgs(RemoteCacheStrategy.ToArgs("--remote-cache-strategy", ""));
        cmd = cmd.AddArgs(ArtifactCompressionLevel.ToArgs("--artifact-compression-level", ""));
        cmd = cmd.AddArgs(MachineType.ToArgs("--machine-type", ""));
        cmd = cmd.AddArgs(BuilderOs.ToArgs("--builder-os", ""));
        cmd = cmd.AddArgs(BuilderOsVersion.ToArgs("--builder-os-version", ""));
        cmd = cmd.AddArgs(Credential.ToArgs("--credential", ""));
        cmd = cmd.AddArgs(ScheduleStart.ToArgs("--schedule-start", ""));
        cmd = cmd.AddArgs(ScheduleCron.ToArgs("--schedule-cron", ""));
        cmd = cmd.AddArgs(ScheduleTimezone.ToArgs("--schedule-timezone", ""));
        cmd = cmd.AddArgs(Scene.ToArgs("--scene", ""));
        cmd = cmd.AddArgs(Schedule.ToArgs("--schedule", ""));
        cmd = cmd.AddBooleanArgs(
            ("--development-build", DevelopmentBuild),
            ("--no-development-build", NoDevelopmentBuild),
            ("--auto-detect-editor-version", AutoDetectEditorVersion),
            ("--no-auto-detect-editor-version", NoAutoDetectEditorVersion),
            ("--build-addressables", BuildAddressables),
            ("--no-build-addressables", NoBuildAddressables),
            ("--run-unit-tests", RunUnitTests),
            ("--no-run-unit-tests", NoRunUnitTests),
            ("--run-edit-mode-tests", RunEditModeTests),
            ("--no-run-edit-mode-tests", NoRunEditModeTests),
            ("--run-play-mode-tests", RunPlayModeTests),
            ("--no-run-play-mode-tests", NoRunPlayModeTests),
            ("--app-bundle", AppBundle),
            ("--no-app-bundle", NoAppBundle),
            ("--auto-build", AutoBuild),
            ("--no-auto-build", NoAutoBuild)
        );
        cmd = cmd.AddNotEmptyArgs(TargetId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Change a Build Automation build target.", ShortName, "pipeline", "cloud-build", "targets", "update", TargetId.ToArg());
}

/// <summary>
/// Show the configuration changes of a build target.
/// <p>
/// Show the configuration changes of a build target.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Page">The page of results to return, starting at 1. Defaults to 1.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="TargetId">The build target, by GUID or slug.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildTargetsAuditlog(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Page = "",
    string Limit = "",
    string TargetId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildTargetsAuditlog(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildTargetsAuditlog()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "targets", "auditlog");
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddNotEmptyArgs(TargetId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show the configuration changes of a build target.", ShortName, "pipeline", "cloud-build", "targets", "auditlog", TargetId.ToArg());
}

/// <summary>
/// List this projectтАЩs build target groups.
/// <p>
/// List this projectтАЩs build target groups.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildTargetsGroups(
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
    public UnityPipelineCloudBuildTargetsGroups(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildTargetsGroups()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "targets", "groups");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List this projectтАЩs build target groups.", ShortName, "pipeline", "cloud-build", "targets", "groups");
}

/// <summary>
/// Start, cancel and inspect Build Automation builds.
/// <p>
/// Start, cancel and inspect Build Automation builds.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="BuildTarget">The build target the build belongs to (required)</param>
/// <param name="Page">The page of results to return, starting at 1. Defaults to 1.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildBuilds(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string BuildTarget = "",
    string Page = "",
    string Limit = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildBuilds(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildBuilds()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "builds");
        cmd = cmd.AddArgs(BuildTarget.ToArgs("--build-target", ""));
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Start, cancel and inspect Build Automation builds.", ShortName, "pipeline", "cloud-build", "builds");
}

/// <summary>
/// Show one Build Automation build.
/// <p>
/// Show one Build Automation build.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="BuildTarget">The build target the build belongs to (required)</param>
/// <param name="BuildNumber">The number of the build to inspect.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildBuildsGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string BuildTarget = "",
    string BuildNumber = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildBuildsGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildBuildsGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "builds", "get");
        cmd = cmd.AddArgs(BuildTarget.ToArgs("--build-target", ""));
        cmd = cmd.AddNotEmptyArgs(BuildNumber.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show one Build Automation build.", ShortName, "pipeline", "cloud-build", "builds", "get", BuildNumber.ToArg());
}

/// <summary>
/// List a Build Automation build's steps.
/// <p>
/// List a Build Automation build's steps.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="BuildTarget">The build target the build belongs to (required)</param>
/// <param name="BuildNumber">The number of the build to inspect.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildBuildsSteps(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string BuildTarget = "",
    string BuildNumber = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildBuildsSteps(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildBuildsSteps()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "builds", "steps");
        cmd = cmd.AddArgs(BuildTarget.ToArgs("--build-target", ""));
        cmd = cmd.AddNotEmptyArgs(BuildNumber.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List a Build Automation build's steps.", ShortName, "pipeline", "cloud-build", "builds", "steps", BuildNumber.ToArg());
}

/// <summary>
/// Get a build's timeline.
/// <p>
/// Get a build's timeline.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="BuildTarget">The build target the build belongs to (required)</param>
/// <param name="BuildNumber">The number of the build to inspect.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildBuildsTimeline(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string BuildTarget = "",
    string BuildNumber = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildBuildsTimeline(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildBuildsTimeline()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "builds", "timeline");
        cmd = cmd.AddArgs(BuildTarget.ToArgs("--build-target", ""));
        cmd = cmd.AddNotEmptyArgs(BuildNumber.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get a build's timeline.", ShortName, "pipeline", "cloud-build", "builds", "timeline", BuildNumber.ToArg());
}

/// <summary>
/// List a Build Automation build's recorded failures.
/// <p>
/// List a Build Automation build's recorded failures.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="BuildTarget">The build target the build belongs to (required)</param>
/// <param name="BuildNumber">The number of the build to inspect.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildBuildsFailures(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string BuildTarget = "",
    string BuildNumber = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildBuildsFailures(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildBuildsFailures()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "builds", "failures");
        cmd = cmd.AddArgs(BuildTarget.ToArgs("--build-target", ""));
        cmd = cmd.AddNotEmptyArgs(BuildNumber.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List a Build Automation build's recorded failures.", ShortName, "pipeline", "cloud-build", "builds", "failures", BuildNumber.ToArg());
}

/// <summary>
/// List a Build Automation build's artifacts.
/// <p>
/// List a Build Automation build's artifacts.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="BuildTarget">The build target the build belongs to (required)</param>
/// <param name="BuildNumber">The number of the build to inspect.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildBuildsArtifacts(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string BuildTarget = "",
    string BuildNumber = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildBuildsArtifacts(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildBuildsArtifacts()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "builds", "artifacts");
        cmd = cmd.AddArgs(BuildTarget.ToArgs("--build-target", ""));
        cmd = cmd.AddNotEmptyArgs(BuildNumber.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List a Build Automation build's artifacts.", ShortName, "pipeline", "cloud-build", "builds", "artifacts", BuildNumber.ToArg());
}

/// <summary>
/// Print a Build Automation build's log.
/// <p>
/// Print a Build Automation build's log.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="BuildTarget">The build target the build belongs to (required)</param>
/// <param name="Compact">Print the compact log, without the full build output.</param>
/// <param name="Follow">Keep printing the step's new lines until its log ends (needs --step)</param>
/// <param name="BuildNumber">The number of the build to inspect.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildBuildsLog(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string BuildTarget = "",
    bool? Compact = null,
    bool? Follow = null,
    string BuildNumber = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildBuildsLog(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildBuildsLog()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "builds", "log");
        cmd = cmd.AddArgs(BuildTarget.ToArgs("--build-target", ""));
        cmd = cmd.AddBooleanArgs(
            ("--compact", Compact),
            ("--follow", Follow)
        );
        cmd = cmd.AddNotEmptyArgs(BuildNumber.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print a Build Automation build's log.", ShortName, "pipeline", "cloud-build", "builds", "log", BuildNumber.ToArg());
}

/// <summary>
/// Download one artifact file from a Build Automation build.
/// <p>
/// Download one artifact file from a Build Automation build.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="BuildTarget">The build target the build belongs to (required)</param>
/// <param name="Output">Output path for the build. Forwarded as -buildOutput with --execute-method (your method is responsible for honoring it); otherwise the built-in build's destination, and required.</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="BuildNumber">The number of the build to inspect.</param>
/// <param name="Filename">The name of the artifact file to download, as unity pipeline cloud-build builds artifacts lists it.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildBuildsDownload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string BuildTarget = "",
    string Output = "",
    bool? Force = null,
    string BuildNumber = "",
    string Filename = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildBuildsDownload(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildBuildsDownload()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "builds", "download");
        cmd = cmd.AddArgs(BuildTarget.ToArgs("--build-target", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force)
        );
        cmd = cmd.AddNotEmptyArgs(BuildNumber.ToArg());
        cmd = cmd.AddNotEmptyArgs(Filename.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Download one artifact file from a Build Automation build.", ShortName, "pipeline", "cloud-build", "builds", "download", BuildNumber.ToArg(), Filename.ToArg());
}

/// <summary>
/// Start a Build Automation build on one build target.
/// <p>
/// Start a Build Automation build on one build target.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="BuildTarget">The build target the build belongs to (required)</param>
/// <param name="Clean">Start a clean build, without the cached library.</param>
/// <param name="Commit">The commit to build, instead of the latest on the branch.</param>
/// <param name="Wait">Wait for the Editor to exit instead of returning right away.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildBuildsStart(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string BuildTarget = "",
    bool? Clean = null,
    string Commit = "",
    bool? Wait = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildBuildsStart(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildBuildsStart()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "builds", "start");
        cmd = cmd.AddArgs(BuildTarget.ToArgs("--build-target", ""));
        cmd = cmd.AddArgs(Commit.ToArgs("--commit", ""));
        cmd = cmd.AddBooleanArgs(
            ("--clean", Clean),
            ("--wait", Wait)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Start a Build Automation build on one build target.", ShortName, "pipeline", "cloud-build", "builds", "start");
}

/// <summary>
/// Cancel a Build Automation build, or every build in progress on one build target.
/// <p>
/// Cancel a Build Automation build, or every build in progress on one build target.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="BuildTarget">The build target the build belongs to (required)</param>
/// <param name="All">Add all available modules.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="BuildNumber">The number of the build to cancel.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildBuildsCancel(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string BuildTarget = "",
    bool? All = null,
    bool? Yes = null,
    string BuildNumber = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildBuildsCancel(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildBuildsCancel()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "builds", "cancel");
        cmd = cmd.AddArgs(BuildTarget.ToArgs("--build-target", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(BuildNumber.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Cancel a Build Automation build, or every build in progress on one build target.", ShortName, "pipeline", "cloud-build", "builds", "cancel", BuildNumber.ToArg());
}

/// <summary>
/// Upload signing credentials to the project.
/// <p>
/// Upload signing credentials to the project.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Label">A name for the credentials.</param>
/// <param name="Keystore">The Android keystore file.</param>
/// <param name="Alias">The key alias in the keystore.</param>
/// <param name="KeystorePasswordFromStdin">Read the keystore password from stdin (or set UNITY_KEYSTORE_PASSWORD)</param>
/// <param name="KeyPasswordFromStdin">Read the key password from stdin (or set UNITY_KEY_PASSWORD)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildCredentialsAndroidUpload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Label = "",
    string Keystore = "",
    string Alias = "",
    bool? KeystorePasswordFromStdin = null,
    bool? KeyPasswordFromStdin = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildCredentialsAndroidUpload(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildCredentialsAndroidUpload()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "credentials", "android", "upload");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Keystore.ToArgs("--keystore", ""));
        cmd = cmd.AddArgs(Alias.ToArgs("--alias", ""));
        cmd = cmd.AddBooleanArgs(
            ("--keystore-password-from-stdin", KeystorePasswordFromStdin),
            ("--key-password-from-stdin", KeyPasswordFromStdin)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Upload signing credentials to the project.", ShortName, "pipeline", "cloud-build", "credentials", "android", "upload");
}

/// <summary>
/// Upload signing credentials to the project.
/// <p>
/// Upload signing credentials to the project.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Label">A name for the credentials.</param>
/// <param name="Certificate">The signing certificate file.</param>
/// <param name="ProvisioningProfile">The provisioning profile (.mobileprovision)</param>
/// <param name="CertificatePasswordFromStdin">Read the certificate password from stdin (or set UNITY_CERTIFICATE_PASSWORD)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildCredentialsIosUpload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Label = "",
    string Certificate = "",
    string ProvisioningProfile = "",
    bool? CertificatePasswordFromStdin = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildCredentialsIosUpload(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildCredentialsIosUpload()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "credentials", "ios", "upload");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Certificate.ToArgs("--certificate", ""));
        cmd = cmd.AddArgs(ProvisioningProfile.ToArgs("--provisioning-profile", ""));
        cmd = cmd.AddBooleanArgs(
            ("--certificate-password-from-stdin", CertificatePasswordFromStdin)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Upload signing credentials to the project.", ShortName, "pipeline", "cloud-build", "credentials", "ios", "upload");
}

/// <summary>
/// Upload signing credentials to the project.
/// <p>
/// Upload signing credentials to the project.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Label">A name for the credentials.</param>
/// <param name="Certificate">The signing certificate file.</param>
/// <param name="AppleId">The Apple ID that notarizes the app.</param>
/// <param name="ProviderName">The App Store Connect provider, when the Apple ID belongs to more than one team.</param>
/// <param name="Entitlements">An entitlements file to sign with.</param>
/// <param name="AppleIdPasswordFromStdin">Read the Apple ID app-specific password from stdin (or set UNITY_APPLE_ID_PASSWORD)</param>
/// <param name="CertificatePasswordFromStdin">Read the certificate password from stdin (or set UNITY_CERTIFICATE_PASSWORD)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildCredentialsOsxUpload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Label = "",
    string Certificate = "",
    string AppleId = "",
    string ProviderName = "",
    string Entitlements = "",
    bool? AppleIdPasswordFromStdin = null,
    bool? CertificatePasswordFromStdin = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildCredentialsOsxUpload(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildCredentialsOsxUpload()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "credentials", "osx", "upload");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Certificate.ToArgs("--certificate", ""));
        cmd = cmd.AddArgs(AppleId.ToArgs("--apple-id", ""));
        cmd = cmd.AddArgs(ProviderName.ToArgs("--provider-name", ""));
        cmd = cmd.AddArgs(Entitlements.ToArgs("--entitlements", ""));
        cmd = cmd.AddBooleanArgs(
            ("--apple-id-password-from-stdin", AppleIdPasswordFromStdin),
            ("--certificate-password-from-stdin", CertificatePasswordFromStdin)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Upload signing credentials to the project.", ShortName, "pipeline", "cloud-build", "credentials", "osx", "upload");
}

/// <summary>
/// Upload signing credentials to the project.
/// <p>
/// Upload signing credentials to the project.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Label">A name for the credentials.</param>
/// <param name="Certificate">The signing certificate file.</param>
/// <param name="CertificatePasswordFromStdin">Read the certificate password from stdin (or set UNITY_CERTIFICATE_PASSWORD)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildCredentialsUwpUpload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Label = "",
    string Certificate = "",
    bool? CertificatePasswordFromStdin = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildCredentialsUwpUpload(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildCredentialsUwpUpload()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "credentials", "uwp", "upload");
        cmd = cmd.AddArgs(Label.ToArgs("--label", ""));
        cmd = cmd.AddArgs(Certificate.ToArgs("--certificate", ""));
        cmd = cmd.AddBooleanArgs(
            ("--certificate-password-from-stdin", CertificatePasswordFromStdin)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Upload signing credentials to the project.", ShortName, "pipeline", "cloud-build", "credentials", "uwp", "upload");
}

/// <summary>
/// Connect the project to a repository.
/// <p>
/// Connect the project to a repository.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Name">Template package name (e.g. com.myorg.template.mytemplate)</param>
/// <param name="Type">The kind of repository. plastic is Unity Version Control, and uses your Unity sign-in.</param>
/// <param name="Url">URL of the Jira server (e.g. https://jira.example.com)</param>
/// <param name="User">The repository user name.</param>
/// <param name="GitProvider">The Git host of an oauth connection.</param>
/// <param name="SshKeyType">Generate an SSH key of this type for an SSH Git URL.</param>
/// <param name="PasswordFromStdin">Read the repository password from stdin (or set UNITY_SCM_PASSWORD)</param>
/// <param name="TokenFromStdin">Read the OAuth access token from stdin (or set UNITY_SCM_TOKEN)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildConnectionsCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Name = "",
    string Type = "",
    string Url = "",
    string User = "",
    string GitProvider = "",
    string SshKeyType = "",
    bool? PasswordFromStdin = null,
    bool? TokenFromStdin = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildConnectionsCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildConnectionsCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "connections", "create");
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Type.ToArgs("--type", ""));
        cmd = cmd.AddArgs(Url.ToArgs("--url", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));
        cmd = cmd.AddArgs(GitProvider.ToArgs("--git-provider", ""));
        cmd = cmd.AddArgs(SshKeyType.ToArgs("--ssh-key-type", ""));
        cmd = cmd.AddBooleanArgs(
            ("--password-from-stdin", PasswordFromStdin),
            ("--token-from-stdin", TokenFromStdin)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Connect the project to a repository.", ShortName, "pipeline", "cloud-build", "connections", "create");
}

/// <summary>
/// Check that Build Automation can reach a repository.
/// <p>
/// Check that Build Automation can reach a repository.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Type">The kind of repository. plastic is Unity Version Control, and uses your Unity sign-in.</param>
/// <param name="Url">URL of the Jira server (e.g. https://jira.example.com)</param>
/// <param name="User">The repository user name.</param>
/// <param name="Connection">The source control connection to build from. Defaults to the project's default connection.</param>
/// <param name="PasswordFromStdin">Read the repository password from stdin (or set UNITY_SCM_PASSWORD)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildScmCheckUrl(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Type = "",
    string Url = "",
    string User = "",
    string Connection = "",
    bool? PasswordFromStdin = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildScmCheckUrl(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildScmCheckUrl()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "scm", "check-url");
        cmd = cmd.AddArgs(Type.ToArgs("--type", ""));
        cmd = cmd.AddArgs(Url.ToArgs("--url", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));
        cmd = cmd.AddArgs(Connection.ToArgs("--connection", ""));
        cmd = cmd.AddBooleanArgs(
            ("--password-from-stdin", PasswordFromStdin)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Check that Build Automation can reach a repository.", ShortName, "pipeline", "cloud-build", "scm", "check-url");
}

/// <summary>
/// Show whether the organization has reached its free tier build limit.
/// <p>
/// Show whether the organization has reached its free tier build limit.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildOrgFreeTier(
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
    public UnityPipelineCloudBuildOrgFreeTier(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildOrgFreeTier()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "org", "free-tier");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show whether the organization has reached its free tier build limit.", ShortName, "pipeline", "cloud-build", "org", "free-tier");
}

/// <summary>
/// Show the current projectтАЩs identity and status.
/// <p>
/// Show the current projectтАЩs identity and status.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildProjectGet(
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
    public UnityPipelineCloudBuildProjectGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildProjectGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "project", "get");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show the current projectтАЩs identity and status.", ShortName, "pipeline", "cloud-build", "project", "get");
}

/// <summary>
/// Show build statistics for the current project.
/// <p>
/// Show build statistics for the current project.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildProjectStats(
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
    public UnityPipelineCloudBuildProjectStats(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildProjectStats()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "project", "stats");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show build statistics for the current project.", ShortName, "pipeline", "cloud-build", "project", "stats");
}

/// <summary>
/// Look up supported Unity Editor versions.
/// <p>
/// Look up supported Unity Editor versions.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Platform">Show only entries for this platform.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildToolingUnity(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Platform = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildToolingUnity(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildToolingUnity()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "tooling", "unity");
        cmd = cmd.AddArgs(Platform.ToArgs("--platform", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Look up supported Unity Editor versions.", ShortName, "pipeline", "cloud-build", "tooling", "unity");
}

/// <summary>
/// Show one supported Unity Editor version.
/// <p>
/// Show one supported Unity Editor version.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Version">Version.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildToolingUnityGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildToolingUnityGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildToolingUnityGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "tooling", "unity", "get");
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show one supported Unity Editor version.", ShortName, "pipeline", "cloud-build", "tooling", "unity", "get", Version.ToArg());
}

/// <summary>
/// Look up supported Xcode versions.
/// <p>
/// Look up supported Xcode versions.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildToolingXcode(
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
    public UnityPipelineCloudBuildToolingXcode(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildToolingXcode()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "tooling", "xcode");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Look up supported Xcode versions.", ShortName, "pipeline", "cloud-build", "tooling", "xcode");
}

/// <summary>
/// Look up supported Visual Studio versions.
/// <p>
/// Look up supported Visual Studio versions.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildToolingVisualStudio(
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
    public UnityPipelineCloudBuildToolingVisualStudio(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildToolingVisualStudio()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "tooling", "visual-studio");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Look up supported Visual Studio versions.", ShortName, "pipeline", "cloud-build", "tooling", "visual-studio");
}

/// <summary>
/// Look up supported operating system versions.
/// <p>
/// Look up supported operating system versions.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Family">Show only entries for this operating system family.</param>
/// <param name="Version">Template version (e.g. 1.0.0)</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="XcodeVersion">The Xcode version to build with, as tooling xcode lists it.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildToolingOs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Family = "",
    string Version = "",
    string EditorVersion = "",
    string XcodeVersion = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildToolingOs(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildToolingOs()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "tooling", "os");
        cmd = cmd.AddArgs(Family.ToArgs("--family", ""));
        cmd = cmd.AddArgs(Version.ToArgs("--version", ""));
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(XcodeVersion.ToArgs("--xcode-version", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Look up supported operating system versions.", ShortName, "pipeline", "cloud-build", "tooling", "os");
}

/// <summary>
/// Show one supported operating system version.
/// <p>
/// Show one supported operating system version.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Value">Value.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildToolingOsGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Value = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildToolingOsGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildToolingOsGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "tooling", "os", "get");
        cmd = cmd.AddNotEmptyArgs(Value.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show one supported operating system version.", ShortName, "pipeline", "cloud-build", "tooling", "os", "get", Value.ToArg());
}

/// <summary>
/// Look up the platforms you can build for.
/// <p>
/// Look up the platforms you can build for.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="Platform">Show only entries for this platform.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildToolingPlatforms(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string EditorVersion = "",
    string Platform = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildToolingPlatforms(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildToolingPlatforms()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "tooling", "platforms");
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(Platform.ToArgs("--platform", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Look up the platforms you can build for.", ShortName, "pipeline", "cloud-build", "tooling", "platforms");
}

/// <summary>
/// Look up the build machines available to this project.
/// <p>
/// Look up the build machines available to this project.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="OperatingSystem">Operating system to plan for: windows, macos or linux (default: this computer's). Another system only works with a download-only run or a dry run.</param>
/// <param name="OperatingSystemVersion">Show only entries for this operating system version.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineCloudBuildToolingMachineTypes(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string OperatingSystem = "",
    string OperatingSystemVersion = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineCloudBuildToolingMachineTypes(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineCloudBuildToolingMachineTypes()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "cloud-build", "tooling", "machine-types");
        cmd = cmd.AddArgs(OperatingSystem.ToArgs("--operating-system", ""));
        cmd = cmd.AddArgs(OperatingSystemVersion.ToArgs("--operating-system-version", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Look up the build machines available to this project.", ShortName, "pipeline", "cloud-build", "tooling", "machine-types");
}

/// <summary>
/// Run and inspect Unity Pipeline Automation resources.
/// <p>
/// Run and inspect Unity Pipeline Automation resources.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomation(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string CloudOrg = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomation(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomation()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation");
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run and inspect Unity Pipeline Automation resources.", ShortName, "pipeline", "automation");
}

/// <summary>
/// Inspect Pipeline Automation apps.
/// <p>
/// Inspect Pipeline Automation apps.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Page">The page of results to return, starting at 1. Defaults to 1.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationApps(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Page = "",
    string Limit = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationApps(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationApps()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "apps");
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Inspect Pipeline Automation apps.", ShortName, "pipeline", "automation", "apps");
}

/// <summary>
/// Show one Pipeline Automation app.
/// <p>
/// Show one Pipeline Automation app.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AppId">The ID of the app to inspect.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationAppsGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string AppId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationAppsGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationAppsGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "apps", "get");
        cmd = cmd.AddNotEmptyArgs(AppId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show one Pipeline Automation app.", ShortName, "pipeline", "automation", "apps", "get", AppId.ToArg());
}

/// <summary>
/// Inspect an appтАЩs versions or create a new one.
/// <p>
/// Inspect an appтАЩs versions or create a new one.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Page">The page of results to return, starting at 1. Defaults to 1.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="AppId">The ID of the app whose versions to read.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationAppsVersions(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Page = "",
    string Limit = "",
    string AppId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationAppsVersions(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationAppsVersions()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "apps", "versions");
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddNotEmptyArgs(AppId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Inspect an appтАЩs versions or create a new one.", ShortName, "pipeline", "automation", "apps", "versions", AppId.ToArg());
}

/// <summary>
/// Show one version of one app.
/// <p>
/// Show one version of one app.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AppId">The ID of the app whose versions to read.</param>
/// <param name="Version">The version to show.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationAppsVersionsGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string AppId = "",
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationAppsVersionsGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationAppsVersionsGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "apps", "versions", "get");
        cmd = cmd.AddNotEmptyArgs(AppId.ToArg());
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show one version of one app.", ShortName, "pipeline", "automation", "apps", "versions", "get", AppId.ToArg(), Version.ToArg());
}

/// <summary>
/// Create a new draft version of one app.
/// <p>
/// Create a new draft version of one app.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Version">Template version (e.g. 1.0.0)</param>
/// <param name="BaseVersion">An existing version to copy actions and events from. Without it, the new version starts empty.</param>
/// <param name="AppId">The ID of the app to add the version to.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationAppsVersionsCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Version = "",
    string BaseVersion = "",
    string AppId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationAppsVersionsCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationAppsVersionsCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "apps", "versions", "create");
        cmd = cmd.AddArgs(Version.ToArgs("--version", ""));
        cmd = cmd.AddArgs(BaseVersion.ToArgs("--base-version", ""));
        cmd = cmd.AddNotEmptyArgs(AppId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new draft version of one app.", ShortName, "pipeline", "automation", "apps", "versions", "create", AppId.ToArg());
}

/// <summary>
/// Create an action on a draft version of one app.
/// <p>
/// Create an action on a draft version of one app.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="File">Read the build target as JSON from a file, or from stdin with -. Options override its fields.</param>
/// <param name="Name">Template package name (e.g. com.myorg.template.mytemplate)</param>
/// <param name="Description">Short description of the template.</param>
/// <param name="AppId">The ID of the app the action belongs to.</param>
/// <param name="Version">The draft version to add the action to.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationAppsActionsCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string File = "",
    string Name = "",
    string Description = "",
    string AppId = "",
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationAppsActionsCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationAppsActionsCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "apps", "actions", "create");
        cmd = cmd.AddArgs(File.ToArgs("--file", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddNotEmptyArgs(AppId.ToArg());
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create an action on a draft version of one app.", ShortName, "pipeline", "automation", "apps", "actions", "create", AppId.ToArg(), Version.ToArg());
}

/// <summary>
/// Create a Pipeline Automation app and its first version.
/// <p>
/// Create a Pipeline Automation app and its first version.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="File">Read the build target as JSON from a file, or from stdin with -. Options override its fields.</param>
/// <param name="Name">Template package name (e.g. com.myorg.template.mytemplate)</param>
/// <param name="Description">Short description of the template.</param>
/// <param name="Version">Template version (e.g. 1.0.0)</param>
/// <param name="Tag">Listing: filter to a tag subtree (e.g. assets or assets/import)</param>
/// <param name="Url">URL of the Jira server (e.g. https://jira.example.com)</param>
/// <param name="Logo">An image file for the app's logo: a 128x128 PNG, JPG, GIF, TIFF or WEBP.</param>
/// <param name="Metadata">Metadata as key=value pairs (repeat the flag)</param>
/// <param name="Id">Use this UUID as the pipeline's ID instead of a generated one.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationAppsCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string File = "",
    string Name = "",
    string Description = "",
    string Version = "",
    string Tag = "",
    string Url = "",
    string Logo = "",
    string Metadata = "",
    string Id = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationAppsCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationAppsCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "apps", "create");
        cmd = cmd.AddArgs(File.ToArgs("--file", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Version.ToArgs("--version", ""));
        cmd = cmd.AddArgs(Tag.ToArgs("--tag", ""));
        cmd = cmd.AddArgs(Url.ToArgs("--url", ""));
        cmd = cmd.AddArgs(Logo.ToArgs("--logo", ""));
        cmd = cmd.AddArgs(Metadata.ToArgs("--metadata", ""));
        cmd = cmd.AddArgs(Id.ToArgs("--id", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a Pipeline Automation app and its first version.", ShortName, "pipeline", "automation", "apps", "create");
}

/// <summary>
/// Run and inspect Pipeline Automation pipelines.
/// <p>
/// Run and inspect Pipeline Automation pipelines.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Page">The page of results to return, starting at 1. Defaults to 1.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationPipelines(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Page = "",
    string Limit = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationPipelines(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationPipelines()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "pipelines");
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run and inspect Pipeline Automation pipelines.", ShortName, "pipeline", "automation", "pipelines");
}

/// <summary>
/// Show one Pipeline Automation pipeline.
/// <p>
/// Show one Pipeline Automation pipeline.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="PipelineId">The ID of the pipeline to inspect.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationPipelinesGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string PipelineId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationPipelinesGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationPipelinesGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "pipelines", "get");
        cmd = cmd.AddNotEmptyArgs(PipelineId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show one Pipeline Automation pipeline.", ShortName, "pipeline", "automation", "pipelines", "get", PipelineId.ToArg());
}

/// <summary>
/// Inspect a pipelineтАЩs version history.
/// <p>
/// Inspect a pipelineтАЩs version history.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Page">The page of results to return, starting at 1. Defaults to 1.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="PipelineId">The ID of the pipeline whose versions to read.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationPipelinesVersions(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Page = "",
    string Limit = "",
    string PipelineId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationPipelinesVersions(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationPipelinesVersions()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "pipelines", "versions");
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddNotEmptyArgs(PipelineId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Inspect a pipelineтАЩs version history.", ShortName, "pipeline", "automation", "pipelines", "versions", PipelineId.ToArg());
}

/// <summary>
/// Show one version of one pipeline.
/// <p>
/// Show one version of one pipeline.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="PipelineId">The ID of the pipeline whose versions to read.</param>
/// <param name="Version">The version to show.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationPipelinesVersionsGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string PipelineId = "",
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationPipelinesVersionsGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationPipelinesVersionsGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "pipelines", "versions", "get");
        cmd = cmd.AddNotEmptyArgs(PipelineId.ToArg());
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show one version of one pipeline.", ShortName, "pipeline", "automation", "pipelines", "versions", "get", PipelineId.ToArg(), Version.ToArg());
}

/// <summary>
/// Start a job from one version of a Pipeline Automation pipeline.
/// <p>
/// Start a job from one version of a Pipeline Automation pipeline.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Input">An input for the job, as key=value. Repeat it for more inputs.</param>
/// <param name="Priority">The job's priority.</param>
/// <param name="Wait">Wait for the Editor to exit instead of returning right away.</param>
/// <param name="PipelineId">The ID of the pipeline to inspect.</param>
/// <param name="Version">The pipeline version to run.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationPipelinesTrigger(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Input = "",
    string Priority = "",
    bool? Wait = null,
    string PipelineId = "",
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationPipelinesTrigger(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationPipelinesTrigger()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "pipelines", "trigger");
        cmd = cmd.AddArgs(Input.ToArgs("--input", ""));
        cmd = cmd.AddArgs(Priority.ToArgs("--priority", ""));
        cmd = cmd.AddBooleanArgs(
            ("--wait", Wait)
        );
        cmd = cmd.AddNotEmptyArgs(PipelineId.ToArg());
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Start a job from one version of a Pipeline Automation pipeline.", ShortName, "pipeline", "automation", "pipelines", "trigger", PipelineId.ToArg(), Version.ToArg());
}

/// <summary>
/// Create a Pipeline Automation pipeline and its first version.
/// <p>
/// Create a Pipeline Automation pipeline and its first version.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="File">Read the build target as JSON from a file, or from stdin with -. Options override its fields.</param>
/// <param name="Name">Template package name (e.g. com.myorg.template.mytemplate)</param>
/// <param name="Description">Short description of the template.</param>
/// <param name="Version">Template version (e.g. 1.0.0)</param>
/// <param name="Tag">Listing: filter to a tag subtree (e.g. assets or assets/import)</param>
/// <param name="Id">Use this UUID as the pipeline's ID instead of a generated one.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationPipelinesCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string File = "",
    string Name = "",
    string Description = "",
    string Version = "",
    string Tag = "",
    string Id = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationPipelinesCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationPipelinesCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "pipelines", "create");
        cmd = cmd.AddArgs(File.ToArgs("--file", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Version.ToArgs("--version", ""));
        cmd = cmd.AddArgs(Tag.ToArgs("--tag", ""));
        cmd = cmd.AddArgs(Id.ToArgs("--id", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a Pipeline Automation pipeline and its first version.", ShortName, "pipeline", "automation", "pipelines", "create");
}

/// <summary>
/// Follow, act on and inspect Pipeline Automation jobs.
/// <p>
/// Follow, act on and inspect Pipeline Automation jobs.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Page">The page of results to return, starting at 1. Defaults to 1.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationJobs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Page = "",
    string Limit = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationJobs(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationJobs()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "jobs");
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Follow, act on and inspect Pipeline Automation jobs.", ShortName, "pipeline", "automation", "jobs");
}

/// <summary>
/// Show one Pipeline Automation job.
/// <p>
/// Show one Pipeline Automation job.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="JobId">The ID of the job to inspect.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationJobsGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string JobId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationJobsGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationJobsGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "jobs", "get");
        cmd = cmd.AddNotEmptyArgs(JobId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show one Pipeline Automation job.", ShortName, "pipeline", "automation", "jobs", "get", JobId.ToArg());
}

/// <summary>
/// Show running, queued, and concurrency-limit job counts.
/// <p>
/// Show running, queued, and concurrency-limit job counts.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationJobsStats(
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
    public UnityPipelineAutomationJobsStats(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationJobsStats()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "jobs", "stats");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show running, queued, and concurrency-limit job counts.", ShortName, "pipeline", "automation", "jobs", "stats");
}

/// <summary>
/// Follow a Pipeline Automation job until it ends or waits on a person.
/// <p>
/// Follow a Pipeline Automation job until it ends or waits on a person.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="JobId">The ID of the job.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationJobsWatch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string JobId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationJobsWatch(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationJobsWatch()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "jobs", "watch");
        cmd = cmd.AddNotEmptyArgs(JobId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Follow a Pipeline Automation job until it ends or waits on a person.", ShortName, "pipeline", "automation", "jobs", "watch", JobId.ToArg());
}

/// <summary>
/// Print a Pipeline Automation job's logs, or one step's.
/// <p>
/// Print a Pipeline Automation job's logs, or one step's.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Step">Print only this step's log.</param>
/// <param name="Follow">Keep printing the step's new lines until its log ends (needs --step)</param>
/// <param name="JobId">The ID of the job.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationJobsLogs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Step = "",
    bool? Follow = null,
    string JobId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationJobsLogs(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationJobsLogs()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "jobs", "logs");
        cmd = cmd.AddArgs(Step.ToArgs("--step", ""));
        cmd = cmd.AddBooleanArgs(
            ("--follow", Follow)
        );
        cmd = cmd.AddNotEmptyArgs(JobId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print a Pipeline Automation job's logs, or one step's.", ShortName, "pipeline", "automation", "jobs", "logs", JobId.ToArg());
}

/// <summary>
/// Terminate a running Pipeline Automation job.
/// <p>
/// Terminate a running Pipeline Automation job.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="JobId">The ID of the job.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationJobsTerminate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    string JobId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationJobsTerminate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationJobsTerminate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "jobs", "terminate");
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(JobId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Terminate a running Pipeline Automation job.", ShortName, "pipeline", "automation", "jobs", "terminate", JobId.ToArg());
}

/// <summary>
/// Resume a suspended step of a Pipeline Automation job.
/// <p>
/// Resume a suspended step of a Pipeline Automation job.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Parameter">A parameter the step asks for, as key=value. Repeat it for more parameters.</param>
/// <param name="JobId">The ID of the job.</param>
/// <param name="StepId">The ID of the job step.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationJobsResume(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Parameter = "",
    string JobId = "",
    string StepId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationJobsResume(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationJobsResume()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "jobs", "resume");
        cmd = cmd.AddArgs(Parameter.ToArgs("--parameter", ""));
        cmd = cmd.AddNotEmptyArgs(JobId.ToArg());
        cmd = cmd.AddNotEmptyArgs(StepId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Resume a suspended step of a Pipeline Automation job.", ShortName, "pipeline", "automation", "jobs", "resume", JobId.ToArg(), StepId.ToArg());
}

/// <summary>
/// Approve a step of a Pipeline Automation job that's waiting for approval.
/// <p>
/// Approve a step of a Pipeline Automation job that's waiting for approval.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Comment">The comment to act on, by id (required)</param>
/// <param name="JobId">The ID of the job.</param>
/// <param name="StepId">The ID of the job step.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationJobsApprove(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Comment = "",
    string JobId = "",
    string StepId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationJobsApprove(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationJobsApprove()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "jobs", "approve");
        cmd = cmd.AddArgs(Comment.ToArgs("--comment", ""));
        cmd = cmd.AddNotEmptyArgs(JobId.ToArg());
        cmd = cmd.AddNotEmptyArgs(StepId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Approve a step of a Pipeline Automation job that's waiting for approval.", ShortName, "pipeline", "automation", "jobs", "approve", JobId.ToArg(), StepId.ToArg());
}

/// <summary>
/// Reject a step of a Pipeline Automation job that's waiting for approval.
/// <p>
/// Reject a step of a Pipeline Automation job that's waiting for approval.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Comment">The comment to act on, by id (required)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="JobId">The ID of the job.</param>
/// <param name="StepId">The ID of the job step.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationJobsReject(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Comment = "",
    bool? Yes = null,
    string JobId = "",
    string StepId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationJobsReject(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationJobsReject()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "jobs", "reject");
        cmd = cmd.AddArgs(Comment.ToArgs("--comment", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(JobId.ToArg());
        cmd = cmd.AddNotEmptyArgs(StepId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Reject a step of a Pipeline Automation job that's waiting for approval.", ShortName, "pipeline", "automation", "jobs", "reject", JobId.ToArg(), StepId.ToArg());
}

/// <summary>
/// Inspect Pipeline Automation automations.
/// <p>
/// Inspect Pipeline Automation automations.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Page">The page of results to return, starting at 1. Defaults to 1.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationAutomations(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Page = "",
    string Limit = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationAutomations(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationAutomations()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "automations");
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Inspect Pipeline Automation automations.", ShortName, "pipeline", "automation", "automations");
}

/// <summary>
/// Show one Pipeline Automation automation.
/// <p>
/// Show one Pipeline Automation automation.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AutomationId">The ID of the automation to inspect.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationAutomationsGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string AutomationId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationAutomationsGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationAutomationsGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "automations", "get");
        cmd = cmd.AddNotEmptyArgs(AutomationId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show one Pipeline Automation automation.", ShortName, "pipeline", "automation", "automations", "get", AutomationId.ToArg());
}

/// <summary>
/// Inspect Pipeline Automation bots.
/// <p>
/// Inspect Pipeline Automation bots.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Page">The page of results to return, starting at 1. Defaults to 1.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationBots(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Page = "",
    string Limit = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationBots(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationBots()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "bots");
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Inspect Pipeline Automation bots.", ShortName, "pipeline", "automation", "bots");
}

/// <summary>
/// Show one Pipeline Automation bot.
/// <p>
/// Show one Pipeline Automation bot.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="BotId">The ID of the bot to inspect.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationBotsGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string BotId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationBotsGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationBotsGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "bots", "get");
        cmd = cmd.AddNotEmptyArgs(BotId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show one Pipeline Automation bot.", ShortName, "pipeline", "automation", "bots", "get", BotId.ToArg());
}

/// <summary>
/// Inspect Pipeline Automation configuration profiles.
/// <p>
/// Inspect Pipeline Automation configuration profiles.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="AppId">Show only profiles available to this app.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationProfiles(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string AppId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationProfiles(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationProfiles()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "profiles");
        cmd = cmd.AddArgs(AppId.ToArgs("--app-id", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Inspect Pipeline Automation configuration profiles.", ShortName, "pipeline", "automation", "profiles");
}

/// <summary>
/// Show one Pipeline Automation configuration profile.
/// <p>
/// Show one Pipeline Automation configuration profile.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProfileId">The ID of the configuration profile to inspect.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationProfilesGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProfileId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationProfilesGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationProfilesGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "profiles", "get");
        cmd = cmd.AddNotEmptyArgs(ProfileId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show one Pipeline Automation configuration profile.", ShortName, "pipeline", "automation", "profiles", "get", ProfileId.ToArg());
}

/// <summary>
/// Inspect Pipeline Automation pipeline templates.
/// <p>
/// Inspect Pipeline Automation pipeline templates.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Page">The page of results to return, starting at 1. Defaults to 1.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="AppIds">Show only templates for this app. Repeat to include more apps.</param>
/// <param name="Tags">Show only templates carrying this tag. Repeat to match more tags.</param>
/// <param name="Metadata">Metadata as key=value pairs (repeat the flag)</param>
/// <param name="SystemMetadata">Show only templates with this system metadata entry. Repeat to match more entries.</param>
/// <param name="UsedWith">Show only templates used with this resource. Repeat to match more resources.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationTemplates(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Page = "",
    string Limit = "",
    string AppIds = "",
    string Tags = "",
    string Metadata = "",
    string SystemMetadata = "",
    string UsedWith = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationTemplates(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationTemplates()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "templates");
        cmd = cmd.AddArgs(Page.ToArgs("--page", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(AppIds.ToArgs("--app-ids", ""));
        cmd = cmd.AddArgs(Tags.ToArgs("--tags", ""));
        cmd = cmd.AddArgs(Metadata.ToArgs("--metadata", ""));
        cmd = cmd.AddArgs(SystemMetadata.ToArgs("--system-metadata", ""));
        cmd = cmd.AddArgs(UsedWith.ToArgs("--used-with", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Inspect Pipeline Automation pipeline templates.", ShortName, "pipeline", "automation", "templates");
}

/// <summary>
/// Show one Pipeline Automation pipeline template.
/// <p>
/// Show one Pipeline Automation pipeline template.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="TemplateId">The ID of the pipeline template to inspect.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPipelineAutomationTemplatesGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string TemplateId = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPipelineAutomationTemplatesGet(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPipelineAutomationTemplatesGet()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pipeline", "automation", "templates", "get");
        cmd = cmd.AddNotEmptyArgs(TemplateId.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show one Pipeline Automation pipeline template.", ShortName, "pipeline", "automation", "templates", "get", TemplateId.ToArg());
}

/// <summary>
/// View and manage the external components Unity installs for you.
/// <p>
/// View and manage the external components Unity installs for you.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Versions">Probe each installed component for its version. Costs one subprocess per component.</param>
/// <param name="Refresh">Check the registry for a fresh document instead of using the cached one.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPlugin(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Versions = null,
    bool? Refresh = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPlugin(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPlugin()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("plugin");
        cmd = cmd.AddBooleanArgs(
            ("--versions", Versions),
            ("--refresh", Refresh)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("View and manage the external components Unity installs for you.", ShortName, "plugin");
}

/// <summary>
/// Show the release notes for a tool.
/// <p>
/// Show the release notes for a tool.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Version">Template version (e.g. 1.0.0)</param>
/// <param name="Id">Which tool to act on. Run unity plugins to see the IDs.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPluginChangelog(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Version = "",
    string Id = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPluginChangelog(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPluginChangelog()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("plugin", "changelog");
        cmd = cmd.AddArgs(Version.ToArgs("--version", ""));
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show the release notes for a tool.", ShortName, "plugin", "changelog", Id.ToArg());
}

/// <summary>
/// Download and install a managed tool.
/// <p>
/// Download and install a managed tool.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Offline">Skip the registry refresh and resolve only from the cached or built-in document.</param>
/// <param name="AcceptEula">Accept all module license agreements automatically.</param>
/// <param name="Local">Write project-local config (for clients that support it, e.g. cursor, vscode)</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Id">Which tool to act on. Run unity plugins to see the IDs.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPluginInstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Offline = null,
    bool? AcceptEula = null,
    bool? Local = null,
    bool? DryRun = null,
    string Id = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPluginInstall(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPluginInstall()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("plugin", "install");
        cmd = cmd.AddBooleanArgs(
            ("--offline", Offline),
            ("--accept-eula", AcceptEula),
            ("--local", Local),
            ("--dry-run", DryRun)
        );
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Download and install a managed tool.", ShortName, "plugin", "install", Id.ToArg());
}

/// <summary>
/// Remove the copy the Unity CLI installed.
/// <p>
/// Remove the copy the Unity CLI installed.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Id">Which tool to act on. Run unity plugins to see the IDs.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPluginRemove(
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
    public UnityPluginRemove(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPluginRemove()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("plugin", "remove");
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove the copy the Unity CLI installed.", ShortName, "plugin", "remove", Id.ToArg());
}

/// <summary>
/// Re-install a managed tool when its pinned build changed.
/// <p>
/// Re-install a managed tool when its pinned build changed.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="Offline">Skip the registry refresh and resolve only from the cached or built-in document.</param>
/// <param name="Changelog">Show release notes for the target version and exit.</param>
/// <param name="AcceptEula">Accept all module license agreements automatically.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Id">Which tool to upgrade. Defaults to every installed one.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityPluginUpgrade(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Force = null,
    bool? Offline = null,
    bool? Changelog = null,
    bool? AcceptEula = null,
    bool? DryRun = null,
    string Id = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityPluginUpgrade(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityPluginUpgrade()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("plugin", "upgrade");
        cmd = cmd.AddBooleanArgs(
            ("--force", Force),
            ("--offline", Offline),
            ("--changelog", Changelog),
            ("--accept-eula", AcceptEula),
            ("--dry-run", DryRun)
        );
        cmd = cmd.AddNotEmptyArgs(Id.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Re-install a managed tool when its pinned build changed.", ShortName, "plugin", "upgrade", Id.ToArg());
}

/// <summary>
/// Create, open, upgrade, and link local Unity projects.
/// <p>
/// Create, open, upgrade, and link local Unity projects (Unity Cloud, GitHub/GitLab)
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Long">Show all columns (name, path, version, modified, cloud, pipeline)</param>
/// <param name="EditorVersion">Show editor version column.</param>
/// <param name="Modified">Show last-modified column.</param>
/// <param name="Cloud">Upgrading to Unity 6.7 or later: link the project to a new Unity Cloud project.</param>
/// <param name="Pipeline">Show render pipeline column.</param>
/// <param name="Vcs">Show VCS provider and repository column.</param>
/// <param name="All">Add all available modules.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="Watch">Watch for project list changes and refresh output (Ctrl-C to stop)</param>
/// <param name="Pattern">Optional glob filter on project title or path (case-insensitive)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjects(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Long = null,
    bool? EditorVersion = null,
    bool? Modified = null,
    bool? Cloud = null,
    bool? Pipeline = null,
    bool? Vcs = null,
    bool? All = null,
    string Limit = "",
    bool? Watch = null,
    string Pattern = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjects(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjects()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects");
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddBooleanArgs(
            ("--long", Long),
            ("--editor-version", EditorVersion),
            ("--modified", Modified),
            ("--cloud", Cloud),
            ("--pipeline", Pipeline),
            ("--vcs", Vcs),
            ("--all", All),
            ("--watch", Watch)
        );
        cmd = cmd.AddNotEmptyArgs(Pattern.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create, open, upgrade, and link local Unity projects.", ShortName, "projects", Pattern.ToArg());
}

/// <summary>
/// Register existing Unity project folders in the Hub registry.
/// <p>
/// Register existing Unity project folders in the Hub registry.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Paths">One or more Unity project directory paths.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Paths,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsAdd(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsAdd()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "add");
        cmd = cmd.AddNotEmptyArgs(Paths.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Register existing Unity project folders in the Hub registry.", ShortName, "projects", "add", string.Join(" ", Paths));
}

/// <summary>
/// Delete a project's regenerable cache folders.
/// <p>
/// Delete a project's regenerable cache folders (Library, Temp, Logs, тАж) to reclaim disk space.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="Project">Path or name of a Unity project (defaults to current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsClean(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? DryRun = null,
    bool? Yes = null,
    bool? Force = null,
    string Project = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsClean(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsClean()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "clean");
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--yes", Yes),
            ("--force", Force)
        );
        cmd = cmd.AddNotEmptyArgs(Project.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a project's regenerable cache folders.", ShortName, "projects", "clean", Project.ToArg());
}

/// <summary>
/// Remove projects from the Hub registry.
/// <p>
/// Remove projects from the Hub registry (does not delete files on disk)
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Paths">One or more Hub-registered project directory paths.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsRemove(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Paths,
    bool? Force = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsRemove(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsRemove()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "remove");
        cmd = cmd.AddBooleanArgs(
            ("--force", Force)
        );
        cmd = cmd.AddNotEmptyArgs(Paths.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove projects from the Hub registry.", ShortName, "projects", "remove", string.Join(" ", Paths));
}

/// <summary>
/// Show details for a local Unity project.
/// <p>
/// Show details for a local Unity project. Defaults to the current directory; pass a path or a name registered with the Hub.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="PathOrName">Project path or name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsInfo(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string PathOrName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsInfo(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsInfo()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "info");
        cmd = cmd.AddNotEmptyArgs(PathOrName.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show details for a local Unity project.", ShortName, "projects", "info", PathOrName.ToArg());
}

/// <summary>
/// Create a new Unity project and register it in the Hub.
/// <p>
/// Create a new Unity project and register it in the Hub.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Module">Module IDs to install alongside editor.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="OutputDir">The exact directory to clone into, not a parent; defaults to a folder named after the repository in the default projects folder.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="Template">Template package ID, or 2d or 3d for the version's URP template (default: 3d)</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="InstallEditor">Install the Editor version if it isn't installed, then create the project.</param>
/// <param name="AcceptEula">Accept all module license agreements automatically.</param>
/// <param name="Open">Open the project in the Editor after creation.</param>
/// <param name="Bare">Create the project from the template alone, without the default project scaffolding.</param>
/// <param name="Cloud">Upgrading to Unity 6.7 or later: link the project to a new Unity Cloud project.</param>
/// <param name="NoCloud">Don't link the project to Unity Cloud (by default, a signed-in run links it to a new cloud project, asking first on a terminal)</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="Coppa">COPPA status to declare when a new Unity Cloud project is created: not_compliant (default), compliant, or unspecified. An existing project keeps its own setting.</param>
/// <param name="Vcs">Create and link a git repository: github, gitlab, or a self-hosted host (created through gh, glab, or tea when installed and signed in)</param>
/// <param name="GitNamespace">GitHub organization or GitLab group for the repository; defaults to the authenticated user.</param>
/// <param name="GitRepo">Name for the remote repository; defaults to the project folder name.</param>
/// <param name="GitVisibility">Repository visibility: private, public, or internal (default private)</param>
/// <param name="GitDefaultBranch">Default branch name for a new repository (default main)</param>
/// <param name="GitRemoteProtocol">Transport for the new remote: https or ssh (default https)</param>
/// <param name="GitDescription">Description for a new repository.</param>
/// <param name="GitToken">Personal access token; overrides your Git credential manager (prefer --git-token-from-stdin in CI)</param>
/// <param name="GitTokenFromStdin">Read the personal access token from stdin (CI-safe)</param>
/// <param name="NoInitialCommit">Skip the automatic initial commit and push.</param>
/// <param name="GitLfs">Initialize Git LFS before the first commit (new repositories only)</param>
/// <param name="VcsRegion">UVCS region for the organization's subscription (first use only).</param>
/// <param name="Name">Project folder name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Module,
    string OutputDir = "",
    string EditorVersion = "",
    string Template = "",
    string Architecture = "",
    bool? InstallEditor = null,
    bool? AcceptEula = null,
    bool? Open = null,
    bool? Bare = null,
    bool? Cloud = null,
    bool? NoCloud = null,
    string CloudOrg = "",
    string CloudProject = "",
    string Coppa = "",
    string Vcs = "",
    string GitNamespace = "",
    string GitRepo = "",
    string GitVisibility = "",
    string GitDefaultBranch = "",
    string GitRemoteProtocol = "",
    string GitDescription = "",
    string GitToken = "",
    bool? GitTokenFromStdin = null,
    bool? NoInitialCommit = null,
    bool? GitLfs = null,
    string VcsRegion = "",
    string Name = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsCreate(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsCreate()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "create");
        cmd = cmd.AddArgs(Module.ToArgs("--module", ""));
        cmd = cmd.AddArgs(OutputDir.ToArgs("--output-dir", ""));
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(Template.ToArgs("--template", ""));
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(Coppa.ToArgs("--coppa", ""));
        cmd = cmd.AddArgs(Vcs.ToArgs("--vcs", ""));
        cmd = cmd.AddArgs(GitNamespace.ToArgs("--git-namespace", ""));
        cmd = cmd.AddArgs(GitRepo.ToArgs("--git-repo", ""));
        cmd = cmd.AddArgs(GitVisibility.ToArgs("--git-visibility", ""));
        cmd = cmd.AddArgs(GitDefaultBranch.ToArgs("--git-default-branch", ""));
        cmd = cmd.AddArgs(GitRemoteProtocol.ToArgs("--git-remote-protocol", ""));
        cmd = cmd.AddArgs(GitDescription.ToArgs("--git-description", ""));
        cmd = cmd.AddArgs(GitToken.ToArgs("--git-token", ""));
        cmd = cmd.AddArgs(VcsRegion.ToArgs("--vcs-region", ""));
        cmd = cmd.AddBooleanArgs(
            ("--install-editor", InstallEditor),
            ("--accept-eula", AcceptEula),
            ("--open", Open),
            ("--bare", Bare),
            ("--cloud", Cloud),
            ("--no-cloud", NoCloud),
            ("--git-token-from-stdin", GitTokenFromStdin),
            ("--no-initial-commit", NoInitialCommit),
            ("--git-lfs", GitLfs)
        );
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new Unity project and register it in the Hub.", ShortName, "projects", "create", Name.ToArg());
}

/// <summary>
/// Run a command in every registered project that matches the filters.
/// <p>
/// Run a command in every registered project that matches the filters.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Command">The command to run in each project, after <c>--</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Filter">Run only tests whose names match this filter.</param>
/// <param name="Parallel">How many projects to run at once (default: 1)</param>
/// <param name="ContinueOnError">Keep going after a project fails instead of stopping the run.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsExec(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Command,
    string Filter = "",
    string Parallel = "",
    bool? ContinueOnError = null,
    bool? DryRun = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsExec(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsExec()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "exec");
        cmd = cmd.AddArgs(Filter.ToArgs("--filter", ""));
        cmd = cmd.AddArgs(Parallel.ToArgs("--parallel", ""));
        cmd = cmd.AddBooleanArgs(
            ("--continue-on-error", ContinueOnError),
            ("--dry-run", DryRun)
        );
        if (Command.Any())
        {
            cmd = cmd.AddNotEmptyArgs("--");
            cmd = cmd.AddNotEmptyArgs(Command.ToArray());
        }

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run a command in every registered project that matches the filters.", ShortName, "projects", "exec");
}

/// <summary>
/// Clone a remote repository and register the Unity project it contains.
/// <p>
/// Clone a remote repository and register the Unity project it contains.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Vcs">Create and link a git repository: github, gitlab, or a self-hosted host (created through gh, glab, or tea when installed and signed in)</param>
/// <param name="VcsNamespace">GitHub organization, GitLab group, or Unity Version Control organization.</param>
/// <param name="VcsRepo">Repository name (github/gitlab) or repository identity (uvcs)</param>
/// <param name="Ref">Branch, commit, or changeset to check out (an all-digits UVCS ref is read as a changeset)</param>
/// <param name="OutputDir">The exact directory to clone into, not a parent; defaults to a folder named after the repository in the default projects folder.</param>
/// <param name="Subpath">Subpath of the project to register when the repository holds more than one.</param>
/// <param name="GitToken">Personal access token; overrides your Git credential manager (prefer --git-token-from-stdin in CI)</param>
/// <param name="GitTokenFromStdin">Read the personal access token from stdin (CI-safe)</param>
/// <param name="NoLfs">Skip downloading Git LFS assets; leave pointer files in place.</param>
/// <param name="Url">Git URL to clone (HTTPS or SSH); an alternative to --vcs, --vcs-namespace, and --vcs-repo.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsClone(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Vcs = "",
    string VcsNamespace = "",
    string VcsRepo = "",
    string Ref = "",
    string OutputDir = "",
    string Subpath = "",
    string GitToken = "",
    bool? GitTokenFromStdin = null,
    bool? NoLfs = null,
    string Url = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsClone(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsClone()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "clone");
        cmd = cmd.AddArgs(Vcs.ToArgs("--vcs", ""));
        cmd = cmd.AddArgs(VcsNamespace.ToArgs("--vcs-namespace", ""));
        cmd = cmd.AddArgs(VcsRepo.ToArgs("--vcs-repo", ""));
        cmd = cmd.AddArgs(Ref.ToArgs("--ref", ""));
        cmd = cmd.AddArgs(OutputDir.ToArgs("--output-dir", ""));
        cmd = cmd.AddArgs(Subpath.ToArgs("--subpath", ""));
        cmd = cmd.AddArgs(GitToken.ToArgs("--git-token", ""));
        cmd = cmd.AddBooleanArgs(
            ("--git-token-from-stdin", GitTokenFromStdin),
            ("--no-lfs", NoLfs)
        );
        cmd = cmd.AddNotEmptyArgs(Url.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Clone a remote repository and register the Unity project it contains.", ShortName, "projects", "clone", Url.ToArg());
}

/// <summary>
/// Link or connect a local project to Unity Cloud.
/// <p>
/// Link or connect a local project to Unity Cloud (uses --cloud-project, UNITY_CLOUD_PROJECT or the saved default project, and creates a Unity Cloud project only when none is set)
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="Coppa">COPPA status to declare when a new Unity Cloud project is created: not_compliant (default), compliant, or unspecified. An existing project keeps its own setting.</param>
/// <param name="Replace">Replace the project's current Unity Cloud link instead of refusing, in ProjectSettings.asset and the Hub's project list. The project comes from --cloud-project, UNITY_CLOUD_PROJECT or the saved default; never creates one.</param>
/// <param name="Path">Path to the local project to link.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsLinkCloud(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string CloudOrg = "",
    string CloudProject = "",
    string Coppa = "",
    bool? Replace = null,
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsLinkCloud(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsLinkCloud()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "link", "cloud");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(Coppa.ToArgs("--coppa", ""));
        cmd = cmd.AddBooleanArgs(
            ("--replace", Replace)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Link or connect a local project to Unity Cloud.", ShortName, "projects", "link", "cloud", Path.ToArg());
}

/// <summary>
/// Publish a local project to a new GitHub or GitLab repository, or adopt one it already has.
/// <p>
/// Publish a local project to a new GitHub or GitLab repository, or adopt one it already has.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Vcs">Create and link a git repository: github, gitlab, or a self-hosted host (created through gh, glab, or tea when installed and signed in)</param>
/// <param name="GitNamespace">GitHub organization or GitLab group for the repository; defaults to the authenticated user.</param>
/// <param name="GitRepo">Name for the remote repository; defaults to the project folder name.</param>
/// <param name="GitVisibility">Repository visibility: private, public, or internal (default private)</param>
/// <param name="GitDefaultBranch">Default branch name for a new repository (default main)</param>
/// <param name="GitRemoteProtocol">Transport for the new remote: https or ssh (default https)</param>
/// <param name="GitDescription">Description for a new repository.</param>
/// <param name="GitToken">Personal access token; overrides your Git credential manager (prefer --git-token-from-stdin in CI)</param>
/// <param name="GitTokenFromStdin">Read the personal access token from stdin (CI-safe)</param>
/// <param name="NoInitialCommit">Skip the automatic initial commit and push.</param>
/// <param name="GitLfs">Initialize Git LFS before the first commit (new repositories only)</param>
/// <param name="VcsRegion">UVCS region for the organization's subscription (first use only).</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Rollback">Undo a half-finished link instead of resuming it.</param>
/// <param name="DeleteRemote">With --rollback, also delete the remote repository when it has no commits.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="Coppa">COPPA status to declare when a new Unity Cloud project is created: not_compliant (default), compliant, or unspecified. An existing project keeps its own setting.</param>
/// <param name="Path">Path to the local project to link (defaults to the current directory)</param>
/// <param name="Url">URL of an existing remote repository to link to, instead of creating one.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsLinkVcs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Vcs = "",
    string GitNamespace = "",
    string GitRepo = "",
    string GitVisibility = "",
    string GitDefaultBranch = "",
    string GitRemoteProtocol = "",
    string GitDescription = "",
    string GitToken = "",
    bool? GitTokenFromStdin = null,
    bool? NoInitialCommit = null,
    bool? GitLfs = null,
    string VcsRegion = "",
    bool? DryRun = null,
    bool? Rollback = null,
    bool? DeleteRemote = null,
    bool? Yes = null,
    string CloudOrg = "",
    string CloudProject = "",
    string Coppa = "",
    string Path = "",
    string Url = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsLinkVcs(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsLinkVcs()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "link", "vcs");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Vcs.ToArgs("--vcs", ""));
        cmd = cmd.AddArgs(GitNamespace.ToArgs("--git-namespace", ""));
        cmd = cmd.AddArgs(GitRepo.ToArgs("--git-repo", ""));
        cmd = cmd.AddArgs(GitVisibility.ToArgs("--git-visibility", ""));
        cmd = cmd.AddArgs(GitDefaultBranch.ToArgs("--git-default-branch", ""));
        cmd = cmd.AddArgs(GitRemoteProtocol.ToArgs("--git-remote-protocol", ""));
        cmd = cmd.AddArgs(GitDescription.ToArgs("--git-description", ""));
        cmd = cmd.AddArgs(GitToken.ToArgs("--git-token", ""));
        cmd = cmd.AddArgs(VcsRegion.ToArgs("--vcs-region", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(Coppa.ToArgs("--coppa", ""));
        cmd = cmd.AddBooleanArgs(
            ("--git-token-from-stdin", GitTokenFromStdin),
            ("--no-initial-commit", NoInitialCommit),
            ("--git-lfs", GitLfs),
            ("--dry-run", DryRun),
            ("--rollback", Rollback),
            ("--delete-remote", DeleteRemote),
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());
        cmd = cmd.AddNotEmptyArgs(Url.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Publish a local project to a new GitHub or GitLab repository, or adopt one it already has.", ShortName, "projects", "link", "vcs", Path.ToArg(), Url.ToArg());
}

/// <summary>
/// Open a Unity project by name, fuzzy title match, or path.
/// <p>
/// Open a Unity project by name, fuzzy title match, or path.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="EditorPath">Path to a specific editor binary.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="BuildTarget">The build target the build belongs to (required)</param>
/// <param name="BuildTargetGroup">Pass -buildTargetGroup to Unity.</param>
/// <param name="EditorArgs">Extra arguments passed to Unity.</param>
/// <param name="Wait">Wait for the Editor to exit instead of returning right away.</param>
/// <param name="AcceptUpgrades">Skip the upgrade dialogs (-skipUpgradeDialogs): upgrade the project to this Editor version and let Unity rewrite scripts that use obsolete APIs, with no prompt. To upgrade deliberately, or to move a project onto Unity 6.7 or later, use unity projects upgrade.</param>
/// <param name="Batchmode">Start the Editor in batch mode (-batchmode), with no window. It keeps running until you stop it with unity close.</param>
/// <param name="UntilReady">Wait until the Editor is ready for commands, and fail if a dialog stops it.</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="Pattern">Project name, fuzzy title pattern, glob, or path (defaults to current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsOpen(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string EditorVersion = "",
    string EditorPath = "",
    string Architecture = "",
    string BuildTarget = "",
    string BuildTargetGroup = "",
    string EditorArgs = "",
    bool? Wait = null,
    bool? AcceptUpgrades = null,
    bool? Batchmode = null,
    bool? UntilReady = null,
    string Timeout = "",
    string Pattern = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsOpen(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsOpen()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "open");
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(EditorPath.ToArgs("--editor-path", ""));
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddArgs(BuildTarget.ToArgs("--build-target", ""));
        cmd = cmd.AddArgs(BuildTargetGroup.ToArgs("--build-target-group", ""));
        cmd = cmd.AddArgs(EditorArgs.ToArgs("--args", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddBooleanArgs(
            ("--wait", Wait),
            ("--accept-upgrades", AcceptUpgrades),
            ("--batchmode", Batchmode),
            ("--until-ready", UntilReady)
        );
        cmd = cmd.AddNotEmptyArgs(Pattern.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Open a Unity project by name, fuzzy title match, or path.", ShortName, "projects", "open", Pattern.ToArg());
}

/// <summary>
/// Pin (favorite) one or more projects by name or path pattern.
/// <p>
/// Pin (favorite) one or more projects by name or path pattern.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Pattern">Glob filter on project title or path тАФ pins all matching projects.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsPin(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Pattern = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsPin(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsPin()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "pin");
        cmd = cmd.AddNotEmptyArgs(Pattern.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Pin (favorite) one or more projects by name or path pattern.", ShortName, "projects", "pin", Pattern.ToArg());
}

/// <summary>
/// Unpin (unfavorite) one or more projects by name or path pattern.
/// <p>
/// Unpin (unfavorite) one or more projects by name or path pattern.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Pattern">Glob filter on project title or path тАФ unpins all matching projects.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsUnpin(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Pattern = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsUnpin(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsUnpin()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "unpin");
        cmd = cmd.AddNotEmptyArgs(Pattern.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Unpin (unfavorite) one or more projects by name or path pattern.", ShortName, "projects", "unpin", Pattern.ToArg());
}

/// <summary>
/// Assert that the required editor version is installed, installing it if necessary.
/// <p>
/// Assert that the required editor version is installed, installing it if necessary.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="NoWait">Fail at once instead of waiting when another install (from the Hub or the CLI) is running.</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="PathOrName">Path or name of a Unity project (defaults to current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsRequire(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    bool? NoWait = null,
    string Timeout = "",
    string PathOrName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsRequire(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsRequire()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "require");
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes),
            ("--no-wait", NoWait)
        );
        cmd = cmd.AddNotEmptyArgs(PathOrName.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Assert that the required editor version is installed, installing it if necessary.", ShortName, "projects", "require", PathOrName.ToArg());
}

/// <summary>
/// Group registered projects by required editor version, and flag missing installs and non-LTS streams.
/// <p>
/// Group registered projects by required editor version, and flag missing installs and non-LTS streams.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsReport(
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
    public UnityProjectsReport(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsReport()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "report");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Group registered projects by required editor version, and flag missing installs and non-LTS streams.", ShortName, "projects", "report");
}

/// <summary>
/// Report a project's disk usage by folder, or summarize every registered project.
/// <p>
/// Report a project's disk usage by folder, or summarize every registered project.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Add all available modules.</param>
/// <param name="Project">Path or name of a Unity project (defaults to current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsSize(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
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
    public UnityProjectsSize(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsSize()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "size");
        cmd = cmd.AddBooleanArgs(
            ("--all", All)
        );
        cmd = cmd.AddNotEmptyArgs(Project.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Report a project's disk usage by folder, or summarize every registered project.", ShortName, "projects", "size", Project.ToArg());
}

/// <summary>
/// Check a project for integrity problems that break a build, without launching the Editor.
/// <p>
/// Check a project for integrity problems that break a build, without launching the Editor.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Strict">Fail when compilation reports warnings.</param>
/// <param name="Check">Run only these checks, comma-separated. Choices: META_MISSING, META_ORPHAN, GUID_DUPLICATE, CONFLICT_MARKERS, MANIFEST_INVALID, EDITOR_VERSION_DRIFT.</param>
/// <param name="ExpectEditor">Editor version this project is expected to target, for the drift check.</param>
/// <param name="Project">Path or name of a Unity project (defaults to current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsVerify(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Strict = null,
    string Check = "",
    string ExpectEditor = "",
    string Project = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsVerify(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsVerify()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "verify");
        cmd = cmd.AddArgs(Check.ToArgs("--check", ""));
        cmd = cmd.AddArgs(ExpectEditor.ToArgs("--expect-editor", ""));
        cmd = cmd.AddBooleanArgs(
            ("--strict", Strict)
        );
        cmd = cmd.AddNotEmptyArgs(Project.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Check a project for integrity problems that break a build, without launching the Editor.", ShortName, "projects", "verify", Project.ToArg());
}

/// <summary>
/// Disable Unity Cloud for a local project.
/// <p>
/// Disable Unity Cloud for a local project.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="CascadeVcs">Also remove the Unity Version Control workspace bound to this project.</param>
/// <param name="UnlinkWorkspace">Confirm cascade removal of a UVCS workspace that contains other projects (workspace-wide).</param>
/// <param name="Path">Path to the local project to unlink.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsUnlinkCloud(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    bool? CascadeVcs = null,
    bool? UnlinkWorkspace = null,
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsUnlinkCloud(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsUnlinkCloud()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "unlink", "cloud");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--cascade-vcs", CascadeVcs),
            ("--unlink-workspace", UnlinkWorkspace)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Disable Unity Cloud for a local project.", ShortName, "projects", "unlink", "cloud", Path.ToArg());
}

/// <summary>
/// Remove all git remotes from a local project, including any you added yourself such as upstream.
/// <p>
/// Remove all git remotes from a local project, including any you added yourself such as upstream (the remote repositories themselves are not deleted)
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="UnlinkWorkspace">Confirm cascade removal of a UVCS workspace that contains other projects (workspace-wide).</param>
/// <param name="Path">Path to the local project to unlink (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsUnlinkVcs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    bool? UnlinkWorkspace = null,
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsUnlinkVcs(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsUnlinkVcs()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "unlink", "vcs");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--unlink-workspace", UnlinkWorkspace)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove all git remotes from a local project, including any you added yourself such as upstream.", ShortName, "projects", "unlink", "vcs", Path.ToArg());
}

/// <summary>
/// Upgrade a Unity project to a different editor version.
/// <p>
/// Upgrade a Unity project to a different editor version.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="To">Revision to end the summary at (default: the commit you have checked out)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Wait">Wait for the Editor to exit instead of returning right away.</param>
/// <param name="Cloud">Upgrading to Unity 6.7 or later: link the project to a new Unity Cloud project.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="NoCloud">Don't link the project to Unity Cloud (by default, a signed-in run links it to a new cloud project, asking first on a terminal)</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="Coppa">COPPA status to declare when a new Unity Cloud project is created: not_compliant (default), compliant, or unspecified. An existing project keeps its own setting.</param>
/// <param name="PathOrName">Project path or name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsUpgrade(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string To = "",
    bool? Yes = null,
    bool? Wait = null,
    bool? Cloud = null,
    string CloudProject = "",
    bool? NoCloud = null,
    string CloudOrg = "",
    string Coppa = "",
    string PathOrName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsUpgrade(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsUpgrade()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "upgrade");
        cmd = cmd.AddArgs(To.ToArgs("--to", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(Coppa.ToArgs("--coppa", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes),
            ("--wait", Wait),
            ("--cloud", Cloud),
            ("--no-cloud", NoCloud)
        );
        cmd = cmd.AddNotEmptyArgs(PathOrName.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Upgrade a Unity project to a different editor version.", ShortName, "projects", "upgrade", PathOrName.ToArg());
}

/// <summary>
/// Export the Hub project list to a JSON file.
/// <p>
/// Export the Hub project list to a JSON file.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Output">Output path for the build. Forwarded as -buildOutput with --execute-method (your method is responsible for honoring it); otherwise the built-in build's destination, and required.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsExport(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Output = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsExport(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsExport()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "export");
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Export the Hub project list to a JSON file.", ShortName, "projects", "export");
}

/// <summary>
/// Import a Hub project list from a previously exported JSON file.
/// <p>
/// Import a Hub project list from a previously exported JSON file.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Input">An input for the job, as key=value. Repeat it for more inputs.</param>
/// <param name="File">JSON export file from 'unity projects export' (reads from stdin if omitted)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsImport(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Input = "",
    string File = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsImport(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsImport()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "import");
        cmd = cmd.AddArgs(Input.ToArgs("--input", ""));
        cmd = cmd.AddNotEmptyArgs(File.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Import a Hub project list from a previously exported JSON file.", ShortName, "projects", "import", File.ToArg());
}

/// <summary>
/// Close the Unity editor that has a project open.
/// <p>
/// Close the Unity editor that has a project open (exits without saving)
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="IfSaved">Close only when the editor has no unsaved scenes; can't be combined with --force.</param>
/// <param name="Project">Project path or name of the editor to close.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsClose(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Timeout = "",
    bool? Force = null,
    bool? IfSaved = null,
    string Project = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsClose(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsClose()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "close");
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force),
            ("--if-saved", IfSaved)
        );
        cmd = cmd.AddNotEmptyArgs(Project.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Close the Unity editor that has a project open.", ShortName, "projects", "close", Project.ToArg());
}

/// <summary>
/// Open Project Auditor in the project's running Editor, ready for you to run an analysis.
/// <p>
/// Open Project Auditor in the project's running Editor, ready for you to run an analysis.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Workflow">Project Auditor page to open the window on.</param>
/// <param name="Report">Saved Project Auditor report (.projectauditor) to open.</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityProjectsAudit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Workflow = "",
    string Report = "",
    string Timeout = "",
    string ProjectPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityProjectsAudit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityProjectsAudit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("projects", "audit");
        cmd = cmd.AddArgs(Workflow.ToArgs("--workflow", ""));
        cmd = cmd.AddArgs(Report.ToArgs("--report", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Open Project Auditor in the project's running Editor, ready for you to run an analysis.", ShortName, "projects", "audit");
}

/// <summary>
/// Execute commands on connected Unity Editor instances, or list available commands.
/// <p>
/// Execute commands on connected Unity Editor instances, or list available commands.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="EditorArgs">Arguments for the command.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Runtime">Connect to a Unity Player runtime instance (search by process name)</param>
/// <param name="RuntimePath">Connect to a Unity Player by path to port file.</param>
/// <param name="Port">Connect to the Unity Editor whose Pipeline server listens on this port.</param>
/// <param name="Pid">Connect to the Unity Editor with this process ID.</param>
/// <param name="Instance">Connect to the Multiplayer Play Mode instance with this name or virtual player ID.</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="Detach">Submit as a detached job and print its job ID immediately.</param>
/// <param name="ResultOnly">Print only the pipeline command's result as JSON, without the command/parameters/target envelope.</param>
/// <param name="Detail">Listing: detail level, compact | full (default: full)</param>
/// <param name="Query">Search the built-in commands, plugins and Pipeline commands of the connected Editor for a term; with another listing option, filter the Editor listing by substring on name, description, or tag.</param>
/// <param name="Tags">Listing: list the available tags instead of the commands.</param>
/// <param name="ObsoleteCommandNames">Listing: list the obsolete command names and the names that replaced them.</param>
/// <param name="Tag">Listing: filter to a tag subtree (e.g. assets or assets/import)</param>
/// <param name="GroupBy">Listing: group results, flat | package | tag | group.</param>
/// <param name="Sort">Sort order: Ascending or Descending (default Ascending)</param>
/// <param name="Order">Listing: sort direction, asc | desc (default: asc)</param>
/// <param name="Offset">Single-page offset. Supplying --offset or --limit switches off the default drain-all behavior.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="Command">Command to execute on Unity Editor (omit to list available commands)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCommand(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> EditorArgs,
    string ProjectPath = "",
    string Runtime = "",
    string RuntimePath = "",
    string Port = "",
    string Pid = "",
    string Instance = "",
    string Timeout = "",
    bool? Detach = null,
    bool? ResultOnly = null,
    string Detail = "",
    string Query = "",
    bool? Tags = null,
    bool? ObsoleteCommandNames = null,
    string Tag = "",
    string GroupBy = "",
    string Sort = "",
    string Order = "",
    string Offset = "",
    string Limit = "",
    string Command = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCommand(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCommand()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("command");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Runtime.ToArgs("--runtime", ""));
        cmd = cmd.AddArgs(RuntimePath.ToArgs("--runtime-path", ""));
        cmd = cmd.AddArgs(Port.ToArgs("--port", ""));
        cmd = cmd.AddArgs(Pid.ToArgs("--pid", ""));
        cmd = cmd.AddArgs(Instance.ToArgs("--instance", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(Detail.ToArgs("--detail", ""));
        cmd = cmd.AddArgs(Query.ToArgs("--query", ""));
        cmd = cmd.AddArgs(Tag.ToArgs("--tag", ""));
        cmd = cmd.AddArgs(GroupBy.ToArgs("--group-by", ""));
        cmd = cmd.AddArgs(Sort.ToArgs("--sort", ""));
        cmd = cmd.AddArgs(Order.ToArgs("--order", ""));
        cmd = cmd.AddArgs(Offset.ToArgs("--offset", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddBooleanArgs(
            ("--detach", Detach),
            ("--result-only", ResultOnly),
            ("--tags", Tags),
            ("--obsolete-command-names", ObsoleteCommandNames)
        );
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());
        cmd = cmd.AddNotEmptyArgs(EditorArgs.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Execute commands on connected Unity Editor instances, or list available commands.", ShortName, "command", Command.ToArg(), string.Join(" ", EditorArgs));
}

/// <summary>
/// List every command and subcommand as a machine-readable manifest.
/// <p>
/// List every command and subcommand as a machine-readable manifest.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Grep">Search command names, descriptions, and options, the plugin catalog (installed or not), and the Pipeline commands of the connected Editor, for a case-insensitive term or regular expression.</param>
/// <param name="IncludeEditor">Also list the commands of the connected Unity Editor, marked as coming from the Editor (waits up to 3 seconds for it)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityCommands(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Grep = "",
    bool? IncludeEditor = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityCommands(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityCommands()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("commands");
        cmd = cmd.AddArgs(Grep.ToArgs("--grep", ""));
        cmd = cmd.AddBooleanArgs(
            ("--include-editor", IncludeEditor)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List every command and subcommand as a machine-readable manifest.", ShortName, "commands");
}

/// <summary>
/// Browse, inspect, create, edit, and delete Unity project templates.
/// <p>
/// Browse, inspect, create, edit, and delete Unity project templates.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="Installed">Show only locally installed templates.</param>
/// <param name="Type">The kind of repository. plastic is Unity Version Control, and uses your Unity sign-in.</param>
/// <param name="Custom">Show only user-generated (custom) templates.</param>
/// <param name="Brief">Emit the trimmed table columns for JSON output.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityTemplates(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string EditorVersion = "",
    bool? Installed = null,
    string Type = "",
    bool? Custom = null,
    bool? Brief = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityTemplates(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityTemplates()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("templates");
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(Type.ToArgs("--type", ""));
        cmd = cmd.AddBooleanArgs(
            ("--installed", Installed),
            ("--custom", Custom),
            ("--brief", Brief)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Browse, inspect, create, edit, and delete Unity project templates.", ShortName, "templates");
}

/// <summary>
/// Show detailed information about a Unity project template.
/// <p>
/// Show detailed information about a Unity project template.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="Name">Template package name (e.g. com.unity.template.3d)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityTemplatesInfo(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string EditorVersion = "",
    string Name = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityTemplatesInfo(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityTemplatesInfo()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("templates", "info");
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show detailed information about a Unity project template.", ShortName, "templates", "info", Name.ToArg());
}

/// <summary>
/// Create a custom template from an existing Unity project.
/// <p>
/// Create a custom template from an existing Unity project.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Name">Template package name (e.g. com.myorg.template.mytemplate)</param>
/// <param name="DisplayName">Human-readable template name (e.g. "My Template")</param>
/// <param name="Description">Short description of the template.</param>
/// <param name="Version">Template version (e.g. 1.0.0)</param>
/// <param name="OutputDir">The exact directory to clone into, not a parent; defaults to a folder named after the repository in the default projects folder.</param>
/// <param name="KeepEmbeddedPackages">Keep embedded packages in the template archive.</param>
/// <param name="KeepProjectSettings">Keep project settings in the template archive.</param>
/// <param name="Overwrite">Replace an existing template archive without error.</param>
/// <param name="ProjectPath">Path to the Unity project to package as a template.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityTemplatesCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Name = "",
    string DisplayName = "",
    string Description = "",
    string Version = "",
    string OutputDir = "",
    bool? KeepEmbeddedPackages = null,
    bool? KeepProjectSettings = null,
    bool? Overwrite = null,
    string ProjectPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityTemplatesCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityTemplatesCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("templates", "create");
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(DisplayName.ToArgs("--display-name", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Version.ToArgs("--version", ""));
        cmd = cmd.AddArgs(OutputDir.ToArgs("--output-dir", ""));
        cmd = cmd.AddBooleanArgs(
            ("--keep-embedded-packages", KeepEmbeddedPackages),
            ("--keep-project-settings", KeepProjectSettings),
            ("--overwrite", Overwrite)
        );
        cmd = cmd.AddNotEmptyArgs(ProjectPath.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a custom template from an existing Unity project.", ShortName, "templates", "create", ProjectPath.ToArg());
}

/// <summary>
/// Pack a Unity project into a portable template archive.
/// <p>
/// Pack a Unity project into a portable template archive.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Output">Output path for the build. Forwarded as -buildOutput with --execute-method (your method is responsible for honoring it); otherwise the built-in build's destination, and required.</param>
/// <param name="Name">Template package name (e.g. com.myorg.template.mytemplate)</param>
/// <param name="DisplayName">Human-readable template name (e.g. "My Template")</param>
/// <param name="Description">Short description of the template.</param>
/// <param name="Version">Template version (e.g. 1.0.0)</param>
/// <param name="KeepEmbeddedPackages">Keep embedded packages in the template archive.</param>
/// <param name="KeepProjectSettings">Keep project settings in the template archive.</param>
/// <param name="Overwrite">Replace an existing template archive without error.</param>
/// <param name="ProjectPath">Path to the Unity project to pack as a template.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityTemplatesPack(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Output = "",
    string Name = "",
    string DisplayName = "",
    string Description = "",
    string Version = "",
    bool? KeepEmbeddedPackages = null,
    bool? KeepProjectSettings = null,
    bool? Overwrite = null,
    string ProjectPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityTemplatesPack(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityTemplatesPack()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("templates", "pack");
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(DisplayName.ToArgs("--display-name", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Version.ToArgs("--version", ""));
        cmd = cmd.AddBooleanArgs(
            ("--keep-embedded-packages", KeepEmbeddedPackages),
            ("--keep-project-settings", KeepProjectSettings),
            ("--overwrite", Overwrite)
        );
        cmd = cmd.AddNotEmptyArgs(ProjectPath.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Pack a Unity project into a portable template archive.", ShortName, "templates", "pack", ProjectPath.ToArg());
}

/// <summary>
/// Delete a user-generated custom template.
/// <p>
/// Delete a user-generated custom template.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Name">Template package name or display name to delete.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityTemplatesDelete(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string EditorVersion = "",
    bool? Yes = null,
    string Name = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityTemplatesDelete(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityTemplatesDelete()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("templates", "delete");
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a user-generated custom template.", ShortName, "templates", "delete", Name.ToArg());
}

/// <summary>
/// Get, set, or reset the default storage path for custom templates.
/// <p>
/// Get, set, or reset the default storage path for custom templates.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Set">Set the display language (e.g. en, fr, de)</param>
/// <param name="Reset">Reset to the Hub default templates path.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityTemplatesLocation(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Set = "",
    bool? Reset = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityTemplatesLocation(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityTemplatesLocation()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("templates", "location");
        cmd = cmd.AddArgs(Set.ToArgs("--set", ""));
        cmd = cmd.AddBooleanArgs(
            ("--reset", Reset)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get, set, or reset the default storage path for custom templates.", ShortName, "templates", "location");
}

/// <summary>
/// Edit a custom.
/// <p>
/// Edit a custom (user-generated) template's metadata.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="DisplayName">Human-readable template name (e.g. "My Template")</param>
/// <param name="Description">Short description of the template.</param>
/// <param name="Version">Template version (e.g. 1.0.0)</param>
/// <param name="PreviewImage">Path to a new preview image for the template.</param>
/// <param name="RemovePreviewImage">Remove the current preview image from the template.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Name">Template package name or display name (e.g. com.myorg.template.mytemplate)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityTemplatesEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string EditorVersion = "",
    string DisplayName = "",
    string Description = "",
    string Version = "",
    string PreviewImage = "",
    bool? RemovePreviewImage = null,
    bool? Yes = null,
    string Name = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityTemplatesEdit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityTemplatesEdit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("templates", "edit");
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(DisplayName.ToArgs("--display-name", ""));
        cmd = cmd.AddArgs(Description.ToArgs("--description", ""));
        cmd = cmd.AddArgs(Version.ToArgs("--version", ""));
        cmd = cmd.AddArgs(PreviewImage.ToArgs("--preview-image", ""));
        cmd = cmd.AddBooleanArgs(
            ("--remove-preview-image", RemovePreviewImage),
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Name.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Edit a custom.", ShortName, "templates", "edit", Name.ToArg());
}

/// <summary>
/// Accept the Unity Editor Software Terms for an installed Editor, so it opens without the terms dialog.
/// <p>
/// Accept the Unity Editor Software Terms for an installed Editor, so it opens without the terms dialog.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Version">Installed Editor version, such as 6000.3.10f1, latest or lts.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityTermsAccept(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Architecture = "",
    bool? Yes = null,
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityTermsAccept(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityTermsAccept()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("terms", "accept");
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Accept the Unity Editor Software Terms for an installed Editor, so it opens without the terms dialog.", ShortName, "terms", "accept", Version.ToArg());
}

/// <summary>
/// Show whether the Unity Editor Software Terms are accepted for each installed Editor.
/// <p>
/// Show whether the Unity Editor Software Terms are accepted for each installed Editor.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="Version">Only this installed Editor version (default: every installed Editor)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityTermsStatus(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Architecture = "",
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityTermsStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityTermsStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("terms", "status");
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show whether the Unity Editor Software Terms are accepted for each installed Editor.", ShortName, "terms", "status", Version.ToArg());
}

/// <summary>
/// Run a project's EditMode/PlayMode tests in the editor and write a results report.
/// <p>
/// Run a project's EditMode/PlayMode tests in the editor and write a results report.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Mode">Test platform to run: EditMode or PlayMode. If omitted, the editor's default test platform runs.</param>
/// <param name="Filter">Run only tests whose names match this filter.</param>
/// <param name="Output">Output path for the build. Forwarded as -buildOutput with --execute-method (your method is responsible for honoring it); otherwise the built-in build's destination, and required.</param>
/// <param name="ReportFormat">Report formats to produce, comma-separated: nunit, junit, or both.</param>
/// <param name="JunitOutput">Path to write the JUnit report to when both report formats are produced.</param>
/// <param name="Shard">Run only one slice of the suite, written as N/M, so parallel CI jobs can split it.</param>
/// <param name="ShardInventory">Path to the results report a full run wrote, whose test list the shards are computed from (default: the unsharded output path)</param>
/// <param name="Retries">Re-run failing tests up to this many extra times (0-10), and report any that pass on a retry as flaky (default: 0)</param>
/// <param name="RerunFailed">Run only the tests that failed in the previous run's results report, instead of the whole suite.</param>
/// <param name="Affected">Run only the tests a change can reach, from the guid impact graph; runs the whole suite when it cannot tell.</param>
/// <param name="AffectedCompare">Run every test, then report what affected-test selection would have skipped and how many of those failed.</param>
/// <param name="Since">Revision to compare against. Its merge base with HEAD is used. Defaults to HEAD, which reports uncommitted work.</param>
/// <param name="Coverage">Collect code coverage (requires the Unity Code Coverage package in the project)</param>
/// <param name="CoverageOutput">Directory to write the coverage report to (default: CodeCoverage)</param>
/// <param name="CoverageOptions">Semicolon-separated options passed through to the Code Coverage package.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="EditorPath">Path to a specific editor binary.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="AllowInstall">Install the project's editor version if it is not already installed.</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="Accelerator">Unity Accelerator endpoint for this invocation. A bare host defaults to port 10080.</param>
/// <param name="NoAccelerator">Ignore any configured Unity Accelerator for this invocation.</param>
/// <param name="Project">Project path or name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityTest(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Mode = "",
    string Filter = "",
    string Output = "",
    string ReportFormat = "",
    string JunitOutput = "",
    string Shard = "",
    string ShardInventory = "",
    string Retries = "",
    bool? RerunFailed = null,
    bool? Affected = null,
    bool? AffectedCompare = null,
    string Since = "",
    bool? Coverage = null,
    string CoverageOutput = "",
    string CoverageOptions = "",
    string EditorVersion = "",
    string EditorPath = "",
    string Architecture = "",
    bool? AllowInstall = null,
    string Timeout = "",
    string Accelerator = "",
    bool? NoAccelerator = null,
    string Project = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityTest(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityTest()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("test");
        cmd = cmd.AddArgs(Mode.ToArgs("--mode", ""));
        cmd = cmd.AddArgs(Filter.ToArgs("--filter", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(ReportFormat.ToArgs("--report-format", ""));
        cmd = cmd.AddArgs(JunitOutput.ToArgs("--junit-output", ""));
        cmd = cmd.AddArgs(Shard.ToArgs("--shard", ""));
        cmd = cmd.AddArgs(ShardInventory.ToArgs("--shard-inventory", ""));
        cmd = cmd.AddArgs(Retries.ToArgs("--retries", ""));
        cmd = cmd.AddArgs(Since.ToArgs("--since", ""));
        cmd = cmd.AddArgs(CoverageOutput.ToArgs("--coverage-output", ""));
        cmd = cmd.AddArgs(CoverageOptions.ToArgs("--coverage-options", ""));
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(EditorPath.ToArgs("--editor-path", ""));
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(Accelerator.ToArgs("--accelerator", ""));
        cmd = cmd.AddBooleanArgs(
            ("--rerun-failed", RerunFailed),
            ("--affected", Affected),
            ("--affected-compare", AffectedCompare),
            ("--coverage", Coverage),
            ("--allow-install", AllowInstall),
            ("--no-accelerator", NoAccelerator)
        );
        cmd = cmd.AddNotEmptyArgs(Project.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run a project's EditMode/PlayMode tests in the editor and write a results report.", ShortName, "test", Project.ToArg());
}

/// <summary>
/// Recompile a running Editor's scripts and report compile errors.
/// <p>
/// Recompile a running Editor's scripts and report compile errors.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="Focus">Bring the Editor to the foreground before compiling.</param>
/// <param name="Strict">Fail when compilation reports warnings.</param>
/// <param name="Path">Path to the Unity project whose Editor recompiles.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityRecompile(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Timeout = "",
    bool? Focus = null,
    bool? Strict = null,
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityRecompile(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityRecompile()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("recompile");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddBooleanArgs(
            ("--focus", Focus),
            ("--strict", Strict)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Recompile a running Editor's scripts and report compile errors.", ShortName, "recompile", Path.ToArg());
}

/// <summary>
/// Open a Unity project with the correct Editor version.
/// <p>
/// Open a Unity project with the correct Editor version.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="EditorPath">Path to a specific editor binary.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="BuildTarget">The build target the build belongs to (required)</param>
/// <param name="BuildTargetGroup">Pass -buildTargetGroup to Unity.</param>
/// <param name="EditorArgs">Extra arguments passed to Unity.</param>
/// <param name="Wait">Wait for the Editor to exit instead of returning right away.</param>
/// <param name="AcceptUpgrades">Skip the upgrade dialogs (-skipUpgradeDialogs): upgrade the project to this Editor version and let Unity rewrite scripts that use obsolete APIs, with no prompt. To upgrade deliberately, or to move a project onto Unity 6.7 or later, use unity projects upgrade.</param>
/// <param name="Batchmode">Start the Editor in batch mode (-batchmode), with no window. It keeps running until you stop it with unity close.</param>
/// <param name="UntilReady">Wait until the Editor is ready for commands, and fail if a dialog stops it.</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="Project">Project name, glob pattern, or file path (defaults to current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityOpen(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string EditorVersion = "",
    string EditorPath = "",
    string Architecture = "",
    string BuildTarget = "",
    string BuildTargetGroup = "",
    string EditorArgs = "",
    bool? Wait = null,
    bool? AcceptUpgrades = null,
    bool? Batchmode = null,
    bool? UntilReady = null,
    string Timeout = "",
    string Project = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityOpen(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityOpen()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("open");
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(EditorPath.ToArgs("--editor-path", ""));
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddArgs(BuildTarget.ToArgs("--build-target", ""));
        cmd = cmd.AddArgs(BuildTargetGroup.ToArgs("--build-target-group", ""));
        cmd = cmd.AddArgs(EditorArgs.ToArgs("--args", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddBooleanArgs(
            ("--wait", Wait),
            ("--accept-upgrades", AcceptUpgrades),
            ("--batchmode", Batchmode),
            ("--until-ready", UntilReady)
        );
        cmd = cmd.AddNotEmptyArgs(Project.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Open a Unity project with the correct Editor version.", ShortName, "open", Project.ToArg());
}

/// <summary>
/// Close the Unity editor that has a project open.
/// <p>
/// Close the Unity editor that has a project open (exits without saving)
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="IfSaved">Close only when the editor has no unsaved scenes; can't be combined with --force.</param>
/// <param name="Project">Project path or name of the editor to close.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityClose(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Timeout = "",
    bool? Force = null,
    bool? IfSaved = null,
    string Project = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityClose(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityClose()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("close");
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force),
            ("--if-saved", IfSaved)
        );
        cmd = cmd.AddNotEmptyArgs(Project.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Close the Unity editor that has a project open.", ShortName, "close", Project.ToArg());
}

/// <summary>
/// Run a Unity project in batch mode and forward args to the editor.
/// <p>
/// Run a Unity project in batch mode and forward args to the editor.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="EditorPath">Path to a specific editor binary.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="AllowInstall">Install the project's editor version if it is not already installed.</param>
/// <param name="Command">Execute a registered Editor command headlessly (args after -- are parsed against the command's schema, not forwarded to Unity)</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="LogFile">Log file path (default: &lt;project&gt;/Logs/build-&lt;target&gt;-&lt;timestamp&gt;.log). The log also streams to the console by default; --no-tail disables it.</param>
/// <param name="NoTail">Do not stream the log to the console in real time.</param>
/// <param name="Accelerator">Unity Accelerator endpoint for this invocation. A bare host defaults to port 10080.</param>
/// <param name="NoAccelerator">Ignore any configured Unity Accelerator for this invocation.</param>
/// <param name="Project">Project path or name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityRun(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string EditorVersion = "",
    string EditorPath = "",
    string Architecture = "",
    bool? AllowInstall = null,
    string Command = "",
    string Timeout = "",
    string LogFile = "",
    bool? NoTail = null,
    string Accelerator = "",
    bool? NoAccelerator = null,
    string Project = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityRun(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityRun()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("run");
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(EditorPath.ToArgs("--editor-path", ""));
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddArgs(Command.ToArgs("--command", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(LogFile.ToArgs("--log-file", ""));
        cmd = cmd.AddArgs(Accelerator.ToArgs("--accelerator", ""));
        cmd = cmd.AddBooleanArgs(
            ("--allow-install", AllowInstall),
            ("--no-tail", NoTail),
            ("--no-accelerator", NoAccelerator)
        );
        cmd = cmd.AddNotEmptyArgs(Project.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run a Unity project in batch mode and forward args to the editor.", ShortName, "run", Project.ToArg());
}

/// <summary>
/// List available Unity releases.
/// <p>
/// List available Unity releases.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Lts">Show only LTS releases.</param>
/// <param name="Stream">Filter by release stream: alpha, beta, lts, tech.</param>
/// <param name="FromYear">Show releases from this year onwards (e.g. 2023)</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="Offset">Single-page offset. Supplying --offset or --limit switches off the default drain-all behavior.</param>
/// <param name="OperatingSystem">Operating system to plan for: windows, macos or linux (default: this computer's). Another system only works with a download-only run or a dry run.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityReleases(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Lts = null,
    string Stream = "",
    string FromYear = "",
    string Limit = "",
    string Offset = "",
    string OperatingSystem = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityReleases(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityReleases()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("releases");
        cmd = cmd.AddArgs(Stream.ToArgs("--stream", ""));
        cmd = cmd.AddArgs(FromYear.ToArgs("--from-year", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Offset.ToArgs("--offset", ""));
        cmd = cmd.AddArgs(OperatingSystem.ToArgs("--operating-system", ""));
        cmd = cmd.AddBooleanArgs(
            ("--lts", Lts)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List available Unity releases.", ShortName, "releases");
}

/// <summary>
/// Uninstall the unity CLI.
/// <p>
/// Uninstall the unity CLI (removes the binary and environment files)
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Purge">Also remove user data directory.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySelfUninstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    bool? Purge = null,
    bool? DryRun = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySelfUninstall(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySelfUninstall()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("self-uninstall");
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes),
            ("--purge", Purge),
            ("--dry-run", DryRun)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Uninstall the unity CLI.", ShortName, "self-uninstall");
}

/// <summary>
/// Set up every coding agent found on this machine to work with Unity.
/// <p>
/// Set up every coding agent found on this machine to work with Unity.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySetupAll(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? DryRun = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySetupAll(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySetupAll()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("setup", "all");
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Set up every coding agent found on this machine to work with Unity.", ShortName, "setup", "all");
}

/// <summary>
/// Install the Unity plugin, with its Unity skills, into Antigravity.
/// <p>
/// Install the Unity plugin, with its Unity skills, into Antigravity.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySetupAntigravity(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? DryRun = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySetupAntigravity(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySetupAntigravity()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("setup", "antigravity");
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install the Unity plugin, with its Unity skills, into Antigravity.", ShortName, "setup", "antigravity");
}

/// <summary>
/// Install the Unity plugin, with its Unity skills, into Claude Code.
/// <p>
/// Install the Unity plugin, with its Unity skills, into Claude Code.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySetupClaude(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? DryRun = null,
    bool? Yes = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySetupClaude(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySetupClaude()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("setup", "claude");
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--yes", Yes)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install the Unity plugin, with its Unity skills, into Claude Code.", ShortName, "setup", "claude");
}

/// <summary>
/// Install the Unity plugin, with its Unity skills, into Codex.
/// <p>
/// Install the Unity plugin, with its Unity skills, into Codex.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySetupCodex(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? DryRun = null,
    bool? Yes = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySetupCodex(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySetupCodex()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("setup", "codex");
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--yes", Yes)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install the Unity plugin, with its Unity skills, into Codex.", ShortName, "setup", "codex");
}

/// <summary>
/// Install the Unity plugin, with its Unity skills, into GitHub Copilot.
/// <p>
/// Install the Unity plugin, with its Unity skills, into GitHub Copilot.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySetupCopilot(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? DryRun = null,
    bool? Yes = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySetupCopilot(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySetupCopilot()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("setup", "copilot");
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--yes", Yes)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install the Unity plugin, with its Unity skills, into GitHub Copilot.", ShortName, "setup", "copilot");
}

/// <summary>
/// Install the Unity plugin, with its Unity skills, into Grok Build.
/// <p>
/// Install the Unity plugin, with its Unity skills, into Grok Build.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySetupGrok(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? DryRun = null,
    bool? Yes = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySetupGrok(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySetupGrok()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("setup", "grok");
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--yes", Yes)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install the Unity plugin, with its Unity skills, into Grok Build.", ShortName, "setup", "grok");
}

/// <summary>
/// Install the Unity skills for OpenCode and a plugin that keeps them current.
/// <p>
/// Install the Unity skills for OpenCode and a plugin that keeps them current.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySetupOpencode(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? DryRun = null,
    bool? Yes = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySetupOpencode(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySetupOpencode()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("setup", "opencode");
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--yes", Yes)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install the Unity skills for OpenCode and a plugin that keeps them current.", ShortName, "setup", "opencode");
}

/// <summary>
/// Install the Unity plugin, with its Unity skills, into Qwen Code.
/// <p>
/// Install the Unity plugin, with its Unity skills, into Qwen Code.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySetupQwen(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? DryRun = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySetupQwen(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySetupQwen()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("setup", "qwen");
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install the Unity plugin, with its Unity skills, into Qwen Code.", ShortName, "setup", "qwen");
}

/// <summary>
/// Install the Unity skills for VS Code and show how to add the Unity plugin.
/// <p>
/// Install the Unity skills for VS Code and show how to add the Unity plugin.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySetupVscode(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? DryRun = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySetupVscode(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySetupVscode()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("setup", "vscode");
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install the Unity skills for VS Code and show how to add the Unity plugin.", ShortName, "setup", "vscode");
}

/// <summary>
/// Start an interactive shell.
/// <p>
/// Start an interactive shell (REPL) that runs many commands in one warm process.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Protocol">Machine-readable request/response protocol over stdio (ndjson) instead of the interactive prompt.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityShell(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Protocol = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityShell(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityShell()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("shell");
        cmd = cmd.AddArgs(Protocol.ToArgs("--protocol", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Start an interactive shell.", ShortName, "shell");
}

/// <summary>
/// Print the embedded Unity CLI agent skill to stdout without installing it.
/// <p>
/// Print the embedded Unity CLI agent skill to stdout without installing it.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Path">Print this file from the embedded skill instead of SKILL.md.</param>
/// <param name="List">List all supported clients and their config paths.</param>
/// <param name="Skill">Print this embedded skill (unity-cli or new-unity-project) instead of unity-cli.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySkillShow(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Path = "",
    bool? List = null,
    string Skill = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySkillShow(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySkillShow()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("skill", "show");
        cmd = cmd.AddArgs(Path.ToArgs("--path", ""));
        cmd = cmd.AddArgs(Skill.ToArgs("--skill", ""));
        cmd = cmd.AddBooleanArgs(
            ("--list", List)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print the embedded Unity CLI agent skill to stdout without installing it.", ShortName, "skill", "show");
}

/// <summary>
/// Install the Unity skills into a specific AI client.
/// <p>
/// Install the Unity skills into a specific AI client.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Add all available modules.</param>
/// <param name="List">List all supported clients and their config paths.</param>
/// <param name="Local">Write project-local config (for clients that support it, e.g. cursor, vscode)</param>
/// <param name="Skill">Print this embedded skill (unity-cli or new-unity-project) instead of unity-cli.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="Client">Client to install the skill into (claude-code, claude-desktop, grok, cursor, windsurf, vscode, cline, codex, opencode, antigravity, qwen)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySkillInstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? All = null,
    bool? List = null,
    bool? Local = null,
    string Skill = "",
    bool? Yes = null,
    bool? DryRun = null,
    bool? Force = null,
    string Client = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySkillInstall(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySkillInstall()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("skill", "install");
        cmd = cmd.AddArgs(Skill.ToArgs("--skill", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--list", List),
            ("--local", Local),
            ("--yes", Yes),
            ("--dry-run", DryRun),
            ("--force", Force)
        );
        cmd = cmd.AddNotEmptyArgs(Client.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install the Unity skills into a specific AI client.", ShortName, "skill", "install", Client.ToArg());
}

/// <summary>
/// Re-render every previously installed Unity CLI skill against the currently-embedded tree.
/// <p>
/// Re-render every previously installed Unity CLI skill against the currently-embedded tree.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySkillRefresh(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Yes = null,
    bool? DryRun = null,
    bool? Force = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySkillRefresh(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySkillRefresh()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("skill", "refresh");
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes),
            ("--dry-run", DryRun),
            ("--force", Force)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Re-render every previously installed Unity CLI skill against the currently-embedded tree.", ShortName, "skill", "refresh");
}

/// <summary>
/// Install or update the Unity skills for one AI client, without prompting; copies you edited are kept.
/// <p>
/// Install or update the Unity skills for one AI client, without prompting; copies you edited are kept.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Hook">Print a session-start hook document for the calling agent and always exit 0.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Client">The AI client to sync (default: the agent running this command)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySkillSync(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Hook = null,
    bool? DryRun = null,
    string Client = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySkillSync(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySkillSync()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("skill", "sync");
        cmd = cmd.AddBooleanArgs(
            ("--hook", Hook),
            ("--dry-run", DryRun)
        );
        cmd = cmd.AddNotEmptyArgs(Client.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install or update the Unity skills for one AI client, without prompting; copies you edited are kept.", ShortName, "skill", "sync", Client.ToArg());
}

/// <summary>
/// Turn off an installed skill without uninstalling it.
/// <p>
/// Turn off an installed skill without uninstalling it.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Client">Only affect this client's install (default: every client that has the skill)</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Skill">Name of the installed skill to act on (for example unity-cli)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySkillDisable(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Client = "",
    bool? DryRun = null,
    string Skill = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySkillDisable(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySkillDisable()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("skill", "disable");
        cmd = cmd.AddArgs(Client.ToArgs("--client", ""));
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun)
        );
        cmd = cmd.AddNotEmptyArgs(Skill.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Turn off an installed skill without uninstalling it.", ShortName, "skill", "disable", Skill.ToArg());
}

/// <summary>
/// Turn a disabled skill back on.
/// <p>
/// Turn a disabled skill back on.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Client">Only affect this client's install (default: every client that has the skill)</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Skill">Name of the installed skill to act on (for example unity-cli)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySkillEnable(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Client = "",
    bool? DryRun = null,
    string Skill = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySkillEnable(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySkillEnable()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("skill", "enable");
        cmd = cmd.AddArgs(Client.ToArgs("--client", ""));
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun)
        );
        cmd = cmd.AddNotEmptyArgs(Skill.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Turn a disabled skill back on.", ShortName, "skill", "enable", Skill.ToArg());
}

/// <summary>
/// Show live state of every connected Unity Editor.
/// <p>
/// Show live state of every connected Unity Editor (port, project, version, PID, state)
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Port">Connect to the Unity Editor whose Pipeline server listens on this port.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="UntilReady">Wait until the Editor is ready for commands, and fail if a dialog stops it.</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityStatus(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Port = "",
    string ProjectPath = "",
    bool? UntilReady = null,
    string Timeout = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("status");
        cmd = cmd.AddArgs(Port.ToArgs("--port", ""));
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddBooleanArgs(
            ("--until-ready", UntilReady)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show live state of every connected Unity Editor.", ShortName, "status");
}

/// <summary>
/// Uninstall an installed Unity editor.
/// <p>
/// Uninstall an installed Unity editor.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Version">Version of the editor to uninstall тАФ full (6000.2.12f1) or short alias (6.2.12f1, 6.2). Uses stored default if omitted.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityUninstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Architecture = "",
    bool? Yes = null,
    string Version = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityUninstall(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityUninstall()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("uninstall");
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddBooleanArgs(
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Version.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Uninstall an installed Unity editor.", ShortName, "uninstall", Version.ToArg());
}

/// <summary>
/// Update the unity CLI to the latest version.
/// <p>
/// Update the unity CLI to the latest version.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Check">Report what needs setting up and write nothing. Exits 4 when work remains.</param>
/// <param name="Changelog">Show release notes for the target version and exit.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Channel">Update channel: stable or beta.</param>
/// <param name="Target">Build target (e.g. StandaloneWindows64, Android, iOS, WebGL). Required unless --profile is used.</param>
/// <param name="Rollback">Restore the most recent previous binary, or the kept version you name.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnitySelfUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Check = null,
    bool? Changelog = null,
    bool? Yes = null,
    string Channel = "",
    string Target = "",
    string Rollback = "",
    bool? DryRun = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnitySelfUpdate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnitySelfUpdate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("self-update");
        cmd = cmd.AddArgs(Channel.ToArgs("--channel", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(Rollback.ToArgs("--rollback", ""));
        cmd = cmd.AddBooleanArgs(
            ("--check", Check),
            ("--changelog", Changelog),
            ("--yes", Yes),
            ("--dry-run", DryRun)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update the unity CLI to the latest version.", ShortName, "self-update");
}

/// <summary>
/// Get this project into version control and push a first commit, asking only what cannot be detected.
/// <p>
/// Get this project into version control and push a first commit, asking only what cannot be detected.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Vcs">Create and link a git repository: github, gitlab, or a self-hosted host (created through gh, glab, or tea when installed and signed in)</param>
/// <param name="GitNamespace">GitHub organization or GitLab group for the repository; defaults to the authenticated user.</param>
/// <param name="GitRepo">Name for the remote repository; defaults to the project folder name.</param>
/// <param name="GitVisibility">Repository visibility: private, public, or internal (default private)</param>
/// <param name="GitDefaultBranch">Default branch name for a new repository (default main)</param>
/// <param name="GitRemoteProtocol">Transport for the new remote: https or ssh (default https)</param>
/// <param name="GitDescription">Description for a new repository.</param>
/// <param name="GitToken">Personal access token; overrides your Git credential manager (prefer --git-token-from-stdin in CI)</param>
/// <param name="GitTokenFromStdin">Read the personal access token from stdin (CI-safe)</param>
/// <param name="NoInitialCommit">Skip the automatic initial commit and push.</param>
/// <param name="GitLfs">Initialize Git LFS before the first commit (new repositories only)</param>
/// <param name="VcsRegion">UVCS region for the organization's subscription (first use only).</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Preset">Preset to fill in every option you did not pass. Defaults to your saved preset.</param>
/// <param name="SavePreset">After a successful run, save its choices under this name and make it your default.</param>
/// <param name="CloudOrg">Unity Cloud organization id or name. Defaults to UNITY_CLOUD_ORG, then the saved default organization.</param>
/// <param name="CloudProject">Unity Cloud project id or name.</param>
/// <param name="Coppa">COPPA status to declare when a new Unity Cloud project is created: not_compliant (default), compliant, or unspecified. An existing project keeps its own setting.</param>
/// <param name="Path">Project path or registered project name. Defaults to the current directory.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsSetup(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Vcs = "",
    string GitNamespace = "",
    string GitRepo = "",
    string GitVisibility = "",
    string GitDefaultBranch = "",
    string GitRemoteProtocol = "",
    string GitDescription = "",
    string GitToken = "",
    bool? GitTokenFromStdin = null,
    bool? NoInitialCommit = null,
    bool? GitLfs = null,
    string VcsRegion = "",
    bool? DryRun = null,
    string Preset = "",
    string SavePreset = "",
    string CloudOrg = "",
    string CloudProject = "",
    string Coppa = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsSetup(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsSetup()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "setup");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Vcs.ToArgs("--vcs", ""));
        cmd = cmd.AddArgs(GitNamespace.ToArgs("--git-namespace", ""));
        cmd = cmd.AddArgs(GitRepo.ToArgs("--git-repo", ""));
        cmd = cmd.AddArgs(GitVisibility.ToArgs("--git-visibility", ""));
        cmd = cmd.AddArgs(GitDefaultBranch.ToArgs("--git-default-branch", ""));
        cmd = cmd.AddArgs(GitRemoteProtocol.ToArgs("--git-remote-protocol", ""));
        cmd = cmd.AddArgs(GitDescription.ToArgs("--git-description", ""));
        cmd = cmd.AddArgs(GitToken.ToArgs("--git-token", ""));
        cmd = cmd.AddArgs(VcsRegion.ToArgs("--vcs-region", ""));
        cmd = cmd.AddArgs(Preset.ToArgs("--preset", ""));
        cmd = cmd.AddArgs(SavePreset.ToArgs("--save-preset", ""));
        cmd = cmd.AddArgs(CloudOrg.ToArgs("--cloud-org", ""));
        cmd = cmd.AddArgs(CloudProject.ToArgs("--cloud-project", ""));
        cmd = cmd.AddArgs(Coppa.ToArgs("--coppa", ""));
        cmd = cmd.AddBooleanArgs(
            ("--git-token-from-stdin", GitTokenFromStdin),
            ("--no-initial-commit", NoInitialCommit),
            ("--git-lfs", GitLfs),
            ("--dry-run", DryRun)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Get this project into version control and push a first commit, asking only what cannot be detected.", ShortName, "vcs", "setup", Path.ToArg());
}

/// <summary>
/// Show what changed, grouped by what it means to Unity, with meta-file pairing problems.
/// <p>
/// Show what changed, grouped by what it means to Unity, with meta-file pairing problems.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Path">Project path or registered project name. Defaults to the current directory.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsStatus(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "status");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show what changed, grouped by what it means to Unity, with meta-file pairing problems.", ShortName, "vcs", "status", Path.ToArg());
}

/// <summary>
/// Pull safely: refuse while an Editor holds the project, pull the commits and the LFS objects, then report the reimport.
/// <p>
/// Pull safely: refuse while an Editor holds the project, pull the commits and the LFS objects, then report the reimport.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Rebase">Replay your local commits on top of the incoming ones.</param>
/// <param name="AllowDirty">Pull over uncommitted changes to tracked files, instead of refusing.</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="Verify">Check the project afterwards without asking.</param>
/// <param name="Path">Project path or registered project name. Defaults to the current directory.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsSync(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    bool? Rebase = null,
    bool? AllowDirty = null,
    bool? Force = null,
    bool? Verify = null,
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsSync(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsSync()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "sync");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--rebase", Rebase),
            ("--allow-dirty", AllowDirty),
            ("--force", Force),
            ("--verify", Verify)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Pull safely: refuse while an Editor holds the project, pull the commits and the LFS objects, then report the reimport.", ShortName, "vcs", "sync", Path.ToArg());
}

/// <summary>
/// Check the repository settings, ignore rules, LFS patterns, and package pinning a Unity project needs under version control.
/// <p>
/// Check the repository settings, ignore rules, LFS patterns, and package pinning a Unity project needs under version control.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Fix">Repair every repairable finding. Running it twice changes nothing the second time.</param>
/// <param name="Check">Run only these checks, comma-separated. Choices: META_MISSING, META_ORPHAN, GUID_DUPLICATE, CONFLICT_MARKERS, MANIFEST_INVALID, EDITOR_VERSION_DRIFT.</param>
/// <param name="Path">Project path or registered project name. Defaults to the current directory.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsDoctor(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    bool? Fix = null,
    string Check = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsDoctor(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsDoctor()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "doctor");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Check.ToArgs("--check", ""));
        cmd = cmd.AddBooleanArgs(
            ("--fix", Fix)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Check the repository settings, ignore rules, LFS patterns, and package pinning a Unity project needs under version control.", ShortName, "vcs", "doctor", Path.ToArg());
}

/// <summary>
/// Report this machine's version control tools, which git providers it can reach and as whom, and what each host allows.
/// <p>
/// Report this machine's version control tools, which git providers it can reach and as whom, and what each host allows.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Host">Also report this host, for a self-hosted GitHub, GitLab, or Gitea instance. Repeatable.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsProviders(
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
    public UnityVcsProviders(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsProviders()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "providers");
        cmd = cmd.AddArgs(Host.ToArgs("--host", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Report this machine's version control tools, which git providers it can reach and as whom, and what each host allows.", ShortName, "vcs", "providers");
}

/// <summary>
/// Make Unity scene and prefab merges work in this repository, using the editor's UnityYAMLMerge tool.
/// <p>
/// Make Unity scene and prefab merges work in this repository, using the editor's UnityYAMLMerge tool.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="EditorPath">Path to a specific editor binary.</param>
/// <param name="Check">Report what needs setting up and write nothing. Exits 4 when work remains.</param>
/// <param name="SkipVerify">Skip the test merge that proves the tool runs.</param>
/// <param name="Path">Project path or registered project name. Defaults to the current directory.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsMergeSetup(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string EditorVersion = "",
    string EditorPath = "",
    bool? Check = null,
    bool? SkipVerify = null,
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsMergeSetup(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsMergeSetup()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "merge-setup");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(EditorPath.ToArgs("--editor-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--check", Check),
            ("--skip-verify", SkipVerify)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Make Unity scene and prefab merges work in this repository, using the editor's UnityYAMLMerge tool.", ShortName, "vcs", "merge-setup", Path.ToArg());
}

/// <summary>
/// Switch branches safely.
/// <p>
/// Switch branches safely: refuse while an Editor holds the project, then report the reimport the switch causes.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="AllowDirty">Pull over uncommitted changes to tracked files, instead of refusing.</param>
/// <param name="DiscardChanges">Delete the worktree even though it holds uncommitted work.</param>
/// <param name="CloseEditor">Ask the Editor holding this project to quit, then switch.</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Branch">The branch to switch to.</param>
/// <param name="Path">Project path or name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsSwitch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    bool? DryRun = null,
    bool? AllowDirty = null,
    bool? DiscardChanges = null,
    bool? CloseEditor = null,
    bool? Force = null,
    bool? Yes = null,
    string Branch = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsSwitch(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsSwitch()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "switch");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--allow-dirty", AllowDirty),
            ("--discard-changes", DiscardChanges),
            ("--close-editor", CloseEditor),
            ("--force", Force),
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Switch branches safely.", ShortName, "vcs", "switch", Branch.ToArg(), Path.ToArg());
}

/// <summary>
/// List unresolved merge conflicts, classified by Unity type, with whether each one can merge automatically.
/// <p>
/// List unresolved merge conflicts, classified by Unity type, with whether each one can merge automatically.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Path">Project path or registered project name. Defaults to the working directory.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsConflicts(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsConflicts(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsConflicts()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "conflicts");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List unresolved merge conflicts, classified by Unity type, with whether each one can merge automatically.", ShortName, "vcs", "conflicts", Path.ToArg());
}

/// <summary>
/// Explain in plain language what each branch changed in a conflicted Unity asset.
/// <p>
/// Explain in plain language what each branch changed in a conflicted Unity asset.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Path">Conflicted file to explain.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsExplain(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsExplain(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsExplain()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "explain");
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Explain in plain language what each branch changed in a conflicted Unity asset.", ShortName, "vcs", "explain", Path.ToArg());
}

/// <summary>
/// Resolve a conflicted Unity asset with UnityYAMLMerge, or by taking one side.
/// <p>
/// Resolve a conflicted Unity asset with UnityYAMLMerge, or by taking one side.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Merge">Merge the two branches with UnityYAMLMerge. The default.</param>
/// <param name="Ours">Take our side of the file, discarding theirs.</param>
/// <param name="Theirs">Take their side of the file, discarding ours.</param>
/// <param name="All">Add all available modules.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="EditorPath">Path to a specific editor binary.</param>
/// <param name="Path">Conflicted file to resolve. Omit it when you pass --all.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsResolve(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Merge = null,
    bool? Ours = null,
    bool? Theirs = null,
    bool? All = null,
    string EditorVersion = "",
    string EditorPath = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsResolve(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsResolve()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "resolve");
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(EditorPath.ToArgs("--editor-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--merge", Merge),
            ("--ours", Ours),
            ("--theirs", Theirs),
            ("--all", All)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Resolve a conflicted Unity asset with UnityYAMLMerge, or by taking one side.", ShortName, "vcs", "resolve", Path.ToArg());
}

/// <summary>
/// Diff a scene or prefab by object and component name instead of by file id.
/// <p>
/// Diff a scene or prefab by object and component name instead of by file id.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="From">Revision to compare from (default: HEAD)</param>
/// <param name="To">Revision to end the summary at (default: the commit you have checked out)</param>
/// <param name="Full">Show annotation text without truncation (whitespace, including line breaks, is still collapsed to one line)</param>
/// <param name="Path">Scene, prefab, or other text-serialized asset to diff.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsDiff(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string From = "",
    string To = "",
    bool? Full = null,
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsDiff(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsDiff()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "diff");
        cmd = cmd.AddArgs(From.ToArgs("--from", ""));
        cmd = cmd.AddArgs(To.ToArgs("--to", ""));
        cmd = cmd.AddBooleanArgs(
            ("--full", Full)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Diff a scene or prefab by object and component name instead of by file id.", ShortName, "vcs", "diff", Path.ToArg());
}

/// <summary>
/// Show who last changed each GameObject and component in a scene or prefab.
/// <p>
/// Show who last changed each GameObject and component in a scene or prefab.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="At">Revision to look at (default: your working tree)</param>
/// <param name="Object">Report only this object, by name or hierarchy path, and its components.</param>
/// <param name="Field">Report only the commit that last changed this serialized field.</param>
/// <param name="MaxRevisions">How many revisions to walk before giving up.</param>
/// <param name="Path">Scene, prefab, or other text-serialized asset to blame.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsBlame(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string At = "",
    string Object = "",
    string Field = "",
    string MaxRevisions = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsBlame(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsBlame()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "blame");
        cmd = cmd.AddArgs(At.ToArgs("--at", ""));
        cmd = cmd.AddArgs(Object.ToArgs("--object", ""));
        cmd = cmd.AddArgs(Field.ToArgs("--field", ""));
        cmd = cmd.AddArgs(MaxRevisions.ToArgs("--max-revisions", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show who last changed each GameObject and component in a scene or prefab.", ShortName, "vcs", "blame", Path.ToArg());
}

/// <summary>
/// Show which asset each guid names, at a commit or in your working tree.
/// <p>
/// Show which asset each guid names, at a commit or in your working tree.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Guid">One or more asset guids (32 hex digits, as in a .meta file)</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="At">Revision to look at (default: your working tree)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsGuid(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Guid,
    string At = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsGuid(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsGuid()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "guid");
        cmd = cmd.AddArgs(At.ToArgs("--at", ""));
        cmd = cmd.AddNotEmptyArgs(Guid.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show which asset each guid names, at a commit or in your working tree.", ShortName, "vcs", "guid", string.Join(" ", Guid));
}

/// <summary>
/// Summarize what a branch changed, ready to paste into a pull request.
/// <p>
/// Summarize what a branch changed, ready to paste into a pull request.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Since">Revision to compare against. Its merge base with HEAD is used. Defaults to HEAD, which reports uncommitted work.</param>
/// <param name="To">Revision to end the summary at (default: the commit you have checked out)</param>
/// <param name="Objects">Show the changed objects inside each changed scene, prefab and asset.</param>
/// <param name="Full">Show annotation text without truncation (whitespace, including line breaks, is still collapsed to one line)</param>
/// <param name="Path">Directory inside the repository to summarize (default: the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsSummarize(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Since = "",
    string To = "",
    bool? Objects = null,
    bool? Full = null,
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsSummarize(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsSummarize()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "summarize");
        cmd = cmd.AddArgs(Since.ToArgs("--since", ""));
        cmd = cmd.AddArgs(To.ToArgs("--to", ""));
        cmd = cmd.AddBooleanArgs(
            ("--objects", Objects),
            ("--full", Full)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Summarize what a branch changed, ready to paste into a pull request.", ShortName, "vcs", "summarize", Path.ToArg());
}

/// <summary>
/// Report which assets, assemblies, and tests a change affects.
/// <p>
/// Report which assets, assemblies, and tests a change affects.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Since">Revision to compare against. Its merge base with HEAD is used. Defaults to HEAD, which reports uncommitted work.</param>
/// <param name="Path">Project path or registered project name. Defaults to the working directory.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsAffected(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Since = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsAffected(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsAffected()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "affected");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Since.ToArgs("--since", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Report which assets, assemblies, and tests a change affects.", ShortName, "vcs", "affected", Path.ToArg());
}

/// <summary>
/// Install or upgrade the managed pre-commit, post-checkout, and post-merge hooks.
/// <p>
/// Install or upgrade the managed pre-commit, post-checkout, and post-merge hooks.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Path">Project path or registered project name. Defaults to the current directory.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsHooksInstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsHooksInstall(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsHooksInstall()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "hooks", "install");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install or upgrade the managed pre-commit, post-checkout, and post-merge hooks.", ShortName, "vcs", "hooks", "install", Path.ToArg());
}

/// <summary>
/// Remove the managed hooks, leaving anything else in the file alone.
/// <p>
/// Remove the managed hooks, leaving anything else in the file alone.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Path">Project path or registered project name. Defaults to the current directory.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsHooksUninstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsHooksUninstall(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsHooksUninstall()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "hooks", "uninstall");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove the managed hooks, leaving anything else in the file alone.", ShortName, "vcs", "hooks", "uninstall", Path.ToArg());
}

/// <summary>
/// Report which managed hooks are installed, and at which version.
/// <p>
/// Report which managed hooks are installed, and at which version.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Path">Project path or registered project name. Defaults to the current directory.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsHooksStatus(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsHooksStatus(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsHooksStatus()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "hooks", "status");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Report which managed hooks are installed, and at which version.", ShortName, "vcs", "hooks", "status", Path.ToArg());
}

/// <summary>
/// Find binaries already committed to git history and print the LFS migration command for them.
/// <p>
/// Find binaries already committed to git history and print the LFS migration command for them.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="MinSize">Blob size floor, such as 500KB or 5MB. Defaults to 1MB.</param>
/// <param name="After">Scan only commits newer than this git date, to bound the cost on a large repository.</param>
/// <param name="Path">Project path or registered project name. Defaults to the working directory.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsGitMigrateLfs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string MinSize = "",
    string After = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsGitMigrateLfs(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsGitMigrateLfs()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "git", "migrate-lfs");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(MinSize.ToArgs("--min-size", ""));
        cmd = cmd.AddArgs(After.ToArgs("--after", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Find binaries already committed to git history and print the LFS migration command for them.", ShortName, "vcs", "git", "migrate-lfs", Path.ToArg());
}

/// <summary>
/// Create a worktree for a branch, seed its Library from this one, and register it with the Hub.
/// <p>
/// Create a worktree for a branch, seed its Library from this one, and register it with the Hub.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="OutputDir">The exact directory to clone into, not a parent; defaults to a folder named after the repository in the default projects folder.</param>
/// <param name="Seed">How much of this checkout's Library to copy: cache, full, or none.</param>
/// <param name="InstallEditor">Install the Editor version if it isn't installed, then create the project.</param>
/// <param name="NoRegister">Leave the new worktree out of the Hub project registry.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Branch">The branch to check out. Created from the current HEAD if it does not exist yet.</param>
/// <param name="Path">Project path or name to branch from (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsGitWorktreeAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string OutputDir = "",
    string Seed = "",
    bool? InstallEditor = null,
    bool? NoRegister = null,
    bool? DryRun = null,
    bool? Yes = null,
    string Branch = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsGitWorktreeAdd(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsGitWorktreeAdd()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "git", "worktree", "add");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(OutputDir.ToArgs("--output-dir", ""));
        cmd = cmd.AddArgs(Seed.ToArgs("--seed", ""));
        cmd = cmd.AddBooleanArgs(
            ("--install-editor", InstallEditor),
            ("--no-register", NoRegister),
            ("--dry-run", DryRun),
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Branch.ToArg());
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a worktree for a branch, seed its Library from this one, and register it with the Hub.", ShortName, "vcs", "git", "worktree", "add", Branch.ToArg(), Path.ToArg());
}

/// <summary>
/// Delete a worktree and drop its row from the Hub project registry.
/// <p>
/// Delete a worktree and drop its row from the Hub project registry.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="DiscardChanges">Delete the worktree even though it holds uncommitted work.</param>
/// <param name="Force">Terminate the editor process (SIGTERM, then SIGKILL) when the editor offers no graceful channel, or once the wait runs out.</param>
/// <param name="DryRun">Show what Unity Version Control setup creates, then exit without creating it (--vcs uvcs only)</param>
/// <param name="Yes">Skip confirmation prompt.</param>
/// <param name="Path">The worktree to remove. Required, so a bare run never deletes the checkout you are in.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsGitWorktreeRemove(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? DiscardChanges = null,
    bool? Force = null,
    bool? DryRun = null,
    bool? Yes = null,
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsGitWorktreeRemove(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsGitWorktreeRemove()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "git", "worktree", "remove");
        cmd = cmd.AddBooleanArgs(
            ("--discard-changes", DiscardChanges),
            ("--force", Force),
            ("--dry-run", DryRun),
            ("--yes", Yes)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Delete a worktree and drop its row from the Hub project registry.", ShortName, "vcs", "git", "worktree", "remove", Path.ToArg());
}

/// <summary>
/// Show who holds a lock, and which locks cover files you have changed.
/// <p>
/// Show who holds a lock, and which locks cover files you have changed.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Path">Project path or registered name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsUvcsLocks(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsUvcsLocks(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsUvcsLocks()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "uvcs", "locks");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show who holds a lock, and which locks cover files you have changed.", ShortName, "vcs", "uvcs", "locks", Path.ToArg());
}

/// <summary>
/// List recent changesets in a stable shape for scripts and agents.
/// <p>
/// List recent changesets in a stable shape for scripts and agents.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="Path">Project path or registered name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsUvcsChangesets(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Limit = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsUvcsChangesets(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsUvcsChangesets()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "uvcs", "changesets");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List recent changesets in a stable shape for scripts and agents.", ShortName, "vcs", "uvcs", "changesets", Path.ToArg());
}

/// <summary>
/// Create, read, answer, and resolve Unity Version Control code reviews.
/// <p>
/// Create, read, answer, and resolve Unity Version Control code reviews.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Changeset">The changeset the comment was applied in (required)</param>
/// <param name="Branch">The branch to build.</param>
/// <param name="Status">Only reviews in this state.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="Path">Project path or registered name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsUvcsReview(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Changeset = "",
    string Branch = "",
    string Status = "",
    string Limit = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsUvcsReview(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsUvcsReview()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "uvcs", "review");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Changeset.ToArgs("--changeset", ""));
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Status.ToArgs("--status", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create, read, answer, and resolve Unity Version Control code reviews.", ShortName, "vcs", "uvcs", "review", Path.ToArg());
}

/// <summary>
/// Read a review's comments with the file and line each one is anchored to.
/// <p>
/// Read a review's comments with the file and line each one is anchored to.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Review">The review holding the comment, by id (required)</param>
/// <param name="Changeset">The changeset the comment was applied in (required)</param>
/// <param name="Branch">The branch to build.</param>
/// <param name="AllActivity">Include status changes and reviewer requests, not just file comments.</param>
/// <param name="Limit">The number of results per page, from 1 through 100. Defaults to 25.</param>
/// <param name="Path">Project path or registered name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsUvcsReviewComments(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Review = "",
    string Changeset = "",
    string Branch = "",
    bool? AllActivity = null,
    string Limit = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsUvcsReviewComments(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsUvcsReviewComments()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "uvcs", "review", "comments");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Review.ToArgs("--review", ""));
        cmd = cmd.AddArgs(Changeset.ToArgs("--changeset", ""));
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all-activity", AllActivity)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Read a review's comments with the file and line each one is anchored to.", ShortName, "vcs", "uvcs", "review", "comments", Path.ToArg());
}

/// <summary>
/// Reply to a review comment.
/// <p>
/// Reply to a review comment.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Review">The review holding the comment, by id (required)</param>
/// <param name="Comment">The comment to act on, by id (required)</param>
/// <param name="Body">The reply text (required)</param>
/// <param name="Path">Project path or registered name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsUvcsReviewReply(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Review = "",
    string Comment = "",
    string Body = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsUvcsReviewReply(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsUvcsReviewReply()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "uvcs", "review", "reply");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Review.ToArgs("--review", ""));
        cmd = cmd.AddArgs(Comment.ToArgs("--comment", ""));
        cmd = cmd.AddArgs(Body.ToArgs("--body", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Reply to a review comment.", ShortName, "vcs", "uvcs", "review", "reply", Path.ToArg());
}

/// <summary>
/// Mark a review comment as applied in a changeset.
/// <p>
/// Mark a review comment as applied in a changeset.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Review">The review holding the comment, by id (required)</param>
/// <param name="Comment">The comment to act on, by id (required)</param>
/// <param name="Changeset">The changeset the comment was applied in (required)</param>
/// <param name="Path">Project path or registered name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsUvcsReviewResolve(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Review = "",
    string Comment = "",
    string Changeset = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsUvcsReviewResolve(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsUvcsReviewResolve()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "uvcs", "review", "resolve");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Review.ToArgs("--review", ""));
        cmd = cmd.AddArgs(Comment.ToArgs("--comment", ""));
        cmd = cmd.AddArgs(Changeset.ToArgs("--changeset", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Mark a review comment as applied in a changeset.", ShortName, "vcs", "uvcs", "review", "resolve", Path.ToArg());
}

/// <summary>
/// Create a code review of a changeset or a branch.
/// <p>
/// Create a code review of a changeset or a branch.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Changeset">The changeset the comment was applied in (required)</param>
/// <param name="Branch">The branch to build.</param>
/// <param name="Title">One-line summary of the bug (at least 3 characters)</param>
/// <param name="Reviewer">A user to ask for a review (required, repeat for more than one)</param>
/// <param name="Path">Project path or registered name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsUvcsReviewCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Changeset = "",
    string Branch = "",
    string Title = "",
    string Reviewer = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsUvcsReviewCreate(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsUvcsReviewCreate()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "uvcs", "review", "create");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Changeset.ToArgs("--changeset", ""));
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Title.ToArgs("--title", ""));
        cmd = cmd.AddArgs(Reviewer.ToArgs("--reviewer", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a code review of a changeset or a branch.", ShortName, "vcs", "uvcs", "review", "create", Path.ToArg());
}

/// <summary>
/// List who is asked to review a code review, and where each one stands.
/// <p>
/// List who is asked to review a code review, and where each one stands.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Review">The review holding the comment, by id (required)</param>
/// <param name="Path">Project path or registered name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsUvcsReviewReviewers(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Review = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsUvcsReviewReviewers(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsUvcsReviewReviewers()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "uvcs", "review", "reviewers");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Review.ToArgs("--review", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List who is asked to review a code review, and where each one stands.", ShortName, "vcs", "uvcs", "review", "reviewers", Path.ToArg());
}

/// <summary>
/// Ask more people to review a code review.
/// <p>
/// Ask more people to review a code review.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ProjectPath">Path to the Unity project (defaults to the current directory); used to infer the project id when --cloud-project is omitted.</param>
/// <param name="Review">The review holding the comment, by id (required)</param>
/// <param name="Reviewer">A user to ask for a review (required, repeat for more than one)</param>
/// <param name="Path">Project path or registered name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVcsUvcsReviewRequest(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ProjectPath = "",
    string Review = "",
    string Reviewer = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityVcsUvcsReviewRequest(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVcsUvcsReviewRequest()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("vcs", "uvcs", "review", "request");
        cmd = cmd.AddArgs(ProjectPath.ToArgs("--project-path", ""));
        cmd = cmd.AddArgs(Review.ToArgs("--review", ""));
        cmd = cmd.AddArgs(Reviewer.ToArgs("--reviewer", ""));
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Ask more people to review a code review.", ShortName, "vcs", "uvcs", "review", "request", Path.ToArg());
}

/// <summary>
/// Re-run unity test --affected each time a project file changes.
/// <p>
/// Re-run unity test --affected each time a project file changes.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Ignore">Additional file or directory pattern to ignore, beyond the default set (Library, Temp, Logs, Build, obj). Repeatable.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Mode">Test platform to run: EditMode or PlayMode. If omitted, the editor's default test platform runs.</param>
/// <param name="Filter">Run only tests whose names match this filter.</param>
/// <param name="EditorVersion">Override editor version (default: from ProjectVersion.txt)</param>
/// <param name="EditorPath">Path to a specific editor binary.</param>
/// <param name="Architecture">Editor architecture (x86_64 or arm64)</param>
/// <param name="AllowInstall">Install the project's editor version if it is not already installed.</param>
/// <param name="Timeout">Stop waiting for another install after this many seconds and fail (default: wait until it finishes)</param>
/// <param name="Project">Project path or name (defaults to the current directory)</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityWatchTest(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Ignore,
    string Mode = "",
    string Filter = "",
    string EditorVersion = "",
    string EditorPath = "",
    string Architecture = "",
    bool? AllowInstall = null,
    string Timeout = "",
    string Project = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public UnityWatchTest(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityWatchTest()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("watch", "test");
        cmd = cmd.AddArgs(Ignore.ToArgs("--ignore", ""));
        cmd = cmd.AddArgs(Mode.ToArgs("--mode", ""));
        cmd = cmd.AddArgs(Filter.ToArgs("--filter", ""));
        cmd = cmd.AddArgs(EditorVersion.ToArgs("--editor-version", ""));
        cmd = cmd.AddArgs(EditorPath.ToArgs("--editor-path", ""));
        cmd = cmd.AddArgs(Architecture.ToArgs("--architecture", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddBooleanArgs(
            ("--allow-install", AllowInstall)
        );
        cmd = cmd.AddNotEmptyArgs(Project.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Re-run unity test --affected each time a project file changes.", ShortName, "watch", "test", Project.ToArg());
}

/// <summary>
/// Print the Unity CLI version and build information.
/// <p>
/// Print the Unity CLI version and build information.
/// </p>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record UnityVersion(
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
    public UnityVersion(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public UnityVersion()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("version");

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "unity" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print the Unity CLI version and build information.", ShortName, "version");
}
