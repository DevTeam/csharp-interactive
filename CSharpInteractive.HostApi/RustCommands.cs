// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace HostApi;
using Internal.Rust;

/// <summary>
/// Run any cargo command.
/// <p>
/// The <c>cargo</c> command is the Rust package manager. The command and its arguments are passed in <c>Args</c>, so any cargo command that has no typed command line, for example <c>new Cargo("metadata", "--format-version", "1")</c>, runs through this command line.
/// </p>
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargo.html">cargo  reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record Cargo(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public Cargo(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public Cargo()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run any cargo command.", ShortName);
}

/// <summary>
/// Add dependencies to a Cargo.toml manifest file
/// <p>
/// Add dependencies to a Cargo.toml manifest file
/// </p>
/// Usage: cargo add [OPTIONS] &lt;DEP&gt;[@&lt;VERSION&gt;] ...
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargoadd.html">cargo add reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Dependencies">The dependencies to add, in the &lt;c&gt;DEP[@VERSION]&lt;/c&gt; form.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="NoDefaultFeatures"></param>
/// <param name="DefaultFeatures"></param>
/// <param name="Features"></param>
/// <param name="Optional"></param>
/// <param name="NoOptional"></param>
/// <param name="Public"></param>
/// <param name="NoPublic"></param>
/// <param name="Rename"></param>
/// <param name="DryRun"></param>
/// <param name="ManifestPath"></param>
/// <param name="IgnoreRustVersion"></param>
/// <param name="Package"></param>
/// <param name="Path"></param>
/// <param name="Base"></param>
/// <param name="Git"></param>
/// <param name="Branch"></param>
/// <param name="Tag"></param>
/// <param name="Rev"></param>
/// <param name="Registry"></param>
/// <param name="Dev"></param>
/// <param name="Build"></param>
/// <param name="Target"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoAdd(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Dependencies,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    bool? NoDefaultFeatures = null,
    bool? DefaultFeatures = null,
    string Features = "",
    bool? Optional = null,
    bool? NoOptional = null,
    bool? Public = null,
    bool? NoPublic = null,
    string Rename = "",
    bool? DryRun = null,
    string ManifestPath = "",
    bool? IgnoreRustVersion = null,
    string Package = "",
    string Path = "",
    string Base = "",
    string Git = "",
    string Branch = "",
    string Tag = "",
    string Rev = "",
    string Registry = "",
    bool? Dev = null,
    bool? Build = null,
    string Target = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoAdd(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoAdd()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("add");
        cmd = cmd.AddArgs(Features.ToArgs("--features", ""));
        cmd = cmd.AddArgs(Rename.ToArgs("--rename", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(Path.ToArgs("--path", ""));
        cmd = cmd.AddArgs(Base.ToArgs("--base", ""));
        cmd = cmd.AddArgs(Git.ToArgs("--git", ""));
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Tag.ToArgs("--tag", ""));
        cmd = cmd.AddArgs(Rev.ToArgs("--rev", ""));
        cmd = cmd.AddArgs(Registry.ToArgs("--registry", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-default-features", NoDefaultFeatures),
            ("--default-features", DefaultFeatures),
            ("--optional", Optional),
            ("--no-optional", NoOptional),
            ("--public", Public),
            ("--no-public", NoPublic),
            ("--dry-run", DryRun),
            ("--ignore-rust-version", IgnoreRustVersion),
            ("--dev", Dev),
            ("--build", Build)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Dependencies.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add dependencies to a Cargo.toml manifest file", ShortName, "add");
}

/// <summary>
/// Execute all benchmarks of a local package
/// <p>
/// Execute all benchmarks of a local package
/// </p>
/// Usage: cargo bench [OPTIONS] [BENCHNAME] [-- [ARGS]...]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargobench.html">cargo bench reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="BenchmarkArguments">The arguments passed to the benchmark harness after &lt;c&gt;--&lt;/c&gt;.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="NoRun">Compile, but don't run benchmarks</param>
/// <param name="NoFailFast">Run all benchmarks regardless of failure</param>
/// <param name="MessageFormat">Error format [possible values: human, short, json, json-diagnostic-short, json-diagnostic-rendered-ansi, json-render-diagnostics]</param>
/// <param name="Package"></param>
/// <param name="Workspace">Benchmark all packages in the workspace</param>
/// <param name="Exclude">Exclude packages from the benchmark</param>
/// <param name="All">Alias for --workspace (deprecated)</param>
/// <param name="Lib">Benchmark only this package's library</param>
/// <param name="Bins">Benchmark all binaries</param>
/// <param name="Bin">Benchmark only the specified binary</param>
/// <param name="Examples">Benchmark all examples</param>
/// <param name="Example">Benchmark only the specified example</param>
/// <param name="Tests">Benchmark all targets that have `test = true` set</param>
/// <param name="Test">Benchmark only the specified test target</param>
/// <param name="Benches">Benchmark all targets that have `bench = true` set</param>
/// <param name="Bench">Benchmark only the specified bench target</param>
/// <param name="AllTargets">Benchmark all targets</param>
/// <param name="Features"></param>
/// <param name="AllFeatures">Activate all available features</param>
/// <param name="NoDefaultFeatures"></param>
/// <param name="Jobs">Number of parallel jobs, defaults to # of CPUs.</param>
/// <param name="Profile">Build artifacts with the specified profile</param>
/// <param name="Target"></param>
/// <param name="TargetDir">Directory for all generated artifacts</param>
/// <param name="UnitGraph">Output build graph in JSON (unstable)</param>
/// <param name="Timings">Output a build timing report at the end of the build</param>
/// <param name="ManifestPath"></param>
/// <param name="IgnoreRustVersion"></param>
/// <param name="BenchName">Runs only the benchmarks whose names contain this string.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoBench(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> BenchmarkArguments,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    bool? NoRun = null,
    bool? NoFailFast = null,
    string MessageFormat = "",
    string Package = "",
    bool? Workspace = null,
    string Exclude = "",
    bool? All = null,
    bool? Lib = null,
    bool? Bins = null,
    string Bin = "",
    bool? Examples = null,
    string Example = "",
    bool? Tests = null,
    string Test = "",
    bool? Benches = null,
    string Bench = "",
    bool? AllTargets = null,
    string Features = "",
    bool? AllFeatures = null,
    bool? NoDefaultFeatures = null,
    string Jobs = "",
    string Profile = "",
    string Target = "",
    string TargetDir = "",
    bool? UnitGraph = null,
    bool? Timings = null,
    string ManifestPath = "",
    bool? IgnoreRustVersion = null,
    string BenchName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoBench(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoBench()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("bench");
        cmd = cmd.AddArgs(MessageFormat.ToArgs("--message-format", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(Exclude.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(Bin.ToArgs("--bin", ""));
        cmd = cmd.AddArgs(Example.ToArgs("--example", ""));
        cmd = cmd.AddArgs(Test.ToArgs("--test", ""));
        cmd = cmd.AddArgs(Bench.ToArgs("--bench", ""));
        cmd = cmd.AddArgs(Features.ToArgs("--features", ""));
        cmd = cmd.AddArgs(Jobs.ToArgs("--jobs", ""));
        cmd = cmd.AddArgs(Profile.ToArgs("--profile", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(TargetDir.ToArgs("--target-dir", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-run", NoRun),
            ("--no-fail-fast", NoFailFast),
            ("--workspace", Workspace),
            ("--all", All),
            ("--lib", Lib),
            ("--bins", Bins),
            ("--examples", Examples),
            ("--tests", Tests),
            ("--benches", Benches),
            ("--all-targets", AllTargets),
            ("--all-features", AllFeatures),
            ("--no-default-features", NoDefaultFeatures),
            ("--unit-graph", UnitGraph),
            ("--timings", Timings),
            ("--ignore-rust-version", IgnoreRustVersion)
        );
        cmd = cmd.AddNotEmptyArgs(BenchName.ToArg());
        if (BenchmarkArguments.Any())
        {
            cmd = cmd.AddNotEmptyArgs("--").AddNotEmptyArgs(BenchmarkArguments.ToArray());
        }
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Execute all benchmarks of a local package", ShortName, "bench");
}

/// <summary>
/// Compile a local package and all of its dependencies
/// <p>
/// Compile a local package and all of its dependencies
/// </p>
/// Usage: cargo build [OPTIONS]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargobuild.html">cargo build reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="FutureIncompatReport">Outputs a future incompatibility report at the end of the build</param>
/// <param name="MessageFormat">Error format [possible values: human, short, json, json-diagnostic-short, json-diagnostic-rendered-ansi, json-render-diagnostics]</param>
/// <param name="Package"></param>
/// <param name="Workspace">Benchmark all packages in the workspace</param>
/// <param name="Exclude">Exclude packages from the benchmark</param>
/// <param name="All">Alias for --workspace (deprecated)</param>
/// <param name="Lib">Benchmark only this package's library</param>
/// <param name="Bins">Benchmark all binaries</param>
/// <param name="Bin">Benchmark only the specified binary</param>
/// <param name="Examples">Benchmark all examples</param>
/// <param name="Example">Benchmark only the specified example</param>
/// <param name="Tests">Benchmark all targets that have `test = true` set</param>
/// <param name="Test">Benchmark only the specified test target</param>
/// <param name="Benches">Benchmark all targets that have `bench = true` set</param>
/// <param name="Bench">Benchmark only the specified bench target</param>
/// <param name="AllTargets">Benchmark all targets</param>
/// <param name="Features"></param>
/// <param name="AllFeatures">Activate all available features</param>
/// <param name="NoDefaultFeatures"></param>
/// <param name="Release">Build artifacts in release mode, with optimizations</param>
/// <param name="Profile">Build artifacts with the specified profile</param>
/// <param name="Jobs">Number of parallel jobs, defaults to # of CPUs.</param>
/// <param name="KeepGoing">Do not abort the build as soon as there is an error</param>
/// <param name="Target"></param>
/// <param name="TargetDir">Directory for all generated artifacts</param>
/// <param name="ArtifactDir">Copy final artifacts to this directory (unstable)</param>
/// <param name="UnitGraph">Output build graph in JSON (unstable)</param>
/// <param name="Timings">Output a build timing report at the end of the build</param>
/// <param name="ManifestPath"></param>
/// <param name="IgnoreRustVersion"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoBuild(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    bool? FutureIncompatReport = null,
    string MessageFormat = "",
    string Package = "",
    bool? Workspace = null,
    string Exclude = "",
    bool? All = null,
    bool? Lib = null,
    bool? Bins = null,
    string Bin = "",
    bool? Examples = null,
    string Example = "",
    bool? Tests = null,
    string Test = "",
    bool? Benches = null,
    string Bench = "",
    bool? AllTargets = null,
    string Features = "",
    bool? AllFeatures = null,
    bool? NoDefaultFeatures = null,
    bool? Release = null,
    string Profile = "",
    string Jobs = "",
    bool? KeepGoing = null,
    string Target = "",
    string TargetDir = "",
    string ArtifactDir = "",
    bool? UnitGraph = null,
    bool? Timings = null,
    string ManifestPath = "",
    bool? IgnoreRustVersion = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoBuild(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoBuild()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("build");
        cmd = cmd.AddArgs(MessageFormat.ToArgs("--message-format", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(Exclude.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(Bin.ToArgs("--bin", ""));
        cmd = cmd.AddArgs(Example.ToArgs("--example", ""));
        cmd = cmd.AddArgs(Test.ToArgs("--test", ""));
        cmd = cmd.AddArgs(Bench.ToArgs("--bench", ""));
        cmd = cmd.AddArgs(Features.ToArgs("--features", ""));
        cmd = cmd.AddArgs(Profile.ToArgs("--profile", ""));
        cmd = cmd.AddArgs(Jobs.ToArgs("--jobs", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(TargetDir.ToArgs("--target-dir", ""));
        cmd = cmd.AddArgs(ArtifactDir.ToArgs("--artifact-dir", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--future-incompat-report", FutureIncompatReport),
            ("--workspace", Workspace),
            ("--all", All),
            ("--lib", Lib),
            ("--bins", Bins),
            ("--examples", Examples),
            ("--tests", Tests),
            ("--benches", Benches),
            ("--all-targets", AllTargets),
            ("--all-features", AllFeatures),
            ("--no-default-features", NoDefaultFeatures),
            ("--release", Release),
            ("--keep-going", KeepGoing),
            ("--unit-graph", UnitGraph),
            ("--timings", Timings),
            ("--ignore-rust-version", IgnoreRustVersion)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Compile a local package and all of its dependencies", ShortName, "build");
}

/// <summary>
/// Check a local package and all of its dependencies for errors
/// <p>
/// Check a local package and all of its dependencies for errors
/// </p>
/// Usage: cargo check [OPTIONS]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargocheck.html">cargo check reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="FutureIncompatReport">Outputs a future incompatibility report at the end of the build</param>
/// <param name="MessageFormat">Error format [possible values: human, short, json, json-diagnostic-short, json-diagnostic-rendered-ansi, json-render-diagnostics]</param>
/// <param name="Package"></param>
/// <param name="Workspace">Benchmark all packages in the workspace</param>
/// <param name="Exclude">Exclude packages from the benchmark</param>
/// <param name="All">Alias for --workspace (deprecated)</param>
/// <param name="Lib">Benchmark only this package's library</param>
/// <param name="Bins">Benchmark all binaries</param>
/// <param name="Bin">Benchmark only the specified binary</param>
/// <param name="Examples">Benchmark all examples</param>
/// <param name="Example">Benchmark only the specified example</param>
/// <param name="Tests">Benchmark all targets that have `test = true` set</param>
/// <param name="Test">Benchmark only the specified test target</param>
/// <param name="Benches">Benchmark all targets that have `bench = true` set</param>
/// <param name="Bench">Benchmark only the specified bench target</param>
/// <param name="AllTargets">Benchmark all targets</param>
/// <param name="Features"></param>
/// <param name="AllFeatures">Activate all available features</param>
/// <param name="NoDefaultFeatures"></param>
/// <param name="Jobs">Number of parallel jobs, defaults to # of CPUs.</param>
/// <param name="KeepGoing">Do not abort the build as soon as there is an error</param>
/// <param name="Release">Build artifacts in release mode, with optimizations</param>
/// <param name="Profile">Build artifacts with the specified profile</param>
/// <param name="Target"></param>
/// <param name="TargetDir">Directory for all generated artifacts</param>
/// <param name="UnitGraph">Output build graph in JSON (unstable)</param>
/// <param name="Timings">Output a build timing report at the end of the build</param>
/// <param name="ManifestPath"></param>
/// <param name="IgnoreRustVersion"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoCheck(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    bool? FutureIncompatReport = null,
    string MessageFormat = "",
    string Package = "",
    bool? Workspace = null,
    string Exclude = "",
    bool? All = null,
    bool? Lib = null,
    bool? Bins = null,
    string Bin = "",
    bool? Examples = null,
    string Example = "",
    bool? Tests = null,
    string Test = "",
    bool? Benches = null,
    string Bench = "",
    bool? AllTargets = null,
    string Features = "",
    bool? AllFeatures = null,
    bool? NoDefaultFeatures = null,
    string Jobs = "",
    bool? KeepGoing = null,
    bool? Release = null,
    string Profile = "",
    string Target = "",
    string TargetDir = "",
    bool? UnitGraph = null,
    bool? Timings = null,
    string ManifestPath = "",
    bool? IgnoreRustVersion = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoCheck(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoCheck()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("check");
        cmd = cmd.AddArgs(MessageFormat.ToArgs("--message-format", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(Exclude.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(Bin.ToArgs("--bin", ""));
        cmd = cmd.AddArgs(Example.ToArgs("--example", ""));
        cmd = cmd.AddArgs(Test.ToArgs("--test", ""));
        cmd = cmd.AddArgs(Bench.ToArgs("--bench", ""));
        cmd = cmd.AddArgs(Features.ToArgs("--features", ""));
        cmd = cmd.AddArgs(Jobs.ToArgs("--jobs", ""));
        cmd = cmd.AddArgs(Profile.ToArgs("--profile", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(TargetDir.ToArgs("--target-dir", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--future-incompat-report", FutureIncompatReport),
            ("--workspace", Workspace),
            ("--all", All),
            ("--lib", Lib),
            ("--bins", Bins),
            ("--examples", Examples),
            ("--tests", Tests),
            ("--benches", Benches),
            ("--all-targets", AllTargets),
            ("--all-features", AllFeatures),
            ("--no-default-features", NoDefaultFeatures),
            ("--keep-going", KeepGoing),
            ("--release", Release),
            ("--unit-graph", UnitGraph),
            ("--timings", Timings),
            ("--ignore-rust-version", IgnoreRustVersion)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Check a local package and all of its dependencies for errors", ShortName, "check");
}

/// <summary>
/// Remove artifacts that cargo has generated in the past
/// <p>
/// Remove artifacts that cargo has generated in the past
/// </p>
/// Usage: cargo clean [OPTIONS]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargoclean.html">cargo clean reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Doc">Clean only the documentation directory</param>
/// <param name="DryRun"></param>
/// <param name="Package"></param>
/// <param name="Workspace">Benchmark all packages in the workspace</param>
/// <param name="Release">Build artifacts in release mode, with optimizations</param>
/// <param name="Profile">Build artifacts with the specified profile</param>
/// <param name="Target"></param>
/// <param name="TargetDir">Directory for all generated artifacts</param>
/// <param name="ManifestPath"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoClean(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    bool? Doc = null,
    bool? DryRun = null,
    string Package = "",
    bool? Workspace = null,
    bool? Release = null,
    string Profile = "",
    string Target = "",
    string TargetDir = "",
    string ManifestPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoClean(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoClean()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("clean");
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(Profile.ToArgs("--profile", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(TargetDir.ToArgs("--target-dir", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--doc", Doc),
            ("--dry-run", DryRun),
            ("--workspace", Workspace),
            ("--release", Release)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove artifacts that cargo has generated in the past", ShortName, "clean");
}

/// <summary>
/// Inspect configuration values
/// <p>
/// Inspect configuration values
/// </p>
/// Usage: cargo config [OPTIONS] &lt;COMMAND&gt;
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargoconfig.html">cargo config reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Subcommand">The config subcommand, for example &lt;c&gt;get&lt;/c&gt;, &lt;c&gt;set&lt;/c&gt;, &lt;c&gt;list&lt;/c&gt; or &lt;c&gt;unset&lt;/c&gt;.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoConfig(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Subcommand = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoConfig(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoConfig()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("config");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Subcommand.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Inspect configuration values", ShortName, "config");
}

/// <summary>
/// Build a package's documentation
/// <p>
/// Build a package's documentation
/// </p>
/// Usage: cargo doc [OPTIONS]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargodoc.html">cargo doc reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Open">Opens the docs in a browser after the operation</param>
/// <param name="NoDeps">Don't build documentation for dependencies</param>
/// <param name="DocumentPrivateItems">Document private items</param>
/// <param name="OutputFormat">The output type to write (unstable) [possible values: html, json]</param>
/// <param name="MessageFormat">Error format [possible values: human, short, json, json-diagnostic-short, json-diagnostic-rendered-ansi, json-render-diagnostics]</param>
/// <param name="Package"></param>
/// <param name="Workspace">Benchmark all packages in the workspace</param>
/// <param name="Exclude">Exclude packages from the benchmark</param>
/// <param name="All">Alias for --workspace (deprecated)</param>
/// <param name="Features"></param>
/// <param name="AllFeatures">Activate all available features</param>
/// <param name="NoDefaultFeatures"></param>
/// <param name="Lib">Benchmark only this package's library</param>
/// <param name="Bins">Benchmark all binaries</param>
/// <param name="Bin">Benchmark only the specified binary</param>
/// <param name="Examples">Benchmark all examples</param>
/// <param name="Example">Benchmark only the specified example</param>
/// <param name="Jobs">Number of parallel jobs, defaults to # of CPUs.</param>
/// <param name="KeepGoing">Do not abort the build as soon as there is an error</param>
/// <param name="Release">Build artifacts in release mode, with optimizations</param>
/// <param name="Profile">Build artifacts with the specified profile</param>
/// <param name="Target"></param>
/// <param name="TargetDir">Directory for all generated artifacts</param>
/// <param name="UnitGraph">Output build graph in JSON (unstable)</param>
/// <param name="Timings">Output a build timing report at the end of the build</param>
/// <param name="ManifestPath"></param>
/// <param name="IgnoreRustVersion"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoDoc(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    bool? Open = null,
    bool? NoDeps = null,
    bool? DocumentPrivateItems = null,
    string OutputFormat = "",
    string MessageFormat = "",
    string Package = "",
    bool? Workspace = null,
    string Exclude = "",
    bool? All = null,
    string Features = "",
    bool? AllFeatures = null,
    bool? NoDefaultFeatures = null,
    bool? Lib = null,
    bool? Bins = null,
    string Bin = "",
    bool? Examples = null,
    string Example = "",
    string Jobs = "",
    bool? KeepGoing = null,
    bool? Release = null,
    string Profile = "",
    string Target = "",
    string TargetDir = "",
    bool? UnitGraph = null,
    bool? Timings = null,
    string ManifestPath = "",
    bool? IgnoreRustVersion = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoDoc(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoDoc()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("doc");
        cmd = cmd.AddArgs(OutputFormat.ToArgs("--output-format", ""));
        cmd = cmd.AddArgs(MessageFormat.ToArgs("--message-format", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(Exclude.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(Features.ToArgs("--features", ""));
        cmd = cmd.AddArgs(Bin.ToArgs("--bin", ""));
        cmd = cmd.AddArgs(Example.ToArgs("--example", ""));
        cmd = cmd.AddArgs(Jobs.ToArgs("--jobs", ""));
        cmd = cmd.AddArgs(Profile.ToArgs("--profile", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(TargetDir.ToArgs("--target-dir", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--open", Open),
            ("--no-deps", NoDeps),
            ("--document-private-items", DocumentPrivateItems),
            ("--workspace", Workspace),
            ("--all", All),
            ("--all-features", AllFeatures),
            ("--no-default-features", NoDefaultFeatures),
            ("--lib", Lib),
            ("--bins", Bins),
            ("--examples", Examples),
            ("--keep-going", KeepGoing),
            ("--release", Release),
            ("--unit-graph", UnitGraph),
            ("--timings", Timings),
            ("--ignore-rust-version", IgnoreRustVersion)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Build a package's documentation", ShortName, "doc");
}

/// <summary>
/// Fetch dependencies of a package from the network
/// <p>
/// Fetch dependencies of a package from the network
/// </p>
/// Usage: cargo fetch [OPTIONS]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargofetch.html">cargo fetch reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Target"></param>
/// <param name="ManifestPath"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoFetch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Target = "",
    string ManifestPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoFetch(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoFetch()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("fetch");
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Fetch dependencies of a package from the network", ShortName, "fetch");
}

/// <summary>
/// Automatically fix lint warnings reported by rustc
/// <p>
/// Automatically fix lint warnings reported by rustc
/// </p>
/// Usage: cargo fix [OPTIONS]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargofix.html">cargo fix reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Edition">Fix in preparation for the next edition</param>
/// <param name="EditionIdioms">Fix warnings to migrate to the idioms of an edition</param>
/// <param name="BrokenCode">Fix code even if it already has compiler errors</param>
/// <param name="AllowNoVcs">Fix code even if a VCS was not detected</param>
/// <param name="AllowDirty">Fix code even if the working directory is dirty or has staged changes</param>
/// <param name="AllowStaged">Fix code even if the working directory has staged changes</param>
/// <param name="MessageFormat">Error format [possible values: human, short, json, json-diagnostic-short, json-diagnostic-rendered-ansi, json-render-diagnostics]</param>
/// <param name="Package"></param>
/// <param name="Workspace">Benchmark all packages in the workspace</param>
/// <param name="Exclude">Exclude packages from the benchmark</param>
/// <param name="All">Alias for --workspace (deprecated)</param>
/// <param name="Lib">Benchmark only this package's library</param>
/// <param name="Bins">Benchmark all binaries</param>
/// <param name="Bin">Benchmark only the specified binary</param>
/// <param name="Examples">Benchmark all examples</param>
/// <param name="Example">Benchmark only the specified example</param>
/// <param name="Tests">Benchmark all targets that have `test = true` set</param>
/// <param name="Test">Benchmark only the specified test target</param>
/// <param name="Benches">Benchmark all targets that have `bench = true` set</param>
/// <param name="Bench">Benchmark only the specified bench target</param>
/// <param name="AllTargets">Benchmark all targets</param>
/// <param name="Features"></param>
/// <param name="AllFeatures">Activate all available features</param>
/// <param name="NoDefaultFeatures"></param>
/// <param name="Jobs">Number of parallel jobs, defaults to # of CPUs.</param>
/// <param name="KeepGoing">Do not abort the build as soon as there is an error</param>
/// <param name="Release">Build artifacts in release mode, with optimizations</param>
/// <param name="Profile">Build artifacts with the specified profile</param>
/// <param name="Target"></param>
/// <param name="TargetDir">Directory for all generated artifacts</param>
/// <param name="Timings">Output a build timing report at the end of the build</param>
/// <param name="ManifestPath"></param>
/// <param name="IgnoreRustVersion"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoFix(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    bool? Edition = null,
    bool? EditionIdioms = null,
    bool? BrokenCode = null,
    bool? AllowNoVcs = null,
    bool? AllowDirty = null,
    bool? AllowStaged = null,
    string MessageFormat = "",
    string Package = "",
    bool? Workspace = null,
    string Exclude = "",
    bool? All = null,
    bool? Lib = null,
    bool? Bins = null,
    string Bin = "",
    bool? Examples = null,
    string Example = "",
    bool? Tests = null,
    string Test = "",
    bool? Benches = null,
    string Bench = "",
    bool? AllTargets = null,
    string Features = "",
    bool? AllFeatures = null,
    bool? NoDefaultFeatures = null,
    string Jobs = "",
    bool? KeepGoing = null,
    bool? Release = null,
    string Profile = "",
    string Target = "",
    string TargetDir = "",
    bool? Timings = null,
    string ManifestPath = "",
    bool? IgnoreRustVersion = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoFix(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoFix()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("fix");
        cmd = cmd.AddArgs(MessageFormat.ToArgs("--message-format", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(Exclude.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(Bin.ToArgs("--bin", ""));
        cmd = cmd.AddArgs(Example.ToArgs("--example", ""));
        cmd = cmd.AddArgs(Test.ToArgs("--test", ""));
        cmd = cmd.AddArgs(Bench.ToArgs("--bench", ""));
        cmd = cmd.AddArgs(Features.ToArgs("--features", ""));
        cmd = cmd.AddArgs(Jobs.ToArgs("--jobs", ""));
        cmd = cmd.AddArgs(Profile.ToArgs("--profile", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(TargetDir.ToArgs("--target-dir", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--edition", Edition),
            ("--edition-idioms", EditionIdioms),
            ("--broken-code", BrokenCode),
            ("--allow-no-vcs", AllowNoVcs),
            ("--allow-dirty", AllowDirty),
            ("--allow-staged", AllowStaged),
            ("--workspace", Workspace),
            ("--all", All),
            ("--lib", Lib),
            ("--bins", Bins),
            ("--examples", Examples),
            ("--tests", Tests),
            ("--benches", Benches),
            ("--all-targets", AllTargets),
            ("--all-features", AllFeatures),
            ("--no-default-features", NoDefaultFeatures),
            ("--keep-going", KeepGoing),
            ("--release", Release),
            ("--timings", Timings),
            ("--ignore-rust-version", IgnoreRustVersion)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Automatically fix lint warnings reported by rustc", ShortName, "fix");
}

/// <summary>
/// Generate the lockfile for a package
/// <p>
/// Generate the lockfile for a package
/// </p>
/// Usage: cargo generate-lockfile [OPTIONS]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargogenerate-lockfile.html">cargo generate-lockfile reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="ManifestPath"></param>
/// <param name="IgnoreRustVersion"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoGenerateLockfile(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string ManifestPath = "",
    bool? IgnoreRustVersion = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoGenerateLockfile(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoGenerateLockfile()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("generate-lockfile");
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--ignore-rust-version", IgnoreRustVersion)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Generate the lockfile for a package", ShortName, "generate-lockfile");
}

/// <summary>
/// Display information about a package
/// <p>
/// Display information about a package
/// </p>
/// Usage: cargo info [OPTIONS] &lt;SPEC&gt;
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargoinfo.html">cargo info reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Index">Registry index URL to search packages in</param>
/// <param name="Registry"></param>
/// <param name="Spec">The package specification, for example &lt;c&gt;serde&lt;/c&gt; or &lt;c&gt;serde@1.0.0&lt;/c&gt;.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoInfo(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Index = "",
    string Registry = "",
    string Spec = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoInfo(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoInfo()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("info");
        cmd = cmd.AddArgs(Index.ToArgs("--index", ""));
        cmd = cmd.AddArgs(Registry.ToArgs("--registry", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Spec.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Display information about a package", ShortName, "info");
}

/// <summary>
/// Create a new cargo package in an existing directory
/// <p>
/// Create a new cargo package in an existing directory
/// </p>
/// Usage: cargo init [OPTIONS] [PATH]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargoinit.html">cargo init reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Vcs">Initialize a new repository for the given version control system, overriding a global configuration. [possible values: git, hg, pijul, fossil, none]</param>
/// <param name="Bin">Benchmark only the specified binary</param>
/// <param name="Lib">Benchmark only this package's library</param>
/// <param name="Edition">Fix in preparation for the next edition</param>
/// <param name="Name">Set the resulting package name, defaults to the directory name</param>
/// <param name="Registry"></param>
/// <param name="Path">The directory of the new package.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoInit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Vcs = "",
    string Bin = "",
    bool? Lib = null,
    bool? Edition = null,
    string Name = "",
    string Registry = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoInit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoInit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("init");
        cmd = cmd.AddArgs(Vcs.ToArgs("--vcs", ""));
        cmd = cmd.AddArgs(Bin.ToArgs("--bin", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Registry.ToArgs("--registry", ""));
        cmd = cmd.AddBooleanArgs(
            ("--lib", Lib),
            ("--edition", Edition)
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
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new cargo package in an existing directory", ShortName, "init");
}

/// <summary>
/// Install a Rust binary
/// <p>
/// Install a Rust binary
/// </p>
/// Usage: cargo install [OPTIONS] [CRATE[@&lt;VER&gt;]]...
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargoinstall.html">cargo install reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Crates">The crates to install, in the &lt;c&gt;CRATE[@VER]&lt;/c&gt; form, or the path of a crate directory.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Index">Registry index URL to search packages in</param>
/// <param name="Registry"></param>
/// <param name="Git"></param>
/// <param name="Branch"></param>
/// <param name="Tag"></param>
/// <param name="Rev"></param>
/// <param name="Path"></param>
/// <param name="Root">Directory to install packages into</param>
/// <param name="Force">Force overwriting existing crates or binaries</param>
/// <param name="DryRun"></param>
/// <param name="NoTrack">Do not save tracking information</param>
/// <param name="MessageFormat">Error format [possible values: human, short, json, json-diagnostic-short, json-diagnostic-rendered-ansi, json-render-diagnostics]</param>
/// <param name="IgnoreRustVersion"></param>
/// <param name="Bin">Benchmark only the specified binary</param>
/// <param name="Bins">Benchmark all binaries</param>
/// <param name="Example">Benchmark only the specified example</param>
/// <param name="Examples">Benchmark all examples</param>
/// <param name="Features"></param>
/// <param name="AllFeatures">Activate all available features</param>
/// <param name="NoDefaultFeatures"></param>
/// <param name="Jobs">Number of parallel jobs, defaults to # of CPUs.</param>
/// <param name="KeepGoing">Do not abort the build as soon as there is an error</param>
/// <param name="Debug">Build in debug mode instead of release mode</param>
/// <param name="Profile">Build artifacts with the specified profile</param>
/// <param name="Target"></param>
/// <param name="TargetDir">Directory for all generated artifacts</param>
/// <param name="Timings">Output a build timing report at the end of the build</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoInstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Crates,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Index = "",
    string Registry = "",
    string Git = "",
    string Branch = "",
    string Tag = "",
    string Rev = "",
    string Path = "",
    string Root = "",
    bool? Force = null,
    bool? DryRun = null,
    bool? NoTrack = null,
    string MessageFormat = "",
    bool? IgnoreRustVersion = null,
    string Bin = "",
    bool? Bins = null,
    string Example = "",
    bool? Examples = null,
    string Features = "",
    bool? AllFeatures = null,
    bool? NoDefaultFeatures = null,
    string Jobs = "",
    bool? KeepGoing = null,
    bool? Debug = null,
    string Profile = "",
    string Target = "",
    string TargetDir = "",
    bool? Timings = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoInstall(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoInstall()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("install");
        cmd = cmd.AddArgs(Index.ToArgs("--index", ""));
        cmd = cmd.AddArgs(Registry.ToArgs("--registry", ""));
        cmd = cmd.AddArgs(Git.ToArgs("--git", ""));
        cmd = cmd.AddArgs(Branch.ToArgs("--branch", ""));
        cmd = cmd.AddArgs(Tag.ToArgs("--tag", ""));
        cmd = cmd.AddArgs(Rev.ToArgs("--rev", ""));
        cmd = cmd.AddArgs(Path.ToArgs("--path", ""));
        cmd = cmd.AddArgs(Root.ToArgs("--root", ""));
        cmd = cmd.AddArgs(MessageFormat.ToArgs("--message-format", ""));
        cmd = cmd.AddArgs(Bin.ToArgs("--bin", ""));
        cmd = cmd.AddArgs(Example.ToArgs("--example", ""));
        cmd = cmd.AddArgs(Features.ToArgs("--features", ""));
        cmd = cmd.AddArgs(Jobs.ToArgs("--jobs", ""));
        cmd = cmd.AddArgs(Profile.ToArgs("--profile", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(TargetDir.ToArgs("--target-dir", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force),
            ("--dry-run", DryRun),
            ("--no-track", NoTrack),
            ("--ignore-rust-version", IgnoreRustVersion),
            ("--bins", Bins),
            ("--examples", Examples),
            ("--all-features", AllFeatures),
            ("--no-default-features", NoDefaultFeatures),
            ("--keep-going", KeepGoing),
            ("--debug", Debug),
            ("--timings", Timings)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Crates.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Install a Rust binary", ShortName, "install");
}

/// <summary>
/// Print a JSON representation of a Cargo.toml file's location
/// <p>
/// Print a JSON representation of a Cargo.toml file's location
/// </p>
/// Usage: cargo locate-project [OPTIONS]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargolocate-project.html">cargo locate-project reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Workspace">Benchmark all packages in the workspace</param>
/// <param name="MessageFormat">Error format [possible values: human, short, json, json-diagnostic-short, json-diagnostic-rendered-ansi, json-render-diagnostics]</param>
/// <param name="ManifestPath"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoLocateProject(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    bool? Workspace = null,
    string MessageFormat = "",
    string ManifestPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoLocateProject(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoLocateProject()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("locate-project");
        cmd = cmd.AddArgs(MessageFormat.ToArgs("--message-format", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--workspace", Workspace)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print a JSON representation of a Cargo.toml file's location", ShortName, "locate-project");
}

/// <summary>
/// Log in to a registry.
/// <p>
/// Log in to a registry.
/// </p>
/// Usage: cargo login [OPTIONS] [-- [args]...]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargologin.html">cargo login reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="TokenArguments">The arguments passed to the credential provider after &lt;c&gt;--&lt;/c&gt;.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Registry"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoLogin(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> TokenArguments,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Registry = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoLogin(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoLogin()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("login");
        cmd = cmd.AddArgs(Registry.ToArgs("--registry", ""));
        if (TokenArguments.Any())
        {
            cmd = cmd.AddNotEmptyArgs("--").AddNotEmptyArgs(TokenArguments.ToArray());
        }
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Log in to a registry.", ShortName, "login");
}

/// <summary>
/// Remove an API token from the registry locally
/// <p>
/// Remove an API token from the registry locally
/// </p>
/// Usage: cargo logout [OPTIONS]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargologout.html">cargo logout reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Registry"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoLogout(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Registry = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoLogout(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoLogout()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("logout");
        cmd = cmd.AddArgs(Registry.ToArgs("--registry", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove an API token from the registry locally", ShortName, "logout");
}

/// <summary>
/// Output the resolved dependencies of a package, the concrete used versions including overrides, in
/// <p>
/// Output the resolved dependencies of a package, the concrete used versions including overrides, in
/// </p>
/// Usage: cargo metadata [OPTIONS]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargometadata.html">cargo metadata reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="FilterPlatform">Only include resolve dependencies matching the given target tuple</param>
/// <param name="NoDeps">Don't build documentation for dependencies</param>
/// <param name="FormatVersion">Format version [possible values: 1]</param>
/// <param name="Features"></param>
/// <param name="AllFeatures">Activate all available features</param>
/// <param name="NoDefaultFeatures"></param>
/// <param name="ManifestPath"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoMetadata(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string FilterPlatform = "",
    bool? NoDeps = null,
    string FormatVersion = "",
    string Features = "",
    bool? AllFeatures = null,
    bool? NoDefaultFeatures = null,
    string ManifestPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoMetadata(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoMetadata()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("metadata");
        cmd = cmd.AddArgs(FilterPlatform.ToArgs("--filter-platform", ""));
        cmd = cmd.AddArgs(FormatVersion.ToArgs("--format-version", ""));
        cmd = cmd.AddArgs(Features.ToArgs("--features", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-deps", NoDeps),
            ("--all-features", AllFeatures),
            ("--no-default-features", NoDefaultFeatures)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Output the resolved dependencies of a package, the concrete used versions including overrides, in", ShortName, "metadata");
}

/// <summary>
/// Create a new cargo package at &lt;path&gt;
/// <p>
/// Create a new cargo package at &lt;path&gt;
/// </p>
/// Usage: cargo new [OPTIONS] &lt;PATH&gt;
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargonew.html">cargo new reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Vcs">Initialize a new repository for the given version control system, overriding a global configuration. [possible values: git, hg, pijul, fossil, none]</param>
/// <param name="Bin">Benchmark only the specified binary</param>
/// <param name="Lib">Benchmark only this package's library</param>
/// <param name="Edition">Fix in preparation for the next edition</param>
/// <param name="Name">Set the resulting package name, defaults to the directory name</param>
/// <param name="Registry"></param>
/// <param name="Path">The directory of the new package.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoNew(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Vcs = "",
    string Bin = "",
    bool? Lib = null,
    bool? Edition = null,
    string Name = "",
    string Registry = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoNew(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoNew()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("new");
        cmd = cmd.AddArgs(Vcs.ToArgs("--vcs", ""));
        cmd = cmd.AddArgs(Bin.ToArgs("--bin", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Registry.ToArgs("--registry", ""));
        cmd = cmd.AddBooleanArgs(
            ("--lib", Lib),
            ("--edition", Edition)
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
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Create a new cargo package at &lt;path&gt;", ShortName, "new");
}

/// <summary>
/// Manage the owners of a crate on the registry
/// <p>
/// Manage the owners of a crate on the registry
/// </p>
/// Usage: cargo owner [OPTIONS] [CRATE]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargoowner.html">cargo owner reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Add">Name of a user or team to invite as an owner</param>
/// <param name="Remove">Name of a user or team to remove as an owner</param>
/// <param name="Index">Registry index URL to search packages in</param>
/// <param name="Registry"></param>
/// <param name="Token">API token to use when authenticating</param>
/// <param name="Crate">The crate to manage the owners of.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoOwner(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Add = "",
    string Remove = "",
    string Index = "",
    string Registry = "",
    string Token = "",
    string Crate = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoOwner(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoOwner()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("owner");
        cmd = cmd.AddArgs(Add.ToArgs("--add", ""));
        cmd = cmd.AddArgs(Remove.ToArgs("--remove", ""));
        cmd = cmd.AddArgs(Index.ToArgs("--index", ""));
        cmd = cmd.AddArgs(Registry.ToArgs("--registry", ""));
        cmd = cmd.AddArgs(Token.ToArgs("--token", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Crate.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage the owners of a crate on the registry", ShortName, "owner");
}

/// <summary>
/// Assemble the local package into a distributable tarball
/// <p>
/// Assemble the local package into a distributable tarball
/// </p>
/// Usage: cargo package [OPTIONS]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargopackage.html">cargo package reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Index">Registry index URL to search packages in</param>
/// <param name="Registry"></param>
/// <param name="NoVerify">Don't verify the contents by building them</param>
/// <param name="NoMetadata">Ignore warnings about a lack of human-usable metadata</param>
/// <param name="AllowDirty">Fix code even if the working directory is dirty or has staged changes</param>
/// <param name="ExcludeLockfile">Don't include the lock file when packaging</param>
/// <param name="MessageFormat">Error format [possible values: human, short, json, json-diagnostic-short, json-diagnostic-rendered-ansi, json-render-diagnostics]</param>
/// <param name="Package"></param>
/// <param name="Workspace">Benchmark all packages in the workspace</param>
/// <param name="Exclude">Exclude packages from the benchmark</param>
/// <param name="Features"></param>
/// <param name="AllFeatures">Activate all available features</param>
/// <param name="NoDefaultFeatures"></param>
/// <param name="Target"></param>
/// <param name="TargetDir">Directory for all generated artifacts</param>
/// <param name="Jobs">Number of parallel jobs, defaults to # of CPUs.</param>
/// <param name="KeepGoing">Do not abort the build as soon as there is an error</param>
/// <param name="ManifestPath"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoPackage(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Index = "",
    string Registry = "",
    bool? NoVerify = null,
    bool? NoMetadata = null,
    bool? AllowDirty = null,
    bool? ExcludeLockfile = null,
    string MessageFormat = "",
    string Package = "",
    bool? Workspace = null,
    string Exclude = "",
    string Features = "",
    bool? AllFeatures = null,
    bool? NoDefaultFeatures = null,
    string Target = "",
    string TargetDir = "",
    string Jobs = "",
    bool? KeepGoing = null,
    string ManifestPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoPackage(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoPackage()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("package");
        cmd = cmd.AddArgs(Index.ToArgs("--index", ""));
        cmd = cmd.AddArgs(Registry.ToArgs("--registry", ""));
        cmd = cmd.AddArgs(MessageFormat.ToArgs("--message-format", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(Exclude.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(Features.ToArgs("--features", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(TargetDir.ToArgs("--target-dir", ""));
        cmd = cmd.AddArgs(Jobs.ToArgs("--jobs", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-verify", NoVerify),
            ("--no-metadata", NoMetadata),
            ("--allow-dirty", AllowDirty),
            ("--exclude-lockfile", ExcludeLockfile),
            ("--workspace", Workspace),
            ("--all-features", AllFeatures),
            ("--no-default-features", NoDefaultFeatures),
            ("--keep-going", KeepGoing)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Assemble the local package into a distributable tarball", ShortName, "package");
}

/// <summary>
/// Print a fully qualified package specification
/// <p>
/// Print a fully qualified package specification
/// </p>
/// Usage: cargo pkgid [OPTIONS] [SPEC]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargopkgid.html">cargo pkgid reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Package"></param>
/// <param name="ManifestPath"></param>
/// <param name="Spec">The package specification to print.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoPkgid(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Package = "",
    string ManifestPath = "",
    string Spec = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoPkgid(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoPkgid()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("pkgid");
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Spec.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print a fully qualified package specification", ShortName, "pkgid");
}

/// <summary>
/// Upload a package to the registry
/// <p>
/// Upload a package to the registry
/// </p>
/// Usage: cargo publish [OPTIONS]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargopublish.html">cargo publish reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="DryRun"></param>
/// <param name="Index">Registry index URL to search packages in</param>
/// <param name="Registry"></param>
/// <param name="NoVerify">Don't verify the contents by building them</param>
/// <param name="AllowDirty">Fix code even if the working directory is dirty or has staged changes</param>
/// <param name="Package"></param>
/// <param name="Workspace">Benchmark all packages in the workspace</param>
/// <param name="Exclude">Exclude packages from the benchmark</param>
/// <param name="Features"></param>
/// <param name="AllFeatures">Activate all available features</param>
/// <param name="NoDefaultFeatures"></param>
/// <param name="Jobs">Number of parallel jobs, defaults to # of CPUs.</param>
/// <param name="KeepGoing">Do not abort the build as soon as there is an error</param>
/// <param name="Target"></param>
/// <param name="TargetDir">Directory for all generated artifacts</param>
/// <param name="ManifestPath"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoPublish(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    bool? DryRun = null,
    string Index = "",
    string Registry = "",
    bool? NoVerify = null,
    bool? AllowDirty = null,
    string Package = "",
    bool? Workspace = null,
    string Exclude = "",
    string Features = "",
    bool? AllFeatures = null,
    bool? NoDefaultFeatures = null,
    string Jobs = "",
    bool? KeepGoing = null,
    string Target = "",
    string TargetDir = "",
    string ManifestPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoPublish(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoPublish()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("publish");
        cmd = cmd.AddArgs(Index.ToArgs("--index", ""));
        cmd = cmd.AddArgs(Registry.ToArgs("--registry", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(Exclude.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(Features.ToArgs("--features", ""));
        cmd = cmd.AddArgs(Jobs.ToArgs("--jobs", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(TargetDir.ToArgs("--target-dir", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--no-verify", NoVerify),
            ("--allow-dirty", AllowDirty),
            ("--workspace", Workspace),
            ("--all-features", AllFeatures),
            ("--no-default-features", NoDefaultFeatures),
            ("--keep-going", KeepGoing)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Upload a package to the registry", ShortName, "publish");
}

/// <summary>
/// Remove dependencies from a Cargo.toml manifest file
/// <p>
/// Remove dependencies from a Cargo.toml manifest file
/// </p>
/// Usage: cargo remove [OPTIONS] &lt;DEP_ID&gt;...
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargoremove.html">cargo remove reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Dependencies">The dependencies to remove from the manifest.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="DryRun"></param>
/// <param name="Dev"></param>
/// <param name="Build"></param>
/// <param name="Target"></param>
/// <param name="Package"></param>
/// <param name="ManifestPath"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoRemove(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Dependencies,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    bool? DryRun = null,
    bool? Dev = null,
    bool? Build = null,
    string Target = "",
    string Package = "",
    string ManifestPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoRemove(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoRemove()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("remove");
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--dev", Dev),
            ("--build", Build)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Dependencies.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove dependencies from a Cargo.toml manifest file", ShortName, "remove");
}

/// <summary>
/// Generate and display various kinds of reports
/// <p>
/// Generate and display various kinds of reports
/// </p>
/// Usage: cargo report [OPTIONS] &lt;COMMAND&gt;
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargoreport.html">cargo report reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Subcommand">The report subcommand: &lt;c&gt;future-incompatibilities&lt;/c&gt; or &lt;c&gt;timings&lt;/c&gt;.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoReport(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Subcommand = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoReport(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoReport()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("report");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Subcommand.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Generate and display various kinds of reports", ShortName, "report");
}

/// <summary>
/// Run a binary or example of the local package
/// <p>
/// Run a binary or example of the local package
/// </p>
/// Usage: cargo run [OPTIONS] [ARGS]...
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargorun.html">cargo run reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ProgramArguments">The arguments passed to the program after &lt;c&gt;--&lt;/c&gt;.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="MessageFormat">Error format [possible values: human, short, json, json-diagnostic-short, json-diagnostic-rendered-ansi, json-render-diagnostics]</param>
/// <param name="Package"></param>
/// <param name="Bin">Benchmark only the specified binary</param>
/// <param name="Example">Benchmark only the specified example</param>
/// <param name="Features"></param>
/// <param name="AllFeatures">Activate all available features</param>
/// <param name="NoDefaultFeatures"></param>
/// <param name="Jobs">Number of parallel jobs, defaults to # of CPUs.</param>
/// <param name="KeepGoing">Do not abort the build as soon as there is an error</param>
/// <param name="Release">Build artifacts in release mode, with optimizations</param>
/// <param name="Profile">Build artifacts with the specified profile</param>
/// <param name="Target"></param>
/// <param name="TargetDir">Directory for all generated artifacts</param>
/// <param name="UnitGraph">Output build graph in JSON (unstable)</param>
/// <param name="Timings">Output a build timing report at the end of the build</param>
/// <param name="ManifestPath"></param>
/// <param name="IgnoreRustVersion"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoRun(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> ProgramArguments,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string MessageFormat = "",
    string Package = "",
    string Bin = "",
    string Example = "",
    string Features = "",
    bool? AllFeatures = null,
    bool? NoDefaultFeatures = null,
    string Jobs = "",
    bool? KeepGoing = null,
    bool? Release = null,
    string Profile = "",
    string Target = "",
    string TargetDir = "",
    bool? UnitGraph = null,
    bool? Timings = null,
    string ManifestPath = "",
    bool? IgnoreRustVersion = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoRun(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoRun()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("run");
        cmd = cmd.AddArgs(MessageFormat.ToArgs("--message-format", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(Bin.ToArgs("--bin", ""));
        cmd = cmd.AddArgs(Example.ToArgs("--example", ""));
        cmd = cmd.AddArgs(Features.ToArgs("--features", ""));
        cmd = cmd.AddArgs(Jobs.ToArgs("--jobs", ""));
        cmd = cmd.AddArgs(Profile.ToArgs("--profile", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(TargetDir.ToArgs("--target-dir", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all-features", AllFeatures),
            ("--no-default-features", NoDefaultFeatures),
            ("--keep-going", KeepGoing),
            ("--release", Release),
            ("--unit-graph", UnitGraph),
            ("--timings", Timings),
            ("--ignore-rust-version", IgnoreRustVersion)
        );
        if (ProgramArguments.Any())
        {
            cmd = cmd.AddNotEmptyArgs("--").AddNotEmptyArgs(ProgramArguments.ToArray());
        }
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run a binary or example of the local package", ShortName, "run");
}

/// <summary>
/// Compile a package, and pass extra options to the compiler
/// <p>
/// Compile a package, and pass extra options to the compiler
/// </p>
/// Usage: cargo rustc [OPTIONS] [ARGS]...
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargorustc.html">cargo rustc reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="CompilerArguments">The extra arguments passed to &lt;c&gt;rustc&lt;/c&gt; after &lt;c&gt;--&lt;/c&gt;.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Print">Output compiler information without compiling</param>
/// <param name="CrateType">Comma separated list of types of crates for the compiler to emit</param>
/// <param name="FutureIncompatReport">Outputs a future incompatibility report at the end of the build</param>
/// <param name="MessageFormat">Error format [possible values: human, short, json, json-diagnostic-short, json-diagnostic-rendered-ansi, json-render-diagnostics]</param>
/// <param name="Package"></param>
/// <param name="Lib">Benchmark only this package's library</param>
/// <param name="Bins">Benchmark all binaries</param>
/// <param name="Bin">Benchmark only the specified binary</param>
/// <param name="Examples">Benchmark all examples</param>
/// <param name="Example">Benchmark only the specified example</param>
/// <param name="Tests">Benchmark all targets that have `test = true` set</param>
/// <param name="Test">Benchmark only the specified test target</param>
/// <param name="Benches">Benchmark all targets that have `bench = true` set</param>
/// <param name="Bench">Benchmark only the specified bench target</param>
/// <param name="AllTargets">Benchmark all targets</param>
/// <param name="Features"></param>
/// <param name="AllFeatures">Activate all available features</param>
/// <param name="NoDefaultFeatures"></param>
/// <param name="Jobs">Number of parallel jobs, defaults to # of CPUs.</param>
/// <param name="KeepGoing">Do not abort the build as soon as there is an error</param>
/// <param name="Release">Build artifacts in release mode, with optimizations</param>
/// <param name="Profile">Build artifacts with the specified profile</param>
/// <param name="Target"></param>
/// <param name="TargetDir">Directory for all generated artifacts</param>
/// <param name="UnitGraph">Output build graph in JSON (unstable)</param>
/// <param name="Timings">Output a build timing report at the end of the build</param>
/// <param name="ManifestPath"></param>
/// <param name="IgnoreRustVersion"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoRustc(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> CompilerArguments,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Print = "",
    string CrateType = "",
    bool? FutureIncompatReport = null,
    string MessageFormat = "",
    string Package = "",
    bool? Lib = null,
    bool? Bins = null,
    string Bin = "",
    bool? Examples = null,
    string Example = "",
    bool? Tests = null,
    string Test = "",
    bool? Benches = null,
    string Bench = "",
    bool? AllTargets = null,
    string Features = "",
    bool? AllFeatures = null,
    bool? NoDefaultFeatures = null,
    string Jobs = "",
    bool? KeepGoing = null,
    bool? Release = null,
    string Profile = "",
    string Target = "",
    string TargetDir = "",
    bool? UnitGraph = null,
    bool? Timings = null,
    string ManifestPath = "",
    bool? IgnoreRustVersion = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoRustc(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoRustc()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("rustc");
        cmd = cmd.AddArgs(Print.ToArgs("--print", ""));
        cmd = cmd.AddArgs(CrateType.ToArgs("--crate-type", ""));
        cmd = cmd.AddArgs(MessageFormat.ToArgs("--message-format", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(Bin.ToArgs("--bin", ""));
        cmd = cmd.AddArgs(Example.ToArgs("--example", ""));
        cmd = cmd.AddArgs(Test.ToArgs("--test", ""));
        cmd = cmd.AddArgs(Bench.ToArgs("--bench", ""));
        cmd = cmd.AddArgs(Features.ToArgs("--features", ""));
        cmd = cmd.AddArgs(Jobs.ToArgs("--jobs", ""));
        cmd = cmd.AddArgs(Profile.ToArgs("--profile", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(TargetDir.ToArgs("--target-dir", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--future-incompat-report", FutureIncompatReport),
            ("--lib", Lib),
            ("--bins", Bins),
            ("--examples", Examples),
            ("--tests", Tests),
            ("--benches", Benches),
            ("--all-targets", AllTargets),
            ("--all-features", AllFeatures),
            ("--no-default-features", NoDefaultFeatures),
            ("--keep-going", KeepGoing),
            ("--release", Release),
            ("--unit-graph", UnitGraph),
            ("--timings", Timings),
            ("--ignore-rust-version", IgnoreRustVersion)
        );
        if (CompilerArguments.Any())
        {
            cmd = cmd.AddNotEmptyArgs("--").AddNotEmptyArgs(CompilerArguments.ToArray());
        }
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Compile a package, and pass extra options to the compiler", ShortName, "rustc");
}

/// <summary>
/// Build a package's documentation, using specified custom flags.
/// <p>
/// Build a package's documentation, using specified custom flags.
/// </p>
/// Usage: cargo rustdoc [OPTIONS] [ARGS]...
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargorustdoc.html">cargo rustdoc reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="RustdocArguments">The extra arguments passed to &lt;c&gt;rustdoc&lt;/c&gt; after &lt;c&gt;--&lt;/c&gt;.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Open">Opens the docs in a browser after the operation</param>
/// <param name="MessageFormat">Error format [possible values: human, short, json, json-diagnostic-short, json-diagnostic-rendered-ansi, json-render-diagnostics]</param>
/// <param name="OutputFormat">The output type to write (unstable) [possible values: html, json]</param>
/// <param name="Package"></param>
/// <param name="Lib">Benchmark only this package's library</param>
/// <param name="Bins">Benchmark all binaries</param>
/// <param name="Bin">Benchmark only the specified binary</param>
/// <param name="Examples">Benchmark all examples</param>
/// <param name="Example">Benchmark only the specified example</param>
/// <param name="Tests">Benchmark all targets that have `test = true` set</param>
/// <param name="Test">Benchmark only the specified test target</param>
/// <param name="Benches">Benchmark all targets that have `bench = true` set</param>
/// <param name="Bench">Benchmark only the specified bench target</param>
/// <param name="AllTargets">Benchmark all targets</param>
/// <param name="Features"></param>
/// <param name="AllFeatures">Activate all available features</param>
/// <param name="NoDefaultFeatures"></param>
/// <param name="Jobs">Number of parallel jobs, defaults to # of CPUs.</param>
/// <param name="KeepGoing">Do not abort the build as soon as there is an error</param>
/// <param name="Release">Build artifacts in release mode, with optimizations</param>
/// <param name="Profile">Build artifacts with the specified profile</param>
/// <param name="Target"></param>
/// <param name="TargetDir">Directory for all generated artifacts</param>
/// <param name="UnitGraph">Output build graph in JSON (unstable)</param>
/// <param name="Timings">Output a build timing report at the end of the build</param>
/// <param name="ManifestPath"></param>
/// <param name="IgnoreRustVersion"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoRustdoc(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> RustdocArguments,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    bool? Open = null,
    string MessageFormat = "",
    string OutputFormat = "",
    string Package = "",
    bool? Lib = null,
    bool? Bins = null,
    string Bin = "",
    bool? Examples = null,
    string Example = "",
    bool? Tests = null,
    string Test = "",
    bool? Benches = null,
    string Bench = "",
    bool? AllTargets = null,
    string Features = "",
    bool? AllFeatures = null,
    bool? NoDefaultFeatures = null,
    string Jobs = "",
    bool? KeepGoing = null,
    bool? Release = null,
    string Profile = "",
    string Target = "",
    string TargetDir = "",
    bool? UnitGraph = null,
    bool? Timings = null,
    string ManifestPath = "",
    bool? IgnoreRustVersion = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoRustdoc(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoRustdoc()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("rustdoc");
        cmd = cmd.AddArgs(MessageFormat.ToArgs("--message-format", ""));
        cmd = cmd.AddArgs(OutputFormat.ToArgs("--output-format", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(Bin.ToArgs("--bin", ""));
        cmd = cmd.AddArgs(Example.ToArgs("--example", ""));
        cmd = cmd.AddArgs(Test.ToArgs("--test", ""));
        cmd = cmd.AddArgs(Bench.ToArgs("--bench", ""));
        cmd = cmd.AddArgs(Features.ToArgs("--features", ""));
        cmd = cmd.AddArgs(Jobs.ToArgs("--jobs", ""));
        cmd = cmd.AddArgs(Profile.ToArgs("--profile", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(TargetDir.ToArgs("--target-dir", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--open", Open),
            ("--lib", Lib),
            ("--bins", Bins),
            ("--examples", Examples),
            ("--tests", Tests),
            ("--benches", Benches),
            ("--all-targets", AllTargets),
            ("--all-features", AllFeatures),
            ("--no-default-features", NoDefaultFeatures),
            ("--keep-going", KeepGoing),
            ("--release", Release),
            ("--unit-graph", UnitGraph),
            ("--timings", Timings),
            ("--ignore-rust-version", IgnoreRustVersion)
        );
        if (RustdocArguments.Any())
        {
            cmd = cmd.AddNotEmptyArgs("--").AddNotEmptyArgs(RustdocArguments.ToArray());
        }
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Build a package's documentation, using specified custom flags.", ShortName, "rustdoc");
}

/// <summary>
/// Search packages in the registry. Default registry is crates.io
/// <p>
/// Search packages in the registry. Default registry is crates.io
/// </p>
/// Usage: cargo search [OPTIONS] [QUERY]...
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargosearch.html">cargo search reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Queries">The strings to search for among the crate names.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Limit">Limit the number of results (default: 10, max: 100)</param>
/// <param name="Index">Registry index URL to search packages in</param>
/// <param name="Registry"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoSearch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Queries,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Limit = "",
    string Index = "",
    string Registry = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoSearch(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoSearch()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("search");
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddArgs(Index.ToArgs("--index", ""));
        cmd = cmd.AddArgs(Registry.ToArgs("--registry", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Queries.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Search packages in the registry. Default registry is crates.io", ShortName, "search");
}

/// <summary>
/// Execute all unit and integration tests and build examples of a local package
/// <p>
/// Execute all unit and integration tests and build examples of a local package
/// </p>
/// Usage: cargo test [OPTIONS] [TESTNAME] [-- [ARGS]...]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargotest.html">cargo test reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="TestArguments">The arguments passed to the test harness after &lt;c&gt;--&lt;/c&gt;.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="NoRun">Compile, but don't run benchmarks</param>
/// <param name="NoFailFast">Run all benchmarks regardless of failure</param>
/// <param name="FutureIncompatReport">Outputs a future incompatibility report at the end of the build</param>
/// <param name="MessageFormat">Error format [possible values: human, short, json, json-diagnostic-short, json-diagnostic-rendered-ansi, json-render-diagnostics]</param>
/// <param name="Package"></param>
/// <param name="Workspace">Benchmark all packages in the workspace</param>
/// <param name="Exclude">Exclude packages from the benchmark</param>
/// <param name="All">Alias for --workspace (deprecated)</param>
/// <param name="Lib">Benchmark only this package's library</param>
/// <param name="Bins">Benchmark all binaries</param>
/// <param name="Bin">Benchmark only the specified binary</param>
/// <param name="Examples">Benchmark all examples</param>
/// <param name="Example">Benchmark only the specified example</param>
/// <param name="Tests">Benchmark all targets that have `test = true` set</param>
/// <param name="Test">Benchmark only the specified test target</param>
/// <param name="Benches">Benchmark all targets that have `bench = true` set</param>
/// <param name="Bench">Benchmark only the specified bench target</param>
/// <param name="AllTargets">Benchmark all targets</param>
/// <param name="Doc">Clean only the documentation directory</param>
/// <param name="Features"></param>
/// <param name="AllFeatures">Activate all available features</param>
/// <param name="NoDefaultFeatures"></param>
/// <param name="Jobs">Number of parallel jobs, defaults to # of CPUs.</param>
/// <param name="Release">Build artifacts in release mode, with optimizations</param>
/// <param name="Profile">Build artifacts with the specified profile</param>
/// <param name="Target"></param>
/// <param name="TargetDir">Directory for all generated artifacts</param>
/// <param name="UnitGraph">Output build graph in JSON (unstable)</param>
/// <param name="Timings">Output a build timing report at the end of the build</param>
/// <param name="ManifestPath"></param>
/// <param name="IgnoreRustVersion"></param>
/// <param name="TestName">Runs only the tests whose names contain this string.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoTest(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> TestArguments,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    bool? NoRun = null,
    bool? NoFailFast = null,
    bool? FutureIncompatReport = null,
    string MessageFormat = "",
    string Package = "",
    bool? Workspace = null,
    string Exclude = "",
    bool? All = null,
    bool? Lib = null,
    bool? Bins = null,
    string Bin = "",
    bool? Examples = null,
    string Example = "",
    bool? Tests = null,
    string Test = "",
    bool? Benches = null,
    string Bench = "",
    bool? AllTargets = null,
    bool? Doc = null,
    string Features = "",
    bool? AllFeatures = null,
    bool? NoDefaultFeatures = null,
    string Jobs = "",
    bool? Release = null,
    string Profile = "",
    string Target = "",
    string TargetDir = "",
    bool? UnitGraph = null,
    bool? Timings = null,
    string ManifestPath = "",
    bool? IgnoreRustVersion = null,
    string TestName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoTest(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoTest()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("test");
        cmd = cmd.AddArgs(MessageFormat.ToArgs("--message-format", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(Exclude.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(Bin.ToArgs("--bin", ""));
        cmd = cmd.AddArgs(Example.ToArgs("--example", ""));
        cmd = cmd.AddArgs(Test.ToArgs("--test", ""));
        cmd = cmd.AddArgs(Bench.ToArgs("--bench", ""));
        cmd = cmd.AddArgs(Features.ToArgs("--features", ""));
        cmd = cmd.AddArgs(Jobs.ToArgs("--jobs", ""));
        cmd = cmd.AddArgs(Profile.ToArgs("--profile", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(TargetDir.ToArgs("--target-dir", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-run", NoRun),
            ("--no-fail-fast", NoFailFast),
            ("--future-incompat-report", FutureIncompatReport),
            ("--workspace", Workspace),
            ("--all", All),
            ("--lib", Lib),
            ("--bins", Bins),
            ("--examples", Examples),
            ("--tests", Tests),
            ("--benches", Benches),
            ("--all-targets", AllTargets),
            ("--doc", Doc),
            ("--all-features", AllFeatures),
            ("--no-default-features", NoDefaultFeatures),
            ("--release", Release),
            ("--unit-graph", UnitGraph),
            ("--timings", Timings),
            ("--ignore-rust-version", IgnoreRustVersion)
        );
        cmd = cmd.AddNotEmptyArgs(TestName.ToArg());
        if (TestArguments.Any())
        {
            cmd = cmd.AddNotEmptyArgs("--").AddNotEmptyArgs(TestArguments.ToArray());
        }
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Execute all unit and integration tests and build examples of a local package", ShortName, "test");
}

/// <summary>
/// Display a tree visualization of a dependency graph
/// <p>
/// Display a tree visualization of a dependency graph
/// </p>
/// Usage: cargo tree [OPTIONS]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargotree.html">cargo tree reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Edges">The kinds of dependencies to display [possible values: all, normal, build, dev, features, public, no-normal, no-build, no-dev, no-proc-macro]</param>
/// <param name="Invert">Invert the tree direction and focus on the given package</param>
/// <param name="Prune">Prune the given package from the display of the dependency tree</param>
/// <param name="Depth">Maximum display depth of the dependency tree</param>
/// <param name="Prefix">Change the prefix (indentation) of how each entry is displayed [default: indent] [possible values: depth, indent, none]</param>
/// <param name="NoDedupe">Do not de-duplicate (repeats all shared dependencies)</param>
/// <param name="Duplicates">Show only dependencies which come in multiple versions (implies -i)</param>
/// <param name="Charset">Character set to use in output [possible values: utf8, ascii]</param>
/// <param name="Format">Format string used for printing dependencies [default: {p}]</param>
/// <param name="Package"></param>
/// <param name="Workspace">Benchmark all packages in the workspace</param>
/// <param name="Exclude">Exclude packages from the benchmark</param>
/// <param name="Features"></param>
/// <param name="AllFeatures">Activate all available features</param>
/// <param name="NoDefaultFeatures"></param>
/// <param name="Target"></param>
/// <param name="ManifestPath"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoTree(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Edges = "",
    string Invert = "",
    string Prune = "",
    string Depth = "",
    string Prefix = "",
    bool? NoDedupe = null,
    bool? Duplicates = null,
    string Charset = "",
    string Format = "",
    string Package = "",
    bool? Workspace = null,
    string Exclude = "",
    string Features = "",
    bool? AllFeatures = null,
    bool? NoDefaultFeatures = null,
    string Target = "",
    string ManifestPath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoTree(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoTree()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("tree");
        cmd = cmd.AddArgs(Edges.ToArgs("--edges", ""));
        cmd = cmd.AddArgs(Invert.ToArgs("--invert", ""));
        cmd = cmd.AddArgs(Prune.ToArgs("--prune", ""));
        cmd = cmd.AddArgs(Depth.ToArgs("--depth", ""));
        cmd = cmd.AddArgs(Prefix.ToArgs("--prefix", ""));
        cmd = cmd.AddArgs(Charset.ToArgs("--charset", ""));
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(Exclude.ToArgs("--exclude", ""));
        cmd = cmd.AddArgs(Features.ToArgs("--features", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-dedupe", NoDedupe),
            ("--duplicates", Duplicates),
            ("--workspace", Workspace),
            ("--all-features", AllFeatures),
            ("--no-default-features", NoDefaultFeatures)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Display a tree visualization of a dependency graph", ShortName, "tree");
}

/// <summary>
/// Remove a Rust binary
/// <p>
/// Remove a Rust binary
/// </p>
/// Usage: cargo uninstall [OPTIONS] [SPEC]...
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargouninstall.html">cargo uninstall reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Specs">The specifications of the binaries to uninstall.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Root">Directory to install packages into</param>
/// <param name="Package"></param>
/// <param name="Bin">Benchmark only the specified binary</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoUninstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Specs,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string Root = "",
    string Package = "",
    string Bin = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoUninstall(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoUninstall()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("uninstall");
        cmd = cmd.AddArgs(Root.ToArgs("--root", ""));
        cmd = cmd.AddArgs(Package.ToArgs("--package", ""));
        cmd = cmd.AddArgs(Bin.ToArgs("--bin", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Specs.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove a Rust binary", ShortName, "uninstall");
}

/// <summary>
/// Update dependencies as recorded in the local lock file
/// <p>
/// Update dependencies as recorded in the local lock file
/// </p>
/// Usage: cargo update [OPTIONS] [SPEC]...
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargoupdate.html">cargo update reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Specs">The specifications of the dependencies to update.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="DryRun"></param>
/// <param name="Recursive">Force updating all dependencies of [SPEC]... as well</param>
/// <param name="Precise">Update [SPEC] to exactly PRECISE</param>
/// <param name="Workspace">Benchmark all packages in the workspace</param>
/// <param name="ManifestPath"></param>
/// <param name="IgnoreRustVersion"></param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Specs,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    bool? DryRun = null,
    bool? Recursive = null,
    string Precise = "",
    bool? Workspace = null,
    string ManifestPath = "",
    bool? IgnoreRustVersion = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoUpdate(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoUpdate()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("update");
        cmd = cmd.AddArgs(Precise.ToArgs("--precise", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--dry-run", DryRun),
            ("--recursive", Recursive),
            ("--workspace", Workspace),
            ("--ignore-rust-version", IgnoreRustVersion)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Specs.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Update dependencies as recorded in the local lock file", ShortName, "update");
}

/// <summary>
/// Vendor all dependencies for a project locally
/// <p>
/// Vendor all dependencies for a project locally
/// </p>
/// Usage: cargo vendor [OPTIONS] [path]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargovendor.html">cargo vendor reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="NoDelete">Don't delete older crates in the vendor directory</param>
/// <param name="Sync">Additional `Cargo.toml` to sync and vendor</param>
/// <param name="RespectSourceConfig">Respect `[source]` config in `.cargo/config`</param>
/// <param name="VersionedDirs">Always include version in subdir name</param>
/// <param name="ManifestPath"></param>
/// <param name="Path">The directory the dependencies are vendored into.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoVendor(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    bool? NoDelete = null,
    string Sync = "",
    bool? RespectSourceConfig = null,
    bool? VersionedDirs = null,
    string ManifestPath = "",
    string Path = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoVendor(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoVendor()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("vendor");
        cmd = cmd.AddArgs(Sync.ToArgs("--sync", ""));
        cmd = cmd.AddArgs(ManifestPath.ToArgs("--manifest-path", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-delete", NoDelete),
            ("--respect-source-config", RespectSourceConfig),
            ("--versioned-dirs", VersionedDirs)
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
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Vendor all dependencies for a project locally", ShortName, "vendor");
}

/// <summary>
/// Show version information
/// <p>
/// Show version information
/// </p>
/// Usage: cargo version [OPTIONS]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargoversion.html">cargo version reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoVersion(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoVersion(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoVersion()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("version");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show version information", ShortName, "version");
}

/// <summary>
/// Remove a pushed crate from the index
/// <p>
/// Remove a pushed crate from the index
/// </p>
/// Usage: cargo yank [OPTIONS] [CRATE]
/// <br/><a href="https://doc.rust-lang.org/cargo/commands/cargoyank.html">cargo yank reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Quiet"></param>
/// <param name="Color"></param>
/// <param name="Config"></param>
/// <param name="Help"></param>
/// <param name="Locked"></param>
/// <param name="Offline"></param>
/// <param name="Frozen"></param>
/// <param name="Version">Specify a version to install</param>
/// <param name="List">List all installed packages and their versions</param>
/// <param name="Undo">Undo a yank, putting a version back into the index</param>
/// <param name="Index">Registry index URL to search packages in</param>
/// <param name="Registry"></param>
/// <param name="Token">API token to use when authenticating</param>
/// <param name="Crate">The crate to yank or unyank.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CargoYank(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Quiet = null,
    string Color = "",
    string Config = "",
    bool? Help = null,
    bool? Locked = null,
    bool? Offline = null,
    bool? Frozen = null,
    bool? Version = null,
    bool? List = null,
    bool? Undo = null,
    string Index = "",
    string Registry = "",
    string Token = "",
    string Crate = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CargoYank(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CargoYank()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cargo");
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet),
            ("--help", Help),
            ("--locked", Locked),
            ("--offline", Offline),
            ("--frozen", Frozen),
            ("--version", Version),
            ("--list", List)
        );
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddNotEmptyArgs("yank");
        cmd = cmd.AddArgs(Index.ToArgs("--index", ""));
        cmd = cmd.AddArgs(Registry.ToArgs("--registry", ""));
        cmd = cmd.AddArgs(Token.ToArgs("--token", ""));
        cmd = cmd.AddBooleanArgs(
            ("--undo", Undo)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Crate.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cargo" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove a pushed crate from the index", ShortName, "yank");
}

/// <summary>
/// Compile a Rust crate with the rustc compiler.
/// <p>
/// The <c>rustc</c> command is the Rust compiler that cargo drives. It accepts the low-level options, including the codegen options after <c>-C</c>, the lint levels after <c>-W</c>, <c>-D</c>, <c>-F</c> and <c>-A</c>, and the metadata options. The source file is the positional argument.
/// </p>
/// <br/><a href="https://doc.rust-lang.org/rustc/command-line-arguments.html">rustc command line arguments</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Help">Display this message</param>
/// <param name="Cfg">Configure the compilation environment. SPEC supports the syntax `&lt;NAME&gt;[='&lt;VALUE&gt;']`.</param>
/// <param name="CheckCfg">Provide list of expected cfgs for checking</param>
/// <param name="L">Add a directory to the library search path. The optional KIND can be one of &lt;dependency|crate|native|framework|all&gt; (default: all). Link the generated crate(s) to the specified native library NAME. The optional KIND can be one of &lt;static|framework|dylib&gt; (default: dylib). Optional comma separated MODIFIERS &lt;bundle|verbatim|whole-archive|as-needed&gt; may be specified each with a prefix of either '+' to enable or '-' to disable.</param>
/// <param name="CrateType">Comma separated list of types of crates for the compiler to emit</param>
/// <param name="CrateName">Specify the name of the crate being built</param>
/// <param name="Edition">Specify which edition of the compiler to use when compiling code. The default is 2015 and the latest stable edition is 2024.</param>
/// <param name="Emit">Comma separated list of types of output for the compiler to emit. Each TYPE has the default FILE name:</param>
/// <param name="Print">Compiler information to print on stdout (or to a file) INFO may be one of &lt;all-target-specs-json|backend-has-mnemonic|backend-has-zstd|calling-conventions|cfg|check-cfg|code-models|crate-name|crate-root-lint-levels|deployment-target|file-names|host-tuple|link-args|native-static-libs|relocation-models|split-debuginfo|stack-protector-strategies|supported-crate-types|sysroot|target-cpus|target-features|target-libdir|target-list|target-spec-json|target-spec-json-schema|tls-models|wasm-proc-macro-tuple&gt;.</param>
/// <param name="G">Equivalent to -C debuginfo=2</param>
/// <param name="O">Equivalent to -C opt-level=3</param>
/// <param name="Test">Build a test harness</param>
/// <param name="Target">Target tuple for which the code is compiled</param>
/// <param name="Allow">Set lint allowed</param>
/// <param name="Warn">Set lint warnings</param>
/// <param name="ForceWarn">Set lint force-warn</param>
/// <param name="Deny">Set lint denied</param>
/// <param name="CapLints">Set the most restrictive lint level. More restrictive lints are capped at this level</param>
/// <param name="Codegen">Set a codegen option</param>
/// <param name="Version">Print version info and exit</param>
/// <param name="Verbose">Use verbose output</param>
/// <param name="Extern">Specify where an external rust library is located</param>
/// <param name="Sysroot">Override the system root</param>
/// <param name="ErrorFormat">How errors and other messages are produced</param>
/// <param name="Color">Configure coloring of output:</param>
/// <param name="DiagnosticWidth">Inform rustc of the width of the output so that diagnostics can be truncated to fit</param>
/// <param name="RemapPathPrefix">Remap source names in all output (compiler messages and output files)</param>
/// <param name="RemapPathScope">Defines which scopes of paths should be remapped by `--remap-path-prefix`</param>
/// <param name="Input">The source file to compile.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record Rustc(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Help = null,
    string Cfg = "",
    string CheckCfg = "",
    string L = "",
    string CrateType = "",
    string CrateName = "",
    string Edition = "",
    string Emit = "",
    string Print = "",
    bool? G = null,
    bool? O = null,
    bool? Test = null,
    string Target = "",
    string Allow = "",
    string Warn = "",
    string ForceWarn = "",
    string Deny = "",
    string CapLints = "",
    string Codegen = "",
    bool? Version = null,
    bool? Verbose = null,
    string Extern = "",
    string Sysroot = "",
    string ErrorFormat = "",
    string Color = "",
    string DiagnosticWidth = "",
    string RemapPathPrefix = "",
    string RemapPathScope = "",
    string Input = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public Rustc(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public Rustc()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "rustc");
        cmd = cmd.AddArgs(Cfg.ToArgs("--cfg", ""));
        cmd = cmd.AddArgs(CheckCfg.ToArgs("--check-cfg", ""));
        cmd = cmd.AddArgs(L.ToArgs("-L", ""));
        cmd = cmd.AddArgs(CrateType.ToArgs("--crate-type", ""));
        cmd = cmd.AddArgs(CrateName.ToArgs("--crate-name", ""));
        cmd = cmd.AddArgs(Edition.ToArgs("--edition", ""));
        cmd = cmd.AddArgs(Emit.ToArgs("--emit", ""));
        cmd = cmd.AddArgs(Print.ToArgs("--print", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddArgs(Allow.ToArgs("-A", ""));
        cmd = cmd.AddArgs(Warn.ToArgs("-W", ""));
        cmd = cmd.AddArgs(ForceWarn.ToArgs("--force-warn", ""));
        cmd = cmd.AddArgs(Deny.ToArgs("-D", ""));
        cmd = cmd.AddArgs(CapLints.ToArgs("--cap-lints", ""));
        cmd = cmd.AddArgs(Codegen.ToArgs("-C", ""));
        cmd = cmd.AddArgs(Extern.ToArgs("--extern", ""));
        cmd = cmd.AddArgs(Sysroot.ToArgs("--sysroot", ""));
        cmd = cmd.AddArgs(ErrorFormat.ToArgs("--error-format", ""));
        cmd = cmd.AddArgs(Color.ToArgs("--color", ""));
        cmd = cmd.AddArgs(DiagnosticWidth.ToArgs("--diagnostic-width", ""));
        cmd = cmd.AddArgs(RemapPathPrefix.ToArgs("--remap-path-prefix", ""));
        cmd = cmd.AddArgs(RemapPathScope.ToArgs("--remap-path-scope", ""));
        cmd = cmd.AddBooleanArgs(
            ("-h", Help),
            ("-g", G),
            ("-O", O),
            ("--test", Test),
            ("-V", Version),
            ("-v", Verbose)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Input.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "rustc" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Compile a Rust crate with the rustc compiler.", ShortName);
}
