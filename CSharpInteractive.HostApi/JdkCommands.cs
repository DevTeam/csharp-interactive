// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace HostApi;
using Internal.Jdk;

/// <summary>
/// Launch a Java application.
/// <p>
/// The <c>java</c> command starts a Java application. It does this by starting the Java Runtime Environment, loading the specified class and invoking its <c>main</c> method. The class is taken from a class file, a JAR file, a module or a single source file.
/// </p>
/// <p>
/// The unmodelled arguments from <paramref name="Args"/> are placed after all the options, so the main class, the source file and the application arguments can be passed there.
/// </p>
/// <br/><a href="https://docs.oracle.com/en/java/javase/11/tools/java.html">JDK tool</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the options, so the main class, the source files, the application arguments or the unmodelled options can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="AddModules">The root modules to resolve in addition to the initial module, for example <c>java.sql</c> or <c>ALL-MODULE-PATH</c>.</param>
/// <param name="LimitModules">Limits the universe of the observable modules to those that are reachable from the specified modules plus the main module.</param>
/// <param name="PatchModule">Overrides or augments a module with classes and resources in JAR files or directories, in the format <c>module=file</c>.</param>
/// <param name="AddExports">Exports a package of a module to the given modules, in the format <c>module/package=target-module</c>.</param>
/// <param name="AddReads">Updates a module to read the target modules, in the format <c>module=target-module</c>.</param>
/// <param name="Opens">Opens a package of a module to the given modules at run time, in the format <c>module/package=target-module</c>.</param>
/// <param name="Properties">Sets a system property, in the format <c>name=value</c>. Each property is passed as its own <c>-Dname=value</c> argument.</param>
/// <param name="JavaAgents">Loads a Java programming language agent from the JAR file. Each value is passed as its own <c>-javaagent:value</c> argument.</param>
/// <param name="AgentLibs">Loads a native agent library, for example <c>jdwp=transport=dt_socket,server=y,suspend=n</c>.</param>
/// <param name="AgentPaths">Loads a native agent library by its full path name.</param>
/// <param name="EnableAssertionsFor">Enables assertions for the given packages or classes, in the format <c>package...</c> or <c>class</c>.</param>
/// <param name="DisableAssertionsFor">Disables assertions for the given packages or classes.</param>
/// <param name="VerboseClasses">Enables the verbose output for the given categories: <c>class</c>, <c>module</c>, <c>gc</c> or <c>jni</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ClassPath">A semicolon separated list of directories, JAR archives and ZIP archives to search for class files.</param>
/// <param name="ModulePath">A semicolon separated list of directories, each of them is a directory of modules.</param>
/// <param name="UpgradeModulePath">A semicolon separated list of directories of modules that replace the upgradeable modules in the runtime image.</param>
/// <param name="Module">The module and, optionally, the main class to execute, in the format <c>module/mainclass</c>.</param>
/// <param name="Jar">The JAR file to launch, with the main entry point taken from its manifest.</param>
/// <param name="MaxHeapSize">Sets the maximum Java heap size, for example <c>512m</c>. The value is glued to the option.</param>
/// <param name="InitialHeapSize">Sets the initial Java heap size, for example <c>256m</c>. The value is glued to the option.</param>
/// <param name="ThreadStackSize">Sets the Java thread stack size, for example <c>1m</c>. The value is glued to the option.</param>
/// <param name="Splash">Shows the splash screen with the specified image. The path is glued to the option.</param>
/// <param name="EnableAssertions">Enables assertions.</param>
/// <param name="DisableAssertions">Disables assertions.</param>
/// <param name="Client">Selects the client virtual machine.</param>
/// <param name="ShowVersion">Prints the product version to the output stream and continues.</param>
/// <param name="ShowModuleResolution">Shows the module resolution output during the startup.</param>
/// <param name="DryRun">Creates the virtual machine and loads the main class without executing the main method.</param>
/// <param name="DescribeModule">Describes the module and exits.</param>
/// <param name="ListModules">Lists the observable modules and exits.</param>
/// <param name="ValidateModules">Validates all the modules and exits.</param>
/// <param name="SourceFileVersion">The source version of a single source-file program.</param>
/// <param name="DisableAtFiles">Prevents further argument file expansion.</param>
/// <param name="EnablePreview">Allows the code to depend on the preview features of this release.</param>
/// <param name="Version">Prints the product version and exits.</param>
/// <param name="Help">Prints the help message and exits.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record Java(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> AddModules,
    IEnumerable<string> LimitModules,
    IEnumerable<string> PatchModule,
    IEnumerable<string> AddExports,
    IEnumerable<string> AddReads,
    IEnumerable<string> Opens,
    IEnumerable<string> Properties,
    IEnumerable<string> JavaAgents,
    IEnumerable<string> AgentLibs,
    IEnumerable<string> AgentPaths,
    IEnumerable<string> EnableAssertionsFor,
    IEnumerable<string> DisableAssertionsFor,
    IEnumerable<string> VerboseClasses,
    string ClassPath = "",
    string ModulePath = "",
    string UpgradeModulePath = "",
    string Module = "",
    string Jar = "",
    string MaxHeapSize = "",
    string InitialHeapSize = "",
    string ThreadStackSize = "",
    string Splash = "",
    bool? EnableAssertions = null,
    bool? DisableAssertions = null,
    bool? Client = null,
    bool? ShowVersion = null,
    bool? ShowModuleResolution = null,
    bool? DryRun = null,
    string DescribeModule = "",
    bool? ListModules = null,
    bool? ValidateModules = null,
    string SourceFileVersion = "",
    bool? DisableAtFiles = null,
    bool? EnablePreview = null,
    bool? Version = null,
    bool? Help = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public Java(params string[] args)
        : this(args, [], [], [], [], [], [], [], [], [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public Java()
        : this([], [], [], [], [], [], [], [], [], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(JdkTool.Java, ExecutablePath);
        cmd = cmd.AddPrefixedValues("-D", Properties);
        cmd = cmd.AddPrefixedValues("-javaagent:", JavaAgents);
        cmd = cmd.AddPrefixedValues("-agentlib:", AgentLibs);
        cmd = cmd.AddPrefixedValues("-agentpath:", AgentPaths);
        cmd = cmd.AddPrefixedValues("-ea:", EnableAssertionsFor);
        cmd = cmd.AddPrefixedValues("-da:", DisableAssertionsFor);
        cmd = cmd.AddPrefixedValues("-verbose:", VerboseClasses);
        cmd = cmd.AddArgs(AddModules.ToArgs("--add-modules", ""));
        cmd = cmd.AddArgs(LimitModules.ToArgs("--limit-modules", ""));
        cmd = cmd.AddArgs(PatchModule.ToArgs("--patch-module", ""));
        cmd = cmd.AddArgs(AddExports.ToArgs("--add-exports", ""));
        cmd = cmd.AddArgs(AddReads.ToArgs("--add-reads", ""));
        cmd = cmd.AddArgs(Opens.ToArgs("--add-opens", ""));
        cmd = cmd.AddPrefixedValue("-Xmx", MaxHeapSize);
        cmd = cmd.AddPrefixedValue("-Xms", InitialHeapSize);
        cmd = cmd.AddPrefixedValue("-Xss", ThreadStackSize);
        cmd = cmd.AddPrefixedValue("-splash:", Splash);
        cmd = cmd.AddArgs(ClassPath.ToArgs("--class-path", ""));
        cmd = cmd.AddArgs(ModulePath.ToArgs("--module-path", ""));
        cmd = cmd.AddArgs(UpgradeModulePath.ToArgs("--upgrade-module-path", ""));
        cmd = cmd.AddArgs(Module.ToArgs("--module", ""));
        cmd = cmd.AddArgs(Jar.ToArgs("-jar", ""));
        cmd = cmd.AddArgs(DescribeModule.ToArgs("--describe-module", ""));
        cmd = cmd.AddArgs(SourceFileVersion.ToArgs("--source", ""));
        cmd = cmd.AddBooleanArgs(
            ("-ea", EnableAssertions),
            ("-da", DisableAssertions),
            ("-client", Client),
            ("--show-version", ShowVersion),
            ("--show-module-resolution", ShowModuleResolution),
            ("--dry-run", DryRun),
            ("--list-modules", ListModules),
            ("--validate-modules", ValidateModules),
            ("-disable-@files", DisableAtFiles),
            ("--enable-preview", EnablePreview),
            ("--version", Version),
            ("--help", Help)
        );
        // The unmodelled arguments are placed after all the options, as the JDK tools expect.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() =>
        JdkCommandLineExtensions.GetExecutableName(JdkTool.Java, ExecutablePath).GetShortName("Launch a Java application.", ShortName);
}

/// <summary>
/// Read Java class and interface definitions and compile them into bytecode and class files.
/// <p>
/// The <c>javac</c> command reads the class and interface definitions written in the Java programming language and compiles them into bytecode class files. It can also process annotations in the Java source files.
/// </p>
/// <p>
/// The source files and any other unmodelled arguments from <paramref name="Args"/> are placed after all the options.
/// </p>
/// <br/><a href="https://docs.oracle.com/en/java/javase/11/tools/javac.html">JDK tool</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the options, so the main class, the source files, the application arguments or the unmodelled options can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Processors">The annotation processors to run, which bypasses the default discovery process.</param>
/// <param name="AnnotationOptions">An option to pass to the annotation processors, in the format <c>key=value</c>.</param>
/// <param name="AddModules">The root modules to resolve in addition to the initial module, for example <c>java.sql</c> or <c>ALL-MODULE-PATH</c>.</param>
/// <param name="LimitModules">Limits the universe of the observable modules to those that are reachable from the specified modules plus the main module.</param>
/// <param name="AddExports">Exports a package of a module to the given modules, in the format <c>module/package=target-module</c>.</param>
/// <param name="AddReads">Updates a module to read the target modules, in the format <c>module=target-module</c>.</param>
/// <param name="PatchModule">Overrides or augments a module with classes and resources in JAR files or directories, in the format <c>module=file</c>.</param>
/// <param name="Plugins">The name and optional arguments of a plug-in to run.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Destination">The directory where the generated class files are placed.</param>
/// <param name="ClassPath">A semicolon separated list of directories, JAR archives and ZIP archives to search for class files.</param>
/// <param name="SourcePath">A semicolon separated list of directories to search for source files.</param>
/// <param name="BootClassPath">Overrides the location of the bootstrap class files.</param>
/// <param name="Release">Compiles or documents for the specified release of the Java platform.</param>
/// <param name="SourceVersion">Provides the source compatibility with the specified release.</param>
/// <param name="Target">Generates the class files for the specified version of the virtual machine.</param>
/// <param name="Encoding">The character encoding of the source files.</param>
/// <param name="G">Generates all the debugging information.</param>
/// <param name="GDebugInfo">Generates only the specified debugging information: <c>lines</c>, <c>vars</c> or <c>source</c>.</param>
/// <param name="GNone">Generates no debugging information.</param>
/// <param name="NoWarn">Generates no warnings.</param>
/// <param name="Deprecation">Shows the source locations where deprecated APIs are used.</param>
/// <param name="WarningsAsErrors">Terminates the compilation when warnings occur.</param>
/// <param name="Lint">Enables the recommended warnings, optionally limited to the given comma separated keys, for example <c>all,-varargs</c>.</param>
/// <param name="Doclint">Enables or disables the checks of the documentation comments: <c>all</c>, <c>none</c> or the comma separated groups to enable or disable.</param>
/// <param name="DoclintFormat">The format of the documentation comments, either <c>html4</c> or <c>html5</c>.</param>
/// <param name="AnnotationProcessing">Controls the annotation processing: <c>none</c> or <c>only</c>.</param>
/// <param name="ProcessorPath">The locations where to find the annotation processors.</param>
/// <param name="ProcessorModulePath">The module path where to find the annotation processors.</param>
/// <param name="Parameters">Generates the metadata for the reflection on the method parameters.</param>
/// <param name="HeadersDir">The directory where the generated native header files are placed.</param>
/// <param name="SourceOutputDir">The directory where the generated source files are placed.</param>
/// <param name="Implicit">Whether class files are generated for the implicitly referenced files: <c>none</c> or <c>class</c>.</param>
/// <param name="Module">Compiles only the specified module and checks the timestamps.</param>
/// <param name="ModulePath">A semicolon separated list of directories, each of them is a directory of modules.</param>
/// <param name="ModuleSourcePath">The location of the input source files for several modules.</param>
/// <param name="ModuleVersion">The version of the modules that are compiled.</param>
/// <param name="UpgradeModulePath">A semicolon separated list of directories of modules that replace the upgradeable modules in the runtime image.</param>
/// <param name="System">Overrides the location of the system modules, or <c>none</c>.</param>
/// <param name="Profile">Checks that the used API is available in the specified profile.</param>
/// <param name="MaxErrors">The maximum number of errors to print.</param>
/// <param name="MaxWarnings">The maximum number of warnings to print.</param>
/// <param name="Stdout">Redirects the standard output to the file.</param>
/// <param name="Print">Prints a textual representation of the specified types.</param>
/// <param name="PrintProcessorInfo">Prints the information about which annotations a processor is asked to process.</param>
/// <param name="PrintRounds">Prints the information about the rounds of the annotation processing.</param>
/// <param name="Prefer">Which file to read when both a source file and a class file are found: <c>source</c> or <c>newer</c>.</param>
/// <param name="PackageInfo">The handling of the package-info files: <c>always</c>, <c>legacy</c> or <c>nonempty</c>.</param>
/// <param name="Diags">The diagnostic mode: <c>compact</c> or <c>verbose</c>.</param>
/// <param name="DefaultModuleForCreatedFiles">The fallback target module for the files created by the annotation processors.</param>
/// <param name="Verbose">Prints additional information about what the tool is doing.</param>
/// <param name="EnablePreview">Allows the code to depend on the preview features of this release.</param>
/// <param name="Version">Prints the product version and exits.</param>
/// <param name="Help">Prints the help message and exits.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record Javac(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Processors,
    IEnumerable<string> AnnotationOptions,
    IEnumerable<string> AddModules,
    IEnumerable<string> LimitModules,
    IEnumerable<string> AddExports,
    IEnumerable<string> AddReads,
    IEnumerable<string> PatchModule,
    IEnumerable<string> Plugins,
    string Destination = "",
    string ClassPath = "",
    string SourcePath = "",
    string BootClassPath = "",
    string Release = "",
    string SourceVersion = "",
    string Target = "",
    string Encoding = "",
    bool? G = null,
    string GDebugInfo = "",
    bool? GNone = null,
    bool? NoWarn = null,
    bool? Deprecation = null,
    bool? WarningsAsErrors = null,
    string Lint = "",
    string Doclint = "",
    string DoclintFormat = "",
    string AnnotationProcessing = "",
    string ProcessorPath = "",
    string ProcessorModulePath = "",
    bool? Parameters = null,
    string HeadersDir = "",
    string SourceOutputDir = "",
    string Implicit = "",
    string Module = "",
    string ModulePath = "",
    string ModuleSourcePath = "",
    string ModuleVersion = "",
    string UpgradeModulePath = "",
    string System = "",
    string Profile = "",
    string MaxErrors = "",
    string MaxWarnings = "",
    string Stdout = "",
    bool? Print = null,
    bool? PrintProcessorInfo = null,
    bool? PrintRounds = null,
    string Prefer = "",
    string PackageInfo = "",
    string Diags = "",
    string DefaultModuleForCreatedFiles = "",
    bool? Verbose = null,
    bool? EnablePreview = null,
    bool? Version = null,
    bool? Help = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public Javac(params string[] args)
        : this(args, [], [], [], [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public Javac()
        : this([], [], [], [], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(JdkTool.Javac, ExecutablePath);
        cmd = cmd.AddPrefixedValues("-A", AnnotationOptions);
        cmd = cmd.AddPrefixedValues("-Xplugin:", Plugins);
        cmd = cmd.AddArgs(Processors.ToArgs("-processor", ","));
        cmd = cmd.AddArgs(AddModules.ToArgs("--add-modules", ""));
        cmd = cmd.AddArgs(LimitModules.ToArgs("--limit-modules", ""));
        cmd = cmd.AddArgs(AddExports.ToArgs("--add-exports", ""));
        cmd = cmd.AddArgs(AddReads.ToArgs("--add-reads", ""));
        cmd = cmd.AddArgs(PatchModule.ToArgs("--patch-module", ""));
        cmd = cmd.AddPrefixedValue("-g:", GDebugInfo);
        cmd = cmd.AddPrefixedValue("-Xlint:", Lint);
        cmd = cmd.AddPrefixedValue("-Xdoclint:", Doclint);
        cmd = cmd.AddPrefixedValue("-proc:", AnnotationProcessing);
        cmd = cmd.AddPrefixedValue("-implicit:", Implicit);
        cmd = cmd.AddPrefixedValue("-Xprefer:", Prefer);
        cmd = cmd.AddPrefixedValue("-Xpkginfo:", PackageInfo);
        cmd = cmd.AddPrefixedValue("-Xdiags:", Diags);
        cmd = cmd.AddArgs(Destination.ToArgs("-d", ""));
        cmd = cmd.AddArgs(ClassPath.ToArgs("--class-path", ""));
        cmd = cmd.AddArgs(SourcePath.ToArgs("--source-path", ""));
        cmd = cmd.AddArgs(BootClassPath.ToArgs("-bootclasspath", ""));
        cmd = cmd.AddArgs(Release.ToArgs("--release", ""));
        cmd = cmd.AddArgs(SourceVersion.ToArgs("-source", ""));
        cmd = cmd.AddArgs(Target.ToArgs("-target", ""));
        cmd = cmd.AddArgs(Encoding.ToArgs("-encoding", ""));
        cmd = cmd.AddArgs(DoclintFormat.ToArgs("--doclint-format", ""));
        cmd = cmd.AddArgs(ProcessorPath.ToArgs("--processor-path", ""));
        cmd = cmd.AddArgs(ProcessorModulePath.ToArgs("--processor-module-path", ""));
        cmd = cmd.AddArgs(HeadersDir.ToArgs("-h", ""));
        cmd = cmd.AddArgs(SourceOutputDir.ToArgs("-s", ""));
        cmd = cmd.AddArgs(Module.ToArgs("--module", ""));
        cmd = cmd.AddArgs(ModulePath.ToArgs("--module-path", ""));
        cmd = cmd.AddArgs(ModuleSourcePath.ToArgs("--module-source-path", ""));
        cmd = cmd.AddArgs(ModuleVersion.ToArgs("--module-version", ""));
        cmd = cmd.AddArgs(UpgradeModulePath.ToArgs("--upgrade-module-path", ""));
        cmd = cmd.AddArgs(System.ToArgs("--system", ""));
        cmd = cmd.AddArgs(Profile.ToArgs("-profile", ""));
        cmd = cmd.AddArgs(MaxErrors.ToArgs("-Xmaxerrs", ""));
        cmd = cmd.AddArgs(MaxWarnings.ToArgs("-Xmaxwarns", ""));
        cmd = cmd.AddArgs(Stdout.ToArgs("-Xstdout", ""));
        cmd = cmd.AddArgs(DefaultModuleForCreatedFiles.ToArgs("--default-module-for-created-files", ""));
        cmd = cmd.AddBooleanArgs(
            ("-g", G),
            ("-g:none", GNone),
            ("-nowarn", NoWarn),
            ("-deprecation", Deprecation),
            ("-Werror", WarningsAsErrors),
            ("-parameters", Parameters),
            ("-Xprint", Print),
            ("-XprintProcessorInfo", PrintProcessorInfo),
            ("-XprintRounds", PrintRounds),
            ("-verbose", Verbose),
            ("--enable-preview", EnablePreview),
            ("--version", Version),
            ("--help", Help)
        );
        // The unmodelled arguments are placed after all the options, as the JDK tools expect.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() =>
        JdkCommandLineExtensions.GetExecutableName(JdkTool.Javac, ExecutablePath).GetShortName("Read Java class and interface definitions and compile them into bytecode and class files.", ShortName);
}

/// <summary>
/// Create an archive for classes and resources, and manipulate or restore individual classes or resources from an archive.
/// <p>
/// The <c>jar</c> command creates an archive for classes and resources and can also manipulate or restore individual classes or resources from an archive. The tool works in one of the modes: create, update, extract, list, generate the index or describe the module.
/// </p>
/// <p>
/// The files of the archive and the <c>-C</c> directives between them come from <paramref name="Args"/>, for example <c>new Jar(&quot;-C&quot;, &quot;build/classes&quot;, &quot;.&quot;)</c>.
/// </p>
/// <br/><a href="https://docs.oracle.com/en/java/javase/11/tools/jar.html">JDK tool</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the options, so the main class, the source files, the application arguments or the unmodelled options can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Create">Creates the archive.</param>
/// <param name="Update">Updates an existing archive.</param>
/// <param name="Extract">Extracts the named, or all, files from the archive.</param>
/// <param name="List">Lists the table of contents of the archive.</param>
/// <param name="GenerateIndex">Generates the index information for the archive file.</param>
/// <param name="DescribeModule">Prints the module descriptor or the automatic module name.</param>
/// <param name="File">The archive file name. When it is omitted, either the standard input or the standard output is used, based on the operation.</param>
/// <param name="Manifest">The manifest file to include the information from.</param>
/// <param name="MainClass">The application entry point of a modular or executable JAR archive.</param>
/// <param name="NoManifest">Does not create a manifest file for the entries.</param>
/// <param name="ModuleVersion">The module version of a modular JAR archive.</param>
/// <param name="HashModules">The pattern of the modules whose hashes are computed and recorded in the archive.</param>
/// <param name="ModulePath">The location of the modules to compute the hashes for.</param>
/// <param name="Release">Places all the following files in the versioned directory of the archive, <c>META-INF/versions/VERSION/</c>.</param>
/// <param name="NoCompress">Stores the entries without the ZIP compression.</param>
/// <param name="Normalize">Normalizes the information in the created archive. The option is deprecated and is planned for removal.</param>
/// <param name="DoNotResolveByDefault">Excludes the modular JAR archive from the default root set of the modules.</param>
/// <param name="WarnIfResolved">The hint for a tool to issue a warning if the module is resolved: <c>deprecated</c>, <c>deprecated-for-removal</c> or <c>incubating</c>.</param>
/// <param name="Verbose">Generates the verbose output on the standard output.</param>
/// <param name="Version">Prints the product version and exits.</param>
/// <param name="Help">Prints the help message and exits.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record Jar(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Create = null,
    bool? Update = null,
    bool? Extract = null,
    bool? List = null,
    string GenerateIndex = "",
    bool? DescribeModule = null,
    string File = "",
    string Manifest = "",
    string MainClass = "",
    bool? NoManifest = null,
    string ModuleVersion = "",
    string HashModules = "",
    string ModulePath = "",
    string Release = "",
    bool? NoCompress = null,
    bool? Normalize = null,
    bool? DoNotResolveByDefault = null,
    string WarnIfResolved = "",
    bool? Verbose = null,
    bool? Version = null,
    bool? Help = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public Jar(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public Jar()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(JdkTool.Jar, ExecutablePath);
        cmd = cmd.AddArgs(GenerateIndex.ToArgs("--generate-index", ""));
        cmd = cmd.AddArgs(File.ToArgs("--file", ""));
        cmd = cmd.AddArgs(Manifest.ToArgs("--manifest", ""));
        cmd = cmd.AddArgs(MainClass.ToArgs("--main-class", ""));
        cmd = cmd.AddArgs(ModuleVersion.ToArgs("--module-version", ""));
        cmd = cmd.AddArgs(HashModules.ToArgs("--hash-modules", ""));
        cmd = cmd.AddArgs(ModulePath.ToArgs("--module-path", ""));
        cmd = cmd.AddArgs(Release.ToArgs("--release", ""));
        cmd = cmd.AddArgs(WarnIfResolved.ToArgs("--warn-if-resolved", ""));
        cmd = cmd.AddBooleanArgs(
            ("--create", Create),
            ("--update", Update),
            ("--extract", Extract),
            ("--list", List),
            ("--describe-module", DescribeModule),
            ("--no-manifest", NoManifest),
            ("--no-compress", NoCompress),
            ("--normalize", Normalize),
            ("--do-not-resolve-by-default", DoNotResolveByDefault),
            ("-verbose", Verbose),
            ("--version", Version),
            ("--help", Help)
        );
        // The unmodelled arguments are placed after all the options, as the JDK tools expect.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() =>
        JdkCommandLineExtensions.GetExecutableName(JdkTool.Jar, ExecutablePath).GetShortName("Create an archive for classes and resources, and manipulate or restore individual classes or resources from an archive.", ShortName);
}

/// <summary>
/// Generate HTML pages of API documentation from Java source files.
/// <p>
/// The <c>javadoc</c> command parses the declarations and the documentation comments in a set of Java source files and produces a set of HTML pages that describe the public and protected classes, the nested classes, the interfaces, the constructors, the methods and the fields.
/// </p>
/// <p>
/// The package names, the source files and the <c>@argument</c> files come from <paramref name="Args"/> and are placed after all the options.
/// </p>
/// <br/><a href="https://docs.oracle.com/en/java/javase/11/tools/javadoc.html">JDK tool</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the options, so the main class, the source files, the application arguments or the unmodelled options can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Links">Creates the links to the documentation at the given URLs.</param>
/// <param name="SubPackages">The subpackages to load recursively.</param>
/// <param name="Exclude">The packages to exclude.</param>
/// <param name="Module">The modules to document.</param>
/// <param name="AddModules">The root modules to resolve in addition to the initial module, for example <c>java.sql</c> or <c>ALL-MODULE-PATH</c>.</param>
/// <param name="LimitModules">Limits the universe of the observable modules to those that are reachable from the specified modules plus the main module.</param>
/// <param name="PatchModule">Overrides or augments a module with classes and resources in JAR files or directories, in the format <c>module=file</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Destination">The destination directory for the output files.</param>
/// <param name="ClassPath">A semicolon separated list of directories, JAR archives and ZIP archives to search for class files.</param>
/// <param name="SourcePath">A semicolon separated list of directories to search for source files.</param>
/// <param name="BootClassPath">Overrides the location of the platform class files used for the non-modular releases.</param>
/// <param name="Release">Compiles or documents for the specified release of the Java platform.</param>
/// <param name="SourceVersion">Provides the source compatibility with the specified release.</param>
/// <param name="Encoding">The character encoding of the source files.</param>
/// <param name="DocEncoding">The character encoding of the output.</param>
/// <param name="Charset">The charset for the cross-platform viewing of the generated documentation.</param>
/// <param name="Doclet">Generates the output via the alternate doclet.</param>
/// <param name="DocletPath">The locations where to find the doclet class files.</param>
/// <param name="WindowTitle">The browser window title of the documentation.</param>
/// <param name="DocTitle">The title of the overview page.</param>
/// <param name="Header">The header text of each page.</param>
/// <param name="Footer">The footer text of each page.</param>
/// <param name="Top">The top text of each page.</param>
/// <param name="Bottom">The bottom text of each page.</param>
/// <param name="Locale">The locale to be used, for example <c>en_US</c>.</param>
/// <param name="Author">Includes the <c>@author</c> paragraphs.</param>
/// <param name="DocVersion">Includes the <c>@version</c> paragraphs.</param>
/// <param name="Since">Includes the <c>@since</c> paragraphs.</param>
/// <param name="Use">Creates the class and package usage pages.</param>
/// <param name="NoComment">Suppresses the description and the tags, and generates only the declarations.</param>
/// <param name="NoIndex">Does not generate the index.</param>
/// <param name="NoNavBar">Does not generate the navigation bar.</param>
/// <param name="NoHelp">Does not generate the help link.</param>
/// <param name="NoTree">Does not generate the class hierarchy.</param>
/// <param name="NoTimestamp">Does not include the hidden time stamp.</param>
/// <param name="NoDeprecated">Does not include the <c>@deprecated</c> information.</param>
/// <param name="NoDeprecatedList">Does not generate the deprecated list.</param>
/// <param name="NoSince">Does not include the <c>@since</c> information.</param>
/// <param name="NoQualifier">Excludes the given colon separated list of qualifiers from the output.</param>
/// <param name="SplitIndex">Splits the index into one file per letter.</param>
/// <param name="LinkOffline">Creates the links to the documentation at the URL given by <paramref name="LinkOffline"/> by using the package list at <paramref name="LinkOfflineCatalog"/>. Both values are passed together and are ignored when the URL is empty.</param>
/// <param name="LinkOfflineCatalog">The location of the package list used by <c>-linkoffline</c>.</param>
/// <param name="Overview">The HTML file to read the overview documentation from.</param>
/// <param name="ShowMembers">Which members are documented: <c>public</c>, <c>protected</c>, <c>package</c> or <c>private</c>.</param>
/// <param name="ShowTypes">Which types are documented: <c>public</c>, <c>protected</c>, <c>package</c> or <c>private</c>.</param>
/// <param name="ShowPackages">Which packages are documented: <c>exported</c> or <c>all</c>.</param>
/// <param name="ShowModuleContents">The documentation granularity of the module declarations: <c>api</c> or <c>all</c>.</param>
/// <param name="ExpandRequires">How the set of documented modules is expanded: <c>transitive</c> or <c>all</c>.</param>
/// <param name="ModulePath">A semicolon separated list of directories, each of them is a directory of modules.</param>
/// <param name="ModuleSourcePath">The location of the input source files for several modules.</param>
/// <param name="UpgradeModulePath">A semicolon separated list of directories of modules that replace the upgradeable modules in the runtime image.</param>
/// <param name="System">Overrides the location of the system modules used for the modular releases.</param>
/// <param name="DocFilesSubDirs">Recursively copies the doc-file subdirectories.</param>
/// <param name="ExcludeDocFilesSubDirs">The colon separated names of the doc-files subdirectories to exclude.</param>
/// <param name="NoFrames">Disables the frames in the generated output.</param>
/// <param name="Frames">Enables the frames in the generated output.</param>
/// <param name="LinkSource">Generates the source in HTML.</param>
/// <param name="Keywords">Includes the HTML meta tags with the package, class and member information.</param>
/// <param name="BreakIterator">Computes the first sentence with <c>BreakIterator</c>.</param>
/// <param name="SourceTab">The number of spaces each tab takes up in the source.</param>
/// <param name="Quiet">Does not display the status messages.</param>
/// <param name="Verbose">Prints additional information about what the tool is doing.</param>
/// <param name="EnablePreview">Allows the code to depend on the preview features of this release.</param>
/// <param name="Version">Prints the product version and exits.</param>
/// <param name="Help">Prints the help message and exits.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record Javadoc(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Links,
    IEnumerable<string> SubPackages,
    IEnumerable<string> Exclude,
    IEnumerable<string> Module,
    IEnumerable<string> AddModules,
    IEnumerable<string> LimitModules,
    IEnumerable<string> PatchModule,
    string Destination = "",
    string ClassPath = "",
    string SourcePath = "",
    string BootClassPath = "",
    string Release = "",
    string SourceVersion = "",
    string Encoding = "",
    string DocEncoding = "",
    string Charset = "",
    string Doclet = "",
    string DocletPath = "",
    string WindowTitle = "",
    string DocTitle = "",
    string Header = "",
    string Footer = "",
    string Top = "",
    string Bottom = "",
    string Locale = "",
    bool? Author = null,
    bool? DocVersion = null,
    bool? Since = null,
    bool? Use = null,
    bool? NoComment = null,
    bool? NoIndex = null,
    bool? NoNavBar = null,
    bool? NoHelp = null,
    bool? NoTree = null,
    bool? NoTimestamp = null,
    bool? NoDeprecated = null,
    bool? NoDeprecatedList = null,
    bool? NoSince = null,
    string NoQualifier = "",
    bool? SplitIndex = null,
    string LinkOffline = "",
    string LinkOfflineCatalog = "",
    string Overview = "",
    string ShowMembers = "",
    string ShowTypes = "",
    string ShowPackages = "",
    string ShowModuleContents = "",
    string ExpandRequires = "",
    string ModulePath = "",
    string ModuleSourcePath = "",
    string UpgradeModulePath = "",
    string System = "",
    bool? DocFilesSubDirs = null,
    string ExcludeDocFilesSubDirs = "",
    bool? NoFrames = null,
    bool? Frames = null,
    bool? LinkSource = null,
    bool? Keywords = null,
    bool? BreakIterator = null,
    string SourceTab = "",
    bool? Quiet = null,
    bool? Verbose = null,
    bool? EnablePreview = null,
    bool? Version = null,
    bool? Help = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public Javadoc(params string[] args)
        : this(args, [], [], [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public Javadoc()
        : this([], [], [], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(JdkTool.Javadoc, ExecutablePath);
        cmd = cmd.AddArgs(Links.ToArgs("-link", ""));
        cmd = cmd.AddArgs(SubPackages.ToArgs("-subpackages", ":"));
        cmd = cmd.AddArgs(Exclude.ToArgs("-exclude", ":"));
        cmd = cmd.AddArgs(Module.ToArgs("--module", ","));
        cmd = cmd.AddArgs(AddModules.ToArgs("--add-modules", ""));
        cmd = cmd.AddArgs(LimitModules.ToArgs("--limit-modules", ""));
        cmd = cmd.AddArgs(PatchModule.ToArgs("--patch-module", ""));
        cmd = cmd.AddArgs(Destination.ToArgs("-d", ""));
        cmd = cmd.AddArgs(ClassPath.ToArgs("--class-path", ""));
        cmd = cmd.AddArgs(SourcePath.ToArgs("--source-path", ""));
        cmd = cmd.AddArgs(BootClassPath.ToArgs("-bootclasspath", ""));
        cmd = cmd.AddArgs(Release.ToArgs("--release", ""));
        cmd = cmd.AddArgs(SourceVersion.ToArgs("-source", ""));
        cmd = cmd.AddArgs(Encoding.ToArgs("-encoding", ""));
        cmd = cmd.AddArgs(DocEncoding.ToArgs("-docencoding", ""));
        cmd = cmd.AddArgs(Charset.ToArgs("-charset", ""));
        cmd = cmd.AddArgs(Doclet.ToArgs("-doclet", ""));
        cmd = cmd.AddArgs(DocletPath.ToArgs("-docletpath", ""));
        cmd = cmd.AddArgs(WindowTitle.ToArgs("-windowtitle", ""));
        cmd = cmd.AddArgs(DocTitle.ToArgs("-doctitle", ""));
        cmd = cmd.AddArgs(Header.ToArgs("-header", ""));
        cmd = cmd.AddArgs(Footer.ToArgs("-footer", ""));
        cmd = cmd.AddArgs(Top.ToArgs("-top", ""));
        cmd = cmd.AddArgs(Bottom.ToArgs("-bottom", ""));
        cmd = cmd.AddArgs(Locale.ToArgs("-locale", ""));
        cmd = cmd.AddArgs(NoQualifier.ToArgs("-noqualifier", ""));
        cmd = cmd.AddArgs(Overview.ToArgs("-overview", ""));
        cmd = cmd.AddArgs(ShowMembers.ToArgs("--show-members", ""));
        cmd = cmd.AddArgs(ShowTypes.ToArgs("--show-types", ""));
        cmd = cmd.AddArgs(ShowPackages.ToArgs("--show-packages", ""));
        cmd = cmd.AddArgs(ShowModuleContents.ToArgs("--show-module-contents", ""));
        cmd = cmd.AddArgs(ExpandRequires.ToArgs("--expand-requires", ""));
        cmd = cmd.AddArgs(ModulePath.ToArgs("--module-path", ""));
        cmd = cmd.AddArgs(ModuleSourcePath.ToArgs("--module-source-path", ""));
        cmd = cmd.AddArgs(UpgradeModulePath.ToArgs("--upgrade-module-path", ""));
        cmd = cmd.AddArgs(System.ToArgs("--system", ""));
        cmd = cmd.AddArgs(ExcludeDocFilesSubDirs.ToArgs("-excludedocfilessubdir", ""));
        cmd = cmd.AddArgs(SourceTab.ToArgs("-sourcetab", ""));
        cmd = cmd.AddBooleanArgs(
            ("-author", Author),
            ("-version", DocVersion),
            ("-since", Since),
            ("-use", Use),
            ("-nocomment", NoComment),
            ("-noindex", NoIndex),
            ("-nonavbar", NoNavBar),
            ("-nohelp", NoHelp),
            ("-notree", NoTree),
            ("-notimestamp", NoTimestamp),
            ("-nodeprecated", NoDeprecated),
            ("-nodeprecatedlist", NoDeprecatedList),
            ("-nosince", NoSince),
            ("-splitindex", SplitIndex),
            ("-docfilessubdirs", DocFilesSubDirs),
            ("--no-frames", NoFrames),
            ("--frames", Frames),
            ("-linksource", LinkSource),
            ("-keywords", Keywords),
            ("-breakiterator", BreakIterator),
            ("-quiet", Quiet),
            ("-verbose", Verbose),
            ("--enable-preview", EnablePreview),
            ("--version", Version),
            ("--help", Help)
        );
        cmd = !string.IsNullOrWhiteSpace(LinkOffline) ? cmd.AddNotEmptyArgs("-linkoffline", LinkOffline, LinkOfflineCatalog) : cmd;
        // The unmodelled arguments are placed after all the options, as the JDK tools expect.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() =>
        JdkCommandLineExtensions.GetExecutableName(JdkTool.Javadoc, ExecutablePath).GetShortName("Generate HTML pages of API documentation from Java source files.", ShortName);
}

/// <summary>
/// Evaluate Java code snippets interactively.
/// <p>
/// The <c>jshell</c> tool provides an interactive Read-Evaluate-Print Loop for evaluating declarations, statements and expressions written in the Java programming language.
/// </p>
/// <p>
/// The files to load come from <paramref name="Args"/> and are placed after all the options.
/// </p>
/// <br/><a href="https://docs.oracle.com/en/java/javase/11/tools/jshell.html">JDK tool</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the options, so the main class, the source files, the application arguments or the unmodelled options can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="AddModules">The root modules to resolve in addition to the initial module, for example <c>java.sql</c> or <c>ALL-MODULE-PATH</c>.</param>
/// <param name="JvmFlags">A flag to pass directly to the runtime system. Each value is passed as its own <c>-Jflag</c> argument.</param>
/// <param name="RemoteFlags">A flag to pass to the remote runtime system. Each value is passed as its own <c>-Rflag</c> argument.</param>
/// <param name="CompilerFlags">A flag to pass to the compiler. Each value is passed as its own <c>-Cflag</c> argument.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ClassPath">A semicolon separated list of directories, JAR archives and ZIP archives to search for class files.</param>
/// <param name="ModulePath">A semicolon separated list of directories, each of them is a directory of modules.</param>
/// <param name="Startup">The file with the startup definitions that replaces the default ones.</param>
/// <param name="NoStartup">Does not run the startup definitions.</param>
/// <param name="Feedback">The initial feedback mode: <c>silent</c>, <c>concise</c>, <c>normal</c>, <c>verbose</c> or a user-defined mode.</param>
/// <param name="Quiet">Uses the concise feedback mode.</param>
/// <param name="Silent">Uses the silent feedback mode.</param>
/// <param name="VerboseFeedback">Uses the verbose feedback mode.</param>
/// <param name="EnablePreview">Allows the code to depend on the preview features of this release.</param>
/// <param name="ShowVersion">Prints the version information and continues.</param>
/// <param name="Version">Prints the product version and exits.</param>
/// <param name="Help">Prints the help message and exits.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record Jshell(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> AddModules,
    IEnumerable<string> JvmFlags,
    IEnumerable<string> RemoteFlags,
    IEnumerable<string> CompilerFlags,
    string ClassPath = "",
    string ModulePath = "",
    string Startup = "",
    bool? NoStartup = null,
    string Feedback = "",
    bool? Quiet = null,
    bool? Silent = null,
    bool? VerboseFeedback = null,
    bool? EnablePreview = null,
    bool? ShowVersion = null,
    bool? Version = null,
    bool? Help = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public Jshell(params string[] args)
        : this(args, [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public Jshell()
        : this([], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(JdkTool.Jshell, ExecutablePath);
        cmd = cmd.AddPrefixedValues("-J", JvmFlags);
        cmd = cmd.AddPrefixedValues("-R", RemoteFlags);
        cmd = cmd.AddPrefixedValues("-C", CompilerFlags);
        cmd = cmd.AddArgs(AddModules.ToArgs("--add-modules", ""));
        cmd = cmd.AddArgs(ClassPath.ToArgs("--class-path", ""));
        cmd = cmd.AddArgs(ModulePath.ToArgs("--module-path", ""));
        cmd = cmd.AddArgs(Startup.ToArgs("--startup", ""));
        cmd = cmd.AddArgs(Feedback.ToArgs("--feedback", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-startup", NoStartup),
            ("--quiet", Quiet),
            ("-s", Silent),
            ("-v", VerboseFeedback),
            ("--enable-preview", EnablePreview),
            ("--show-version", ShowVersion),
            ("--version", Version),
            ("--help", Help)
        );
        // The unmodelled arguments are placed after all the options, as the JDK tools expect.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() =>
        JdkCommandLineExtensions.GetExecutableName(JdkTool.Jshell, ExecutablePath).GetShortName("Evaluate Java code snippets interactively.", ShortName);
}
