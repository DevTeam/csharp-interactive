// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace HostApi;
using Internal.Cmake;

/// <summary>
/// Generate a project build system or run a script with CMake.
/// <p>
/// The <code>cmake</code> command generates the project build system in the build tree from the project sources, or runs a CMake script in the <code>-P</code> mode. The source and the build trees are usually selected with <code>-S</code> and <code>-B</code>; a plain positional path is classified by its content, so it can be either the source tree or an existing build tree.
/// </p>
/// <p>
/// The cache entries are passed with <code>-D</code> in the <code>name=value</code> format and the entries are removed with <code>-U</code> using globbing expressions.
/// </p>
/// <br/><a href="https://cmake.org/cmake/help/latest/manual/cmake.1.html">CMake documentation</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="CacheEntries">Create or update a cache entry in the <c>name=value</c> or <c>name:type=value</c> format.</param>
/// <param name="CacheUnset">Remove the matching entries from the cache. The globbing expressions <c>*</c> and <c>?</c> are supported.</param>
/// <param name="TraceSources">Trace only the calls of the given files. The option may be repeated.</param>
/// <param name="AfterDoubleDash">The arguments passed after the <c>--</c> separator. In the script mode they are not parsed by CMake and are passed to the script.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Path">The source tree, the build tree or the directory of an existing build tree. It is passed as the last plain argument.</param>
/// <param name="SourcePath">Path to the root directory of the CMake project to build.</param>
/// <param name="BuildPath">Path to the directory which CMake uses as the root of the build directory. The directory is created when it does not exist.</param>
/// <param name="Generator">Specify the build system generator, for example <c>Ninja</c> or <c>Visual Studio 17 2022</c>.</param>
/// <param name="Toolset">The toolset specification for the generator, if it is supported.</param>
/// <param name="Platform">The platform name for the generator, if it is supported.</param>
/// <param name="InitialCache">Pre-load the script that populates the cache, before the first pass through the project list files.</param>
/// <param name="Toolchain">Specify the cross compiling toolchain file, which is equivalent to setting <c>CMAKE_TOOLCHAIN_FILE</c>.</param>
/// <param name="InstallPrefix">Specify the absolute installation directory, which is used by <c>CMAKE_INSTALL_PREFIX</c>.</param>
/// <param name="ProjectFile">Specify an alternate top-level project file name instead of <c>CMakeLists.txt</c>. Added in version 4.0.</param>
/// <param name="Graphviz">Generate the Graphviz input file with the target dependencies at the given path.</param>
/// <param name="LogLevel">Set the message log level: <c>ERROR</c>, <c>WARNING</c>, <c>NOTICE</c>, <c>STATUS</c>, <c>VERBOSE</c>, <c>DEBUG</c> or <c>TRACE</c>.</param>
/// <param name="LogContext">Show the context attached to each message.</param>
/// <param name="SarifOutput">Write the diagnostic messages in the SARIF format to the given file. Added in version 4.0.</param>
/// <param name="DebugOutput">Print the extra information during the run, like the stack traces of <c>message(SEND_ERROR)</c> calls.</param>
/// <param name="DebugFind">Print the extra information of the find calls to the standard error.</param>
/// <param name="DebugTryCompile">Do not delete the files and the directories created for the <c>try_compile()</c> and <c>try_run()</c> calls.</param>
/// <param name="Trace">Print a trace of all the calls made and from where.</param>
/// <param name="TraceExpand">Print a trace of all the calls made and from where, with the variables expanded.</param>
/// <param name="TraceFormat">Set the trace output format: <c>human</c> (the default) or <c>json-v1</c>.</param>
/// <param name="TraceRedirect">Redirect the trace output to the given file instead of the standard error.</param>
/// <param name="CheckSystemVars">Look for the unused and the uninitialized variables in the system files as well.</param>
/// <param name="Fresh">Perform a fresh configuration, removing the existing <c>CMakeCache.txt</c> file and the <c>CMakeFiles/</c> directory.</param>
/// <param name="CompileNoWarningAsError">Do not treat the compile warnings as errors, ignoring <c>COMPILE_WARNING_AS_ERROR</c>.</param>
/// <param name="ProfilingOutput">The path to write the profiling data of the CMake scripts, used together with <c>--profiling-format</c>.</param>
/// <param name="ProfilingFormat">Enable the profiling data output in the given format, currently <c>google-trace</c>.</param>
/// <param name="Preset">Use the preset with the given name from the CMake presets files.</param>
/// <param name="PresetsFile">Read the presets from the given file instead of <c>CMakePresets.json</c> and <c>CMakeUserPresets.json</c>. Added in version 4.4.</param>
/// <param name="ListPresets">List the available presets and exit. An optional value selects the preset type, for example <c>configure</c>, <c>build</c>, <c>test</c> or <c>all</c>.</param>
/// <param name="Script">Process the given file as a script written in the CMake language, without the configure and the generate steps.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CMake(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> CacheEntries,
    IEnumerable<string> CacheUnset,
    IEnumerable<string> TraceSources,
    IEnumerable<string> AfterDoubleDash,
    string Path = "",
    string SourcePath = "",
    string BuildPath = "",
    string Generator = "",
    string Toolset = "",
    string Platform = "",
    string InitialCache = "",
    string Toolchain = "",
    string InstallPrefix = "",
    string ProjectFile = "",
    string Graphviz = "",
    string LogLevel = "",
    bool? LogContext = null,
    string SarifOutput = "",
    bool? DebugOutput = null,
    bool? DebugFind = null,
    bool? DebugTryCompile = null,
    bool? Trace = null,
    bool? TraceExpand = null,
    string TraceFormat = "",
    string TraceRedirect = "",
    bool? CheckSystemVars = null,
    bool? Fresh = null,
    bool? CompileNoWarningAsError = null,
    string ProfilingOutput = "",
    string ProfilingFormat = "",
    string Preset = "",
    string PresetsFile = "",
    string ListPresets = "",
    string Script = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CMake(params string[] args)
        : this(args, [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CMake()
        : this([], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cmake");
        cmd = cmd.AddArgs(CacheEntries.ToArgs("-D", ""));
        cmd = cmd.AddArgs(CacheUnset.ToArgs("-U", ""));
        cmd = cmd.AddArgs(TraceSources.ToArgs("--trace-source", ""));
        cmd = cmd.AddArgs(SourcePath.ToArgs("-S", ""));
        cmd = cmd.AddArgs(BuildPath.ToArgs("-B", ""));
        cmd = cmd.AddArgs(Generator.ToArgs("-G", ""));
        cmd = cmd.AddArgs(Toolset.ToArgs("-T", ""));
        cmd = cmd.AddArgs(Platform.ToArgs("-A", ""));
        cmd = cmd.AddArgs(InitialCache.ToArgs("-C", ""));
        cmd = cmd.AddArgs(Toolchain.ToArgs("--toolchain", ""));
        cmd = cmd.AddArgs(InstallPrefix.ToArgs("--install-prefix", ""));
        cmd = cmd.AddArgs(ProjectFile.ToArgs("--project-file", ""));
        cmd = cmd.AddArgs(Graphviz.ToArgs("--graphviz", "="));
        cmd = cmd.AddArgs(LogLevel.ToArgs("--log-level", "="));
        cmd = cmd.AddArgs(SarifOutput.ToArgs("--sarif-output", "="));
        cmd = cmd.AddArgs(TraceFormat.ToArgs("--trace-format", "="));
        cmd = cmd.AddArgs(TraceRedirect.ToArgs("--trace-redirect", ""));
        cmd = cmd.AddArgs(ProfilingOutput.ToArgs("--profiling-output", "="));
        cmd = cmd.AddArgs(ProfilingFormat.ToArgs("--profiling-format", "="));
        cmd = cmd.AddArgs(Preset.ToArgs("--preset", ""));
        cmd = cmd.AddArgs(PresetsFile.ToArgs("--presets-file", ""));
        cmd = cmd.AddArgs(ListPresets.ToArgs("--list-presets", "="));
        cmd = cmd.AddArgs(Script.ToArgs("-P", ""));
        cmd = cmd.AddBooleanArgs(
            ("--log-context", LogContext),
            ("--debug-output", DebugOutput),
            ("--debug-find", DebugFind),
            ("--debug-trycompile", DebugTryCompile),
            ("--trace", Trace),
            ("--trace-expand", TraceExpand),
            ("--check-system-vars", CheckSystemVars),
            ("--fresh", Fresh),
            ("--compile-no-warning-as-error", CompileNoWarningAsError)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());
        cmd = cmd.AddAfterDoubleDash(AfterDoubleDash);
        // The arguments that are not modelled explicitly follow everything else.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cmake" : global::System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Generate a project build system or run a script with CMake.", ShortName);
}

/// <summary>
/// Build, install or open a project with CMake.
/// <p>
/// The <code>cmake --build</code> command builds an already generated project binary tree using the appropriate native build tool. The <code>Install</code> switch runs the install step instead and the <code>Open</code> switch opens the generated project in the associated application, which is supported by some generators only.
/// </p>
/// <p>
/// The options of the native tool are passed after the <code>--</code> separator.
/// </p>
/// <br/><a href="https://cmake.org/cmake/help/latest/manual/cmake.1.html">CMake documentation</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Targets">Build the given targets instead of the default one, separated by spaces.</param>
/// <param name="Components">Install only the given components. The option may be repeated.</param>
/// <param name="AfterDoubleDash">The options passed after the <c>--</c> separator to the native build tool.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="BuildPath">The project binary directory to build, install or open. It follows the action and is required.</param>
/// <param name="Install">Run the install step, the <c>--install</c> action, instead of the build.</param>
/// <param name="Open">Open the generated project in the associated application, the <c>--open</c> action.</param>
/// <param name="Preset">Use the preset with the given name from the CMake presets files.</param>
/// <param name="PresetsFile">Read the presets from the given file instead of <c>CMakePresets.json</c> and <c>CMakeUserPresets.json</c>. Added in version 4.4.</param>
/// <param name="ListPresets">List the available presets and exit. An optional value selects the preset type, for example <c>configure</c>, <c>build</c>, <c>test</c> or <c>all</c>.</param>
/// <param name="Jobs">The maximum number of concurrent jobs. The native tool default is used when the value is not specified.</param>
/// <param name="Config">Choose the configuration for a multi-configuration tool, for example <c>Debug</c> or <c>Release</c>.</param>
/// <param name="CleanFirst">Build the <c>clean</c> target first and then build.</param>
/// <param name="ResolvePackageReferences">Resolve the remote package references before the build: <c>on</c> (the default), <c>only</c> or <c>off</c>.</param>
/// <param name="Verbose">Enable the verbose output, including the commands to be executed.</param>
/// <param name="Prefix">The installation prefix, temporarily replacing <c>CMAKE_INSTALL_PREFIX</c> at the installation phase.</param>
/// <param name="Strip">Strip the binaries before installing.</param>
/// <param name="DefaultDirectoryPermissions">The default directory install permissions, for example <c>u=rwx,g=rx,o=rx</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CMakeBuild(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Targets,
    IEnumerable<string> Components,
    IEnumerable<string> AfterDoubleDash,
    string BuildPath = "",
    bool? Install = null,
    bool? Open = null,
    string Preset = "",
    string PresetsFile = "",
    string ListPresets = "",
    int? Jobs = null,
    string Config = "",
    bool? CleanFirst = null,
    string ResolvePackageReferences = "",
    bool? Verbose = null,
    string Prefix = "",
    bool? Strip = null,
    string DefaultDirectoryPermissions = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CMakeBuild(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CMakeBuild()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cmake");
        // The action word is selected by the switches, the build is the default one.
        cmd = cmd.AddNotEmptyArgs(Install ?? false ? "--install" : Open ?? false ? "--open" : "--build");
        cmd = cmd.AddNotEmptyArgs(BuildPath.ToArg());
        cmd = cmd.AddArgs(Components.ToArgs("--component", ""));
        cmd = cmd.AddArgs(Preset.ToArgs("--preset", ""));
        cmd = cmd.AddArgs(PresetsFile.ToArgs("--presets-file", ""));
        cmd = cmd.AddArgs(ListPresets.ToArgs("--list-presets", "="));
        cmd = cmd.AddArgs(Jobs.ToArgs("--parallel", ""));
        cmd = cmd.AddArgs(Config.ToArgs("--config", ""));
        cmd = cmd.AddArgs(ResolvePackageReferences.ToArgs("--resolve-package-references", "="));
        cmd = cmd.AddArgs(Prefix.ToArgs("--prefix", ""));
        cmd = cmd.AddArgs(DefaultDirectoryPermissions.ToArgs("--default-directory-permissions", ""));
        cmd = cmd.AddBooleanArgs(
            ("--clean-first", CleanFirst),
            ("-v", Verbose),
            ("--strip", Strip)
        );
        // The group is emitted once, followed by all its values.
        cmd = cmd.AddArgsGroup("--target", Targets);
        cmd = cmd.AddAfterDoubleDash(AfterDoubleDash);
        // The arguments that are not modelled explicitly follow everything else.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cmake" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Build, install or open a project with CMake.", ShortName);
}

/// <summary>
/// Run the tests with CTest.
/// <p>
/// The <code>ctest</code> command runs the tests defined by the <c>CTestTestfile.cmake</c> file in a CMake build tree and reports the results. The exit code is zero when all the tests pass.
/// </p>
/// <p>
/// The tests are selected and excluded with <code>-R</code> and <code>-E</code> by their names and with <code>-L</code> and <code>-LE</code> by their labels.
/// </p>
/// <br/><a href="https://cmake.org/cmake/help/latest/manual/ctest.1.html">CMake documentation</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="BuildAndTest">Switch into the build and test mode with the source and the build directories as the values.</param>
/// <param name="BuildTargets">The targets to build in the build and test mode instead of the <c>all</c> target. The option may be repeated.</param>
/// <param name="LabelRegex">Run the tests with the labels matching the regular expression. The option may be repeated, and then every expression must match.</param>
/// <param name="LabelExclude">Exclude the tests with the labels matching the regular expression. The option may be repeated, and then every expression must match.</param>
/// <param name="TestCommand">The command to run as the test step in the build and test mode, followed by its arguments. It must be the last option.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="TestDir">The directory in which to look for the tests, typically a CMake project build directory.</param>
/// <param name="BuildGenerator">The generator to use in the build and test mode. It must be provided in that mode.</param>
/// <param name="BuildGeneratorPlatform">The generator-specific platform in the build and test mode.</param>
/// <param name="BuildGeneratorToolset">The generator-specific toolset in the build and test mode.</param>
/// <param name="BuildProject">The name of the project to build in the build and test mode.</param>
/// <param name="BuildExeDir">The directory for the executable in the build and test mode.</param>
/// <param name="BuildRunDir">The directory to run the programs from in the build and test mode.</param>
/// <param name="BuildNoClean">Skip the <c>clean</c> step in the build and test mode.</param>
/// <param name="BuildNoCmake">Skip the <c>cmake</c> step in the build and test mode.</param>
/// <param name="BuildTwoConfig">Run CMake twice in the build and test mode.</param>
/// <param name="TestTimeout">The time limit in seconds in the build and test mode.</param>
/// <param name="Preset">Use the preset with the given name from the CMake presets files.</param>
/// <param name="PresetsFile">Read the presets from the given file instead of <c>CMakePresets.json</c> and <c>CMakeUserPresets.json</c>. Added in version 4.4.</param>
/// <param name="ListPresets">List the available presets and exit. An optional value selects the preset type, for example <c>configure</c>, <c>build</c>, <c>test</c> or <c>all</c>.</param>
/// <param name="BuildConfig">Choose the configuration to test, for example <c>Debug</c> or <c>Release</c>.</param>
/// <param name="Progress">Enable the short progress output of the tests.</param>
/// <param name="Verbose">Enable the verbose output from the tests.</param>
/// <param name="ExtraVerbose">Enable the more verbose output from the tests.</param>
/// <param name="Quiet">Suppress all the output, the verbose options are ignored.</param>
/// <param name="Debug">Display more verbose internals, which is mostly useful to diagnose the tool itself.</param>
/// <param name="OutputOnFailure">Show the output of the test program when the test fails.</param>
/// <param name="StopOnFailure">Stop running the tests when the first failure happens.</param>
/// <param name="Failover">Enable the failover, which resumes a test set execution that was previously interrupted.</param>
/// <param name="Jobs">Run the tests in parallel, optionally limited to the given level of parallelism.</param>
/// <param name="ResourceSpecFile">Run CTest with the resource allocation enabled, using the given resource specification file.</param>
/// <param name="TestLoad">Do not start the tests when they may cause the CPU load to pass above the given threshold.</param>
/// <param name="OutputLog">Write all the output to the given log file.</param>
/// <param name="OutputJunit">Write the test results in the JUnit XML format to the given file.</param>
/// <param name="ShowOnly">List the tests without running them. An optional value selects the format: <c>human</c> (the default) or <c>json-v1</c>.</param>
/// <param name="TestsRegex">Run the tests whose names match the regular expression.</param>
/// <param name="ExcludeRegex">Exclude the tests whose names match the regular expression.</param>
/// <param name="TestsFromFile">Run the tests listed in the given file, one exact test name per line.</param>
/// <param name="ExcludeFromFile">Exclude the tests listed in the given file, one exact test name per line.</param>
/// <param name="RerunFailed">Run only the tests that failed previously.</param>
/// <param name="Repeat">Run the tests repeatedly in the <c>mode:n</c> format, where the mode is <c>until-fail</c>, <c>until-pass</c> or <c>after-timeout</c>.</param>
/// <param name="MaxWidth">Set the maximum width for a test name to show in the output.</param>
/// <param name="InteractiveDebugMode">Disable (<c>0</c>) or enable (<c>1</c>) the interactive debug mode.</param>
/// <param name="NoLabelSummary">Do not print the timing summary information for the labels.</param>
/// <param name="NoSubprojectSummary">Do not print the timing summary information for the subprojects.</param>
/// <param name="ScheduleRandom">Use a random order to schedule the tests, which detects implicit dependencies in a test suite.</param>
/// <param name="Timeout">Set the default test timeout in seconds for the tests that do not set their own one.</param>
/// <param name="StopTime">Set the real time of day at which all the tests should stop running, for example <c>7:00:00 -0400</c>.</param>
/// <param name="PrintLabels">Print all the available test labels without running any test.</param>
/// <param name="NoTests">The behavior when no test is run: <c>error</c> or <c>ignore</c>.</param>
/// <param name="TestInfo">Run a specific number of tests by number in the <c>Start,End,Stride,test#,test#</c> format.</param>
/// <param name="Union">Take the union of the tests selected by <c>-I</c> and <c>-R</c> instead of the intersection.</param>
/// <param name="TestOutputSizePassed">Limit the output of the passed tests to the given number of bytes.</param>
/// <param name="TestOutputSizeFailed">Limit the output of the failed tests to the given number of bytes.</param>
/// <param name="TestOutputTruncation">Truncate the <c>tail</c> (the default), the <c>middle</c> or the <c>head</c> of the test output when the maximum size is reached.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CTest(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> BuildAndTest,
    IEnumerable<string> BuildTargets,
    IEnumerable<string> LabelRegex,
    IEnumerable<string> LabelExclude,
    IEnumerable<string> TestCommand,
    string TestDir = "",
    string BuildGenerator = "",
    string BuildGeneratorPlatform = "",
    string BuildGeneratorToolset = "",
    string BuildProject = "",
    string BuildExeDir = "",
    string BuildRunDir = "",
    bool? BuildNoClean = null,
    bool? BuildNoCmake = null,
    bool? BuildTwoConfig = null,
    int? TestTimeout = null,
    string Preset = "",
    string PresetsFile = "",
    string ListPresets = "",
    string BuildConfig = "",
    bool? Progress = null,
    bool? Verbose = null,
    bool? ExtraVerbose = null,
    bool? Quiet = null,
    bool? Debug = null,
    bool? OutputOnFailure = null,
    bool? StopOnFailure = null,
    bool? Failover = null,
    int? Jobs = null,
    string ResourceSpecFile = "",
    int? TestLoad = null,
    string OutputLog = "",
    string OutputJunit = "",
    string ShowOnly = "",
    string TestsRegex = "",
    string ExcludeRegex = "",
    string TestsFromFile = "",
    string ExcludeFromFile = "",
    bool? RerunFailed = null,
    string Repeat = "",
    int? MaxWidth = null,
    string InteractiveDebugMode = "",
    bool? NoLabelSummary = null,
    bool? NoSubprojectSummary = null,
    bool? ScheduleRandom = null,
    int? Timeout = null,
    string StopTime = "",
    bool? PrintLabels = null,
    string NoTests = "",
    string TestInfo = "",
    bool? Union = null,
    int? TestOutputSizePassed = null,
    int? TestOutputSizeFailed = null,
    string TestOutputTruncation = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CTest(params string[] args)
        : this(args, [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CTest()
        : this([], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "ctest");
        cmd = cmd.AddArgsGroup("--build-and-test", BuildAndTest);
        cmd = cmd.AddArgs(BuildTargets.ToArgs("--build-target", ""));
        cmd = cmd.AddArgs(LabelRegex.ToArgs("-L", ""));
        cmd = cmd.AddArgs(LabelExclude.ToArgs("-LE", ""));
        cmd = cmd.AddArgs(TestDir.ToArgs("--test-dir", ""));
        cmd = cmd.AddArgs(BuildGenerator.ToArgs("--build-generator", ""));
        cmd = cmd.AddArgs(BuildGeneratorPlatform.ToArgs("--build-generator-platform", ""));
        cmd = cmd.AddArgs(BuildGeneratorToolset.ToArgs("--build-generator-toolset", ""));
        cmd = cmd.AddArgs(BuildProject.ToArgs("--build-project", ""));
        cmd = cmd.AddArgs(BuildExeDir.ToArgs("--build-exe-dir", ""));
        cmd = cmd.AddArgs(BuildRunDir.ToArgs("--build-run-dir", ""));
        cmd = cmd.AddArgs(TestTimeout.ToArgs("--test-timeout", ""));
        cmd = cmd.AddArgs(Preset.ToArgs("--preset", ""));
        cmd = cmd.AddArgs(PresetsFile.ToArgs("--presets-file", ""));
        cmd = cmd.AddArgs(ListPresets.ToArgs("--list-presets", "="));
        cmd = cmd.AddArgs(BuildConfig.ToArgs("-C", ""));
        cmd = cmd.AddArgs(Jobs.ToArgs("--parallel", ""));
        cmd = cmd.AddArgs(ResourceSpecFile.ToArgs("--resource-spec-file", ""));
        cmd = cmd.AddArgs(TestLoad.ToArgs("--test-load", ""));
        cmd = cmd.AddArgs(OutputLog.ToArgs("--output-log", ""));
        cmd = cmd.AddArgs(OutputJunit.ToArgs("--output-junit", ""));
        cmd = cmd.AddArgs(ShowOnly.ToArgs("--show-only", "="));
        cmd = cmd.AddArgs(TestsRegex.ToArgs("-R", ""));
        cmd = cmd.AddArgs(ExcludeRegex.ToArgs("-E", ""));
        cmd = cmd.AddArgs(TestsFromFile.ToArgs("--tests-from-file", ""));
        cmd = cmd.AddArgs(ExcludeFromFile.ToArgs("--exclude-from-file", ""));
        cmd = cmd.AddArgs(Repeat.ToArgs("--repeat", ""));
        cmd = cmd.AddArgs(MaxWidth.ToArgs("--max-width", ""));
        cmd = cmd.AddArgs(InteractiveDebugMode.ToArgs("--interactive-debug-mode", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddArgs(StopTime.ToArgs("--stop-time", ""));
        cmd = cmd.AddArgs(NoTests.ToArgs("--no-tests", "="));
        cmd = cmd.AddArgs(TestInfo.ToArgs("--tests-information", ""));
        cmd = cmd.AddArgs(TestOutputSizePassed.ToArgs("--test-output-size-passed", ""));
        cmd = cmd.AddArgs(TestOutputSizeFailed.ToArgs("--test-output-size-failed", ""));
        cmd = cmd.AddArgs(TestOutputTruncation.ToArgs("--test-output-truncation", ""));
        cmd = cmd.AddBooleanArgs(
            ("--build-noclean", BuildNoClean),
            ("--build-nocmake", BuildNoCmake),
            ("--build-two-config", BuildTwoConfig),
            ("--progress", Progress),
            ("-V", Verbose),
            ("-VV", ExtraVerbose),
            ("-Q", Quiet),
            ("--debug", Debug),
            ("--output-on-failure", OutputOnFailure),
            ("--stop-on-failure", StopOnFailure),
            ("-F", Failover),
            ("--rerun-failed", RerunFailed),
            ("--no-label-summary", NoLabelSummary),
            ("--no-subproject-summary", NoSubprojectSummary),
            ("--schedule-random", ScheduleRandom),
            ("--print-labels", PrintLabels),
            ("--union", Union)
        );
        // The group is emitted once, followed by all its values.
        cmd = cmd.AddArgsGroup("--test-command", TestCommand);
        // The arguments that are not modelled explicitly follow everything else.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "ctest" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run the tests with CTest.", ShortName);
}

/// <summary>
/// Generate the installers and the source packages with CPack.
/// <p>
/// The <code>cpack</code> command generates installers and source packages in a variety of formats, each one provided by a generator. The command is steered by the <c>CPackConfig.cmake</c> configuration file in the current directory, which is generated by <c>cmake</c> when the project includes the <c>CPack</c> module.
/// </p>
/// <br/><a href="https://cmake.org/cmake/help/latest/manual/cpack.1.html">CMake documentation</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Generators">The package generators to use instead of the <c>CPACK_GENERATOR</c> variable, for example <c>ZIP</c>, <c>TGZ</c>, <c>NSIS</c> or <c>DEB</c>. The values are separated by a semicolon.</param>
/// <param name="Configurations">The project configurations to package, for example <c>Debug</c> or <c>Release</c>. The option is needed for a multi-configuration generator, and the values are separated by a semicolon.</param>
/// <param name="Variables">Set a CPack variable in the <c>name=value</c> format, which overrides the value from the configuration file.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ConfigFile">The configuration file to read instead of <c>CPackConfig.cmake</c> in the current directory.</param>
/// <param name="Verbose">Run CPack with the verbose output, showing more details from the package generation tools.</param>
/// <param name="Debug">Display more verbose internals, which is mostly useful to diagnose the tool itself.</param>
/// <param name="Trace">Print a trace of all the calls made and from where.</param>
/// <param name="TraceExpand">Print a trace of all the calls made and from where, with the variables expanded.</param>
/// <param name="PackageName">Override the <c>CPACK_PACKAGE_NAME</c> variable used for the packaging.</param>
/// <param name="PackageVersion">Override the <c>CPACK_PACKAGE_VERSION</c> variable used for the packaging.</param>
/// <param name="PackageDirectory">Override the <c>CPACK_PACKAGE_DIRECTORY</c> variable, the directory where the package is created.</param>
/// <param name="Vendor">Override the <c>CPACK_PACKAGE_VENDOR</c> variable.</param>
/// <param name="Preset">Use the preset with the given name from the CMake presets files.</param>
/// <param name="PresetsFile">Read the presets from the given file instead of <c>CMakePresets.json</c> and <c>CMakeUserPresets.json</c>. Added in version 4.4.</param>
/// <param name="ListPresets">List the available presets and exit. An optional value selects the preset type, for example <c>configure</c>, <c>build</c>, <c>test</c> or <c>all</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record CPack(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Generators,
    IEnumerable<string> Configurations,
    IEnumerable<string> Variables,
    string ConfigFile = "",
    bool? Verbose = null,
    bool? Debug = null,
    bool? Trace = null,
    bool? TraceExpand = null,
    string PackageName = "",
    string PackageVersion = "",
    string PackageDirectory = "",
    string Vendor = "",
    string Preset = "",
    string PresetsFile = "",
    string ListPresets = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public CPack(params string[] args)
        : this(args, [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public CPack()
        : this([], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath, "cpack");
        cmd = cmd.AddArgs(Generators.ToArgs("-G", ";"));
        cmd = cmd.AddArgs(Configurations.ToArgs("-C", ";"));
        cmd = cmd.AddArgs(Variables.ToArgs("-D", ""));
        cmd = cmd.AddArgs(ConfigFile.ToArgs("--config", ""));
        cmd = cmd.AddArgs(PackageName.ToArgs("-P", ""));
        cmd = cmd.AddArgs(PackageVersion.ToArgs("-R", ""));
        cmd = cmd.AddArgs(PackageDirectory.ToArgs("-B", ""));
        cmd = cmd.AddArgs(Vendor.ToArgs("--vendor", ""));
        cmd = cmd.AddArgs(Preset.ToArgs("--preset", ""));
        cmd = cmd.AddArgs(PresetsFile.ToArgs("--presets-file", ""));
        cmd = cmd.AddArgs(ListPresets.ToArgs("--list-presets", "="));
        cmd = cmd.AddBooleanArgs(
            ("-V", Verbose),
            ("--debug", Debug),
            ("--trace", Trace),
            ("--trace-expand", TraceExpand)
        );
        // The arguments that are not modelled explicitly follow everything else.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "cpack" : Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Generate the installers and the source packages with CPack.", ShortName);
}
