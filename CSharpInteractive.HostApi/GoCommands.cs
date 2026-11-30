// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace HostApi;
using Internal.Go;

/// <summary>
/// Compile the packages and their dependencies.
/// <p>
/// The <c>go build</c> command compiles the packages named by the import paths, along with their dependencies, but it does not install the results. When the packages name a single main package, it writes the resulting executable to an output file named after that source directory, or to the file named by <c>-o</c>.
/// </p>
/// <p>
/// The package arguments accept the package patterns, for example <c>./...</c>. When no package is named, the package in the current directory is built.
/// </p>
/// <br/><a href="https://pkg.go.dev/cmd/go">Go command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Packages">The packages, the import paths or the package patterns to operate on. See <c>go help packages</c> for the description of the patterns.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="C">Change to the directory before running the command. Any files named on the command line are interpreted after changing directories. If used, this flag must be the first one in the command line.</param>
/// <param name="A">Force rebuilding of the packages that are already up-to-date.</param>
/// <param name="N">Print the commands but do not run them.</param>
/// <param name="P">The number of the programs, such as the build commands or the test binaries, that can be run in parallel. The default is GOMAXPROCS, normally the number of the CPU available.</param>
/// <param name="Race">Enable the data race detection. Supported only on darwin/amd64, darwin/arm64, freebsd/amd64, linux/amd64, linux/arm64 (only for the 48-bit VMA), linux/ppc64le, linux/riscv64 and windows/amd64.</param>
/// <param name="Msan">Enable the interoperation with the memory sanitizer. Supported only on linux/amd64, linux/arm64, linux/loong64 and freebsd/amd64, and only with Clang/LLVM as the host C compiler.</param>
/// <param name="Asan">Enable the interoperation with the address sanitizer. Supported only on linux/arm64, linux/amd64 and linux/loong64.</param>
/// <param name="Cover">Enable the code coverage instrumentation.</param>
/// <param name="CoverMode">The mode for the coverage analysis: <c>set</c>, <c>count</c> or <c>atomic</c>. The default is <c>set</c> unless <c>-race</c> is enabled, in which case it is <c>atomic</c>. Sets <c>-cover</c>.</param>
/// <param name="CoverPkg">For a build that targets a <c>main</c> package, apply the coverage analysis to each package whose import path matches the comma-separated patterns. Sets <c>-cover</c>.</param>
/// <param name="V">Print the names of the packages as they are compiled.</param>
/// <param name="Work">Print the name of the temporary work directory and do not delete it when exiting.</param>
/// <param name="X">Print the commands.</param>
/// <param name="AsmFlags">The arguments to pass on each <c>go tool asm</c> invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="BuildMode">The build mode to use, for example <c>exe</c>, <c>pie</c> or <c>plugin</c>. See <c>go help buildmode</c> for more.</param>
/// <param name="BuildVcs">Whether to stamp the binaries with the version control information: <c>true</c>, <c>false</c> or <c>auto</c>, which is the default.</param>
/// <param name="Compiler">The name of the compiler to use, as in <c>runtime.Compiler</c>: <c>gccgo</c> or <c>gc</c>.</param>
/// <param name="GccgoFlags">The arguments to pass on each gccgo compiler and linker invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="GcFlags">The arguments to pass on each <c>go tool compile</c> invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="InstallSuffix">A suffix to use in the name of the package installation directory, in order to keep the output separate from the default builds.</param>
/// <param name="Json">Emit the build output in JSON suitable for the automated processing. See <c>go help buildjson</c> for the encoding details.</param>
/// <param name="LdFlags">The arguments to pass on each <c>go tool link</c> invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="LinkShared">Build the code that will be linked against the shared libraries previously created with <c>-buildmode=shared</c>.</param>
/// <param name="Mod">The module download mode to use: <c>readonly</c>, <c>vendor</c> or <c>mod</c>. See https://go.dev/ref/mod#build-commands for details.</param>
/// <param name="ModCacheRw">Leave the newly-created directories in the module cache read-write instead of making them read-only.</param>
/// <param name="ModFile">In the module aware mode, read and possibly write an alternate <c>go.mod</c> file instead of the one in the module root directory. The <c>go.sum</c> path is derived by trimming the <c>.mod</c> extension and appending <c>.sum</c>.</param>
/// <param name="Overlay">Read a JSON config file that provides an overlay for the build operations, mapping each disk file path to its backing file path.</param>
/// <param name="PkgDir">Install and load all the packages from the directory instead of the usual locations.</param>
/// <param name="Tags">A comma-separated list of the additional build tags to consider satisfied during the build. See <c>go help buildconstraint</c> for more.</param>
/// <param name="TrimPath">Remove all the file system paths from the resulting executable.</param>
/// <param name="TooLexec">A program to use to invoke the toolchain programs like vet and asm, in the format <c>'cmd args'</c>.</param>
/// <param name="Output">The output file or directory for the resulting binary or object. On Windows a file name must end in <c>.exe</c>.</param>
/// <param name="Pgo">The file path of a profile for the profile-guided optimization. The special name <c>auto</c> selects <c>default.pgo</c> in the package directory, and <c>off</c> turns the PGO off. The default is <c>auto</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoBuild(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Packages,
    string C = "",
    bool? A = null,
    bool? N = null,
    int? P = null,
    bool? Race = null,
    bool? Msan = null,
    bool? Asan = null,
    bool? Cover = null,
    string CoverMode = "",
    string CoverPkg = "",
    bool? V = null,
    bool? Work = null,
    bool? X = null,
    string AsmFlags = "",
    string BuildMode = "",
    string BuildVcs = "",
    string Compiler = "",
    string GccgoFlags = "",
    string GcFlags = "",
    string InstallSuffix = "",
    bool? Json = null,
    string LdFlags = "",
    bool? LinkShared = null,
    string Mod = "",
    bool? ModCacheRw = null,
    string ModFile = "",
    string Overlay = "",
    string PkgDir = "",
    string Tags = "",
    bool? TrimPath = null,
    string TooLexec = "",
    string Output = "",
    string Pgo = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoBuild(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoBuild()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("build");
        cmd = cmd.AddArgs(C.ToArgs("-C", ""));
        cmd = cmd.AddArgs(P.ToArgs("-p", ""));
        cmd = cmd.AddArgs(CoverMode.ToArgs("-covermode", ""));
        cmd = cmd.AddArgs(CoverPkg.ToArgs("-coverpkg", ""));
        cmd = cmd.AddArgs(AsmFlags.ToArgs("-asmflags", ""));
        cmd = cmd.AddArgs(BuildMode.ToArgs("-buildmode", ""));
        cmd = cmd.AddArgs(BuildVcs.ToArgs("-buildvcs", ""));
        cmd = cmd.AddArgs(Compiler.ToArgs("-compiler", ""));
        cmd = cmd.AddArgs(GccgoFlags.ToArgs("-gccgoflags", ""));
        cmd = cmd.AddArgs(GcFlags.ToArgs("-gcflags", ""));
        cmd = cmd.AddArgs(InstallSuffix.ToArgs("-installsuffix", ""));
        cmd = cmd.AddArgs(LdFlags.ToArgs("-ldflags", ""));
        cmd = cmd.AddArgs(Mod.ToArgs("-mod", ""));
        cmd = cmd.AddArgs(ModFile.ToArgs("-modfile", ""));
        cmd = cmd.AddArgs(Overlay.ToArgs("-overlay", ""));
        cmd = cmd.AddArgs(PkgDir.ToArgs("-pkgdir", ""));
        cmd = cmd.AddArgs(Tags.ToArgs("-tags", ""));
        cmd = cmd.AddArgs(TooLexec.ToArgs("-toolexec", ""));
        cmd = cmd.AddArgs(Output.ToArgs("-o", ""));
        cmd = cmd.AddArgs(Pgo.ToArgs("-pgo", ""));
        cmd = cmd.AddBooleanArgs(
            ("-a", A),
            ("-n", N),
            ("-race", Race),
            ("-msan", Msan),
            ("-asan", Asan),
            ("-cover", Cover),
            ("-v", V),
            ("-work", Work),
            ("-x", X),
            ("-json", Json),
            ("-linkshared", LinkShared),
            ("-modcacherw", ModCacheRw),
            ("-trimpath", TrimPath)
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
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Compile the packages and their dependencies.", ShortName, "build");
}

/// <summary>
/// Remove the object files and the cached files.
/// <p>
/// The <c>go clean</c> command removes the object files from the package source directories. The go command builds most of the objects in a temporary directory, so go clean is mainly concerned with the object files left by other tools or by the manual invocations of go build.
/// </p>
/// <br/><a href="https://pkg.go.dev/cmd/go">Go command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Packages">The packages, the import paths or the package patterns to operate on. See <c>go help packages</c> for the description of the patterns.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Installed">Remove the corresponding installed archive or binary, what <c>go install</c> would create.</param>
/// <param name="Recursive">Apply clean recursively to all the dependencies of the packages named by the import paths.</param>
/// <param name="Cache">Remove the entire go build cache.</param>
/// <param name="TestCache">Expire all the test results in the go build cache.</param>
/// <param name="ModCache">Remove the entire module download cache, including the unpacked source code of the versioned dependencies.</param>
/// <param name="FuzzCache">Remove the files stored in the go build cache for the fuzz testing.</param>
/// <param name="N">Print the commands but do not run them.</param>
/// <param name="X">Print the commands.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoClean(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Packages,
    bool? Installed = null,
    bool? Recursive = null,
    bool? Cache = null,
    bool? TestCache = null,
    bool? ModCache = null,
    bool? FuzzCache = null,
    bool? N = null,
    bool? X = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoClean(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoClean()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("clean");
        cmd = cmd.AddBooleanArgs(
            ("-i", Installed),
            ("-r", Recursive),
            ("-cache", Cache),
            ("-testcache", TestCache),
            ("-modcache", ModCache),
            ("-fuzzcache", FuzzCache),
            ("-n", N),
            ("-x", X)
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
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Remove the object files and the cached files.", ShortName, "clean");
}

/// <summary>
/// Show the documentation for a package or a symbol.
/// <p>
/// The <c>go doc</c> command prints the documentation comments associated with the item identified by its arguments, a package, a const, a func, a type, a var, a method or a struct field, followed by a one-line summary of each of the first-level items under that item.
/// </p>
/// <p>
/// Doc accepts zero, one or two arguments. The go tool's usual package mechanism does not apply here: the package path elements like <c>.</c> and <c>...</c> are not implemented by go doc.
/// </p>
/// <br/><a href="https://pkg.go.dev/cmd/go">Go command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Package">The package to document: a qualified path or a proper suffix of a path. With no package, the package in the current directory is documented.</param>
/// <param name="Symbol">The symbol, optionally with the method or the struct field, to document, for example <c>json.Number.Int64</c>.</param>
/// <param name="All">Show all the documentation for the package.</param>
/// <param name="RespectCase">Respect the case when matching the symbols.</param>
/// <param name="Cmd">Treat a command, the package main, like a regular package. Otherwise the exported symbols of the package main are hidden when the top-level documentation of the package is shown.</param>
/// <param name="Examples">Include the executable examples.</param>
/// <param name="Http">Serve the HTML docs over HTTP.</param>
/// <param name="Short">Use the one-line representation for each symbol. It cannot be combined with <c>-all</c>.</param>
/// <param name="Source">Show the full source code for the symbol, including the declaration and the definition.</param>
/// <param name="Unexported">Show the documentation for the unexported as well as the exported symbols, methods and fields.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoDoc(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Package = "",
    string Symbol = "",
    bool? All = null,
    bool? RespectCase = null,
    bool? Cmd = null,
    bool? Examples = null,
    bool? Http = null,
    bool? Short = null,
    bool? Source = null,
    bool? Unexported = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoDoc(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoDoc()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("doc");
        cmd = cmd.AddBooleanArgs(
            ("-all", All),
            ("-c", RespectCase),
            ("-cmd", Cmd),
            ("-ex", Examples),
            ("-http", Http),
            ("-short", Short),
            ("-src", Source),
            ("-u", Unexported)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Package.ToArg());
        cmd = cmd.AddNotEmptyArgs(Symbol.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Show the documentation for a package or a symbol.", ShortName, "doc");
}

/// <summary>
/// Print the Go environment information.
/// <p>
/// The <c>go env</c> command prints the Go environment information. By default it prints the information as a shell script, a batch file on Windows. If one or more variable names is given, it prints the value of each named variable on its own line.
/// </p>
/// <br/><a href="https://pkg.go.dev/cmd/go#hdr-Environment_variables">Go environment variables</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Names">The environment variable names to print, one value per line.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Json">Print the environment in JSON format instead of as a shell script.</param>
/// <param name="Changed">Print only those settings whose effective value differs from the default value that would be obtained in an empty environment with no prior uses of the <c>-w</c> flag.</param>
/// <param name="U">Unset the default setting of the named environment variables, which requires one or more names.</param>
/// <param name="W">Change the default settings of the named environment variables, which requires one or more <c>NAME=VALUE</c> arguments.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoEnv(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Names,
    bool? Json = null,
    bool? Changed = null,
    bool? U = null,
    bool? W = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoEnv(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoEnv()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("env");
        cmd = cmd.AddBooleanArgs(
            ("-json", Json),
            ("-changed", Changed),
            ("-u", U),
            ("-w", W)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Names.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print the Go environment information.", ShortName, "env");
}

/// <summary>
/// Apply the fixes suggested by the static checkers.
/// <p>
/// The <c>go fix</c> command runs the Go fix tool, cmd/fix, on the named packages and applies the suggested fixes.
/// </p>
/// <br/><a href="https://pkg.go.dev/cmd/go">Go command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Packages">The packages, the import paths or the package patterns to operate on. See <c>go help packages</c> for the description of the patterns.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="C">Change to the directory before running the command. Any files named on the command line are interpreted after changing directories. If used, this flag must be the first one in the command line.</param>
/// <param name="N">Print the commands but do not run them.</param>
/// <param name="X">Print the commands.</param>
/// <param name="V">Print the names of the packages as they are compiled.</param>
/// <param name="Tags">A comma-separated list of the additional build tags to consider satisfied during the build. See <c>go help buildconstraint</c> for more.</param>
/// <param name="TooLexec">A program to use to invoke the toolchain programs like vet and asm, in the format <c>'cmd args'</c>.</param>
/// <param name="Diff">Instead of applying each fix, print the patch as a unified diff and exit with a non-zero status if the diff is not empty.</param>
/// <param name="FixTool">Select a different analysis tool with the alternative or the additional fixers, in the same way as the <c>-vettool</c> flag of go vet.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoFix(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Packages,
    string C = "",
    bool? N = null,
    bool? X = null,
    bool? V = null,
    string Tags = "",
    string TooLexec = "",
    bool? Diff = null,
    string FixTool = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoFix(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoFix()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("fix");
        cmd = cmd.AddArgs(C.ToArgs("-C", ""));
        cmd = cmd.AddArgs(Tags.ToArgs("-tags", ""));
        cmd = cmd.AddArgs(TooLexec.ToArgs("-toolexec", ""));
        cmd = cmd.AddArgs(FixTool.ToArgs("-fixtool", ""));
        cmd = cmd.AddBooleanArgs(
            ("-n", N),
            ("-x", X),
            ("-v", V),
            ("-diff", Diff)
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
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Apply the fixes suggested by the static checkers.", ShortName, "fix");
}

/// <summary>
/// Run gofmt on the package sources.
/// <p>
/// The <c>go fmt</c> command runs the command <c>gofmt -l -w</c> on the packages named by the import paths. It prints the names of the files that are modified. To run gofmt with the specific options, run gofmt itself.
/// </p>
/// <br/><a href="https://pkg.go.dev/cmd/go">Go command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Packages">The packages, the import paths or the package patterns to operate on. See <c>go help packages</c> for the description of the patterns.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="N">Print the commands but do not run them.</param>
/// <param name="X">Print the commands.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoFmt(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Packages,
    bool? N = null,
    bool? X = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoFmt(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoFmt()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("fmt");
        cmd = cmd.AddBooleanArgs(
            ("-n", N),
            ("-x", X)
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
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run gofmt on the package sources.", ShortName, "fmt");
}

/// <summary>
/// Generate the Go files by processing the source.
/// <p>
/// The <c>go generate</c> command runs the commands described by the <c>//go:generate</c> directives within the existing files. Those commands can run any process, but the intent is to create or update the Go source files. Go generate is never run automatically by go build, go test and so on, it must be run explicitly.
/// </p>
/// <br/><a href="https://pkg.go.dev/cmd/go">Go command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Packages">The packages, the import paths or the package patterns to operate on. See <c>go help packages</c> for the description of the patterns.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="C">Change to the directory before running the command. Any files named on the command line are interpreted after changing directories. If used, this flag must be the first one in the command line.</param>
/// <param name="N">Print the commands but do not run them.</param>
/// <param name="X">Print the commands.</param>
/// <param name="V">Print the names of the packages as they are compiled.</param>
/// <param name="Tags">A comma-separated list of the additional build tags to consider satisfied during the build. See <c>go help buildconstraint</c> for more.</param>
/// <param name="TooLexec">A program to use to invoke the toolchain programs like vet and asm, in the format <c>'cmd args'</c>.</param>
/// <param name="Run">If non-empty, a regular expression to select the directives whose full original source text, excluding the trailing spaces and the final newline, matches the expression.</param>
/// <param name="Skip">If non-empty, a regular expression to suppress the directives whose full original source text, excluding the trailing spaces and the final newline, matches the expression. A directive matching both <c>-run</c> and <c>-skip</c> is skipped.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoGenerate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Packages,
    string C = "",
    bool? N = null,
    bool? X = null,
    bool? V = null,
    string Tags = "",
    string TooLexec = "",
    string Run = "",
    string Skip = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoGenerate(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoGenerate()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("generate");
        cmd = cmd.AddArgs(C.ToArgs("-C", ""));
        cmd = cmd.AddArgs(Tags.ToArgs("-tags", ""));
        cmd = cmd.AddArgs(TooLexec.ToArgs("-toolexec", ""));
        cmd = cmd.AddArgs(Run.ToArgs("-run", ""));
        cmd = cmd.AddArgs(Skip.ToArgs("-skip", ""));
        cmd = cmd.AddBooleanArgs(
            ("-n", N),
            ("-x", X),
            ("-v", V)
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
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Generate the Go files by processing the source.", ShortName, "generate");
}

/// <summary>
/// Add the dependencies to the current module and install them.
/// <p>
/// The <c>go get</c> command resolves its command-line arguments to packages at specific module versions, updates <c>go.mod</c> to require those versions, and downloads the source code into the module cache. To remove a dependency, use <c>path@none</c>.
/// </p>
/// <p>
/// In the earlier versions of Go, <c>go get</c> was used to build and install the packages. Now it is dedicated to adjusting the dependencies in <c>go.mod</c>, and <c>go install</c> is used to build and install the commands instead.
/// </p>
/// <br/><a href="https://go.dev/ref/mod">Go modules reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Packages">The packages, the import paths or the package patterns to operate on. See <c>go help packages</c> for the description of the patterns.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Tests">Consider the modules needed to build the tests of the packages specified on the command line.</param>
/// <param name="Update">Update the modules providing the dependencies of the packages named on the command line to use the newer minor or patch releases when available. The <c>-u=patch</c> form can be passed through <c>Args</c>.</param>
/// <param name="Tool">Add a matching <c>tool</c> line to <c>go.mod</c> for each listed package. With <c>@none</c> the line is removed.</param>
/// <param name="X">Print the commands.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoGet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Packages,
    bool? Tests = null,
    bool? Update = null,
    bool? Tool = null,
    bool? X = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoGet(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoGet()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("get");
        cmd = cmd.AddBooleanArgs(
            ("-t", Tests),
            ("-u", Update),
            ("-tool", Tool),
            ("-x", X)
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
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add the dependencies to the current module and install them.", ShortName, "get");
}

/// <summary>
/// Compile and install the packages and their dependencies.
/// <p>
/// The <c>go install</c> command compiles and installs the packages named by the import paths. The executables are installed in the directory named by the <c>GOBIN</c> environment variable, which defaults to <c>$GOPATH/bin</c> or <c>$HOME/go/bin</c>.
/// </p>
/// <p>
/// If the arguments have the version suffixes like <c>@latest</c> or <c>@v1.0.0</c>, go install builds the packages in the module aware mode, ignoring the <c>go.mod</c> file in the current directory or any parent directory, if there is one.
/// </p>
/// <br/><a href="https://go.dev/ref/mod">Go modules reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Packages">The packages, the import paths or the package patterns to operate on. See <c>go help packages</c> for the description of the patterns.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="C">Change to the directory before running the command. Any files named on the command line are interpreted after changing directories. If used, this flag must be the first one in the command line.</param>
/// <param name="A">Force rebuilding of the packages that are already up-to-date.</param>
/// <param name="N">Print the commands but do not run them.</param>
/// <param name="P">The number of the programs, such as the build commands or the test binaries, that can be run in parallel. The default is GOMAXPROCS, normally the number of the CPU available.</param>
/// <param name="Race">Enable the data race detection. Supported only on darwin/amd64, darwin/arm64, freebsd/amd64, linux/amd64, linux/arm64 (only for the 48-bit VMA), linux/ppc64le, linux/riscv64 and windows/amd64.</param>
/// <param name="Msan">Enable the interoperation with the memory sanitizer. Supported only on linux/amd64, linux/arm64, linux/loong64 and freebsd/amd64, and only with Clang/LLVM as the host C compiler.</param>
/// <param name="Asan">Enable the interoperation with the address sanitizer. Supported only on linux/arm64, linux/amd64 and linux/loong64.</param>
/// <param name="Cover">Enable the code coverage instrumentation.</param>
/// <param name="CoverMode">The mode for the coverage analysis: <c>set</c>, <c>count</c> or <c>atomic</c>. The default is <c>set</c> unless <c>-race</c> is enabled, in which case it is <c>atomic</c>. Sets <c>-cover</c>.</param>
/// <param name="CoverPkg">For a build that targets a <c>main</c> package, apply the coverage analysis to each package whose import path matches the comma-separated patterns. Sets <c>-cover</c>.</param>
/// <param name="V">Print the names of the packages as they are compiled.</param>
/// <param name="Work">Print the name of the temporary work directory and do not delete it when exiting.</param>
/// <param name="X">Print the commands.</param>
/// <param name="AsmFlags">The arguments to pass on each <c>go tool asm</c> invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="BuildMode">The build mode to use, for example <c>exe</c>, <c>pie</c> or <c>plugin</c>. See <c>go help buildmode</c> for more.</param>
/// <param name="BuildVcs">Whether to stamp the binaries with the version control information: <c>true</c>, <c>false</c> or <c>auto</c>, which is the default.</param>
/// <param name="Compiler">The name of the compiler to use, as in <c>runtime.Compiler</c>: <c>gccgo</c> or <c>gc</c>.</param>
/// <param name="GccgoFlags">The arguments to pass on each gccgo compiler and linker invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="GcFlags">The arguments to pass on each <c>go tool compile</c> invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="InstallSuffix">A suffix to use in the name of the package installation directory, in order to keep the output separate from the default builds.</param>
/// <param name="Json">Emit the build output in JSON suitable for the automated processing. See <c>go help buildjson</c> for the encoding details.</param>
/// <param name="LdFlags">The arguments to pass on each <c>go tool link</c> invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="LinkShared">Build the code that will be linked against the shared libraries previously created with <c>-buildmode=shared</c>.</param>
/// <param name="Mod">The module download mode to use: <c>readonly</c>, <c>vendor</c> or <c>mod</c>. See https://go.dev/ref/mod#build-commands for details.</param>
/// <param name="ModCacheRw">Leave the newly-created directories in the module cache read-write instead of making them read-only.</param>
/// <param name="ModFile">In the module aware mode, read and possibly write an alternate <c>go.mod</c> file instead of the one in the module root directory. The <c>go.sum</c> path is derived by trimming the <c>.mod</c> extension and appending <c>.sum</c>.</param>
/// <param name="Overlay">Read a JSON config file that provides an overlay for the build operations, mapping each disk file path to its backing file path.</param>
/// <param name="PkgDir">Install and load all the packages from the directory instead of the usual locations.</param>
/// <param name="Tags">A comma-separated list of the additional build tags to consider satisfied during the build. See <c>go help buildconstraint</c> for more.</param>
/// <param name="TrimPath">Remove all the file system paths from the resulting executable.</param>
/// <param name="TooLexec">A program to use to invoke the toolchain programs like vet and asm, in the format <c>'cmd args'</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoInstall(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Packages,
    string C = "",
    bool? A = null,
    bool? N = null,
    int? P = null,
    bool? Race = null,
    bool? Msan = null,
    bool? Asan = null,
    bool? Cover = null,
    string CoverMode = "",
    string CoverPkg = "",
    bool? V = null,
    bool? Work = null,
    bool? X = null,
    string AsmFlags = "",
    string BuildMode = "",
    string BuildVcs = "",
    string Compiler = "",
    string GccgoFlags = "",
    string GcFlags = "",
    string InstallSuffix = "",
    bool? Json = null,
    string LdFlags = "",
    bool? LinkShared = null,
    string Mod = "",
    bool? ModCacheRw = null,
    string ModFile = "",
    string Overlay = "",
    string PkgDir = "",
    string Tags = "",
    bool? TrimPath = null,
    string TooLexec = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoInstall(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoInstall()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("install");
        cmd = cmd.AddArgs(C.ToArgs("-C", ""));
        cmd = cmd.AddArgs(P.ToArgs("-p", ""));
        cmd = cmd.AddArgs(CoverMode.ToArgs("-covermode", ""));
        cmd = cmd.AddArgs(CoverPkg.ToArgs("-coverpkg", ""));
        cmd = cmd.AddArgs(AsmFlags.ToArgs("-asmflags", ""));
        cmd = cmd.AddArgs(BuildMode.ToArgs("-buildmode", ""));
        cmd = cmd.AddArgs(BuildVcs.ToArgs("-buildvcs", ""));
        cmd = cmd.AddArgs(Compiler.ToArgs("-compiler", ""));
        cmd = cmd.AddArgs(GccgoFlags.ToArgs("-gccgoflags", ""));
        cmd = cmd.AddArgs(GcFlags.ToArgs("-gcflags", ""));
        cmd = cmd.AddArgs(InstallSuffix.ToArgs("-installsuffix", ""));
        cmd = cmd.AddArgs(LdFlags.ToArgs("-ldflags", ""));
        cmd = cmd.AddArgs(Mod.ToArgs("-mod", ""));
        cmd = cmd.AddArgs(ModFile.ToArgs("-modfile", ""));
        cmd = cmd.AddArgs(Overlay.ToArgs("-overlay", ""));
        cmd = cmd.AddArgs(PkgDir.ToArgs("-pkgdir", ""));
        cmd = cmd.AddArgs(Tags.ToArgs("-tags", ""));
        cmd = cmd.AddArgs(TooLexec.ToArgs("-toolexec", ""));
        cmd = cmd.AddBooleanArgs(
            ("-a", A),
            ("-n", N),
            ("-race", Race),
            ("-msan", Msan),
            ("-asan", Asan),
            ("-cover", Cover),
            ("-v", V),
            ("-work", Work),
            ("-x", X),
            ("-json", Json),
            ("-linkshared", LinkShared),
            ("-modcacherw", ModCacheRw),
            ("-trimpath", TrimPath)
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
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Compile and install the packages and their dependencies.", ShortName, "install");
}

/// <summary>
/// List the packages or the modules.
/// <p>
/// The <c>go list</c> command lists the named packages, one per line. The most commonly-used flags are <c>-f</c> and <c>-json</c>, which control the form of the output printed for each package. The <c>-m</c> flag causes list to list the modules instead of the packages.
/// </p>
/// <br/><a href="https://pkg.go.dev/cmd/go">Go command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Packages">The packages, the import paths or the package patterns to operate on. See <c>go help packages</c> for the description of the patterns.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">An alternate format for the list, using the syntax of the package template. The default output is equivalent to <c>'{{.ImportPath}}'</c>.</param>
/// <param name="Json">Print the package data in JSON format. The optional comma-separated value lists the fields that must always appear in the JSON output.</param>
/// <param name="Modules">List the modules instead of the packages.</param>
/// <param name="Compiled">Set <c>CompiledGoFiles</c> to the Go source files presented to the compiler.</param>
/// <param name="Deps">Iterate over the named packages and all their dependencies in the depth-first post-order, setting <c>DepOnly</c> for the dependencies.</param>
/// <param name="Erroneous">Change the handling of the erroneous packages, processing them with the usual printing instead of printing the errors to the standard error.</param>
/// <param name="Export">Set <c>Export</c> to the name of the file containing the up-to-date export information of the package, and <c>BuildID</c> to the build ID of the compiled package.</param>
/// <param name="Find">Identify the named packages but do not resolve their dependencies. It cannot be combined with <c>-deps</c>, <c>-test</c> or <c>-export</c>.</param>
/// <param name="Test">Report the test binaries of the named packages as well.</param>
/// <param name="Updates">Add the information about the available upgrades of the modules.</param>
/// <param name="Versions">Set the <c>Versions</c> field of the module to the list of all the known versions, ordered by the semantic versioning.</param>
/// <param name="Retracted">Report the information about the retracted module versions.</param>
/// <param name="Reuse">With <c>-m</c>, the name of the file containing the JSON output of a previous <c>go list -m -json</c> invocation with the same set of the modifier flags, to avoid redownloading the information about the unchanged modules.</param>
/// <param name="LinkShared">Build the code that will be linked against the shared libraries previously created with <c>-buildmode=shared</c>.</param>
/// <param name="ModFile">In the module aware mode, read and possibly write an alternate <c>go.mod</c> file instead of the one in the module root directory. The <c>go.sum</c> path is derived by trimming the <c>.mod</c> extension and appending <c>.sum</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoList(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Packages,
    string Format = "",
    string Json = "",
    bool? Modules = null,
    bool? Compiled = null,
    bool? Deps = null,
    bool? Erroneous = null,
    bool? Export = null,
    bool? Find = null,
    bool? Test = null,
    bool? Updates = null,
    bool? Versions = null,
    bool? Retracted = null,
    string Reuse = "",
    bool? LinkShared = null,
    string ModFile = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoList(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoList()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("list");
        cmd = cmd.AddArgs(Format.ToArgs("-f", ""));
        cmd = cmd.AddArgs(Json.ToArgs("-json", "="));
        cmd = cmd.AddArgs(Reuse.ToArgs("-reuse", ""));
        cmd = cmd.AddArgs(ModFile.ToArgs("-modfile", ""));
        cmd = cmd.AddBooleanArgs(
            ("-m", Modules),
            ("-compiled", Compiled),
            ("-deps", Deps),
            ("-e", Erroneous),
            ("-export", Export),
            ("-find", Find),
            ("-test", Test),
            ("-u", Updates),
            ("-versions", Versions),
            ("-retracted", Retracted),
            ("-linkshared", LinkShared)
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
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("List the packages or the modules.", ShortName, "list");
}

/// <summary>
/// Provide access to the operations on the modules.
/// <p>
/// The <c>go mod</c> command provides access to the operations on the modules. The subcommands are <c>download</c>, <c>edit</c>, <c>graph</c>, <c>init</c>, <c>tidy</c>, <c>vendor</c>, <c>verify</c> and <c>why</c>, and each of them has its own typed command.
/// </p>
/// <p>
/// Note that the support for the modules is built into all the go commands, not just go mod. For example, the day-to-day adding, removing, upgrading and downgrading of the dependencies should be done using <c>go get</c>.
/// </p>
/// <br/><a href="https://go.dev/ref/mod">Go modules reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoMod(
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
    public GoMod(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoMod()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mod");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Provide access to the operations on the modules.", ShortName, "mod");
}

/// <summary>
/// Download the modules to the local cache.
/// <p>
/// The <c>go mod download</c> command downloads the named modules, which can be the module patterns selecting the dependencies of the main module or the module queries of the form <c>path@version</c>. With no arguments it applies to the modules needed to build and test the packages in the main module.
/// </p>
/// <br/><a href="https://go.dev/ref/mod">Go modules reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Modules">The module patterns selecting the dependencies of the main module, or the module queries of the form <c>path@version</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="X">Print the commands.</param>
/// <param name="Json">Print a sequence of the JSON objects describing each downloaded module or failure.</param>
/// <param name="Reuse">The name of the file containing the JSON output of a previous <c>go mod download -json</c> invocation, to avoid redownloading the unchanged modules.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoModDownload(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Modules,
    bool? X = null,
    bool? Json = null,
    string Reuse = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoModDownload(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoModDownload()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mod", "download");
        cmd = cmd.AddArgs(Reuse.ToArgs("-reuse", ""));
        cmd = cmd.AddBooleanArgs(
            ("-x", X),
            ("-json", Json)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Modules.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Download the modules to the local cache.", ShortName, "mod", "download");
}

/// <summary>
/// Edit go.mod from the tools or the scripts.
/// <p>
/// The <c>go mod edit</c> command provides a command-line interface for editing <c>go.mod</c>, for use primarily by the tools or the scripts. It reads only <c>go.mod</c> and does not look up the information about the modules involved. By default it reads and writes the <c>go.mod</c> file of the main module.
/// </p>
/// <p>
/// The editing flags specify a sequence of the editing operations, and the flags that add or drop a line may be repeated. The changes are applied in the order given.
/// </p>
/// <br/><a href="https://go.dev/ref/mod">Go modules reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Godebug">Add a <c>godebug key=value</c> line, replacing any existing godebug lines with the given key.</param>
/// <param name="DropGodebug">Drop any existing godebug lines with the given key.</param>
/// <param name="Require">Add a requirement on the given module path and version, in the format <c>path@version</c>, overriding any existing requirement on the path.</param>
/// <param name="DropRequire">Drop the requirement on the given module path.</param>
/// <param name="Exclude">Add an exclusion for the given module path and version, in the format <c>path@version</c>.</param>
/// <param name="DropExclude">Drop the exclusion for the given module path and version.</param>
/// <param name="Replace">Add a replacement of the given module path and version pair, in the format <c>old[@v]=new[@v]</c>.</param>
/// <param name="DropReplace">Drop the replacement of the given module path and version pair.</param>
/// <param name="Retract">Add a retraction on the given version, either a single version like <c>v1.2.3</c> or a closed interval like <c>[v1.1.0,v1.1.9]</c>.</param>
/// <param name="DropRetract">Drop the retraction on the given version.</param>
/// <param name="Tool">Add a tool declaration for the given path.</param>
/// <param name="DropTool">Drop the tool declaration for the given path.</param>
/// <param name="Ignore">Add an ignore declaration for the given path.</param>
/// <param name="DropIgnore">Drop the ignore declaration for the given path.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="File">The <c>go.mod</c> file to edit, the one of the main module by default.</param>
/// <param name="Fmt">Reformat the <c>go.mod</c> file without making other changes. This reformatting is implied by any other modification.</param>
/// <param name="Module">Change the module path, in other words the module line of the <c>go.mod</c> file.</param>
/// <param name="Go">Use the given Go version instead of the version indicated by the <c>go</c> directive of the <c>go.mod</c> file.</param>
/// <param name="Toolchain">Set the Go toolchain to use, for example <c>go1.26</c>. The name <c>none</c> removes the toolchain directive.</param>
/// <param name="Print">Print the final file in its text format instead of writing it back.</param>
/// <param name="Json">Print the final file in JSON format instead of writing it back.</param>
/// <param name="C">Change to the directory before running the command. Any files named on the command line are interpreted after changing directories. If used, this flag must be the first one in the command line.</param>
/// <param name="N">Print the commands but do not run them.</param>
/// <param name="X">Print the commands.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoModEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Godebug,
    IEnumerable<string> DropGodebug,
    IEnumerable<string> Require,
    IEnumerable<string> DropRequire,
    IEnumerable<string> Exclude,
    IEnumerable<string> DropExclude,
    IEnumerable<string> Replace,
    IEnumerable<string> DropReplace,
    IEnumerable<string> Retract,
    IEnumerable<string> DropRetract,
    IEnumerable<string> Tool,
    IEnumerable<string> DropTool,
    IEnumerable<string> Ignore,
    IEnumerable<string> DropIgnore,
    string File = "",
    bool? Fmt = null,
    string Module = "",
    string Go = "",
    string Toolchain = "",
    bool? Print = null,
    bool? Json = null,
    string C = "",
    bool? N = null,
    bool? X = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoModEdit(params string[] args)
        : this(args, [], [], [], [], [], [], [], [], [], [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoModEdit()
        : this([], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mod", "edit");
        cmd = cmd.AddArgs(Godebug.ToArgs("-godebug", ""));
        cmd = cmd.AddArgs(DropGodebug.ToArgs("-dropgodebug", ""));
        cmd = cmd.AddArgs(Require.ToArgs("-require", ""));
        cmd = cmd.AddArgs(DropRequire.ToArgs("-droprequire", ""));
        cmd = cmd.AddArgs(Exclude.ToArgs("-exclude", ""));
        cmd = cmd.AddArgs(DropExclude.ToArgs("-dropexclude", ""));
        cmd = cmd.AddArgs(Replace.ToArgs("-replace", ""));
        cmd = cmd.AddArgs(DropReplace.ToArgs("-dropreplace", ""));
        cmd = cmd.AddArgs(Retract.ToArgs("-retract", ""));
        cmd = cmd.AddArgs(DropRetract.ToArgs("-dropretract", ""));
        cmd = cmd.AddArgs(Tool.ToArgs("-tool", ""));
        cmd = cmd.AddArgs(DropTool.ToArgs("-droptool", ""));
        cmd = cmd.AddArgs(Ignore.ToArgs("-ignore", ""));
        cmd = cmd.AddArgs(DropIgnore.ToArgs("-dropignore", ""));
        cmd = cmd.AddArgs(Module.ToArgs("-module", ""));
        cmd = cmd.AddArgs(Go.ToArgs("-go", ""));
        cmd = cmd.AddArgs(Toolchain.ToArgs("-toolchain", ""));
        cmd = cmd.AddArgs(C.ToArgs("-C", ""));
        cmd = cmd.AddBooleanArgs(
            ("-fmt", Fmt),
            ("-print", Print),
            ("-json", Json),
            ("-n", N),
            ("-x", X)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(File.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Edit go.mod from the tools or the scripts.", ShortName, "mod", "edit");
}

/// <summary>
/// Print the module requirement graph.
/// <p>
/// The <c>go mod graph</c> command prints the module requirement graph, with the replacements applied, in text form. Each line in the output has two space-separated fields: a module and one of its requirements, and each module is identified as <c>path@version</c>, except for the main module.
/// </p>
/// <br/><a href="https://go.dev/ref/mod">Go modules reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Go">Use the given Go version instead of the version indicated by the <c>go</c> directive of the <c>go.mod</c> file.</param>
/// <param name="X">Print the commands.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoModGraph(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Go = "",
    bool? X = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoModGraph(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoModGraph()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mod", "graph");
        cmd = cmd.AddArgs(Go.ToArgs("-go", ""));
        cmd = cmd.AddBooleanArgs(
            ("-x", X)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print the module requirement graph.", ShortName, "mod", "graph");
}

/// <summary>
/// Initialize a new module in the current directory.
/// <p>
/// The <c>go mod init</c> command initializes and writes a new <c>go.mod</c> file in the current directory, creating a new module rooted at the current directory. The <c>go.mod</c> file must not already exist.
/// </p>
/// <br/><a href="https://go.dev/ref/mod">Go modules reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ModulePath">The module path of the new module. When omitted, the path is inferred from the import comments in the <c>.go</c> files and the current directory, if it is in GOPATH.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoModInit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ModulePath = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoModInit(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoModInit()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mod", "init");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(ModulePath.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Initialize a new module in the current directory.", ShortName, "mod", "init");
}

/// <summary>
/// Add the missing modules and remove the unused ones.
/// <p>
/// The <c>go mod tidy</c> command makes sure that <c>go.mod</c> matches the source code in the module. It adds any missing modules necessary to build the current module's packages and dependencies, removes the unused modules, and adds or removes the missing or unnecessary entries of <c>go.sum</c>.
/// </p>
/// <br/><a href="https://go.dev/ref/mod">Go modules reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Erroneous">Attempt to proceed despite the errors encountered while loading the packages.</param>
/// <param name="V">Print the names of the packages as they are compiled.</param>
/// <param name="X">Print the commands.</param>
/// <param name="Diff">Instead of applying each fix, print the patch as a unified diff and exit with a non-zero status if the diff is not empty.</param>
/// <param name="Go">Use the given Go version instead of the version indicated by the <c>go</c> directive of the <c>go.mod</c> file.</param>
/// <param name="Compat">Preserve the additional checksums needed for the <c>go</c> command of the indicated major Go release to load the module graph successfully, and error out if that version would load any imported package from a different module version.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoModTidy(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Erroneous = null,
    bool? V = null,
    bool? X = null,
    bool? Diff = null,
    string Go = "",
    string Compat = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoModTidy(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoModTidy()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mod", "tidy");
        cmd = cmd.AddArgs(Go.ToArgs("-go", ""));
        cmd = cmd.AddArgs(Compat.ToArgs("-compat", ""));
        cmd = cmd.AddBooleanArgs(
            ("-e", Erroneous),
            ("-v", V),
            ("-x", X),
            ("-diff", Diff)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add the missing modules and remove the unused ones.", ShortName, "mod", "tidy");
}

/// <summary>
/// Make a vendored copy of the dependencies.
/// <p>
/// The <c>go mod vendor</c> command resets the main module's vendor directory to include all the packages needed to build and test all the main module's packages. It does not include the test code of the vendored packages.
/// </p>
/// <br/><a href="https://go.dev/ref/mod">Go modules reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Erroneous">Attempt to proceed despite the errors encountered while loading the packages.</param>
/// <param name="V">Print the names of the packages as they are compiled.</param>
/// <param name="OutputDir">Create the vendor directory at the given path instead of <c>vendor</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoModVendor(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Erroneous = null,
    bool? V = null,
    string OutputDir = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoModVendor(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoModVendor()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mod", "vendor");
        cmd = cmd.AddArgs(OutputDir.ToArgs("-o", ""));
        cmd = cmd.AddBooleanArgs(
            ("-e", Erroneous),
            ("-v", V)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Make a vendored copy of the dependencies.", ShortName, "mod", "vendor");
}

/// <summary>
/// Verify that the dependencies have the expected content.
/// <p>
/// The <c>go mod verify</c> command checks that the dependencies of the current module, which are stored in a local downloaded source cache, have not been modified since being downloaded. If all the modules are unmodified, it prints <c>all modules verified.</c>
/// </p>
/// <br/><a href="https://go.dev/ref/mod">Go modules reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoModVerify(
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
    public GoModVerify(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoModVerify()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mod", "verify");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Verify that the dependencies have the expected content.", ShortName, "mod", "verify");
}

/// <summary>
/// Explain why the packages or the modules are needed.
/// <p>
/// The <c>go mod why</c> command shows the shortest path in the import graph from the main module to each of the listed packages. With the <c>-m</c> flag it treats the arguments as a list of modules and finds a path to any package in each of the modules.
/// </p>
/// <br/><a href="https://go.dev/ref/mod">Go modules reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Packages">The packages, the import paths or the package patterns to operate on. See <c>go help packages</c> for the description of the patterns.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Modules">Treat the arguments as a list of modules and find a path to any package in each of the modules.</param>
/// <param name="Vendor">Exclude the tests of the dependencies.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoModWhy(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Packages,
    bool? Modules = null,
    bool? Vendor = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoModWhy(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoModWhy()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("mod", "why");
        cmd = cmd.AddBooleanArgs(
            ("-m", Modules),
            ("-vendor", Vendor)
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
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Explain why the packages or the modules are needed.", ShortName, "mod", "why");
}

/// <summary>
/// Compile and run a Go program.
/// <p>
/// The <c>go run</c> command compiles and runs the named main Go package. Typically the package is specified as a list of the <c>.go</c> source files from a single directory, but it may also be an import path, a file system path or a pattern matching a single known package, as in <c>go run .</c>.
/// </p>
/// <p>
/// By default go run runs the compiled binary directly, and with the <c>-exec</c> flag it invokes the binary through the given program.
/// </p>
/// <br/><a href="https://pkg.go.dev/cmd/go">Go command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="C">Change to the directory before running the command. Any files named on the command line are interpreted after changing directories. If used, this flag must be the first one in the command line.</param>
/// <param name="A">Force rebuilding of the packages that are already up-to-date.</param>
/// <param name="N">Print the commands but do not run them.</param>
/// <param name="P">The number of the programs, such as the build commands or the test binaries, that can be run in parallel. The default is GOMAXPROCS, normally the number of the CPU available.</param>
/// <param name="Race">Enable the data race detection. Supported only on darwin/amd64, darwin/arm64, freebsd/amd64, linux/amd64, linux/arm64 (only for the 48-bit VMA), linux/ppc64le, linux/riscv64 and windows/amd64.</param>
/// <param name="Msan">Enable the interoperation with the memory sanitizer. Supported only on linux/amd64, linux/arm64, linux/loong64 and freebsd/amd64, and only with Clang/LLVM as the host C compiler.</param>
/// <param name="Asan">Enable the interoperation with the address sanitizer. Supported only on linux/arm64, linux/amd64 and linux/loong64.</param>
/// <param name="Cover">Enable the code coverage instrumentation.</param>
/// <param name="CoverMode">The mode for the coverage analysis: <c>set</c>, <c>count</c> or <c>atomic</c>. The default is <c>set</c> unless <c>-race</c> is enabled, in which case it is <c>atomic</c>. Sets <c>-cover</c>.</param>
/// <param name="CoverPkg">For a build that targets a <c>main</c> package, apply the coverage analysis to each package whose import path matches the comma-separated patterns. Sets <c>-cover</c>.</param>
/// <param name="V">Print the names of the packages as they are compiled.</param>
/// <param name="Work">Print the name of the temporary work directory and do not delete it when exiting.</param>
/// <param name="X">Print the commands.</param>
/// <param name="AsmFlags">The arguments to pass on each <c>go tool asm</c> invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="BuildMode">The build mode to use, for example <c>exe</c>, <c>pie</c> or <c>plugin</c>. See <c>go help buildmode</c> for more.</param>
/// <param name="BuildVcs">Whether to stamp the binaries with the version control information: <c>true</c>, <c>false</c> or <c>auto</c>, which is the default.</param>
/// <param name="Compiler">The name of the compiler to use, as in <c>runtime.Compiler</c>: <c>gccgo</c> or <c>gc</c>.</param>
/// <param name="GccgoFlags">The arguments to pass on each gccgo compiler and linker invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="GcFlags">The arguments to pass on each <c>go tool compile</c> invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="InstallSuffix">A suffix to use in the name of the package installation directory, in order to keep the output separate from the default builds.</param>
/// <param name="Json">Emit the build output in JSON suitable for the automated processing. See <c>go help buildjson</c> for the encoding details.</param>
/// <param name="LdFlags">The arguments to pass on each <c>go tool link</c> invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="LinkShared">Build the code that will be linked against the shared libraries previously created with <c>-buildmode=shared</c>.</param>
/// <param name="Mod">The module download mode to use: <c>readonly</c>, <c>vendor</c> or <c>mod</c>. See https://go.dev/ref/mod#build-commands for details.</param>
/// <param name="ModCacheRw">Leave the newly-created directories in the module cache read-write instead of making them read-only.</param>
/// <param name="ModFile">In the module aware mode, read and possibly write an alternate <c>go.mod</c> file instead of the one in the module root directory. The <c>go.sum</c> path is derived by trimming the <c>.mod</c> extension and appending <c>.sum</c>.</param>
/// <param name="Overlay">Read a JSON config file that provides an overlay for the build operations, mapping each disk file path to its backing file path.</param>
/// <param name="PkgDir">Install and load all the packages from the directory instead of the usual locations.</param>
/// <param name="Tags">A comma-separated list of the additional build tags to consider satisfied during the build. See <c>go help buildconstraint</c> for more.</param>
/// <param name="TrimPath">Remove all the file system paths from the resulting executable.</param>
/// <param name="TooLexec">A program to use to invoke the toolchain programs like vet and asm, in the format <c>'cmd args'</c>.</param>
/// <param name="Package">The main package to compile and run.</param>
/// <param name="Exec">Invoke the compiled binary through the given program: <c>xprog a.out arguments...</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoRun(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string C = "",
    bool? A = null,
    bool? N = null,
    int? P = null,
    bool? Race = null,
    bool? Msan = null,
    bool? Asan = null,
    bool? Cover = null,
    string CoverMode = "",
    string CoverPkg = "",
    bool? V = null,
    bool? Work = null,
    bool? X = null,
    string AsmFlags = "",
    string BuildMode = "",
    string BuildVcs = "",
    string Compiler = "",
    string GccgoFlags = "",
    string GcFlags = "",
    string InstallSuffix = "",
    bool? Json = null,
    string LdFlags = "",
    bool? LinkShared = null,
    string Mod = "",
    bool? ModCacheRw = null,
    string ModFile = "",
    string Overlay = "",
    string PkgDir = "",
    string Tags = "",
    bool? TrimPath = null,
    string TooLexec = "",
    string Package = "",
    string Exec = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoRun(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoRun()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("run");
        cmd = cmd.AddArgs(C.ToArgs("-C", ""));
        cmd = cmd.AddArgs(P.ToArgs("-p", ""));
        cmd = cmd.AddArgs(CoverMode.ToArgs("-covermode", ""));
        cmd = cmd.AddArgs(CoverPkg.ToArgs("-coverpkg", ""));
        cmd = cmd.AddArgs(AsmFlags.ToArgs("-asmflags", ""));
        cmd = cmd.AddArgs(BuildMode.ToArgs("-buildmode", ""));
        cmd = cmd.AddArgs(BuildVcs.ToArgs("-buildvcs", ""));
        cmd = cmd.AddArgs(Compiler.ToArgs("-compiler", ""));
        cmd = cmd.AddArgs(GccgoFlags.ToArgs("-gccgoflags", ""));
        cmd = cmd.AddArgs(GcFlags.ToArgs("-gcflags", ""));
        cmd = cmd.AddArgs(InstallSuffix.ToArgs("-installsuffix", ""));
        cmd = cmd.AddArgs(LdFlags.ToArgs("-ldflags", ""));
        cmd = cmd.AddArgs(Mod.ToArgs("-mod", ""));
        cmd = cmd.AddArgs(ModFile.ToArgs("-modfile", ""));
        cmd = cmd.AddArgs(Overlay.ToArgs("-overlay", ""));
        cmd = cmd.AddArgs(PkgDir.ToArgs("-pkgdir", ""));
        cmd = cmd.AddArgs(Tags.ToArgs("-tags", ""));
        cmd = cmd.AddArgs(TooLexec.ToArgs("-toolexec", ""));
        cmd = cmd.AddArgs(Exec.ToArgs("-exec", ""));
        cmd = cmd.AddBooleanArgs(
            ("-a", A),
            ("-n", N),
            ("-race", Race),
            ("-msan", Msan),
            ("-asan", Asan),
            ("-cover", Cover),
            ("-v", V),
            ("-work", Work),
            ("-x", X),
            ("-json", Json),
            ("-linkshared", LinkShared),
            ("-modcacherw", ModCacheRw),
            ("-trimpath", TrimPath)
        );
        cmd = cmd.AddNotEmptyArgs(Package.ToArg());
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Compile and run a Go program.", ShortName, "run");
}

/// <summary>
/// Manage the telemetry data and the settings.
/// <p>
/// The <c>go telemetry</c> command manages the Go telemetry data and settings. The telemetry can be in one of the three modes: <c>off</c>, <c>local</c> or <c>on</c>. In the local mode the counter data is written to the local file system, but is not uploaded to the remote servers.
/// </p>
/// <br/><a href="https://go.dev/doc/telemetry">Go telemetry</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Mode">The telemetry mode to set: <c>off</c>, <c>local</c> or <c>on</c>. With no argument the current mode is printed.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoTelemetry(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Mode = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoTelemetry(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoTelemetry()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("telemetry");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Mode.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Manage the telemetry data and the settings.", ShortName, "telemetry");
}

/// <summary>
/// Test the packages.
/// <p>
/// The <c>go test</c> command automates the testing of the packages named by the import paths. It recompiles each package along with any files with names matching the file pattern <c>*_test.go</c>, and prints a summary of the test results followed by the detailed output for each failed package.
/// </p>
/// <p>
/// As part of building a test binary, go test runs go vet on the package and its test source files. To disable it, use <c>-vet=off</c>, and to run all the checks, use <c>-vet=all</c>. The <c>-json</c> flag also converts the test output to JSON.
/// </p>
/// <br/><a href="https://pkg.go.dev/cmd/go">Go command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Packages">The packages, the import paths or the package patterns to operate on. See <c>go help packages</c> for the description of the patterns.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="C">Change to the directory before running the command. Any files named on the command line are interpreted after changing directories. If used, this flag must be the first one in the command line.</param>
/// <param name="A">Force rebuilding of the packages that are already up-to-date.</param>
/// <param name="N">Print the commands but do not run them.</param>
/// <param name="P">The number of the programs, such as the build commands or the test binaries, that can be run in parallel. The default is GOMAXPROCS, normally the number of the CPU available.</param>
/// <param name="Race">Enable the data race detection. Supported only on darwin/amd64, darwin/arm64, freebsd/amd64, linux/amd64, linux/arm64 (only for the 48-bit VMA), linux/ppc64le, linux/riscv64 and windows/amd64.</param>
/// <param name="Msan">Enable the interoperation with the memory sanitizer. Supported only on linux/amd64, linux/arm64, linux/loong64 and freebsd/amd64, and only with Clang/LLVM as the host C compiler.</param>
/// <param name="Asan">Enable the interoperation with the address sanitizer. Supported only on linux/arm64, linux/amd64 and linux/loong64.</param>
/// <param name="Cover">Enable the code coverage instrumentation.</param>
/// <param name="CoverMode">The mode for the coverage analysis: <c>set</c>, <c>count</c> or <c>atomic</c>. The default is <c>set</c> unless <c>-race</c> is enabled, in which case it is <c>atomic</c>. Sets <c>-cover</c>.</param>
/// <param name="CoverPkg">For a build that targets a <c>main</c> package, apply the coverage analysis to each package whose import path matches the comma-separated patterns. Sets <c>-cover</c>.</param>
/// <param name="V">Print the names of the packages as they are compiled.</param>
/// <param name="Work">Print the name of the temporary work directory and do not delete it when exiting.</param>
/// <param name="X">Print the commands.</param>
/// <param name="AsmFlags">The arguments to pass on each <c>go tool asm</c> invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="BuildMode">The build mode to use, for example <c>exe</c>, <c>pie</c> or <c>plugin</c>. See <c>go help buildmode</c> for more.</param>
/// <param name="BuildVcs">Whether to stamp the binaries with the version control information: <c>true</c>, <c>false</c> or <c>auto</c>, which is the default.</param>
/// <param name="Compiler">The name of the compiler to use, as in <c>runtime.Compiler</c>: <c>gccgo</c> or <c>gc</c>.</param>
/// <param name="GccgoFlags">The arguments to pass on each gccgo compiler and linker invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="GcFlags">The arguments to pass on each <c>go tool compile</c> invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="InstallSuffix">A suffix to use in the name of the package installation directory, in order to keep the output separate from the default builds.</param>
/// <param name="LdFlags">The arguments to pass on each <c>go tool link</c> invocation, in the format <c>'[pattern=]arg list'</c>.</param>
/// <param name="LinkShared">Build the code that will be linked against the shared libraries previously created with <c>-buildmode=shared</c>.</param>
/// <param name="Mod">The module download mode to use: <c>readonly</c>, <c>vendor</c> or <c>mod</c>. See https://go.dev/ref/mod#build-commands for details.</param>
/// <param name="ModCacheRw">Leave the newly-created directories in the module cache read-write instead of making them read-only.</param>
/// <param name="ModFile">In the module aware mode, read and possibly write an alternate <c>go.mod</c> file instead of the one in the module root directory. The <c>go.sum</c> path is derived by trimming the <c>.mod</c> extension and appending <c>.sum</c>.</param>
/// <param name="Overlay">Read a JSON config file that provides an overlay for the build operations, mapping each disk file path to its backing file path.</param>
/// <param name="PkgDir">Install and load all the packages from the directory instead of the usual locations.</param>
/// <param name="Tags">A comma-separated list of the additional build tags to consider satisfied during the build. See <c>go help buildconstraint</c> for more.</param>
/// <param name="TrimPath">Remove all the file system paths from the resulting executable.</param>
/// <param name="TooLexec">A program to use to invoke the toolchain programs like vet and asm, in the format <c>'cmd args'</c>.</param>
/// <param name="TestBinaryArgs">Pass the remainder of the command line, everything after <c>-args</c>, to the test binary uninterpreted and unchanged. Because the flag consumes the remainder of the command line, the package list must appear before this flag.</param>
/// <param name="Compile">Compile the test binary to <c>pkg.test</c> in the current directory but do not run it. The file name or the target directory can be changed with <c>-o</c>.</param>
/// <param name="Exec">Run the test binary using the given program, in the same way as in <c>go run</c>.</param>
/// <param name="Json">Convert the test output to JSON suitable for the automated processing, as described by <c>go doc test2json</c>. Also emits the build output in JSON.</param>
/// <param name="Output">The output file or directory for the resulting binary or object. On Windows a file name must end in <c>.exe</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoTest(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Packages,
    string C = "",
    bool? A = null,
    bool? N = null,
    int? P = null,
    bool? Race = null,
    bool? Msan = null,
    bool? Asan = null,
    bool? Cover = null,
    string CoverMode = "",
    string CoverPkg = "",
    bool? V = null,
    bool? Work = null,
    bool? X = null,
    string AsmFlags = "",
    string BuildMode = "",
    string BuildVcs = "",
    string Compiler = "",
    string GccgoFlags = "",
    string GcFlags = "",
    string InstallSuffix = "",
    string LdFlags = "",
    bool? LinkShared = null,
    string Mod = "",
    bool? ModCacheRw = null,
    string ModFile = "",
    string Overlay = "",
    string PkgDir = "",
    string Tags = "",
    bool? TrimPath = null,
    string TooLexec = "",
    bool? TestBinaryArgs = null,
    bool? Compile = null,
    string Exec = "",
    bool? Json = null,
    string Output = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoTest(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoTest()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("test");
        cmd = cmd.AddArgs(C.ToArgs("-C", ""));
        cmd = cmd.AddArgs(P.ToArgs("-p", ""));
        cmd = cmd.AddArgs(CoverMode.ToArgs("-covermode", ""));
        cmd = cmd.AddArgs(CoverPkg.ToArgs("-coverpkg", ""));
        cmd = cmd.AddArgs(AsmFlags.ToArgs("-asmflags", ""));
        cmd = cmd.AddArgs(BuildMode.ToArgs("-buildmode", ""));
        cmd = cmd.AddArgs(BuildVcs.ToArgs("-buildvcs", ""));
        cmd = cmd.AddArgs(Compiler.ToArgs("-compiler", ""));
        cmd = cmd.AddArgs(GccgoFlags.ToArgs("-gccgoflags", ""));
        cmd = cmd.AddArgs(GcFlags.ToArgs("-gcflags", ""));
        cmd = cmd.AddArgs(InstallSuffix.ToArgs("-installsuffix", ""));
        cmd = cmd.AddArgs(LdFlags.ToArgs("-ldflags", ""));
        cmd = cmd.AddArgs(Mod.ToArgs("-mod", ""));
        cmd = cmd.AddArgs(ModFile.ToArgs("-modfile", ""));
        cmd = cmd.AddArgs(Overlay.ToArgs("-overlay", ""));
        cmd = cmd.AddArgs(PkgDir.ToArgs("-pkgdir", ""));
        cmd = cmd.AddArgs(Tags.ToArgs("-tags", ""));
        cmd = cmd.AddArgs(TooLexec.ToArgs("-toolexec", ""));
        cmd = cmd.AddArgs(Exec.ToArgs("-exec", ""));
        cmd = cmd.AddArgs(Output.ToArgs("-o", ""));
        cmd = cmd.AddBooleanArgs(
            ("-a", A),
            ("-n", N),
            ("-race", Race),
            ("-msan", Msan),
            ("-asan", Asan),
            ("-cover", Cover),
            ("-v", V),
            ("-work", Work),
            ("-x", X),
            ("-linkshared", LinkShared),
            ("-modcacherw", ModCacheRw),
            ("-trimpath", TrimPath),
            ("-args", TestBinaryArgs),
            ("-c", Compile),
            ("-json", Json)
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
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Test the packages.", ShortName, "test");
}

/// <summary>
/// Run the specified go tool.
/// <p>
/// The <c>go tool</c> command runs the go tool command identified by the arguments. Go ships with a number of the builtin tools, and additional tools may be defined in the <c>go.mod</c> of the current module with the <c>tool</c> directive, which <c>go get -tool</c> can add. With no arguments it prints the list of the known tools.
/// </p>
/// <br/><a href="https://pkg.go.dev/cmd/go">Go command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Command">The go tool command to run: the full package path of a tool declared with a <c>tool</c> directive or its binary name, which is the last element of the package path, when it is unique among the declared tools.</param>
/// <param name="N">Print the commands but do not run them.</param>
/// <param name="C">Change to the directory before running the command. Any files named on the command line are interpreted after changing directories. If used, this flag must be the first one in the command line.</param>
/// <param name="Overlay">Read a JSON config file that provides an overlay for the build operations, mapping each disk file path to its backing file path.</param>
/// <param name="ModCacheRw">Leave the newly-created directories in the module cache read-write instead of making them read-only.</param>
/// <param name="ModFile">In the module aware mode, read and possibly write an alternate <c>go.mod</c> file instead of the one in the module root directory. The <c>go.sum</c> path is derived by trimming the <c>.mod</c> extension and appending <c>.sum</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoTool(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Command = "",
    bool? N = null,
    string C = "",
    string Overlay = "",
    bool? ModCacheRw = null,
    string ModFile = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoTool(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoTool()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("tool");
        cmd = cmd.AddArgs(C.ToArgs("-C", ""));
        cmd = cmd.AddArgs(Overlay.ToArgs("-overlay", ""));
        cmd = cmd.AddArgs(ModFile.ToArgs("-modfile", ""));
        cmd = cmd.AddBooleanArgs(
            ("-n", N),
            ("-modcacherw", ModCacheRw)
        );
        cmd = cmd.AddNotEmptyArgs(Command.ToArg());
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run the specified go tool.", ShortName, "tool");
}

/// <summary>
/// Print the Go version.
/// <p>
/// The <c>go version</c> command prints the build information for the Go binary files. It reports the Go version used to build each of the named files. If no files are named, it prints its own version information, and if a directory is named, it walks that directory recursively looking for the recognized Go binaries.
/// </p>
/// <br/><a href="https://pkg.go.dev/cmd/go">Go command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Files">The Go binary files or directories to report the version for.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ModulesInfo">Print the embedded module version information of each file, when available.</param>
/// <param name="Verbose">Report the unrecognized files found during a directory scan.</param>
/// <param name="Json">Output the <c>runtime/debug.BuildInfo</c> in JSON format. It requires <c>-m</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoVersion(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Files,
    bool? ModulesInfo = null,
    bool? Verbose = null,
    bool? Json = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoVersion(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoVersion()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("version");
        cmd = cmd.AddBooleanArgs(
            ("-m", ModulesInfo),
            ("-v", Verbose),
            ("-json", Json)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Files.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Print the Go version.", ShortName, "version");
}

/// <summary>
/// Report the likely mistakes in the packages.
/// <p>
/// The <c>go vet</c> command runs the Go vet tool, cmd/vet, on the named packages and reports the diagnostics. The <c>-vettool</c> flag selects a different analysis tool with the alternative or the additional checks.
/// </p>
/// <br/><a href="https://pkg.go.dev/cmd/go">Go command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Packages">The packages, the import paths or the package patterns to operate on. See <c>go help packages</c> for the description of the patterns.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="C">Change to the directory before running the command. Any files named on the command line are interpreted after changing directories. If used, this flag must be the first one in the command line.</param>
/// <param name="N">Print the commands but do not run them.</param>
/// <param name="X">Print the commands.</param>
/// <param name="V">Print the names of the packages as they are compiled.</param>
/// <param name="Tags">A comma-separated list of the additional build tags to consider satisfied during the build. See <c>go help buildconstraint</c> for more.</param>
/// <param name="TooLexec">A program to use to invoke the toolchain programs like vet and asm, in the format <c>'cmd args'</c>.</param>
/// <param name="Context">Display the offending line with this many lines of context, -1 by default.</param>
/// <param name="Json">Emit the JSON output.</param>
/// <param name="Fix">Instead of printing each diagnostic, apply its first fix, if any.</param>
/// <param name="Diff">Instead of applying each fix, print the patch as a unified diff and exit with a non-zero status if the diff is not empty.</param>
/// <param name="VetTool">Select a different analysis tool with the alternative or the additional checks, built atop <c>golang.org/x/tools/go/analysis/unitchecker</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoVet(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Packages,
    string C = "",
    bool? N = null,
    bool? X = null,
    bool? V = null,
    string Tags = "",
    string TooLexec = "",
    int? Context = null,
    bool? Json = null,
    bool? Fix = null,
    bool? Diff = null,
    string VetTool = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoVet(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoVet()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("vet");
        cmd = cmd.AddArgs(C.ToArgs("-C", ""));
        cmd = cmd.AddArgs(Tags.ToArgs("-tags", ""));
        cmd = cmd.AddArgs(TooLexec.ToArgs("-toolexec", ""));
        cmd = cmd.AddArgs(Context.ToArgs("-c", ""));
        cmd = cmd.AddArgs(VetTool.ToArgs("-vettool", ""));
        cmd = cmd.AddBooleanArgs(
            ("-n", N),
            ("-x", X),
            ("-v", V),
            ("-json", Json),
            ("-fix", Fix),
            ("-diff", Diff)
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
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Report the likely mistakes in the packages.", ShortName, "vet");
}

/// <summary>
/// Provide access to the operations on the workspaces.
/// <p>
/// The <c>go work</c> command provides access to the operations on the workspaces. The subcommands are <c>edit</c>, <c>init</c>, <c>sync</c>, <c>use</c> and <c>vendor</c>, and each of them has its own typed command.
/// </p>
/// <p>
/// A workspace is specified by a <c>go.work</c> file that specifies a set of the module directories with the <c>use</c> directive. These modules are used as the root modules by the go command for the builds and the related operations.
/// </p>
/// <br/><a href="https://go.dev/ref/mod#workspaces">Go workspaces reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoWork(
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
    public GoWork(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoWork()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("work");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Provide access to the operations on the workspaces.", ShortName, "work");
}

/// <summary>
/// Edit go.work from the tools or the scripts.
/// <p>
/// The <c>go work edit</c> command provides a command-line interface for editing <c>go.work</c>, for use primarily by the tools or the scripts. It only reads <c>go.work</c> and does not look up the information about the modules involved. If no file is specified, it looks for a <c>go.work</c> file in the current directory and its parent directories.
/// </p>
/// <br/><a href="https://go.dev/ref/mod#workspaces">Go workspaces reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Godebug">Add a <c>godebug key=value</c> line, replacing any existing godebug lines with the given key.</param>
/// <param name="DropGodebug">Drop any existing godebug lines with the given key.</param>
/// <param name="Use">Add a use directive from the <c>go.work</c> file's set of the module directories.</param>
/// <param name="DropUse">Drop the use directive from the <c>go.work</c> file's set of the module directories.</param>
/// <param name="Replace">Add a replacement of the given module path and version pair, in the format <c>old[@v]=new[@v]</c>.</param>
/// <param name="DropReplace">Drop the replacement of the given module path and version pair.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="File">The <c>go.work</c> file to edit.</param>
/// <param name="Fmt">Reformat the <c>go.work</c> file without making other changes. This reformatting is implied by any other modification.</param>
/// <param name="Go">Use the given Go version instead of the version indicated by the <c>go</c> directive of the <c>go.mod</c> file.</param>
/// <param name="Toolchain">Set the Go toolchain to use, for example <c>go1.26</c>. The name <c>none</c> removes the toolchain directive.</param>
/// <param name="Print">Print the final file in its text format instead of writing it back.</param>
/// <param name="Json">Print the final file in JSON format instead of writing it back.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoWorkEdit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Godebug,
    IEnumerable<string> DropGodebug,
    IEnumerable<string> Use,
    IEnumerable<string> DropUse,
    IEnumerable<string> Replace,
    IEnumerable<string> DropReplace,
    string File = "",
    bool? Fmt = null,
    string Go = "",
    string Toolchain = "",
    bool? Print = null,
    bool? Json = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoWorkEdit(params string[] args)
        : this(args, [], [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoWorkEdit()
        : this([], [], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("work", "edit");
        cmd = cmd.AddArgs(Godebug.ToArgs("-godebug", ""));
        cmd = cmd.AddArgs(DropGodebug.ToArgs("-dropgodebug", ""));
        cmd = cmd.AddArgs(Use.ToArgs("-use", ""));
        cmd = cmd.AddArgs(DropUse.ToArgs("-dropuse", ""));
        cmd = cmd.AddArgs(Replace.ToArgs("-replace", ""));
        cmd = cmd.AddArgs(DropReplace.ToArgs("-dropreplace", ""));
        cmd = cmd.AddArgs(Go.ToArgs("-go", ""));
        cmd = cmd.AddArgs(Toolchain.ToArgs("-toolchain", ""));
        cmd = cmd.AddBooleanArgs(
            ("-fmt", Fmt),
            ("-print", Print),
            ("-json", Json)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(File.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Edit go.work from the tools or the scripts.", ShortName, "work", "edit");
}

/// <summary>
/// Initialize a workspace file.
/// <p>
/// The <c>go work init</c> command initializes and writes a new <c>go.work</c> file in the current directory, creating a new workspace at the current directory. Each argument path is added to a use directive, and the current go version is also listed in the <c>go.work</c> file.
/// </p>
/// <br/><a href="https://go.dev/ref/mod#workspaces">Go workspaces reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ModuleDirs">The paths to the workspace modules, each added to a use directive of the <c>go.work</c> file. With no paths an empty workspace is created.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoWorkInit(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> ModuleDirs,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoWorkInit(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoWorkInit()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("work", "init");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(ModuleDirs.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Initialize a workspace file.", ShortName, "work", "init");
}

/// <summary>
/// Sync the workspace build list to the modules.
/// <p>
/// The <c>go work sync</c> command syncs the workspace's build list back to the workspace's modules. The build list is generated using the Minimal Version Selection algorithm and then synced back to each of the modules specified in the workspace.
/// </p>
/// <br/><a href="https://go.dev/ref/mod#workspaces">Go workspaces reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoWorkSync(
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
    public GoWorkSync(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoWorkSync()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("work", "sync");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Sync the workspace build list to the modules.", ShortName, "work", "sync");
}

/// <summary>
/// Add the modules to the workspace file.
/// <p>
/// The <c>go work use</c> command provides a command-line interface for adding the directories, optionally recursively, to a <c>go.work</c> file. A use directive is added for each argument directory that exists, and removed for each one that does not.
/// </p>
/// <br/><a href="https://go.dev/ref/mod#workspaces">Go workspaces reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ModuleDirs">The paths to the workspace modules, each added to a use directive of the <c>go.work</c> file. With no paths an empty workspace is created.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Recursive">Search recursively for the modules in the argument directories. The symlinks to the directories inside the argument tree are ignored.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoWorkUse(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> ModuleDirs,
    bool? Recursive = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoWorkUse(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoWorkUse()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("work", "use");
        cmd = cmd.AddBooleanArgs(
            ("-r", Recursive)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(ModuleDirs.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Add the modules to the workspace file.", ShortName, "work", "use");
}

/// <summary>
/// Make a vendored copy of the workspace dependencies.
/// <p>
/// The <c>go work vendor</c> command resets the workspace's vendor directory to include all the packages needed to build and test all the workspace's packages. It does not include the test code of the vendored packages.
/// </p>
/// <br/><a href="https://go.dev/ref/mod#workspaces">Go workspaces reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Erroneous">Attempt to proceed despite the errors encountered while loading the packages.</param>
/// <param name="V">Print the names of the packages as they are compiled.</param>
/// <param name="OutputDir">Create the vendor directory at the given path instead of <c>vendor</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record GoWorkVendor(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Erroneous = null,
    bool? V = null,
    string OutputDir = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public GoWorkVendor(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public GoWorkVendor()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("work", "vendor");
        cmd = cmd.AddArgs(OutputDir.ToArgs("-o", ""));
        cmd = cmd.AddBooleanArgs(
            ("-e", Erroneous),
            ("-v", V)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "go" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Make a vendored copy of the workspace dependencies.", ShortName, "work", "vendor");
}
