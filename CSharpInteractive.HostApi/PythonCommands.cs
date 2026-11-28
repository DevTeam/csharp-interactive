// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace HostApi;
using Internal.Py;

/// <summary>
/// Run the Python interpreter.
/// <p>
/// The <c>python</c> command runs a script file, a module or the code passed as a string, and passes the remaining arguments to the program in <c>sys.argv</c>. All the interpreter options precede the script, so they are accepted by this command line only before the <c>Script</c> and <c>ScriptArguments</c>.
/// </p>
/// <br/><a href="https://docs.python.org/3/using/cmdline.html#interface">Python command line</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Warnings">The warning control in the <c>action:message:category:module:lineno</c> form.</param>
/// <param name="ImplementationOptions">Set an implementation-specific option.</param>
/// <param name="ScriptArguments">The arguments passed to the program in <c>sys.argv</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="BytesWarnings">Issue warnings about converting bytes or bytearray to str and comparing bytes or bytearray with str or bytes with int.</param>
/// <param name="BytesWarningsAsErrors">Issue errors about converting bytes or bytearray to str and comparing bytes or bytearray with str or bytes with int.</param>
/// <param name="NoBytecode">Do not write the .pyc files on import.</param>
/// <param name="Code">The program passed in as a string. Terminates the option list.</param>
/// <param name="ParserDebug">Turn on the parser debugging output, only for the debug builds of Python.</param>
/// <param name="IgnoreEnvironment">Ignore the PYTHON* environment variables such as PYTHONPATH.</param>
/// <param name="Help">Print the help message and exit.</param>
/// <param name="Inspect">Inspect interactively after running the script.</param>
/// <param name="Isolated">Isolate Python from the user environment. Implies the <c>-E</c>, <c>-P</c> and <c>-s</c> options.</param>
/// <param name="Module">Run the library module as a script. Terminates the option list.</param>
/// <param name="Optimize">Remove the assert and __debug__-dependent statements.</param>
/// <param name="OptimizeDocStrings">Do the <c>-O</c> changes and also discard the docstrings.</param>
/// <param name="SafePath">Do not prepend a potentially unsafe path to sys.path.</param>
/// <param name="NoInteractiveVersion">Do not print the version and copyright messages on the interactive startup.</param>
/// <param name="NoUserSite">Do not add the user site directory to sys.path.</param>
/// <param name="NoSite">Do not imply the site import on initialization.</param>
/// <param name="Unbuffered">Force the stdout and stderr streams to be unbuffered.</param>
/// <param name="Verbose">Trace the import statements. Can be supplied multiple times to increase the verbosity.</param>
/// <param name="Version">Print the Python version number and exit.</param>
/// <param name="SkipFirstLine">Skip the first line of the source, allowing the use of the non-Unix forms of #!cmd.</param>
/// <param name="CheckHashBasedPyc">Control how Python invalidates the hash-based .pyc files: <c>always</c>, <c>default</c> or <c>never</c>.</param>
/// <param name="Script">The script file to run, <c>-</c> to read the program from the standard input.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record Python(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Warnings,
    IEnumerable<string> ImplementationOptions,
    IEnumerable<string> ScriptArguments,
    bool? BytesWarnings = null,
    bool? BytesWarningsAsErrors = null,
    bool? NoBytecode = null,
    string Code = "",
    bool? ParserDebug = null,
    bool? IgnoreEnvironment = null,
    bool? Help = null,
    bool? Inspect = null,
    bool? Isolated = null,
    string Module = "",
    bool? Optimize = null,
    bool? OptimizeDocStrings = null,
    bool? SafePath = null,
    bool? NoInteractiveVersion = null,
    bool? NoUserSite = null,
    bool? NoSite = null,
    bool? Unbuffered = null,
    bool? Verbose = null,
    bool? Version = null,
    bool? SkipFirstLine = null,
    string CheckHashBasedPyc = "",
    string Script = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public Python(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public Python()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "python");
        cmd = cmd.AddArgs(Warnings.ToArgs("-W", ""));
        cmd = cmd.AddArgs(ImplementationOptions.ToArgs("-X", ""));
        cmd = cmd.AddArgs(Code.ToArgs("-c", ""));
        cmd = cmd.AddArgs(Module.ToArgs("-m", ""));
        cmd = cmd.AddArgs(CheckHashBasedPyc.ToArgs("--check-hash-based-pycs", ""));
        cmd = cmd.AddBooleanArgs(
            ("-b", BytesWarnings),
            ("-bb", BytesWarningsAsErrors),
            ("-B", NoBytecode),
            ("-d", ParserDebug),
            ("-E", IgnoreEnvironment),
            ("-h", Help),
            ("-i", Inspect),
            ("-I", Isolated),
            ("-O", Optimize),
            ("-OO", OptimizeDocStrings),
            ("-P", SafePath),
            ("-q", NoInteractiveVersion),
            ("-s", NoUserSite),
            ("-S", NoSite),
            ("-u", Unbuffered),
            ("-v", Verbose),
            ("-V", Version),
            ("-x", SkipFirstLine)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Script.ToArg());
        cmd = cmd.AddNotEmptyArgs(ScriptArguments.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "python" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run the Python interpreter.", ShortName);
}

/// <summary>
/// Run any pip command.
/// <p>
/// The <c>pip</c> command manages the Python packages. The subcommand and its options are passed as the arguments, so any pip subcommand that has no typed command line, for example <c>new Pip("list", "--format", "json")</c>, runs through this command line. The general pip options precede the arguments.
/// </p>
/// <br/><a href="https://pip.pypa.io/en/stable/cli/pip/">pip command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="TrustedHosts">Mark this host or host:port pair as trusted, even though it does not have a valid or any HTTPS.</param>
/// <param name="UseFeatures">Enable the new functionality that may be backward incompatible.</param>
/// <param name="UseDeprecated">Enable the deprecated functionality that will be removed in the future.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Debug">Let unhandled exceptions propagate outside the main subroutine instead of logging them to stderr.</param>
/// <param name="Isolated">Run pip in an isolated mode, ignoring environment variables and user configuration.</param>
/// <param name="RequireVirtualEnv">Allow pip to only run in a virtual environment and exit with an error otherwise.</param>
/// <param name="Python">Run pip with the specified Python interpreter.</param>
/// <param name="Verbose">Give more output. The option is additive and can be used up to 3 times.</param>
/// <param name="ShowVersion">Show the version and exit.</param>
/// <param name="Quiet">Give less output. The option is additive and can be used up to 3 times.</param>
/// <param name="Log">Path to a verbose appending log.</param>
/// <param name="NoInput">Disable prompting for input.</param>
/// <param name="KeyringProvider">Enable the credential lookup via the keyring library: <c>auto</c>, <c>disabled</c>, <c>import</c> or <c>subprocess</c>.</param>
/// <param name="Proxy">Use the proxy in the form <c>scheme://[user:passwd@]proxy.server:port</c>.</param>
/// <param name="Retries">The maximum number of retries each connection should attempt, 5 by default.</param>
/// <param name="Timeout">The socket timeout in seconds, 15 by default.</param>
/// <param name="ExistsAction">The default action when a path already exists: <c>s</c>witch, <c>i</c>gnore, <c>w</c>ipe, <c>b</c>ackup or <c>a</c>bort.</param>
/// <param name="Cert">Path to a PEM-encoded CA certificate bundle that overrides the default.</param>
/// <param name="ClientCert">Path to a single file with an SSL client certificate and its private key in PEM format.</param>
/// <param name="CacheDir">Store the cache data in the directory.</param>
/// <param name="NoCacheDir">Disable the cache.</param>
/// <param name="DisablePipVersionCheck">Do not periodically check PyPI for a new pip version.</param>
/// <param name="NoColor">Suppress the colored output.</param>
/// <param name="NoPythonVersionWarning">Silence the deprecation warnings for the upcoming unsupported Python versions.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record Pip(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> TrustedHosts,
    IEnumerable<string> UseFeatures,
    IEnumerable<string> UseDeprecated,
    bool? Debug = null,
    bool? Isolated = null,
    bool? RequireVirtualEnv = null,
    string Python = "",
    bool? Verbose = null,
    bool? ShowVersion = null,
    bool? Quiet = null,
    string Log = "",
    bool? NoInput = null,
    string KeyringProvider = "",
    string Proxy = "",
    int? Retries = null,
    int? Timeout = null,
    string ExistsAction = "",
    string Cert = "",
    string ClientCert = "",
    string CacheDir = "",
    bool? NoCacheDir = null,
    bool? DisablePipVersionCheck = null,
    bool? NoColor = null,
    bool? NoPythonVersionWarning = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public Pip(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public Pip()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "pip");
        cmd = cmd.AddArgs(TrustedHosts.ToArgs("--trusted-host", ""));
        cmd = cmd.AddArgs(UseFeatures.ToArgs("--use-feature", ""));
        cmd = cmd.AddArgs(UseDeprecated.ToArgs("--use-deprecated", ""));
        cmd = cmd.AddArgs(Python.ToArgs("--python", ""));
        cmd = cmd.AddArgs(Log.ToArgs("--log", ""));
        cmd = cmd.AddArgs(KeyringProvider.ToArgs("--keyring-provider", ""));
        cmd = cmd.AddArgs(Proxy.ToArgs("--proxy", ""));
        cmd = cmd.AddArgs(Retries.ToArgs("--retries", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(ExistsAction.ToArgs("--exists-action", ""));
        cmd = cmd.AddArgs(Cert.ToArgs("--cert", ""));
        cmd = cmd.AddArgs(ClientCert.ToArgs("--client-cert", ""));
        cmd = cmd.AddArgs(CacheDir.ToArgs("--cache-dir", ""));
        cmd = cmd.AddBooleanArgs(
            ("--debug", Debug),
            ("--isolated", Isolated),
            ("--require-virtualenv", RequireVirtualEnv),
            ("--verbose", Verbose),
            ("--version", ShowVersion),
            ("--quiet", Quiet),
            ("--no-input", NoInput),
            ("--no-cache-dir", NoCacheDir),
            ("--disable-pip-version-check", DisablePipVersionCheck),
            ("--no-color", NoColor),
            ("--no-python-version-warning", NoPythonVersionWarning)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "pip" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run any pip command.", ShortName);
}

/// <summary>
/// Install the Python packages.
/// <p>
/// The <c>pip install</c> command installs the packages from PyPI and other indexes by the requirement specifiers, from the VCS project URLs, the local project directories and the local or remote source archives, and from the requirements files.
/// </p>
/// <br/><a href="https://pip.pypa.io/en/stable/cli/pip_install/">pip install command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="TrustedHosts">Mark this host or host:port pair as trusted, even though it does not have a valid or any HTTPS.</param>
/// <param name="UseFeatures">Enable the new functionality that may be backward incompatible.</param>
/// <param name="UseDeprecated">Enable the deprecated functionality that will be removed in the future.</param>
/// <param name="ExtraIndexUrls">The extra URLs of package indexes to use in addition to the index URL.</param>
/// <param name="FindLinks">The URLs or paths to look for the archives of the packages.</param>
/// <param name="Requirements">Use the given requirements file. The option can be used multiple times.</param>
/// <param name="Constraints">Constrain the versions using the given constraints file. The option can be used multiple times.</param>
/// <param name="Editables">Install a project in the editable mode from a local project path or a VCS URL.</param>
/// <param name="Platforms">Use only the wheels compatible with the platform. The option can be used multiple times.</param>
/// <param name="Abis">Use only the wheels compatible with the Python ABI. The option can be used multiple times.</param>
/// <param name="ConfigSettings">The configuration settings passed to the PEP 517 build backend in the <c>KEY=VALUE</c> form.</param>
/// <param name="GlobalOptions">The extra global options supplied to the setup.py call before the install or bdist_wheel command.</param>
/// <param name="NoBinary">Do not use the binary packages, either <c>:all:</c>, <c>:none:</c> or the package names.</param>
/// <param name="OnlyBinary">Do not use the source packages, either <c>:all:</c>, <c>:none:</c> or the package names.</param>
/// <param name="Packages">The requirement specifiers, VCS URLs, local paths or archives to install.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Debug">Let unhandled exceptions propagate outside the main subroutine instead of logging them to stderr.</param>
/// <param name="Isolated">Run pip in an isolated mode, ignoring environment variables and user configuration.</param>
/// <param name="RequireVirtualEnv">Allow pip to only run in a virtual environment and exit with an error otherwise.</param>
/// <param name="Python">Run pip with the specified Python interpreter.</param>
/// <param name="Verbose">Give more output. The option is additive and can be used up to 3 times.</param>
/// <param name="ShowVersion">Show the version and exit.</param>
/// <param name="Quiet">Give less output. The option is additive and can be used up to 3 times.</param>
/// <param name="Log">Path to a verbose appending log.</param>
/// <param name="NoInput">Disable prompting for input.</param>
/// <param name="KeyringProvider">Enable the credential lookup via the keyring library: <c>auto</c>, <c>disabled</c>, <c>import</c> or <c>subprocess</c>.</param>
/// <param name="Proxy">Use the proxy in the form <c>scheme://[user:passwd@]proxy.server:port</c>.</param>
/// <param name="Retries">The maximum number of retries each connection should attempt, 5 by default.</param>
/// <param name="Timeout">The socket timeout in seconds, 15 by default.</param>
/// <param name="ExistsAction">The default action when a path already exists: <c>s</c>witch, <c>i</c>gnore, <c>w</c>ipe, <c>b</c>ackup or <c>a</c>bort.</param>
/// <param name="Cert">Path to a PEM-encoded CA certificate bundle that overrides the default.</param>
/// <param name="ClientCert">Path to a single file with an SSL client certificate and its private key in PEM format.</param>
/// <param name="CacheDir">Store the cache data in the directory.</param>
/// <param name="NoCacheDir">Disable the cache.</param>
/// <param name="DisablePipVersionCheck">Do not periodically check PyPI for a new pip version.</param>
/// <param name="NoColor">Suppress the colored output.</param>
/// <param name="NoPythonVersionWarning">Silence the deprecation warnings for the upcoming unsupported Python versions.</param>
/// <param name="IndexUrl">The base URL of the Python Package Index, <c>https://pypi.org/simple</c> by default.</param>
/// <param name="NoIndex">Ignore the package index and look only at the find-links URLs.</param>
/// <param name="NoDeps">Do not install the package dependencies.</param>
/// <param name="Pre">Include the pre-release and development versions.</param>
/// <param name="DryRun">Do not install anything, just print what would be installed.</param>
/// <param name="Target">Install the packages into the directory.</param>
/// <param name="PythonVersion">The Python interpreter version to use for the wheel and Requires-Python compatibility checks.</param>
/// <param name="Implementation">Use only the wheels compatible with the Python implementation, for example <c>cp</c>, <c>pp</c>, <c>jy</c> or <c>ip</c>.</param>
/// <param name="User">Install to the Python user install directory for the platform.</param>
/// <param name="Root">Install everything relative to this alternate root directory.</param>
/// <param name="Prefix">The installation prefix where lib, bin and the other top-level folders are placed.</param>
/// <param name="Src">The directory to check out the editable projects into.</param>
/// <param name="Upgrade">Upgrade the specified packages to the newest available versions.</param>
/// <param name="UpgradeStrategy">How the dependency upgrading is handled: <c>only-if-needed</c> (the default) or <c>eager</c>.</param>
/// <param name="ForceReinstall">Reinstall all the packages even if they are already up-to-date.</param>
/// <param name="IgnoreInstalled">Ignore the installed packages and overwrite them.</param>
/// <param name="IgnoreRequiresPython">Ignore the Requires-Python information.</param>
/// <param name="NoBuildIsolation">Disable the isolation when building a modern source distribution.</param>
/// <param name="UsePep517">Use PEP 517 for building the source distributions.</param>
/// <param name="CheckBuildDependencies">Check the build dependencies when PEP 517 is used.</param>
/// <param name="BreakSystemPackages">Allow pip to modify an externally managed Python installation.</param>
/// <param name="Compile">Compile the Python source files to bytecode.</param>
/// <param name="NoCompile">Do not compile the Python source files to bytecode.</param>
/// <param name="NoWarnScriptLocation">Do not warn when the scripts are installed outside PATH.</param>
/// <param name="NoWarnConflicts">Do not warn about the broken dependencies.</param>
/// <param name="PreferBinary">Prefer the binary packages over the source packages even if the source packages are newer.</param>
/// <param name="RequireHashes">Require a hash to check each requirement against for the repeatable installs.</param>
/// <param name="ProgressBar">Whether the progress bar should be used: <c>on</c>, <c>off</c> or <c>raw</c>.</param>
/// <param name="RootUserAction">The action when pip is run as a root user: <c>warn</c> (the default) or <c>ignore</c>.</param>
/// <param name="Report">Generate a JSON file describing what pip did to install the requirements.</param>
/// <param name="NoClean">Do not clean up the build directories.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PipInstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> TrustedHosts,
    IEnumerable<string> UseFeatures,
    IEnumerable<string> UseDeprecated,
    IEnumerable<string> ExtraIndexUrls,
    IEnumerable<string> FindLinks,
    IEnumerable<string> Requirements,
    IEnumerable<string> Constraints,
    IEnumerable<string> Editables,
    IEnumerable<string> Platforms,
    IEnumerable<string> Abis,
    IEnumerable<string> ConfigSettings,
    IEnumerable<string> GlobalOptions,
    IEnumerable<string> NoBinary,
    IEnumerable<string> OnlyBinary,
    IEnumerable<string> Packages,
    bool? Debug = null,
    bool? Isolated = null,
    bool? RequireVirtualEnv = null,
    string Python = "",
    bool? Verbose = null,
    bool? ShowVersion = null,
    bool? Quiet = null,
    string Log = "",
    bool? NoInput = null,
    string KeyringProvider = "",
    string Proxy = "",
    int? Retries = null,
    int? Timeout = null,
    string ExistsAction = "",
    string Cert = "",
    string ClientCert = "",
    string CacheDir = "",
    bool? NoCacheDir = null,
    bool? DisablePipVersionCheck = null,
    bool? NoColor = null,
    bool? NoPythonVersionWarning = null,
    string IndexUrl = "",
    bool? NoIndex = null,
    bool? NoDeps = null,
    bool? Pre = null,
    bool? DryRun = null,
    string Target = "",
    string PythonVersion = "",
    string Implementation = "",
    bool? User = null,
    string Root = "",
    string Prefix = "",
    string Src = "",
    bool? Upgrade = null,
    string UpgradeStrategy = "",
    bool? ForceReinstall = null,
    bool? IgnoreInstalled = null,
    bool? IgnoreRequiresPython = null,
    bool? NoBuildIsolation = null,
    bool? UsePep517 = null,
    bool? CheckBuildDependencies = null,
    bool? BreakSystemPackages = null,
    bool? Compile = null,
    bool? NoCompile = null,
    bool? NoWarnScriptLocation = null,
    bool? NoWarnConflicts = null,
    bool? PreferBinary = null,
    bool? RequireHashes = null,
    string ProgressBar = "",
    string RootUserAction = "",
    string Report = "",
    bool? NoClean = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PipInstall(params string[] args)
        : this(args, [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PipInstall()
        : this([], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "pip");
        cmd = cmd.AddNotEmptyArgs("install");
        cmd = cmd.AddArgs(TrustedHosts.ToArgs("--trusted-host", ""));
        cmd = cmd.AddArgs(UseFeatures.ToArgs("--use-feature", ""));
        cmd = cmd.AddArgs(UseDeprecated.ToArgs("--use-deprecated", ""));
        cmd = cmd.AddArgs(ExtraIndexUrls.ToArgs("--extra-index-url", ""));
        cmd = cmd.AddArgs(FindLinks.ToArgs("--find-links", ""));
        cmd = cmd.AddArgs(Requirements.ToArgs("--requirement", ""));
        cmd = cmd.AddArgs(Constraints.ToArgs("--constraint", ""));
        cmd = cmd.AddArgs(Editables.ToArgs("--editable", ""));
        cmd = cmd.AddArgs(Platforms.ToArgs("--platform", ""));
        cmd = cmd.AddArgs(Abis.ToArgs("--abi", ""));
        cmd = cmd.AddArgs(ConfigSettings.ToArgs("--config-settings", ""));
        cmd = cmd.AddArgs(GlobalOptions.ToArgs("--global-option", ""));
        cmd = cmd.AddArgs(NoBinary.ToArgs("--no-binary", ""));
        cmd = cmd.AddArgs(OnlyBinary.ToArgs("--only-binary", ""));
        cmd = cmd.AddArgs(Python.ToArgs("--python", ""));
        cmd = cmd.AddArgs(Log.ToArgs("--log", ""));
        cmd = cmd.AddArgs(KeyringProvider.ToArgs("--keyring-provider", ""));
        cmd = cmd.AddArgs(Proxy.ToArgs("--proxy", ""));
        cmd = cmd.AddArgs(Retries.ToArgs("--retries", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(ExistsAction.ToArgs("--exists-action", ""));
        cmd = cmd.AddArgs(Cert.ToArgs("--cert", ""));
        cmd = cmd.AddArgs(ClientCert.ToArgs("--client-cert", ""));
        cmd = cmd.AddArgs(CacheDir.ToArgs("--cache-dir", ""));
        cmd = cmd.AddArgs(IndexUrl.ToArgs("--index-url", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(PythonVersion.ToArgs("--python-version", ""));
        cmd = cmd.AddArgs(Implementation.ToArgs("--implementation", ""));
        cmd = cmd.AddArgs(Root.ToArgs("--root", ""));
        cmd = cmd.AddArgs(Prefix.ToArgs("--prefix", ""));
        cmd = cmd.AddArgs(Src.ToArgs("--src", ""));
        cmd = cmd.AddArgs(UpgradeStrategy.ToArgs("--upgrade-strategy", ""));
        cmd = cmd.AddArgs(ProgressBar.ToArgs("--progress-bar", ""));
        cmd = cmd.AddArgs(RootUserAction.ToArgs("--root-user-action", ""));
        cmd = cmd.AddArgs(Report.ToArgs("--report", ""));
        cmd = cmd.AddBooleanArgs(
            ("--debug", Debug),
            ("--isolated", Isolated),
            ("--require-virtualenv", RequireVirtualEnv),
            ("--verbose", Verbose),
            ("--version", ShowVersion),
            ("--quiet", Quiet),
            ("--no-input", NoInput),
            ("--no-cache-dir", NoCacheDir),
            ("--disable-pip-version-check", DisablePipVersionCheck),
            ("--no-color", NoColor),
            ("--no-python-version-warning", NoPythonVersionWarning),
            ("--no-index", NoIndex),
            ("--no-deps", NoDeps),
            ("--pre", Pre),
            ("--dry-run", DryRun),
            ("--user", User),
            ("--upgrade", Upgrade),
            ("--force-reinstall", ForceReinstall),
            ("--ignore-installed", IgnoreInstalled),
            ("--ignore-requires-python", IgnoreRequiresPython),
            ("--no-build-isolation", NoBuildIsolation),
            ("--use-pep517", UsePep517),
            ("--check-build-dependencies", CheckBuildDependencies),
            ("--break-system-packages", BreakSystemPackages),
            ("--compile", Compile),
            ("--no-compile", NoCompile),
            ("--no-warn-script-location", NoWarnScriptLocation),
            ("--no-warn-conflicts", NoWarnConflicts),
            ("--prefer-binary", PreferBinary),
            ("--require-hashes", RequireHashes),
            ("--no-clean", NoClean)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Packages.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "pip" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install the Python packages.", ShortName, "install");
}

/// <summary>
/// Uninstall the Python packages.
/// <p>
/// The <c>pip uninstall</c> command removes the installed packages. The pure distutils packages installed with <c>python setup.py install</c> and the script wrappers installed with <c>python setup.py develop</c> cannot be uninstalled.
/// </p>
/// <br/><a href="https://pip.pypa.io/en/stable/cli/pip_uninstall/">pip uninstall command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="TrustedHosts">Mark this host or host:port pair as trusted, even though it does not have a valid or any HTTPS.</param>
/// <param name="UseFeatures">Enable the new functionality that may be backward incompatible.</param>
/// <param name="UseDeprecated">Enable the deprecated functionality that will be removed in the future.</param>
/// <param name="Requirements">Uninstall all the packages listed in the given requirements file.</param>
/// <param name="Packages">The installed packages to uninstall.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Debug">Let unhandled exceptions propagate outside the main subroutine instead of logging them to stderr.</param>
/// <param name="Isolated">Run pip in an isolated mode, ignoring environment variables and user configuration.</param>
/// <param name="RequireVirtualEnv">Allow pip to only run in a virtual environment and exit with an error otherwise.</param>
/// <param name="Python">Run pip with the specified Python interpreter.</param>
/// <param name="Verbose">Give more output. The option is additive and can be used up to 3 times.</param>
/// <param name="ShowVersion">Show the version and exit.</param>
/// <param name="Quiet">Give less output. The option is additive and can be used up to 3 times.</param>
/// <param name="Log">Path to a verbose appending log.</param>
/// <param name="NoInput">Disable prompting for input.</param>
/// <param name="KeyringProvider">Enable the credential lookup via the keyring library: <c>auto</c>, <c>disabled</c>, <c>import</c> or <c>subprocess</c>.</param>
/// <param name="Proxy">Use the proxy in the form <c>scheme://[user:passwd@]proxy.server:port</c>.</param>
/// <param name="Retries">The maximum number of retries each connection should attempt, 5 by default.</param>
/// <param name="Timeout">The socket timeout in seconds, 15 by default.</param>
/// <param name="ExistsAction">The default action when a path already exists: <c>s</c>witch, <c>i</c>gnore, <c>w</c>ipe, <c>b</c>ackup or <c>a</c>bort.</param>
/// <param name="Cert">Path to a PEM-encoded CA certificate bundle that overrides the default.</param>
/// <param name="ClientCert">Path to a single file with an SSL client certificate and its private key in PEM format.</param>
/// <param name="CacheDir">Store the cache data in the directory.</param>
/// <param name="NoCacheDir">Disable the cache.</param>
/// <param name="DisablePipVersionCheck">Do not periodically check PyPI for a new pip version.</param>
/// <param name="NoColor">Suppress the colored output.</param>
/// <param name="NoPythonVersionWarning">Silence the deprecation warnings for the upcoming unsupported Python versions.</param>
/// <param name="Yes">Do not ask for the confirmation of the uninstall deletions.</param>
/// <param name="RootUserAction">The action when pip is run as a root user: <c>warn</c> (the default) or <c>ignore</c>.</param>
/// <param name="BreakSystemPackages">Allow pip to modify an externally managed Python installation.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PipUninstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> TrustedHosts,
    IEnumerable<string> UseFeatures,
    IEnumerable<string> UseDeprecated,
    IEnumerable<string> Requirements,
    IEnumerable<string> Packages,
    bool? Debug = null,
    bool? Isolated = null,
    bool? RequireVirtualEnv = null,
    string Python = "",
    bool? Verbose = null,
    bool? ShowVersion = null,
    bool? Quiet = null,
    string Log = "",
    bool? NoInput = null,
    string KeyringProvider = "",
    string Proxy = "",
    int? Retries = null,
    int? Timeout = null,
    string ExistsAction = "",
    string Cert = "",
    string ClientCert = "",
    string CacheDir = "",
    bool? NoCacheDir = null,
    bool? DisablePipVersionCheck = null,
    bool? NoColor = null,
    bool? NoPythonVersionWarning = null,
    bool? Yes = null,
    string RootUserAction = "",
    bool? BreakSystemPackages = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PipUninstall(params string[] args)
        : this(args, [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PipUninstall()
        : this([], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "pip");
        cmd = cmd.AddNotEmptyArgs("uninstall");
        cmd = cmd.AddArgs(TrustedHosts.ToArgs("--trusted-host", ""));
        cmd = cmd.AddArgs(UseFeatures.ToArgs("--use-feature", ""));
        cmd = cmd.AddArgs(UseDeprecated.ToArgs("--use-deprecated", ""));
        cmd = cmd.AddArgs(Requirements.ToArgs("--requirement", ""));
        cmd = cmd.AddArgs(Python.ToArgs("--python", ""));
        cmd = cmd.AddArgs(Log.ToArgs("--log", ""));
        cmd = cmd.AddArgs(KeyringProvider.ToArgs("--keyring-provider", ""));
        cmd = cmd.AddArgs(Proxy.ToArgs("--proxy", ""));
        cmd = cmd.AddArgs(Retries.ToArgs("--retries", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(ExistsAction.ToArgs("--exists-action", ""));
        cmd = cmd.AddArgs(Cert.ToArgs("--cert", ""));
        cmd = cmd.AddArgs(ClientCert.ToArgs("--client-cert", ""));
        cmd = cmd.AddArgs(CacheDir.ToArgs("--cache-dir", ""));
        cmd = cmd.AddArgs(RootUserAction.ToArgs("--root-user-action", ""));
        cmd = cmd.AddBooleanArgs(
            ("--debug", Debug),
            ("--isolated", Isolated),
            ("--require-virtualenv", RequireVirtualEnv),
            ("--verbose", Verbose),
            ("--version", ShowVersion),
            ("--quiet", Quiet),
            ("--no-input", NoInput),
            ("--no-cache-dir", NoCacheDir),
            ("--disable-pip-version-check", DisablePipVersionCheck),
            ("--no-color", NoColor),
            ("--no-python-version-warning", NoPythonVersionWarning),
            ("--yes", Yes),
            ("--break-system-packages", BreakSystemPackages)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Packages.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "pip" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Uninstall the Python packages.", ShortName, "uninstall");
}

/// <summary>
/// List the installed Python packages.
/// <p>
/// The <c>pip list</c> command lists the installed packages, including the editable ones, in a case-insensitive sorted order.
/// </p>
/// <br/><a href="https://pip.pypa.io/en/stable/cli/pip_list/">pip list command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="TrustedHosts">Mark this host or host:port pair as trusted, even though it does not have a valid or any HTTPS.</param>
/// <param name="UseFeatures">Enable the new functionality that may be backward incompatible.</param>
/// <param name="UseDeprecated">Enable the deprecated functionality that will be removed in the future.</param>
/// <param name="ExtraIndexUrls">The extra URLs of package indexes to use in addition to the index URL.</param>
/// <param name="FindLinks">The URLs or paths to look for the archives of the packages.</param>
/// <param name="Paths">Restrict to the specified installation path. The option can be used multiple times.</param>
/// <param name="Excludes">Exclude the specified package from the output.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Debug">Let unhandled exceptions propagate outside the main subroutine instead of logging them to stderr.</param>
/// <param name="Isolated">Run pip in an isolated mode, ignoring environment variables and user configuration.</param>
/// <param name="RequireVirtualEnv">Allow pip to only run in a virtual environment and exit with an error otherwise.</param>
/// <param name="Python">Run pip with the specified Python interpreter.</param>
/// <param name="Verbose">Give more output. The option is additive and can be used up to 3 times.</param>
/// <param name="ShowVersion">Show the version and exit.</param>
/// <param name="Quiet">Give less output. The option is additive and can be used up to 3 times.</param>
/// <param name="Log">Path to a verbose appending log.</param>
/// <param name="NoInput">Disable prompting for input.</param>
/// <param name="KeyringProvider">Enable the credential lookup via the keyring library: <c>auto</c>, <c>disabled</c>, <c>import</c> or <c>subprocess</c>.</param>
/// <param name="Proxy">Use the proxy in the form <c>scheme://[user:passwd@]proxy.server:port</c>.</param>
/// <param name="Retries">The maximum number of retries each connection should attempt, 5 by default.</param>
/// <param name="Timeout">The socket timeout in seconds, 15 by default.</param>
/// <param name="ExistsAction">The default action when a path already exists: <c>s</c>witch, <c>i</c>gnore, <c>w</c>ipe, <c>b</c>ackup or <c>a</c>bort.</param>
/// <param name="Cert">Path to a PEM-encoded CA certificate bundle that overrides the default.</param>
/// <param name="ClientCert">Path to a single file with an SSL client certificate and its private key in PEM format.</param>
/// <param name="CacheDir">Store the cache data in the directory.</param>
/// <param name="NoCacheDir">Disable the cache.</param>
/// <param name="DisablePipVersionCheck">Do not periodically check PyPI for a new pip version.</param>
/// <param name="NoColor">Suppress the colored output.</param>
/// <param name="NoPythonVersionWarning">Silence the deprecation warnings for the upcoming unsupported Python versions.</param>
/// <param name="IndexUrl">The base URL of the Python Package Index, <c>https://pypi.org/simple</c> by default.</param>
/// <param name="NoIndex">Ignore the package index and look only at the find-links URLs.</param>
/// <param name="Outdated">List the outdated packages.</param>
/// <param name="Uptodate">List the up-to-date packages.</param>
/// <param name="Editable">List the editable projects only.</param>
/// <param name="Local">In a virtualenv with global access, do not output or list the globally installed packages.</param>
/// <param name="User">Use only the packages installed in the user site.</param>
/// <param name="Pre">Include the pre-release and development versions.</param>
/// <param name="Format">The output format: <c>columns</c> (the default), <c>freeze</c> or <c>json</c>.</param>
/// <param name="NotRequired">List the packages that are not dependencies of the installed packages.</param>
/// <param name="ExcludeEditable">Exclude the editable packages from the output.</param>
/// <param name="IncludeEditable">Include the editable packages in the output.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PipList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> TrustedHosts,
    IEnumerable<string> UseFeatures,
    IEnumerable<string> UseDeprecated,
    IEnumerable<string> ExtraIndexUrls,
    IEnumerable<string> FindLinks,
    IEnumerable<string> Paths,
    IEnumerable<string> Excludes,
    bool? Debug = null,
    bool? Isolated = null,
    bool? RequireVirtualEnv = null,
    string Python = "",
    bool? Verbose = null,
    bool? ShowVersion = null,
    bool? Quiet = null,
    string Log = "",
    bool? NoInput = null,
    string KeyringProvider = "",
    string Proxy = "",
    int? Retries = null,
    int? Timeout = null,
    string ExistsAction = "",
    string Cert = "",
    string ClientCert = "",
    string CacheDir = "",
    bool? NoCacheDir = null,
    bool? DisablePipVersionCheck = null,
    bool? NoColor = null,
    bool? NoPythonVersionWarning = null,
    string IndexUrl = "",
    bool? NoIndex = null,
    bool? Outdated = null,
    bool? Uptodate = null,
    bool? Editable = null,
    bool? Local = null,
    bool? User = null,
    bool? Pre = null,
    string Format = "",
    bool? NotRequired = null,
    bool? ExcludeEditable = null,
    bool? IncludeEditable = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PipList(params string[] args)
        : this(args, [], [], [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PipList()
        : this([], [], [], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "pip");
        cmd = cmd.AddNotEmptyArgs("list");
        cmd = cmd.AddArgs(TrustedHosts.ToArgs("--trusted-host", ""));
        cmd = cmd.AddArgs(UseFeatures.ToArgs("--use-feature", ""));
        cmd = cmd.AddArgs(UseDeprecated.ToArgs("--use-deprecated", ""));
        cmd = cmd.AddArgs(ExtraIndexUrls.ToArgs("--extra-index-url", ""));
        cmd = cmd.AddArgs(FindLinks.ToArgs("--find-links", ""));
        cmd = cmd.AddArgs(Paths.ToArgs("--path", ""));
        cmd = cmd.AddArgs(Excludes.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(Python.ToArgs("--python", ""));
        cmd = cmd.AddArgs(Log.ToArgs("--log", ""));
        cmd = cmd.AddArgs(KeyringProvider.ToArgs("--keyring-provider", ""));
        cmd = cmd.AddArgs(Proxy.ToArgs("--proxy", ""));
        cmd = cmd.AddArgs(Retries.ToArgs("--retries", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(ExistsAction.ToArgs("--exists-action", ""));
        cmd = cmd.AddArgs(Cert.ToArgs("--cert", ""));
        cmd = cmd.AddArgs(ClientCert.ToArgs("--client-cert", ""));
        cmd = cmd.AddArgs(CacheDir.ToArgs("--cache-dir", ""));
        cmd = cmd.AddArgs(IndexUrl.ToArgs("--index-url", ""));
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddBooleanArgs(
            ("--debug", Debug),
            ("--isolated", Isolated),
            ("--require-virtualenv", RequireVirtualEnv),
            ("--verbose", Verbose),
            ("--version", ShowVersion),
            ("--quiet", Quiet),
            ("--no-input", NoInput),
            ("--no-cache-dir", NoCacheDir),
            ("--disable-pip-version-check", DisablePipVersionCheck),
            ("--no-color", NoColor),
            ("--no-python-version-warning", NoPythonVersionWarning),
            ("--no-index", NoIndex),
            ("--outdated", Outdated),
            ("--uptodate", Uptodate),
            ("--editable", Editable),
            ("--local", Local),
            ("--user", User),
            ("--pre", Pre),
            ("--not-required", NotRequired),
            ("--exclude-editable", ExcludeEditable),
            ("--include-editable", IncludeEditable)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "pip" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List the installed Python packages.", ShortName, "list");
}

/// <summary>
/// Show information about the installed Python packages.
/// <p>
/// The <c>pip show</c> command shows the information about the installed packages in the RFC-compliant mail header format.
/// </p>
/// <br/><a href="https://pip.pypa.io/en/stable/cli/pip_show/">pip show command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="TrustedHosts">Mark this host or host:port pair as trusted, even though it does not have a valid or any HTTPS.</param>
/// <param name="UseFeatures">Enable the new functionality that may be backward incompatible.</param>
/// <param name="UseDeprecated">Enable the deprecated functionality that will be removed in the future.</param>
/// <param name="Packages">The installed packages to show.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Debug">Let unhandled exceptions propagate outside the main subroutine instead of logging them to stderr.</param>
/// <param name="Isolated">Run pip in an isolated mode, ignoring environment variables and user configuration.</param>
/// <param name="RequireVirtualEnv">Allow pip to only run in a virtual environment and exit with an error otherwise.</param>
/// <param name="Python">Run pip with the specified Python interpreter.</param>
/// <param name="Verbose">Give more output. The option is additive and can be used up to 3 times.</param>
/// <param name="ShowVersion">Show the version and exit.</param>
/// <param name="Quiet">Give less output. The option is additive and can be used up to 3 times.</param>
/// <param name="Log">Path to a verbose appending log.</param>
/// <param name="NoInput">Disable prompting for input.</param>
/// <param name="KeyringProvider">Enable the credential lookup via the keyring library: <c>auto</c>, <c>disabled</c>, <c>import</c> or <c>subprocess</c>.</param>
/// <param name="Proxy">Use the proxy in the form <c>scheme://[user:passwd@]proxy.server:port</c>.</param>
/// <param name="Retries">The maximum number of retries each connection should attempt, 5 by default.</param>
/// <param name="Timeout">The socket timeout in seconds, 15 by default.</param>
/// <param name="ExistsAction">The default action when a path already exists: <c>s</c>witch, <c>i</c>gnore, <c>w</c>ipe, <c>b</c>ackup or <c>a</c>bort.</param>
/// <param name="Cert">Path to a PEM-encoded CA certificate bundle that overrides the default.</param>
/// <param name="ClientCert">Path to a single file with an SSL client certificate and its private key in PEM format.</param>
/// <param name="CacheDir">Store the cache data in the directory.</param>
/// <param name="NoCacheDir">Disable the cache.</param>
/// <param name="DisablePipVersionCheck">Do not periodically check PyPI for a new pip version.</param>
/// <param name="NoColor">Suppress the colored output.</param>
/// <param name="NoPythonVersionWarning">Silence the deprecation warnings for the upcoming unsupported Python versions.</param>
/// <param name="Files">Show the full list of the installed files for each package.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PipShow(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> TrustedHosts,
    IEnumerable<string> UseFeatures,
    IEnumerable<string> UseDeprecated,
    IEnumerable<string> Packages,
    bool? Debug = null,
    bool? Isolated = null,
    bool? RequireVirtualEnv = null,
    string Python = "",
    bool? Verbose = null,
    bool? ShowVersion = null,
    bool? Quiet = null,
    string Log = "",
    bool? NoInput = null,
    string KeyringProvider = "",
    string Proxy = "",
    int? Retries = null,
    int? Timeout = null,
    string ExistsAction = "",
    string Cert = "",
    string ClientCert = "",
    string CacheDir = "",
    bool? NoCacheDir = null,
    bool? DisablePipVersionCheck = null,
    bool? NoColor = null,
    bool? NoPythonVersionWarning = null,
    bool? Files = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PipShow(params string[] args)
        : this(args, [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PipShow()
        : this([], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "pip");
        cmd = cmd.AddNotEmptyArgs("show");
        cmd = cmd.AddArgs(TrustedHosts.ToArgs("--trusted-host", ""));
        cmd = cmd.AddArgs(UseFeatures.ToArgs("--use-feature", ""));
        cmd = cmd.AddArgs(UseDeprecated.ToArgs("--use-deprecated", ""));
        cmd = cmd.AddArgs(Python.ToArgs("--python", ""));
        cmd = cmd.AddArgs(Log.ToArgs("--log", ""));
        cmd = cmd.AddArgs(KeyringProvider.ToArgs("--keyring-provider", ""));
        cmd = cmd.AddArgs(Proxy.ToArgs("--proxy", ""));
        cmd = cmd.AddArgs(Retries.ToArgs("--retries", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(ExistsAction.ToArgs("--exists-action", ""));
        cmd = cmd.AddArgs(Cert.ToArgs("--cert", ""));
        cmd = cmd.AddArgs(ClientCert.ToArgs("--client-cert", ""));
        cmd = cmd.AddArgs(CacheDir.ToArgs("--cache-dir", ""));
        cmd = cmd.AddBooleanArgs(
            ("--debug", Debug),
            ("--isolated", Isolated),
            ("--require-virtualenv", RequireVirtualEnv),
            ("--verbose", Verbose),
            ("--version", ShowVersion),
            ("--quiet", Quiet),
            ("--no-input", NoInput),
            ("--no-cache-dir", NoCacheDir),
            ("--disable-pip-version-check", DisablePipVersionCheck),
            ("--no-color", NoColor),
            ("--no-python-version-warning", NoPythonVersionWarning),
            ("--files", Files)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Packages.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "pip" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show information about the installed Python packages.", ShortName, "show");
}

/// <summary>
/// Output the installed packages in the requirements format.
/// <p>
/// The <c>pip freeze</c> command outputs the installed packages in the requirements format, sorted case-insensitively, so the output can be used as a requirements file.
/// </p>
/// <br/><a href="https://pip.pypa.io/en/stable/cli/pip_freeze/">pip freeze command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="TrustedHosts">Mark this host or host:port pair as trusted, even though it does not have a valid or any HTTPS.</param>
/// <param name="UseFeatures">Enable the new functionality that may be backward incompatible.</param>
/// <param name="UseDeprecated">Enable the deprecated functionality that will be removed in the future.</param>
/// <param name="Requirements">Use the order in the given requirements file and its comments when generating the output.</param>
/// <param name="Paths">Restrict to the specified installation path. The option can be used multiple times.</param>
/// <param name="Excludes">Exclude the specified package from the output.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Debug">Let unhandled exceptions propagate outside the main subroutine instead of logging them to stderr.</param>
/// <param name="Isolated">Run pip in an isolated mode, ignoring environment variables and user configuration.</param>
/// <param name="RequireVirtualEnv">Allow pip to only run in a virtual environment and exit with an error otherwise.</param>
/// <param name="Python">Run pip with the specified Python interpreter.</param>
/// <param name="Verbose">Give more output. The option is additive and can be used up to 3 times.</param>
/// <param name="ShowVersion">Show the version and exit.</param>
/// <param name="Quiet">Give less output. The option is additive and can be used up to 3 times.</param>
/// <param name="Log">Path to a verbose appending log.</param>
/// <param name="NoInput">Disable prompting for input.</param>
/// <param name="KeyringProvider">Enable the credential lookup via the keyring library: <c>auto</c>, <c>disabled</c>, <c>import</c> or <c>subprocess</c>.</param>
/// <param name="Proxy">Use the proxy in the form <c>scheme://[user:passwd@]proxy.server:port</c>.</param>
/// <param name="Retries">The maximum number of retries each connection should attempt, 5 by default.</param>
/// <param name="Timeout">The socket timeout in seconds, 15 by default.</param>
/// <param name="ExistsAction">The default action when a path already exists: <c>s</c>witch, <c>i</c>gnore, <c>w</c>ipe, <c>b</c>ackup or <c>a</c>bort.</param>
/// <param name="Cert">Path to a PEM-encoded CA certificate bundle that overrides the default.</param>
/// <param name="ClientCert">Path to a single file with an SSL client certificate and its private key in PEM format.</param>
/// <param name="CacheDir">Store the cache data in the directory.</param>
/// <param name="NoCacheDir">Disable the cache.</param>
/// <param name="DisablePipVersionCheck">Do not periodically check PyPI for a new pip version.</param>
/// <param name="NoColor">Suppress the colored output.</param>
/// <param name="NoPythonVersionWarning">Silence the deprecation warnings for the upcoming unsupported Python versions.</param>
/// <param name="Local">In a virtualenv with global access, do not output the globally installed packages.</param>
/// <param name="User">Use only the packages installed in the user site.</param>
/// <param name="All">Do not skip the pip, setuptools, distribute and wheel packages in the output.</param>
/// <param name="ExcludeEditable">Exclude the editable packages from the output.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PipFreeze(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> TrustedHosts,
    IEnumerable<string> UseFeatures,
    IEnumerable<string> UseDeprecated,
    IEnumerable<string> Requirements,
    IEnumerable<string> Paths,
    IEnumerable<string> Excludes,
    bool? Debug = null,
    bool? Isolated = null,
    bool? RequireVirtualEnv = null,
    string Python = "",
    bool? Verbose = null,
    bool? ShowVersion = null,
    bool? Quiet = null,
    string Log = "",
    bool? NoInput = null,
    string KeyringProvider = "",
    string Proxy = "",
    int? Retries = null,
    int? Timeout = null,
    string ExistsAction = "",
    string Cert = "",
    string ClientCert = "",
    string CacheDir = "",
    bool? NoCacheDir = null,
    bool? DisablePipVersionCheck = null,
    bool? NoColor = null,
    bool? NoPythonVersionWarning = null,
    bool? Local = null,
    bool? User = null,
    bool? All = null,
    bool? ExcludeEditable = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PipFreeze(params string[] args)
        : this(args, [], [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PipFreeze()
        : this([], [], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "pip");
        cmd = cmd.AddNotEmptyArgs("freeze");
        cmd = cmd.AddArgs(TrustedHosts.ToArgs("--trusted-host", ""));
        cmd = cmd.AddArgs(UseFeatures.ToArgs("--use-feature", ""));
        cmd = cmd.AddArgs(UseDeprecated.ToArgs("--use-deprecated", ""));
        cmd = cmd.AddArgs(Requirements.ToArgs("--requirement", ""));
        cmd = cmd.AddArgs(Paths.ToArgs("--path", ""));
        cmd = cmd.AddArgs(Excludes.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(Python.ToArgs("--python", ""));
        cmd = cmd.AddArgs(Log.ToArgs("--log", ""));
        cmd = cmd.AddArgs(KeyringProvider.ToArgs("--keyring-provider", ""));
        cmd = cmd.AddArgs(Proxy.ToArgs("--proxy", ""));
        cmd = cmd.AddArgs(Retries.ToArgs("--retries", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(ExistsAction.ToArgs("--exists-action", ""));
        cmd = cmd.AddArgs(Cert.ToArgs("--cert", ""));
        cmd = cmd.AddArgs(ClientCert.ToArgs("--client-cert", ""));
        cmd = cmd.AddArgs(CacheDir.ToArgs("--cache-dir", ""));
        cmd = cmd.AddBooleanArgs(
            ("--debug", Debug),
            ("--isolated", Isolated),
            ("--require-virtualenv", RequireVirtualEnv),
            ("--verbose", Verbose),
            ("--version", ShowVersion),
            ("--quiet", Quiet),
            ("--no-input", NoInput),
            ("--no-cache-dir", NoCacheDir),
            ("--disable-pip-version-check", DisablePipVersionCheck),
            ("--no-color", NoColor),
            ("--no-python-version-warning", NoPythonVersionWarning),
            ("--local", Local),
            ("--user", User),
            ("--all", All),
            ("--exclude-editable", ExcludeEditable)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "pip" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Output the installed packages in the requirements format.", ShortName, "freeze");
}

/// <summary>
/// Download the Python packages.
/// <p>
/// The <c>pip download</c> command downloads the packages from PyPI and other indexes by the requirement specifiers, from the VCS project URLs, the local project directories and the local or remote source archives, without installing them.
/// </p>
/// <br/><a href="https://pip.pypa.io/en/stable/cli/pip_download/">pip download command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="TrustedHosts">Mark this host or host:port pair as trusted, even though it does not have a valid or any HTTPS.</param>
/// <param name="UseFeatures">Enable the new functionality that may be backward incompatible.</param>
/// <param name="UseDeprecated">Enable the deprecated functionality that will be removed in the future.</param>
/// <param name="ExtraIndexUrls">The extra URLs of package indexes to use in addition to the index URL.</param>
/// <param name="FindLinks">The URLs or paths to look for the archives of the packages.</param>
/// <param name="Constraints">Constrain the versions using the given constraints file. The option can be used multiple times.</param>
/// <param name="Requirements">Download all the packages listed in the given requirements file.</param>
/// <param name="GlobalOptions">The extra global options supplied to the setup.py call before the install or bdist_wheel command.</param>
/// <param name="NoBinary">Do not use the binary packages, either <c>:all:</c>, <c>:none:</c> or the package names.</param>
/// <param name="OnlyBinary">Do not use the source packages, either <c>:all:</c>, <c>:none:</c> or the package names.</param>
/// <param name="Platforms">Use only the wheels compatible with the platform. The option can be used multiple times.</param>
/// <param name="Abis">Use only the wheels compatible with the Python ABI. The option can be used multiple times.</param>
/// <param name="Packages">The requirement specifiers, VCS URLs, local paths or archives to download.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Debug">Let unhandled exceptions propagate outside the main subroutine instead of logging them to stderr.</param>
/// <param name="Isolated">Run pip in an isolated mode, ignoring environment variables and user configuration.</param>
/// <param name="RequireVirtualEnv">Allow pip to only run in a virtual environment and exit with an error otherwise.</param>
/// <param name="Python">Run pip with the specified Python interpreter.</param>
/// <param name="Verbose">Give more output. The option is additive and can be used up to 3 times.</param>
/// <param name="ShowVersion">Show the version and exit.</param>
/// <param name="Quiet">Give less output. The option is additive and can be used up to 3 times.</param>
/// <param name="Log">Path to a verbose appending log.</param>
/// <param name="NoInput">Disable prompting for input.</param>
/// <param name="KeyringProvider">Enable the credential lookup via the keyring library: <c>auto</c>, <c>disabled</c>, <c>import</c> or <c>subprocess</c>.</param>
/// <param name="Proxy">Use the proxy in the form <c>scheme://[user:passwd@]proxy.server:port</c>.</param>
/// <param name="Retries">The maximum number of retries each connection should attempt, 5 by default.</param>
/// <param name="Timeout">The socket timeout in seconds, 15 by default.</param>
/// <param name="ExistsAction">The default action when a path already exists: <c>s</c>witch, <c>i</c>gnore, <c>w</c>ipe, <c>b</c>ackup or <c>a</c>bort.</param>
/// <param name="Cert">Path to a PEM-encoded CA certificate bundle that overrides the default.</param>
/// <param name="ClientCert">Path to a single file with an SSL client certificate and its private key in PEM format.</param>
/// <param name="CacheDir">Store the cache data in the directory.</param>
/// <param name="NoCacheDir">Disable the cache.</param>
/// <param name="DisablePipVersionCheck">Do not periodically check PyPI for a new pip version.</param>
/// <param name="NoColor">Suppress the colored output.</param>
/// <param name="NoPythonVersionWarning">Silence the deprecation warnings for the upcoming unsupported Python versions.</param>
/// <param name="IndexUrl">The base URL of the Python Package Index, <c>https://pypi.org/simple</c> by default.</param>
/// <param name="NoIndex">Ignore the package index and look only at the find-links URLs.</param>
/// <param name="Dest">Download the packages into the directory.</param>
/// <param name="NoDeps">Do not install the package dependencies.</param>
/// <param name="PreferBinary">Prefer the binary packages over the source packages even if the source packages are newer.</param>
/// <param name="Src">The directory to check out the editable projects into.</param>
/// <param name="Pre">Include the pre-release and development versions.</param>
/// <param name="RequireHashes">Require a hash to check each requirement against for the repeatable installs.</param>
/// <param name="ProgressBar">Whether the progress bar should be used: <c>on</c>, <c>off</c> or <c>raw</c>.</param>
/// <param name="NoBuildIsolation">Disable the isolation when building a modern source distribution.</param>
/// <param name="UsePep517">Use PEP 517 for building the source distributions.</param>
/// <param name="CheckBuildDependencies">Check the build dependencies when PEP 517 is used.</param>
/// <param name="IgnoreRequiresPython">Ignore the Requires-Python information.</param>
/// <param name="PythonVersion">The Python interpreter version to use for the wheel and Requires-Python compatibility checks.</param>
/// <param name="Implementation">Use only the wheels compatible with the Python implementation, for example <c>cp</c>, <c>pp</c>, <c>jy</c> or <c>ip</c>.</param>
/// <param name="NoClean">Do not clean up the build directories.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PipDownload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> TrustedHosts,
    IEnumerable<string> UseFeatures,
    IEnumerable<string> UseDeprecated,
    IEnumerable<string> ExtraIndexUrls,
    IEnumerable<string> FindLinks,
    IEnumerable<string> Constraints,
    IEnumerable<string> Requirements,
    IEnumerable<string> GlobalOptions,
    IEnumerable<string> NoBinary,
    IEnumerable<string> OnlyBinary,
    IEnumerable<string> Platforms,
    IEnumerable<string> Abis,
    IEnumerable<string> Packages,
    bool? Debug = null,
    bool? Isolated = null,
    bool? RequireVirtualEnv = null,
    string Python = "",
    bool? Verbose = null,
    bool? ShowVersion = null,
    bool? Quiet = null,
    string Log = "",
    bool? NoInput = null,
    string KeyringProvider = "",
    string Proxy = "",
    int? Retries = null,
    int? Timeout = null,
    string ExistsAction = "",
    string Cert = "",
    string ClientCert = "",
    string CacheDir = "",
    bool? NoCacheDir = null,
    bool? DisablePipVersionCheck = null,
    bool? NoColor = null,
    bool? NoPythonVersionWarning = null,
    string IndexUrl = "",
    bool? NoIndex = null,
    string Dest = "",
    bool? NoDeps = null,
    bool? PreferBinary = null,
    string Src = "",
    bool? Pre = null,
    bool? RequireHashes = null,
    string ProgressBar = "",
    bool? NoBuildIsolation = null,
    bool? UsePep517 = null,
    bool? CheckBuildDependencies = null,
    bool? IgnoreRequiresPython = null,
    string PythonVersion = "",
    string Implementation = "",
    bool? NoClean = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PipDownload(params string[] args)
        : this(args, [], [], [], [], [], [], [], [], [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PipDownload()
        : this([], [], [], [], [], [], [], [], [], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "pip");
        cmd = cmd.AddNotEmptyArgs("download");
        cmd = cmd.AddArgs(TrustedHosts.ToArgs("--trusted-host", ""));
        cmd = cmd.AddArgs(UseFeatures.ToArgs("--use-feature", ""));
        cmd = cmd.AddArgs(UseDeprecated.ToArgs("--use-deprecated", ""));
        cmd = cmd.AddArgs(ExtraIndexUrls.ToArgs("--extra-index-url", ""));
        cmd = cmd.AddArgs(FindLinks.ToArgs("--find-links", ""));
        cmd = cmd.AddArgs(Constraints.ToArgs("--constraint", ""));
        cmd = cmd.AddArgs(Requirements.ToArgs("--requirement", ""));
        cmd = cmd.AddArgs(GlobalOptions.ToArgs("--global-option", ""));
        cmd = cmd.AddArgs(NoBinary.ToArgs("--no-binary", ""));
        cmd = cmd.AddArgs(OnlyBinary.ToArgs("--only-binary", ""));
        cmd = cmd.AddArgs(Platforms.ToArgs("--platform", ""));
        cmd = cmd.AddArgs(Abis.ToArgs("--abi", ""));
        cmd = cmd.AddArgs(Python.ToArgs("--python", ""));
        cmd = cmd.AddArgs(Log.ToArgs("--log", ""));
        cmd = cmd.AddArgs(KeyringProvider.ToArgs("--keyring-provider", ""));
        cmd = cmd.AddArgs(Proxy.ToArgs("--proxy", ""));
        cmd = cmd.AddArgs(Retries.ToArgs("--retries", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(ExistsAction.ToArgs("--exists-action", ""));
        cmd = cmd.AddArgs(Cert.ToArgs("--cert", ""));
        cmd = cmd.AddArgs(ClientCert.ToArgs("--client-cert", ""));
        cmd = cmd.AddArgs(CacheDir.ToArgs("--cache-dir", ""));
        cmd = cmd.AddArgs(IndexUrl.ToArgs("--index-url", ""));
        cmd = cmd.AddArgs(Dest.ToArgs("--dest", ""));
        cmd = cmd.AddArgs(Src.ToArgs("--src", ""));
        cmd = cmd.AddArgs(ProgressBar.ToArgs("--progress-bar", ""));
        cmd = cmd.AddArgs(PythonVersion.ToArgs("--python-version", ""));
        cmd = cmd.AddArgs(Implementation.ToArgs("--implementation", ""));
        cmd = cmd.AddBooleanArgs(
            ("--debug", Debug),
            ("--isolated", Isolated),
            ("--require-virtualenv", RequireVirtualEnv),
            ("--verbose", Verbose),
            ("--version", ShowVersion),
            ("--quiet", Quiet),
            ("--no-input", NoInput),
            ("--no-cache-dir", NoCacheDir),
            ("--disable-pip-version-check", DisablePipVersionCheck),
            ("--no-color", NoColor),
            ("--no-python-version-warning", NoPythonVersionWarning),
            ("--no-index", NoIndex),
            ("--no-deps", NoDeps),
            ("--prefer-binary", PreferBinary),
            ("--pre", Pre),
            ("--require-hashes", RequireHashes),
            ("--no-build-isolation", NoBuildIsolation),
            ("--use-pep517", UsePep517),
            ("--check-build-dependencies", CheckBuildDependencies),
            ("--ignore-requires-python", IgnoreRequiresPython),
            ("--no-clean", NoClean)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Packages.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "pip" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Download the Python packages.", ShortName, "download");
}

/// <summary>
/// Verify the installed Python packages have compatible dependencies.
/// <p>
/// The <c>pip check</c> command verifies that the installed packages have compatible dependencies and reports the broken requirements.
/// </p>
/// <br/><a href="https://pip.pypa.io/en/stable/cli/pip_check/">pip check command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="TrustedHosts">Mark this host or host:port pair as trusted, even though it does not have a valid or any HTTPS.</param>
/// <param name="UseFeatures">Enable the new functionality that may be backward incompatible.</param>
/// <param name="UseDeprecated">Enable the deprecated functionality that will be removed in the future.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Debug">Let unhandled exceptions propagate outside the main subroutine instead of logging them to stderr.</param>
/// <param name="Isolated">Run pip in an isolated mode, ignoring environment variables and user configuration.</param>
/// <param name="RequireVirtualEnv">Allow pip to only run in a virtual environment and exit with an error otherwise.</param>
/// <param name="Python">Run pip with the specified Python interpreter.</param>
/// <param name="Verbose">Give more output. The option is additive and can be used up to 3 times.</param>
/// <param name="ShowVersion">Show the version and exit.</param>
/// <param name="Quiet">Give less output. The option is additive and can be used up to 3 times.</param>
/// <param name="Log">Path to a verbose appending log.</param>
/// <param name="NoInput">Disable prompting for input.</param>
/// <param name="KeyringProvider">Enable the credential lookup via the keyring library: <c>auto</c>, <c>disabled</c>, <c>import</c> or <c>subprocess</c>.</param>
/// <param name="Proxy">Use the proxy in the form <c>scheme://[user:passwd@]proxy.server:port</c>.</param>
/// <param name="Retries">The maximum number of retries each connection should attempt, 5 by default.</param>
/// <param name="Timeout">The socket timeout in seconds, 15 by default.</param>
/// <param name="ExistsAction">The default action when a path already exists: <c>s</c>witch, <c>i</c>gnore, <c>w</c>ipe, <c>b</c>ackup or <c>a</c>bort.</param>
/// <param name="Cert">Path to a PEM-encoded CA certificate bundle that overrides the default.</param>
/// <param name="ClientCert">Path to a single file with an SSL client certificate and its private key in PEM format.</param>
/// <param name="CacheDir">Store the cache data in the directory.</param>
/// <param name="NoCacheDir">Disable the cache.</param>
/// <param name="DisablePipVersionCheck">Do not periodically check PyPI for a new pip version.</param>
/// <param name="NoColor">Suppress the colored output.</param>
/// <param name="NoPythonVersionWarning">Silence the deprecation warnings for the upcoming unsupported Python versions.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PipCheck(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> TrustedHosts,
    IEnumerable<string> UseFeatures,
    IEnumerable<string> UseDeprecated,
    bool? Debug = null,
    bool? Isolated = null,
    bool? RequireVirtualEnv = null,
    string Python = "",
    bool? Verbose = null,
    bool? ShowVersion = null,
    bool? Quiet = null,
    string Log = "",
    bool? NoInput = null,
    string KeyringProvider = "",
    string Proxy = "",
    int? Retries = null,
    int? Timeout = null,
    string ExistsAction = "",
    string Cert = "",
    string ClientCert = "",
    string CacheDir = "",
    bool? NoCacheDir = null,
    bool? DisablePipVersionCheck = null,
    bool? NoColor = null,
    bool? NoPythonVersionWarning = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PipCheck(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PipCheck()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "pip");
        cmd = cmd.AddNotEmptyArgs("check");
        cmd = cmd.AddArgs(TrustedHosts.ToArgs("--trusted-host", ""));
        cmd = cmd.AddArgs(UseFeatures.ToArgs("--use-feature", ""));
        cmd = cmd.AddArgs(UseDeprecated.ToArgs("--use-deprecated", ""));
        cmd = cmd.AddArgs(Python.ToArgs("--python", ""));
        cmd = cmd.AddArgs(Log.ToArgs("--log", ""));
        cmd = cmd.AddArgs(KeyringProvider.ToArgs("--keyring-provider", ""));
        cmd = cmd.AddArgs(Proxy.ToArgs("--proxy", ""));
        cmd = cmd.AddArgs(Retries.ToArgs("--retries", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(ExistsAction.ToArgs("--exists-action", ""));
        cmd = cmd.AddArgs(Cert.ToArgs("--cert", ""));
        cmd = cmd.AddArgs(ClientCert.ToArgs("--client-cert", ""));
        cmd = cmd.AddArgs(CacheDir.ToArgs("--cache-dir", ""));
        cmd = cmd.AddBooleanArgs(
            ("--debug", Debug),
            ("--isolated", Isolated),
            ("--require-virtualenv", RequireVirtualEnv),
            ("--verbose", Verbose),
            ("--version", ShowVersion),
            ("--quiet", Quiet),
            ("--no-input", NoInput),
            ("--no-cache-dir", NoCacheDir),
            ("--disable-pip-version-check", DisablePipVersionCheck),
            ("--no-color", NoColor),
            ("--no-python-version-warning", NoPythonVersionWarning)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "pip" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Verify the installed Python packages have compatible dependencies.", ShortName, "check");
}

/// <summary>
/// Build the wheel archives for the Python requirements.
/// <p>
/// The <c>pip wheel</c> command builds the wheel archives for the requirements and their dependencies, so the software is not recompiled on every install.
/// </p>
/// <br/><a href="https://pip.pypa.io/en/stable/cli/pip_wheel/">pip wheel command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the subcommand and its options but before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="TrustedHosts">Mark this host or host:port pair as trusted, even though it does not have a valid or any HTTPS.</param>
/// <param name="UseFeatures">Enable the new functionality that may be backward incompatible.</param>
/// <param name="UseDeprecated">Enable the deprecated functionality that will be removed in the future.</param>
/// <param name="ExtraIndexUrls">The extra URLs of package indexes to use in addition to the index URL.</param>
/// <param name="FindLinks">The URLs or paths to look for the archives of the packages.</param>
/// <param name="NoBinary">Do not use the binary packages, either <c>:all:</c>, <c>:none:</c> or the package names.</param>
/// <param name="OnlyBinary">Do not use the source packages, either <c>:all:</c>, <c>:none:</c> or the package names.</param>
/// <param name="Constraints">Constrain the versions using the given constraints file. The option can be used multiple times.</param>
/// <param name="Editables">Install a project in the editable mode from a local project path or a VCS URL.</param>
/// <param name="Requirements">Use the given requirements file. The option can be used multiple times.</param>
/// <param name="ConfigSettings">The configuration settings passed to the PEP 517 build backend in the <c>KEY=VALUE</c> form.</param>
/// <param name="BuildOptions">The extra arguments supplied to the <c>setup.py bdist_wheel</c> command.</param>
/// <param name="GlobalOptions">The extra global options supplied to the setup.py call before the install or bdist_wheel command.</param>
/// <param name="Packages">The requirement specifiers, VCS URLs, local paths or archives to build the wheels for.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Debug">Let unhandled exceptions propagate outside the main subroutine instead of logging them to stderr.</param>
/// <param name="Isolated">Run pip in an isolated mode, ignoring environment variables and user configuration.</param>
/// <param name="RequireVirtualEnv">Allow pip to only run in a virtual environment and exit with an error otherwise.</param>
/// <param name="Python">Run pip with the specified Python interpreter.</param>
/// <param name="Verbose">Give more output. The option is additive and can be used up to 3 times.</param>
/// <param name="ShowVersion">Show the version and exit.</param>
/// <param name="Quiet">Give less output. The option is additive and can be used up to 3 times.</param>
/// <param name="Log">Path to a verbose appending log.</param>
/// <param name="NoInput">Disable prompting for input.</param>
/// <param name="KeyringProvider">Enable the credential lookup via the keyring library: <c>auto</c>, <c>disabled</c>, <c>import</c> or <c>subprocess</c>.</param>
/// <param name="Proxy">Use the proxy in the form <c>scheme://[user:passwd@]proxy.server:port</c>.</param>
/// <param name="Retries">The maximum number of retries each connection should attempt, 5 by default.</param>
/// <param name="Timeout">The socket timeout in seconds, 15 by default.</param>
/// <param name="ExistsAction">The default action when a path already exists: <c>s</c>witch, <c>i</c>gnore, <c>w</c>ipe, <c>b</c>ackup or <c>a</c>bort.</param>
/// <param name="Cert">Path to a PEM-encoded CA certificate bundle that overrides the default.</param>
/// <param name="ClientCert">Path to a single file with an SSL client certificate and its private key in PEM format.</param>
/// <param name="CacheDir">Store the cache data in the directory.</param>
/// <param name="NoCacheDir">Disable the cache.</param>
/// <param name="DisablePipVersionCheck">Do not periodically check PyPI for a new pip version.</param>
/// <param name="NoColor">Suppress the colored output.</param>
/// <param name="NoPythonVersionWarning">Silence the deprecation warnings for the upcoming unsupported Python versions.</param>
/// <param name="IndexUrl">The base URL of the Python Package Index, <c>https://pypi.org/simple</c> by default.</param>
/// <param name="NoIndex">Ignore the package index and look only at the find-links URLs.</param>
/// <param name="WheelDir">Build the wheels into the directory, the current working directory by default.</param>
/// <param name="PreferBinary">Prefer the binary packages over the source packages even if the source packages are newer.</param>
/// <param name="NoBuildIsolation">Disable the isolation when building a modern source distribution.</param>
/// <param name="UsePep517">Use PEP 517 for building the source distributions.</param>
/// <param name="CheckBuildDependencies">Check the build dependencies when PEP 517 is used.</param>
/// <param name="Src">The directory to check out the editable projects into.</param>
/// <param name="IgnoreRequiresPython">Ignore the Requires-Python information.</param>
/// <param name="NoDeps">Do not install the package dependencies.</param>
/// <param name="ProgressBar">Whether the progress bar should be used: <c>on</c>, <c>off</c> or <c>raw</c>.</param>
/// <param name="NoVerify">Do not verify that the built wheel is valid.</param>
/// <param name="Pre">Include the pre-release and development versions.</param>
/// <param name="RequireHashes">Require a hash to check each requirement against for the repeatable installs.</param>
/// <param name="NoClean">Do not clean up the build directories.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PipWheel(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> TrustedHosts,
    IEnumerable<string> UseFeatures,
    IEnumerable<string> UseDeprecated,
    IEnumerable<string> ExtraIndexUrls,
    IEnumerable<string> FindLinks,
    IEnumerable<string> NoBinary,
    IEnumerable<string> OnlyBinary,
    IEnumerable<string> Constraints,
    IEnumerable<string> Editables,
    IEnumerable<string> Requirements,
    IEnumerable<string> ConfigSettings,
    IEnumerable<string> BuildOptions,
    IEnumerable<string> GlobalOptions,
    IEnumerable<string> Packages,
    bool? Debug = null,
    bool? Isolated = null,
    bool? RequireVirtualEnv = null,
    string Python = "",
    bool? Verbose = null,
    bool? ShowVersion = null,
    bool? Quiet = null,
    string Log = "",
    bool? NoInput = null,
    string KeyringProvider = "",
    string Proxy = "",
    int? Retries = null,
    int? Timeout = null,
    string ExistsAction = "",
    string Cert = "",
    string ClientCert = "",
    string CacheDir = "",
    bool? NoCacheDir = null,
    bool? DisablePipVersionCheck = null,
    bool? NoColor = null,
    bool? NoPythonVersionWarning = null,
    string IndexUrl = "",
    bool? NoIndex = null,
    string WheelDir = "",
    bool? PreferBinary = null,
    bool? NoBuildIsolation = null,
    bool? UsePep517 = null,
    bool? CheckBuildDependencies = null,
    string Src = "",
    bool? IgnoreRequiresPython = null,
    bool? NoDeps = null,
    string ProgressBar = "",
    bool? NoVerify = null,
    bool? Pre = null,
    bool? RequireHashes = null,
    bool? NoClean = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PipWheel(params string[] args)
        : this(args, [], [], [], [], [], [], [], [], [], [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PipWheel()
        : this([], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "pip");
        cmd = cmd.AddNotEmptyArgs("wheel");
        cmd = cmd.AddArgs(TrustedHosts.ToArgs("--trusted-host", ""));
        cmd = cmd.AddArgs(UseFeatures.ToArgs("--use-feature", ""));
        cmd = cmd.AddArgs(UseDeprecated.ToArgs("--use-deprecated", ""));
        cmd = cmd.AddArgs(ExtraIndexUrls.ToArgs("--extra-index-url", ""));
        cmd = cmd.AddArgs(FindLinks.ToArgs("--find-links", ""));
        cmd = cmd.AddArgs(NoBinary.ToArgs("--no-binary", ""));
        cmd = cmd.AddArgs(OnlyBinary.ToArgs("--only-binary", ""));
        cmd = cmd.AddArgs(Constraints.ToArgs("--constraint", ""));
        cmd = cmd.AddArgs(Editables.ToArgs("--editable", ""));
        cmd = cmd.AddArgs(Requirements.ToArgs("--requirement", ""));
        cmd = cmd.AddArgs(ConfigSettings.ToArgs("--config-settings", ""));
        cmd = cmd.AddArgs(BuildOptions.ToArgs("--build-option", ""));
        cmd = cmd.AddArgs(GlobalOptions.ToArgs("--global-option", ""));
        cmd = cmd.AddArgs(Python.ToArgs("--python", ""));
        cmd = cmd.AddArgs(Log.ToArgs("--log", ""));
        cmd = cmd.AddArgs(KeyringProvider.ToArgs("--keyring-provider", ""));
        cmd = cmd.AddArgs(Proxy.ToArgs("--proxy", ""));
        cmd = cmd.AddArgs(Retries.ToArgs("--retries", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(ExistsAction.ToArgs("--exists-action", ""));
        cmd = cmd.AddArgs(Cert.ToArgs("--cert", ""));
        cmd = cmd.AddArgs(ClientCert.ToArgs("--client-cert", ""));
        cmd = cmd.AddArgs(CacheDir.ToArgs("--cache-dir", ""));
        cmd = cmd.AddArgs(IndexUrl.ToArgs("--index-url", ""));
        cmd = cmd.AddArgs(WheelDir.ToArgs("--wheel-dir", ""));
        cmd = cmd.AddArgs(Src.ToArgs("--src", ""));
        cmd = cmd.AddArgs(ProgressBar.ToArgs("--progress-bar", ""));
        cmd = cmd.AddBooleanArgs(
            ("--debug", Debug),
            ("--isolated", Isolated),
            ("--require-virtualenv", RequireVirtualEnv),
            ("--verbose", Verbose),
            ("--version", ShowVersion),
            ("--quiet", Quiet),
            ("--no-input", NoInput),
            ("--no-cache-dir", NoCacheDir),
            ("--disable-pip-version-check", DisablePipVersionCheck),
            ("--no-color", NoColor),
            ("--no-python-version-warning", NoPythonVersionWarning),
            ("--no-index", NoIndex),
            ("--prefer-binary", PreferBinary),
            ("--no-build-isolation", NoBuildIsolation),
            ("--use-pep517", UsePep517),
            ("--check-build-dependencies", CheckBuildDependencies),
            ("--ignore-requires-python", IgnoreRequiresPython),
            ("--no-deps", NoDeps),
            ("--no-verify", NoVerify),
            ("--pre", Pre),
            ("--require-hashes", RequireHashes),
            ("--no-clean", NoClean)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Packages.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "pip" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Build the wheel archives for the Python requirements.", ShortName, "wheel");
}

/// <summary>
/// Inspect and manage the pip wheel cache.
/// <p>
/// The <c>pip cache</c> command inspects and manages the wheel cache with the <c>dir</c>, <c>info</c>, <c>list</c>, <c>remove</c> and <c>purge</c> subcommands, for example <c>new PipCache().WithSubcommand("purge")</c>. The pattern of the <c>list</c> and <c>remove</c> subcommands is a glob expression or a package name.
/// </p>
/// <br/><a href="https://pip.pypa.io/en/stable/cli/pip_cache/">pip cache command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="TrustedHosts">Mark this host or host:port pair as trusted, even though it does not have a valid or any HTTPS.</param>
/// <param name="UseFeatures">Enable the new functionality that may be backward incompatible.</param>
/// <param name="UseDeprecated">Enable the deprecated functionality that will be removed in the future.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Debug">Let unhandled exceptions propagate outside the main subroutine instead of logging them to stderr.</param>
/// <param name="Isolated">Run pip in an isolated mode, ignoring environment variables and user configuration.</param>
/// <param name="RequireVirtualEnv">Allow pip to only run in a virtual environment and exit with an error otherwise.</param>
/// <param name="Python">Run pip with the specified Python interpreter.</param>
/// <param name="Verbose">Give more output. The option is additive and can be used up to 3 times.</param>
/// <param name="ShowVersion">Show the version and exit.</param>
/// <param name="Quiet">Give less output. The option is additive and can be used up to 3 times.</param>
/// <param name="Log">Path to a verbose appending log.</param>
/// <param name="NoInput">Disable prompting for input.</param>
/// <param name="KeyringProvider">Enable the credential lookup via the keyring library: <c>auto</c>, <c>disabled</c>, <c>import</c> or <c>subprocess</c>.</param>
/// <param name="Proxy">Use the proxy in the form <c>scheme://[user:passwd@]proxy.server:port</c>.</param>
/// <param name="Retries">The maximum number of retries each connection should attempt, 5 by default.</param>
/// <param name="Timeout">The socket timeout in seconds, 15 by default.</param>
/// <param name="ExistsAction">The default action when a path already exists: <c>s</c>witch, <c>i</c>gnore, <c>w</c>ipe, <c>b</c>ackup or <c>a</c>bort.</param>
/// <param name="Cert">Path to a PEM-encoded CA certificate bundle that overrides the default.</param>
/// <param name="ClientCert">Path to a single file with an SSL client certificate and its private key in PEM format.</param>
/// <param name="CacheDir">Store the cache data in the directory.</param>
/// <param name="NoCacheDir">Disable the cache.</param>
/// <param name="DisablePipVersionCheck">Do not periodically check PyPI for a new pip version.</param>
/// <param name="NoColor">Suppress the colored output.</param>
/// <param name="NoPythonVersionWarning">Silence the deprecation warnings for the upcoming unsupported Python versions.</param>
/// <param name="Format">The output format of the <c>list</c> subcommand: <c>human</c> (the default) or <c>abspath</c>.</param>
/// <param name="Subcommand">The cache subcommand: <c>dir</c>, <c>info</c>, <c>list</c>, <c>remove</c> or <c>purge</c>.</param>
/// <param name="Pattern">The glob expression or the package name of the <c>list</c> and <c>remove</c> subcommands.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PipCache(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> TrustedHosts,
    IEnumerable<string> UseFeatures,
    IEnumerable<string> UseDeprecated,
    bool? Debug = null,
    bool? Isolated = null,
    bool? RequireVirtualEnv = null,
    string Python = "",
    bool? Verbose = null,
    bool? ShowVersion = null,
    bool? Quiet = null,
    string Log = "",
    bool? NoInput = null,
    string KeyringProvider = "",
    string Proxy = "",
    int? Retries = null,
    int? Timeout = null,
    string ExistsAction = "",
    string Cert = "",
    string ClientCert = "",
    string CacheDir = "",
    bool? NoCacheDir = null,
    bool? DisablePipVersionCheck = null,
    bool? NoColor = null,
    bool? NoPythonVersionWarning = null,
    string Format = "",
    string Subcommand = "",
    string Pattern = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public PipCache(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PipCache()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "pip");
        cmd = cmd.AddNotEmptyArgs("cache");
        cmd = cmd.AddArgs(TrustedHosts.ToArgs("--trusted-host", ""));
        cmd = cmd.AddArgs(UseFeatures.ToArgs("--use-feature", ""));
        cmd = cmd.AddArgs(UseDeprecated.ToArgs("--use-deprecated", ""));
        cmd = cmd.AddArgs(Python.ToArgs("--python", ""));
        cmd = cmd.AddArgs(Log.ToArgs("--log", ""));
        cmd = cmd.AddArgs(KeyringProvider.ToArgs("--keyring-provider", ""));
        cmd = cmd.AddArgs(Proxy.ToArgs("--proxy", ""));
        cmd = cmd.AddArgs(Retries.ToArgs("--retries", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(ExistsAction.ToArgs("--exists-action", ""));
        cmd = cmd.AddArgs(Cert.ToArgs("--cert", ""));
        cmd = cmd.AddArgs(ClientCert.ToArgs("--client-cert", ""));
        cmd = cmd.AddArgs(CacheDir.ToArgs("--cache-dir", ""));
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddBooleanArgs(
            ("--debug", Debug),
            ("--isolated", Isolated),
            ("--require-virtualenv", RequireVirtualEnv),
            ("--verbose", Verbose),
            ("--version", ShowVersion),
            ("--quiet", Quiet),
            ("--no-input", NoInput),
            ("--no-cache-dir", NoCacheDir),
            ("--disable-pip-version-check", DisablePipVersionCheck),
            ("--no-color", NoColor),
            ("--no-python-version-warning", NoPythonVersionWarning)
        );
        cmd = cmd.AddNotEmptyArgs(Subcommand.ToArg());
        cmd = cmd.AddNotEmptyArgs(Pattern.ToArg());
        // The unmodelled arguments follow the options and the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "pip" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Inspect and manage the pip wheel cache.", ShortName, "cache");
}

/// <summary>
/// Manage the local and global pip configuration.
/// <p>
/// The <c>pip config</c> command manages the local and global configuration with the <c>list</c>, <c>edit</c>, <c>get</c>, <c>set</c>, <c>unset</c> and <c>debug</c> subcommands, for example <c>new PipConfig().WithSubcommand("set").WithKey("global.index-url").WithValue("https://example.org/")</c>. The configuration keys are dot separated command and option names with the <c>global</c> prefix that affects any command.
/// </p>
/// <br/><a href="https://pip.pypa.io/en/stable/cli/pip_config/">pip config command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="TrustedHosts">Mark this host or host:port pair as trusted, even though it does not have a valid or any HTTPS.</param>
/// <param name="UseFeatures">Enable the new functionality that may be backward incompatible.</param>
/// <param name="UseDeprecated">Enable the deprecated functionality that will be removed in the future.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Debug">Let unhandled exceptions propagate outside the main subroutine instead of logging them to stderr.</param>
/// <param name="Isolated">Run pip in an isolated mode, ignoring environment variables and user configuration.</param>
/// <param name="RequireVirtualEnv">Allow pip to only run in a virtual environment and exit with an error otherwise.</param>
/// <param name="Python">Run pip with the specified Python interpreter.</param>
/// <param name="Verbose">Give more output. The option is additive and can be used up to 3 times.</param>
/// <param name="ShowVersion">Show the version and exit.</param>
/// <param name="Quiet">Give less output. The option is additive and can be used up to 3 times.</param>
/// <param name="Log">Path to a verbose appending log.</param>
/// <param name="NoInput">Disable prompting for input.</param>
/// <param name="KeyringProvider">Enable the credential lookup via the keyring library: <c>auto</c>, <c>disabled</c>, <c>import</c> or <c>subprocess</c>.</param>
/// <param name="Proxy">Use the proxy in the form <c>scheme://[user:passwd@]proxy.server:port</c>.</param>
/// <param name="Retries">The maximum number of retries each connection should attempt, 5 by default.</param>
/// <param name="Timeout">The socket timeout in seconds, 15 by default.</param>
/// <param name="ExistsAction">The default action when a path already exists: <c>s</c>witch, <c>i</c>gnore, <c>w</c>ipe, <c>b</c>ackup or <c>a</c>bort.</param>
/// <param name="Cert">Path to a PEM-encoded CA certificate bundle that overrides the default.</param>
/// <param name="ClientCert">Path to a single file with an SSL client certificate and its private key in PEM format.</param>
/// <param name="CacheDir">Store the cache data in the directory.</param>
/// <param name="NoCacheDir">Disable the cache.</param>
/// <param name="DisablePipVersionCheck">Do not periodically check PyPI for a new pip version.</param>
/// <param name="NoColor">Suppress the colored output.</param>
/// <param name="NoPythonVersionWarning">Silence the deprecation warnings for the upcoming unsupported Python versions.</param>
/// <param name="Editor">The editor to use to edit the file. The <c>VISUAL</c> or <c>EDITOR</c> environment variables are used when it is not provided.</param>
/// <param name="Global">Use the system-wide configuration file only.</param>
/// <param name="User">Use the user configuration file only.</param>
/// <param name="Site">Use the current environment configuration file only.</param>
/// <param name="Subcommand">The config subcommand: <c>list</c>, <c>edit</c>, <c>get</c>, <c>set</c>, <c>unset</c> or <c>debug</c>.</param>
/// <param name="Key">The configuration key in the <c>command.option</c> form, for example <c>global.index-url</c>.</param>
/// <param name="Value">The configuration value of the <c>set</c> subcommand.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record PipConfig(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> TrustedHosts,
    IEnumerable<string> UseFeatures,
    IEnumerable<string> UseDeprecated,
    bool? Debug = null,
    bool? Isolated = null,
    bool? RequireVirtualEnv = null,
    string Python = "",
    bool? Verbose = null,
    bool? ShowVersion = null,
    bool? Quiet = null,
    string Log = "",
    bool? NoInput = null,
    string KeyringProvider = "",
    string Proxy = "",
    int? Retries = null,
    int? Timeout = null,
    string ExistsAction = "",
    string Cert = "",
    string ClientCert = "",
    string CacheDir = "",
    bool? NoCacheDir = null,
    bool? DisablePipVersionCheck = null,
    bool? NoColor = null,
    bool? NoPythonVersionWarning = null,
    string Editor = "",
    bool? Global = null,
    bool? User = null,
    bool? Site = null,
    string Subcommand = "",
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
    public PipConfig(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public PipConfig()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "pip");
        cmd = cmd.AddNotEmptyArgs("config");
        cmd = cmd.AddArgs(TrustedHosts.ToArgs("--trusted-host", ""));
        cmd = cmd.AddArgs(UseFeatures.ToArgs("--use-feature", ""));
        cmd = cmd.AddArgs(UseDeprecated.ToArgs("--use-deprecated", ""));
        cmd = cmd.AddArgs(Python.ToArgs("--python", ""));
        cmd = cmd.AddArgs(Log.ToArgs("--log", ""));
        cmd = cmd.AddArgs(KeyringProvider.ToArgs("--keyring-provider", ""));
        cmd = cmd.AddArgs(Proxy.ToArgs("--proxy", ""));
        cmd = cmd.AddArgs(Retries.ToArgs("--retries", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(ExistsAction.ToArgs("--exists-action", ""));
        cmd = cmd.AddArgs(Cert.ToArgs("--cert", ""));
        cmd = cmd.AddArgs(ClientCert.ToArgs("--client-cert", ""));
        cmd = cmd.AddArgs(CacheDir.ToArgs("--cache-dir", ""));
        cmd = cmd.AddArgs(Editor.ToArgs("--editor", ""));
        cmd = cmd.AddBooleanArgs(
            ("--debug", Debug),
            ("--isolated", Isolated),
            ("--require-virtualenv", RequireVirtualEnv),
            ("--verbose", Verbose),
            ("--version", ShowVersion),
            ("--quiet", Quiet),
            ("--no-input", NoInput),
            ("--no-cache-dir", NoCacheDir),
            ("--disable-pip-version-check", DisablePipVersionCheck),
            ("--no-color", NoColor),
            ("--no-python-version-warning", NoPythonVersionWarning),
            ("--global", Global),
            ("--user", User),
            ("--site", Site)
        );
        cmd = cmd.AddNotEmptyArgs(Subcommand.ToArg());
        cmd = cmd.AddNotEmptyArgs(Key.ToArg());
        cmd = cmd.AddNotEmptyArgs(Value.ToArg());
        // The unmodelled arguments follow the options and the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "pip" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage the local and global pip configuration.", ShortName, "config");
}
