# CSharp Interactive

[![NuGet dotnet-csi](https://img.shields.io/nuget/v/dotnet-csi)](https://www.nuget.org/packages/dotnet-csi)
[![License MIT](https://img.shields.io/github/license/devteam/csharp-interactive)](LICENSE)
[![GitHub build](https://github.com/DevTeam/csharp-interactive/actions/workflows/main.yml/badge.svg)](https://github.com/DevTeam/csharp-interactive/actions/workflows/main.yml)

CSharp Interactive automates .NET builds in C#. Write a console build project, run a `.csx` script, or try commands in an interactive REPL. The Host API covers tasks such as building and testing .NET projects, restoring NuGet packages, and running external commands or Docker containers.

## Quick start

Install the script runner with a supported [.NET SDK](#compatibility).

```sh
dotnet tool install --global dotnet-csi
```

Save this as `hello.csx`.

```csharp
System.Console.WriteLine($"Hello, {Args[0]}!");
```

Run the script with an argument.

```sh
dotnet csi hello.csx World
```

The script prints `Hello, World!`.

<details>
<summary>Watch a demo</summary>

![CSharp Interactive demo](docs/CSharpInteractive.gif)

</details>

## Operating modes

### Build project

A build project is a console application you can add to your solution and debug in your IDE. The `build` template creates `Program.cs` with a Release build step and `Program.csx` that loads the same code.

Run these commands from the directory that contains your solution.

```sh
dotnet new install CSharpInteractive.Templates
dotnet new build -o ./Build --version 1.2.3
dotnet run --project ./Build
```

The `--version` option sets the minimum version of the CSharpInteractive library in the generated project.

With `dotnet-csi` installed, run the same build as a script.

```sh
dotnet csi ./Build/Program.csx
```

To use the Host API in an existing console project, add the library from that project's directory.

```sh
dotnet add package CSharpInteractive
```

### C# script

Pass a `.csx` file or a directory containing a single `.csx` file. Arguments following the script path are available through `Args`. Reference NuGet packages with `#r "nuget: PackageName, 1.2.3"` and load other scripts with `#load "other.csx"`.

<details>
<summary>Command-line options</summary>

```text
dotnet csi [options] [--] [script] [script arguments]
```

`--` ends option parsing. `@file` reads options from a response file.

| Option | Description | Aliases |
|---|---|---|
| `--help` | Show command-line help. | `/?`, `-h`, `/h`, `/help` |
| `--version` | Show the tool version. | `/version` |
| `--source <source>` | Use a NuGet source URL or UNC path. | `-s`, `/s`, `/source` |
| `--report <file>` | Write a machine-readable JSON report of the run to the file. | `/report` |
| `--log <file>` | Write the full plain-text log of the run, including trace messages, to the file. | `/log` |
| `--property <key=value>` | Set a property exposed through `Props`. | `-p`, `/p`, `/property` |
| `--property:<key=value>` | Set properties in MSBuild style, for example `-p:key1=val1;key2=val2`. | `-p:`, `/p:`, `/property:` |

</details>

### Interactive REPL

Run `dotnet csi` without a script path to evaluate C# statements interactively.

`#help` shows the available REPL commands and key bindings. `#reset` discards the variables and types that the previous submissions defined, so the next ones start from a clean state; a script file can use it too, for example to reuse a name. `#vars` lists the variables and properties of the current session, `#refs` lists the references added with `#r`, and `#time On` prints the time of every submission.

An interactive session keeps its command history between runs, so the Up and Down arrows walk through the submissions of previous sessions as well. The history is stored in `%LOCALAPPDATA%\dotnet-csi\history.txt` on Windows and `~/.local/share/dotnet-csi/history.txt` elsewhere; a redirected input is read as plain text and leaves no history.

## Output

The host writes its own messages and the output of child processes to `stdOut` and `stdErr` through one serialized channel, so a line from a child process never splits a line of the host or a TeamCity service message.

### Command output in a result

A result of a command line keeps the output of the process in `Output`, so a command that is run for its result alone does not need a handler to read what it has printed:

```csharp
var result = new CommandLine("git", "status", "--short").Run();
if (result.ExitCode != 0)
{
    Error(string.Join(Environment.NewLine, result.Output.StdErr));
}
```

The same `Output` is available on a build result. It keeps the end of each stream, at most 1000 lines, and counts the lines it has dropped in `DroppedStdOutLines` and `DroppedStdErrLines`, so a long build does not grow the memory of the host and a cut output is never mistaken for a short one. A line reaches the result even when a handler marks it as handled. The output is not a part of the report of `--report`: a child process can print a token or a password.

### Build log annotations

Under GitHub Actions and Azure DevOps an error or a warning that belongs to a file is also written as a command of the build log, so the service shows it next to the source of a pull request instead of only in the log:

| Service | Written line |
|---|---|
| GitHub Actions (`GITHUB_ACTIONS=true`) | `::error file=a.cs,line=1,col=5,title=CS0103::text` |
| Azure DevOps (`TF_BUILD`) | `##vso[task.logissue type=error;sourcepath=a.cs;linenumber=1;columnnumber=5;code=CS0103;]text` |

A warning uses `warning` instead of `error`. The file, the line, the column and the code come from a build message of a child process or from a diagnostic of the compiler, so nothing is parsed back from the text. A message without a file, the output of a child process and every other line keep their usual place in the log, and the exit code does not change. TeamCity, GitLab and a local run are not affected.

### Summary

A script that runs to its end prints a summary: the failed and ignored tests, the messages that were not shown before, the warnings and errors, the time of the commands and the verdict of the run. The time profile shows which command has taken the run:

```text
Summary:
  dotnet test MyLib.Tests.csproj failed
  2 Warnings
  Time profile (3 commands, 0:00:09,790 of 0:00:09,843):
  dotnet build MyLib.csproj       0:00:04,120   42%
  dotnet test MyLib.Tests.csproj  0:00:03,980   41%  failed
  dotnet pack                     0:00:01,690   17%
Time Elapsed 0:00:09,843
Running FAILED.
```

A command that has run more than once is one row with the sum of its times and the number of the runs, so the profile answers which work has taken the run, not in what order it has happened. The share is the part of the time of the commands, not of the run: the host also compiles the script, so the two totals in the header differ and both are shown. Only the eight most expensive commands are listed, and the rest is one row with their sum. A long command name is cut, and a command that failed, was canceled or failed to start is marked at the end of its row. An interactive session prints the time of every submission as it finishes instead, and shows no summary.

### Full log file

Pass `--log <file>` to write the full plain-text log of a run to a file, including the output of the host, the script and its child processes, and the trace messages that the console hides at the current verbosity level. The log is written as the run goes, so an interrupted run keeps the part it has produced; it has no ANSI color sequences and works on a terminal or in a redirected stream. A failure to write the file never fails the run.

### Run report

Pass `--report <file>` to get the result of a run as JSON instead of parsing the console output. The report is written for a successful run, a failed run and a run stopped by `Ctrl-C` or `Environment.Exit`, and the outcome in it is the same as the exit code of the tool:

```json
{
  "SchemaVersion": 1,
  "Tool": { "Name": "dotnet-csi", "Version": "1.2.4", "Runtime": ".NET 11.0.0" },
  "Run": { "Success": false, "ExitCode": 1, "Verdict": "Running FAILED.", "ElapsedMilliseconds": 1234 },
  "Counts": { "Commands": 1, "Errors": 1, "Warnings": 0, "Tests": 2, "FailedTests": 1, "IgnoredTests": 0, "PassedTests": 1 },
  "Commands": [
    {
      "ShortName": "dotnet build",
      "ExecutablePath": "dotnet",
      "WorkingDirectory": "/repo",
      "Args": ["build"],
      "State": "Finished",
      "ExitCode": 0,
      "ElapsedMilliseconds": 1234,
      "Errors": [{ "State": "BuildProblem", "Text": "...", "Code": "CS1002", "File": "a.cs", "LineNumber": 1 }],
      "Warnings": [],
      "Tests": [{ "State": "Failed", "SuiteName": "Suite", "Name": "Test", "Message": "..." }]
    }
  ],
  "Messages": [{ "Type": "Error", "Text": "...", "Shown": true }]
}
```

`Run.Success` is `null` for a run that was stopped before its outcome was known. The tests are the distinct tests of every build, so a test reported twice counts once by its worst state — the same rule the console summary uses. The environment variables of a child process are not part of the report, because they may hold a secret. A missing parent directory of the report file is created.

### Colors

The host colorizes its output on a terminal and follows the usual environment conventions for CI:

| Variable | Effect |
|---|---|
| `NO_COLOR` | Set to a non-empty value to disable any color, including the ANSI escape sequences. |
| `FORCE_COLOR` | Set to a non-empty value to write the ANSI escape sequences into a redirected stream, which is what a CI log viewer needs. |
| `TERM=dumb` | A terminal without attributes: no ANSI escape sequences are written. |

A redirected stream is never colorized unless `FORCE_COLOR` is set, and the console color of the host is not changed for such a stream. When `FORCE_COLOR` is set, the codes of a redirected stream are the same as on a terminal.

### Encoding of a child process output

By default the output of a child process is decoded automatically: a valid UTF-8 sequence is decoded as UTF-8, and the rest uses the OEM code page of the current culture. Set `CSI_CHILD_OUTPUT_ENCODING` to select the decoding explicitly:

| Value | Encoding |
|---|---|
| `utf-8`, `utf8` | UTF-8 without a byte order mark. |
| `oem`, `console` | The OEM code page of the current culture, for example 866. |
| `ansi` | The ANSI code page of the current culture, for example 1251. |
| A number, for example `1251` | That code page. |

An unknown value is ignored and traced, so the automatic detection is used. The automatic detection is a heuristic: text that is a valid UTF-8 sequence is decoded as UTF-8, so a code page that produces such a sequence would be read as UTF-8. Set the variable when a child process is known to write a specific encoding.

## NuGet packages

| Package | Use it to | Install |
|---|---|---|
| [dotnet-csi](https://www.nuget.org/packages/dotnet-csi) | Run scripts and open the REPL. | `dotnet tool install --global dotnet-csi` |
| [CSharpInteractive](https://www.nuget.org/packages/CSharpInteractive) | Write a console build project with the Host API. | `dotnet add package CSharpInteractive` |
| [CSharpInteractive.Templates](https://www.nuget.org/packages/CSharpInteractive.Templates) | Scaffold a build project with both a console and a script entry point. | `dotnet new install CSharpInteractive.Templates` |

## Compatibility

### Using the packages

| Component | .NET requirements |
|---|---|
| `dotnet-csi` | The stable tool ships builds for .NET 8, 9, and 10. Use a .NET SDK to install it and the runtime matching the installed tool. Select a specific build during installation with `--framework`, for example `--framework net8.0`. |
| `CSharpInteractive` | The stable library targets .NET 8, 9, and 10. The 1.2.4-beta02 package also targets .NET 11. |
| `CSharpInteractive.Templates` | The stable template generates a .NET 10 project by default. The 1.2.4-beta02 template defaults to .NET 11. Use the SDK for the project's target framework. |

### Building CSharp Interactive from source

Use the .NET 11 SDK selected in [global.json](global.json). The repository builds the tool and library for .NET 8, 9, 10, and 11. The full build and compatibility checks use all four versions on Windows, Linux, and macOS. See the [GitHub Actions workflow](.github/workflows/main.yml).

## Regenerate the typed CLI wrappers

From the repository root, run `dotnet run --project ./Build/HostApi -- generate` with the repository's .NET SDK. Commit the regenerated `.cs` files with their template or example changes. If you edit a usage scenario, run `dotnet run --project ./Build -- readme` first to refresh the [example snippets](CSharpInteractive.Tests/UsageScenarios/Comments) used by the templates.

Run `dotnet run --project ./Build/HostApi -- check` to compare the generated files without updating them. CI runs this target before building the project.

## Build and release targets

Run `dotnet run --project ./Build -- check` to package the projects, run tests and check compatibility. Run `pack`, `test` or `compatibility` separately when needed. Pass build properties before the target, for example `dotnet run --project ./Build -- -p:integrationTests=false test`.

The release workflow calls `dotnet run --project ./Build/Release -- <target>` to resolve the release tag, stage and validate artifacts, and publish them. Run the command with `--help` to list the release targets.

## Usage examples

- [Sample library build](Samples/MySampleLib)
- [CSharp Interactive build project](Build)
- [Pure.DI build project](https://github.com/DevTeam/Pure.DI/tree/master/build)
- [Immutype build project](https://github.com/DevTeam/Immutype/tree/master/Build)
- [Comparison with Cake and Nuke](https://github.com/DevTeam/ci-cd)

## API

- Output, logging and tracing
  - [Writing a line to a build log](#writing-a-line-to-a-build-log)
  - [Writing a line highlighted with "Header" color to a build log](#writing-a-line-highlighted-with-"header"-color-to-a-build-log)
  - [Writing an empty line to a build log](#writing-an-empty-line-to-a-build-log)
  - [Registering errors in the build log](#registering-errors-in-the-build-log)
  - [Registering warnings in the build log](#registering-warnings-in-the-build-log)
  - [Registering a summary in the build log](#registering-a-summary-in-the-build-log)
  - [Registering information in the build log](#registering-information-in-the-build-log)
  - [Registering trace information in the build log](#registering-trace-information-in-the-build-log)
- Arguments and parameters
  - [Command line arguments](#command-line-arguments)
  - [Using properties](#using-properties)
- Microsoft DI
  - [Using the Host property](#using-the-host-property)
  - [Getting services](#getting-services)
  - [Using service collections](#using-service-collections)
- NuGet
  - [Restoring a NuGet package of newest version](#restoring-a-nuget-package-of-newest-version)
  - [Restoring a NuGet package by a version range for the specified .NET and path](#restoring-a-nuget-package-by-a-version-range-for-the-specified-.net-and-path)
- Command Line
  - [Building custom command lines](#building-custom-command-lines)
  - [Running a command line](#running-a-command-line)
  - [Running a command line asynchronously](#running-a-command-line-asynchronously)
  - [Running and analyzing an output](#running-and-analyzing-an-output)
  - [Reading the output of a command line from its result](#reading-the-output-of-a-command-line-from-its-result)
  - [Running asynchronously in parallel](#running-asynchronously-in-parallel)
  - [Cancellation of asynchronous run](#cancellation-of-asynchronous-run)
  - [Running with timeout](#running-with-timeout)
- Docker CLI
  - [Building a project in a docker container](#building-a-project-in-a-docker-container)
  - [Running in docker](#running-in-docker)
  - [Building an image](#building-an-image)
  - [Managing a container](#managing-a-container)
  - [Running a compose project](#running-a-compose-project)
- .NET CLI
  - [Adding a NuGet package](#adding-a-nuget-package)
  - [Adding a NuGet source](#adding-a-nuget-source)
  - [Adding a project reference](#adding-a-project-reference)
  - [Adding project-to-project (P2P) references](#adding-project-to-project-(p2p)-references)
  - [Adding projects to the solution file](#adding-projects-to-the-solution-file)
  - [Building a project](#building-a-project)
  - [Building a project using MSBuild](#building-a-project-using-msbuild)
  - [Cleaning a project](#cleaning-a-project)
  - [Clearing the specified NuGet cache type](#clearing-the-specified-nuget-cache-type)
  - [Creating a new project, configuration file, or solution based on the specified template](#creating-a-new-project,-configuration-file,-or-solution-based-on-the-specified-template)
  - [Deleting a NuGet package to the server](#deleting-a-nuget-package-to-the-server)
  - [Disabling a NuGet source](#disabling-a-nuget-source)
  - [Displaing template package metadata](#displaing-template-package-metadata)
  - [Enabling a NuGet source](#enabling-a-nuget-source)
  - [Enabling or disabling workload-set update mode](#enabling-or-disabling-workload-set-update-mode)
  - [Executing a dotnet application](#executing-a-dotnet-application)
  - [Fixing (non code style) analyzer issues](#fixing-(non-code-style)-analyzer-issues)
  - [Fixing code style issues](#fixing-code-style-issues)
  - [Formatting a code](#formatting-a-code)
  - [Getting a value of a specified NuGet configuration setting](#getting-a-value-of-a-specified-nuget-configuration-setting)
  - [Installing a template package](#installing-a-template-package)
  - [Installing optional workloads](#installing-optional-workloads)
  - [Installing the .NET local tools that are in scope for the current directory](#installing-the-.net-local-tools-that-are-in-scope-for-the-current-directory)
  - [Installing the specified .NET tool](#installing-the-specified-.net-tool)
  - [Installing workloads needed for a project or a solution](#installing-workloads-needed-for-a-project-or-a-solution)
  - [Invoking a local tool](#invoking-a-local-tool)
  - [Packing a code into a NuGet package](#packing-a-code-into-a-nuget-package)
  - [Printing a dependency graph for NuGet package](#printing-a-dependency-graph-for-nuget-package)
  - [Printing all .NET tools of the specified type currently installed](#printing-all-.net-tools-of-the-specified-type-currently-installed)
  - [Printing all configured NuGet sources](#printing-all-configured-nuget-sources)
  - [Printing all projects in a solution file](#printing-all-projects-in-a-solution-file)
  - [Printing available templates to be run using dotnet new](#printing-available-templates-to-be-run-using-dotnet-new)
  - [Printing installed workloads](#printing-installed-workloads)
  - [Printing nuget configuration files currently being applied to a directory](#printing-nuget-configuration-files-currently-being-applied-to-a-directory)
  - [Printing NuGet packages for a project](#printing-nuget-packages-for-a-project)
  - [Printing project references for a project](#printing-project-references-for-a-project)
  - [Printing the latest available version of the .NET SDK and .NET Runtime, for each feature band](#printing-the-latest-available-version-of-the-.net-sdk-and-.net-runtime,-for-each-feature-band)
  - [Printing the location of the specified NuGet cache type](#printing-the-location-of-the-specified-nuget-cache-type)
  - [Publishing an application and its dependencies to a folder for deployment to a hosting system](#publishing-an-application-and-its-dependencies-to-a-folder-for-deployment-to-a-hosting-system)
  - [Pushing a NuGet package to the server](#pushing-a-nuget-package-to-the-server)
  - [Removing a NuGet package](#removing-a-nuget-package)
  - [Removing a project or multiple projects from the solution file](#removing-a-project-or-multiple-projects-from-the-solution-file)
  - [Removing an existing source from your NuGet configuration files](#removing-an-existing-source-from-your-nuget-configuration-files)
  - [Repairing workloads installations](#repairing-workloads-installations)
  - [Restoring the dependencies and tools of a project](#restoring-the-dependencies-and-tools-of-a-project)
  - [Running a .NET application](#running-a-.net-application)
  - [Running a custom .NET command](#running-a-custom-.net-command)
  - [Running source code without any explicit compile or launch commands](#running-source-code-without-any-explicit-compile-or-launch-commands)
  - [Running tests from the specified assemblies](#running-tests-from-the-specified-assemblies)
  - [Searching all .NET tools that are published to NuGet](#searching-all-.net-tools-that-are-published-to-nuget)
  - [Searching for a NuGet package](#searching-for-a-nuget-package)
  - [Searching for optional workloads](#searching-for-optional-workloads)
  - [Searching for the templates](#searching-for-the-templates)
  - [Setting the value of a specified NuGet configuration setting](#setting-the-value-of-a-specified-nuget-configuration-setting)
  - [Signing with certificate](#signing-with-certificate)
  - [Storing the specified assemblies in the runtime package store.](#storing-the-specified-assemblies-in-the-runtime-package-store.)
  - [Testing a project using the MSBuild VSTest target](#testing-a-project-using-the-msbuild-vstest-target)
  - [Testing from the specified project](#testing-from-the-specified-project)
  - [Uninstalling a specified workload](#uninstalling-a-specified-workload)
  - [Uninstalling a template package](#uninstalling-a-template-package)
  - [Uninstalling the specified .NET tool](#uninstalling-the-specified-.net-tool)
  - [Unsetting the value of a specified NuGet configuration setting](#unsetting-the-value-of-a-specified-nuget-configuration-setting)
  - [Updating a NuGet source](#updating-a-nuget-source)
  - [Updating installed template packages](#updating-installed-template-packages)
  - [Updating installed workloads](#updating-installed-workloads)
  - [Updating the specified .NET tool](#updating-the-specified-.net-tool)
  - [Working with development certificates](#working-with-development-certificates)
  - [Running C# script](#running-c#-script)
  - [Shutting down build servers](#shutting-down-build-servers)
- Git CLI
  - [Committing the changes](#committing-the-changes)
  - [Getting the version and running a custom command](#getting-the-version-and-running-a-custom-command)
- GitHub CLI
  - [Checking the GitHub CLI state and requesting the API](#checking-the-github-cli-state-and-requesting-the-api)
- Unity CLI
  - [Building and testing a Unity project](#building-and-testing-a-unity-project)
- Java CLI
  - [Compiling, packaging and running a Java application](#compiling,-packaging-and-running-a-java-application)
- Maven CLI
  - [Running a Maven build](#running-a-maven-build)
- Python CLI
  - [Running the Python interpreter and managing the Python packages with pip](#running-the-python-interpreter-and-managing-the-python-packages-with-pip)
- CMake CLI
  - [Configuring, building, testing and packaging a project](#configuring,-building,-testing-and-packaging-a-project)
- PowerShell CLI
  - [Running the PowerShell script, the command text and the custom commands](#running-the-powershell-script,-the-command-text-and-the-custom-commands)
- Cake CLI
  - [Running the Cake build script with the targets and the script arguments](#running-the-cake-build-script-with-the-targets-and-the-script-arguments)
- Paket CLI
  - [Creating the dependency file and checking the installed Paket version](#creating-the-dependency-file-and-checking-the-installed-paket-version)
- Node.js CLI
  - [Running the Node.js runtime and managing the packages with npm](#running-the-node.js-runtime-and-managing-the-packages-with-npm)
- Go CLI
  - [Printing the Go version, the build environment and the module information](#printing-the-go-version,-the-build-environment-and-the-module-information)
- Rust CLI
  - [Printing the Rust toolchain versions and analysing a crate with cargo and rustc](#printing-the-rust-toolchain-versions-and-analysing-a-crate-with-cargo-and-rustc)
- GitLab CLI
  - [Checking the GitLab CLI state and requesting the GitLab API](#checking-the-gitlab-cli-state-and-requesting-the-gitlab-api)
- Jenkins CLI
  - [Running the Jenkins built-in CLI commands](#running-the-jenkins-built-in-cli-commands)
- TeamCity API
  - [TeamCity integration via service messages](#teamcity-integration-via-service-messages)

## Output, logging and tracing

### Writing a line to a build log

``` CSharp
WriteLine("Hello");
```

### Writing a line highlighted with "Header" color to a build log

``` CSharp
WriteLine("Hello", Header);
WriteLine("Hello ".WithColor(Header), "world!");
```

### Writing an empty line to a build log

``` CSharp
WriteLine();
```

### Registering errors in the build log

``` CSharp
Error("Error info");
Error("Error info", "Error identifier");
Error("Error: ".WithColor(), "datails".WithColor(Color.Details));
```

### Registering warnings in the build log

``` CSharp
Warning("Warning info");
Warning("Warning ", "info".WithColor(Color.Details));
```

### Registering a summary in the build log

``` CSharp
Summary("Summary message");
Summary("Summary ", "message".WithColor(Color.Details));
```

### Registering information in the build log

``` CSharp
Info("Some info");
Info("Some ", "info".WithColor(Color.Details));
```

### Registering trace information in the build log

``` CSharp
Trace("Some trace info");
Trace("Some trace ", "info".WithColor(Color.Details));
```

## Arguments and parameters

### Command line arguments
_Args_ have got from the script arguments.
``` CSharp
if (Args.Count > 0)
{
    WriteLine(Args[0]);
}

if (Args.Count > 1)
{
    WriteLine(Args[1]);
}
```

### Using properties

``` CSharp
WriteLine(Props["version"]);
WriteLine(Props.Get("configuration", "Release"));

// Some CI/CDs have integration of these properties.
// For example in TeamCity this property with all changes will be available in the next TeamCity steps.
Props["version"] = "1.1.6";
```

## Microsoft DI

### Using the Host property
[_Host_](TeamCity.CSharpInteractive.HostApi/IHost.cs) is actually the provider of all global properties and methods.
``` CSharp
var packages = Host.GetService<INuGet>();
Host.WriteLine("Hello");
```

### Getting services
This method might be used to get access to different APIs like [INuGet](TeamCity.CSharpInteractive.HostApi/INuGet.cs) or [ICommandLine](TeamCity.CSharpInteractive.HostApi/ICommandLine.cs).
``` CSharp
GetService<INuGet>();

var serviceProvider = GetService<IServiceProvider>();
serviceProvider.GetService(typeof(INuGet));
```
Besides that, it is possible to get an instance of [System.IServiceProvider](https://docs.microsoft.com/en-US/dotnet/api/system.iserviceprovider) to access APIs.
### Using service collections

``` CSharp
public void Run()
{
    var serviceProvider =
        GetService<IServiceCollection>()
            .AddTransient<MyTask>()
            .BuildServiceProvider();

    var myTask = serviceProvider.GetRequiredService<MyTask>();
    var exitCode = myTask.Run();
    exitCode.ShouldBe(0);
}

private class MyTask(ICommandLineRunner runner)
{
    public int? Run() => runner
        .Run(new CommandLine("whoami"))
        .EnsureSuccess()
        .ExitCode;
}

```

## NuGet

### Restoring a NuGet package of newest version

``` CSharp
using HostApi;

IEnumerable<NuGetPackage> packages = GetService<INuGet>()
    .Restore(new NuGetRestoreSettings("IoC.Container").WithVersionRange(VersionRange.All));
```

### Restoring a NuGet package by a version range for the specified .NET and path

``` CSharp
using HostApi;

var packagesPath = Path.Combine(
    Path.GetTempPath(),
    Guid.NewGuid().ToString()[..4]);

var settings = new NuGetRestoreSettings("IoC.Container")
    .WithVersionRange(VersionRange.Parse("[1.3, 1.3.8)"))
    .WithTargetFrameworkMoniker("net5.0")
    .WithPackagesPath(packagesPath);

IEnumerable<NuGetPackage> packages = GetService<INuGet>().Restore(settings);
```

## Command Line

### Building custom command lines

``` CSharp
using HostApi;

// Creates and run a simple command line 
"whoami".AsCommandLine().Run().EnsureSuccess();

// Creates and run a simple command line 
new CommandLine("whoami").Run().EnsureSuccess();

// Creates and run a command line with arguments 
new CommandLine("cmd", "/c", "echo", "Hello").Run();

// Same as previous statement
new CommandLine("cmd", "/c")
    .AddArgs("echo", "Hello")
    .Run().EnsureSuccess();

(new CommandLine("cmd") + "/c" + "echo" + "Hello")
    .Run().EnsureSuccess();

"cmd".AsCommandLine("/c", "echo", "Hello")
    .Run().EnsureSuccess();

("cmd".AsCommandLine() + "/c" + "echo" + "Hello")
    .Run().EnsureSuccess();

// Just builds a command line with multiple environment variables
var cmd = new CommandLine("cmd", "/c", "echo", "Hello")
    .AddVars(("Var1", "val1"), ("var2", "Val2"));

// Same as previous statement
cmd = new CommandLine("cmd") + "/c" + "echo" + "Hello" + ("Var1", "val1") + ("var2", "Val2");

// Builds a command line to run from a specific working directory 
cmd = new CommandLine("cmd", "/c", "echo", "Hello")
    .WithWorkingDirectory("MyDyrectory");

// Builds a command line and replaces all command line arguments
cmd = new CommandLine("cmd", "/c", "echo", "Hello")
    .WithArgs("/c", "echo", "Hello !!!");
```

### Running a command line

``` CSharp
using HostApi;

GetService<ICommandLineRunner>()
    .Run(new CommandLine("cmd", "/c", "DIR")).EnsureSuccess();

// or the same thing using the extension method
new CommandLine("cmd", "/c", "DIR")
    .Run().EnsureSuccess();

// using operator '+'
var cmd = new CommandLine("cmd") + "/c" + "DIR";
cmd.Run().EnsureSuccess();

// with environment variables
cmd = new CommandLine("cmd") + "/c" + "DIR" + ("MyEnvVar", "Some Value");
cmd.Run().EnsureSuccess();
```

### Running a command line asynchronously

``` CSharp
using HostApi;

await GetService<ICommandLineRunner>()
    .RunAsync(new CommandLine("cmd", "/C", "DIR")).EnsureSuccess();

// or the same thing using the extension method
var result = await new CommandLine("cmd", "/c", "DIR")
    .RunAsync().EnsureSuccess();
```

### Running and analyzing an output

``` CSharp
using HostApi;

var lines = new List<string>();
var result = new CommandLine("cmd", "/c", "SET")
    .AddVars(("MyEnv", "MyVal"))
    .Run(output => lines.Add(output.Line)).EnsureSuccess();

lines.ShouldContain("MyEnv=MyVal");
```

### Reading the output of a command line from its result

``` CSharp
using HostApi;

// The result keeps the end of both streams, so no handler is needed to read them.
var result = new CommandLine("cmd", "/c", "echo Hello")
    .Run().EnsureSuccess();

result.Output.StdOut.ShouldContain("Hello");
result.Output.StdErr.ShouldBeEmpty();

// A result that has dropped the oldest lines counts them, so a cut output is never
// mistaken for a short one.
result.Output.DroppedStdOutLines.ShouldBe(0);
```

### Running asynchronously in parallel

``` CSharp
using HostApi;

var task = new CommandLine("cmd", "/c", "DIR")
    .RunAsync().EnsureSuccess();

var result = new CommandLine("cmd", "/c", "SET")
    .Run().EnsureSuccess();

await task;
```

### Cancellation of asynchronous run
Cancellation will destroy the process and its child processes.
``` CSharp
using HostApi;

var cancellationTokenSource = new CancellationTokenSource();
var task = new CommandLine("cmd", "/c", "TIMEOUT", "/T", "120")
    .RunAsync(null, cancellationTokenSource.Token);

cancellationTokenSource.CancelAfter(TimeSpan.FromMilliseconds(100));
task.IsCompleted.ShouldBeFalse();
```

### Running with timeout
If timeout expired a process will be killed.
``` CSharp
using HostApi;

var exitCode = new CommandLine("cmd", "/c", "TIMEOUT", "/T", "120")
    .Run(null, TimeSpan.FromMilliseconds(1))
    .ExitCode;
```

## Docker CLI

### Building a project in a docker container

``` CSharp
using HostApi;

// Creates a base docker command line
var dockerRun = new DockerRun()
    .WithAutoRemove(true)
    .WithInteractive(true)
    .WithImage("mcr.microsoft.com/dotnet/sdk")
    .WithPlatform("linux")
    .WithContainerWorkingDirectory("/MyProjects")
    .AddVolumes((ToAbsoluteLinuxPath(Environment.CurrentDirectory), "/MyProjects"));

// Creates a new library project in a docker container
dockerRun
    .WithCommandLine(new DotNetCustom("new", "classlib", "-n", "MyLib", "--force"))
    .Run().EnsureSuccess();

// Builds the library project in a docker container
var result = dockerRun
    .WithCommandLine(new DotNetBuild().WithProject("MyLib/MyLib.csproj"))
    .Build().EnsureSuccess();

string ToAbsoluteLinuxPath(string path) =>
    "/" + path.Replace(":", "").Replace('\\', '/');
```

### Running in docker

``` CSharp
using HostApi;

// Creates some command line to run in a docker container
var cmd = new CommandLine("whoami");

// Runs the command line in a docker container
var result = new DockerRun(cmd, "mcr.microsoft.com/dotnet/sdk")
    .WithAutoRemove(true)
    .Run().EnsureSuccess();
```

### Building an image

``` CSharp
using HostApi;

// Creates a Dockerfile in the current directory
File.WriteAllText("Dockerfile", "FROM mcr.microsoft.com/dotnet/sdk\nRUN dotnet --version\n");

// Builds the image from the Dockerfile
new DockerBuild()
    .WithPath(".")
    .WithTags("my-image:1.0")
    .Run().EnsureSuccess();
```

### Managing a container

``` CSharp
using HostApi;

// Creates a container
new DockerCreate()
    .WithImage("mcr.microsoft.com/dotnet/sdk")
    .WithName("my-container")
    .AddArgs("sleep", "60")
    .Run().EnsureSuccess();

// Starts the container
new DockerStart()
    .WithContainers("my-container")
    .Run().EnsureSuccess();

// Runs a command inside the running container
new DockerExec()
    .WithContainer("my-container")
    .WithCommandLine(new CommandLine("dotnet", "--version"))
    .Run().EnsureSuccess();

// Lists the running containers by the name filter
new DockerPs()
    .WithFilters("name=my-container")
    .WithFormat("{{.Names}}")
    .Run().EnsureSuccess();

// Stops and removes the container
new DockerStop()
    .WithContainers("my-container")
    .WithTimeout(5)
    .Run().EnsureSuccess();

new DockerRemoveContainer()
    .WithContainers("my-container")
    .WithForce(true)
    .Run().EnsureSuccess();
```

### Running a compose project

``` CSharp
using HostApi;

// Creates a compose file with a single service
File.WriteAllText("compose.yaml", "services:\n  app:\n    image: mcr.microsoft.com/dotnet/sdk\n    command: [\"sleep\", \"60\"]\n");

// Creates and starts the services and waits until they are healthy
new DockerComposeUp()
    .WithProjectFiles("compose.yaml")
    .WithProjectName("my-project")
    .WithWait(true)
    .WithWaitTimeout(120)
    .Run().EnsureSuccess();

// Runs a command inside the running service container
new DockerComposeExec()
    .WithProjectFiles("compose.yaml")
    .WithProjectName("my-project")
    .WithService("app")
    .WithCommandLine(new CommandLine("dotnet", "--version"))
    .Run().EnsureSuccess();

// Shows the last lines of the service logs
new DockerComposeLogs()
    .WithProjectFiles("compose.yaml")
    .WithProjectName("my-project")
    .WithTail("20")
    .Run().EnsureSuccess();

// Stops the services and removes the containers and the networks
new DockerComposeDown()
    .WithProjectFiles("compose.yaml")
    .WithProjectName("my-project")
    .WithVolumes(true)
    .Run().EnsureSuccess();
```

## .NET CLI

### Adding a NuGet package

``` CSharp
using HostApi;

var result = new DotNetAddPackage()
    .WithWorkingDirectory("MyLib")
    .WithPackage("Pure.DI")
    .Run().EnsureSuccess();
```

### Adding a NuGet source

``` CSharp
using HostApi;

new DotNetNuGetAddSource()
    .WithName("TestSource")
    .WithSource(source)
    .Run().EnsureSuccess();
```

### Adding a project reference

``` CSharp
using HostApi;

new DotNetAddReference()
    .WithProject(Path.Combine("MyTests", "MyTests.csproj"))
    .WithReferences(Path.Combine("MyLib", "MyLib.csproj"))
    .Run().EnsureSuccess();

new DotNetRemoveReference()
    .WithProject(Path.Combine("MyTests", "MyTests.csproj"))
    .WithReferences(Path.Combine("MyLib", "MyLib.csproj"))
    .Run().EnsureSuccess();

var lines = new List<string>();
new DotNetListReference()
    .WithProject(Path.Combine("MyTests", "MyTests.csproj"))
    .Run(output => lines.Add(output.Line));

lines.Any(i => i.Contains("MyLib.csproj")).ShouldBeFalse();
```

### Adding project-to-project (P2P) references

``` CSharp
using HostApi;

var result = new DotNetAddReference()
    .WithProject(Path.Combine("MyTests", "MyTests.csproj"))
    .WithReferences(Path.Combine("MyLib", "MyLib.csproj"))
    .Run().EnsureSuccess();

```

### Adding projects to the solution file

``` CSharp
using HostApi;

new DotNetNew()
    .WithTemplateName("sln")
    .WithName("MySolution")
    .WithForce(true)
    .AddArgs("--format", "sln")
    .Run().EnsureSuccess();

new DotNetSlnAdd()
    .WithSolution("MySolution.sln")
    .AddProjects(
        Path.Combine("MyLib", "MyLib.csproj"),
        Path.Combine("MyTests", "MyTests.csproj"))
    .Run().EnsureSuccess();
```

### Building a project

``` CSharp
using HostApi;

var messages = new List<BuildMessage>();
var result = new DotNetBuild()
    .WithWorkingDirectory("MyTests")
    .Build(messages.Add).EnsureSuccess();

result.Errors.Any(message => message.State == BuildMessageState.StdError).ShouldBeFalse(result.ToString());
result.ExitCode.ShouldBe(0, result.ToString());
```

### Building a project using MSBuild

``` CSharp
using HostApi;

// Creates a new library project, running a command like: "dotnet new classlib -n MyLib --force"
new DotNetNew()
    .WithTemplateName("classlib")
    .WithName("MyLib")
    .WithForce(true)
    .Build().EnsureSuccess();

// Builds the library project, running a command like: "dotnet msbuild /t:Build -restore /p:configuration=Release -verbosity=detailed" from the directory "MyLib"
var result = new MSBuild()
    .WithWorkingDirectory("MyLib")
    .WithTarget("Build")
    .WithRestore(true)
    .AddProps(("configuration", "Release"))
    .WithVerbosity(DotNetVerbosity.Detailed)
    .Build().EnsureSuccess();

// The "result" variable provides details about a build
result.Errors.Any(message => message.State == BuildMessageState.StdError).ShouldBeFalse(result.ToString());
result.ExitCode.ShouldBe(0, result.ToString());
```

### Cleaning a project

``` CSharp
using HostApi;

// Clean the project, running a command like: "dotnet clean" from the directory "MyLib"
new DotNetClean()
    .WithWorkingDirectory("MyLib")
    .Build().EnsureSuccess();
```

### Clearing the specified NuGet cache type

``` CSharp
using HostApi;

new DotNetNuGetLocalsClear()
    .WithCacheLocation(NuGetCacheLocation.Temp)
    .Run().EnsureSuccess();
```

### Creating a new project, configuration file, or solution based on the specified template

``` CSharp
using HostApi;

new DotNetNew()
    .WithTemplateName("classlib")
    .WithName("MyLib")
    .WithForce(true)
    .Run().EnsureSuccess();
```

### Deleting a NuGet package to the server

``` CSharp
using HostApi;

new DotNetNuGetDelete()
    .WithPackage("MyLib")
    .WithPackageVersion("1.0.0")
    .WithSource(repoUrl)
    .Run().EnsureSuccess();
```

### Disabling a NuGet source

``` CSharp
using HostApi;

new DotNetNuGetDisableSource()
    .WithName("TestSource")
    .Run().EnsureSuccess();
```

### Displaing template package metadata

``` CSharp
using HostApi;

new DotNetNewDetails()
    .WithTemplateName("CSharpInteractive.Templates")
    .Run().EnsureSuccess();
```

### Enabling a NuGet source

``` CSharp
using HostApi;

new DotNetNuGetEnableSource()
    .WithName("TestSource")
    .Run().EnsureSuccess();
```

### Enabling or disabling workload-set update mode

``` CSharp
using HostApi;

new DotNetWorkloadConfig()
    .WithUpdateMode(DotNetWorkloadUpdateMode.WorkloadSet)
    .Run().EnsureSuccess();
```

### Executing a dotnet application

``` CSharp
using HostApi;
new DotNetExec()
    .WithPathToApplication(Path.Combine(path, "MyApp.dll"))
    .Run().EnsureSuccess();
```

### Fixing (non code style) analyzer issues

``` CSharp
using HostApi;

new DotNetFormatAnalyzers()
    .WithWorkingDirectory("MyLib")
    .WithProject("MyLib.csproj")
    .AddDiagnostics("CA1831", "CA1832")
    .WithSeverity(DotNetFormatSeverity.Warning)
    .Run().EnsureSuccess();
```

### Fixing code style issues

``` CSharp
using HostApi;

new DotNetFormatStyle()
    .WithWorkingDirectory("MyLib")
    .WithProject("MyLib.csproj")
    .AddDiagnostics("IDE0005", "IDE0006")
    .WithSeverity(DotNetFormatSeverity.Information)
    .Run().EnsureSuccess();
```

### Formatting a code

``` CSharp
using HostApi;

new DotNetFormat()
    .WithWorkingDirectory("MyLib")
    .WithProject("MyLib.csproj")
    .AddDiagnostics("IDE0005", "IDE0006")
    .AddIncludes(".", "./tests")
    .AddExcludes("./obj")
    .WithSeverity(DotNetFormatSeverity.Information)
    .Run().EnsureSuccess();
```

### Getting a value of a specified NuGet configuration setting

``` CSharp
using HostApi;

string? repositoryPath = null;
new DotNetNuGetConfigGet()
    .WithConfigKey("repositoryPath")
    .Run(output => repositoryPath = output.Line).EnsureSuccess();
```

### Installing a template package

``` CSharp
using HostApi;

new DotNetNewInstall()
    .WithPackage("Pure.DI.Templates")
    .Run().EnsureSuccess();
```

### Installing optional workloads

``` CSharp
using HostApi;

new DotNetWorkloadInstall()
    .AddWorkloads("aspire")
    .Run().EnsureSuccess();
```

### Installing the .NET local tools that are in scope for the current directory

``` CSharp
using HostApi;

// Creates a local tool manifest 
new DotNetNew()
    .WithTemplateName("tool-manifest")
    .Run().EnsureSuccess();

new DotNetToolRestore()
    .Run().EnsureSuccess();
```

### Installing the specified .NET tool

``` CSharp
using HostApi;

new DotNetToolInstall()
    .WithLocal(true)
    .WithPackage("dotnet-csi")
    .WithVersion("1.1.2")
    .Run().EnsureSuccess();
```

### Installing workloads needed for a project or a solution

``` CSharp
using HostApi;

new DotNetWorkloadRestore()
    .WithProject(Path.Combine("MyLib", "MyLib.csproj"))
    .Run().EnsureSuccess();
```

### Invoking a local tool

``` CSharp
using HostApi;

var script = Path.GetTempFileName();
File.WriteAllText(script, "Console.WriteLine($\"Hello, {Args[0]}!\");");

var stdOut = new List<string>();
new DotNetToolRun()
    .WithCommandName("dotnet-csi")
    .AddArgs(script)
    .AddArgs("World")
    .Run(output => stdOut.Add(output.Line))
    .EnsureSuccess();

// Checks stdOut
stdOut.Contains("Hello, World!").ShouldBeTrue();
```

### Packing a code into a NuGet package

``` CSharp
using HostApi;

// Creates a NuGet package of version 1.2.3 for the project
new DotNetPack()
    .WithWorkingDirectory("MyLib")
    .WithOutput(path)
    .AddProps(("version", "1.2.3"))
    .Build().EnsureSuccess();
```

### Printing a dependency graph for NuGet package

``` CSharp
using HostApi;

new DotNetNuGetWhy()
    .WithProject(Path.Combine("MyLib", "MyLib.csproj"))
    .WithPackage("MyLib.1.2.3.nupkg")
    .Run().EnsureSuccess();
```

### Printing all .NET tools of the specified type currently installed

``` CSharp
using HostApi;

new DotNetToolList()
    .WithLocal(true)
    .Run().EnsureSuccess();

new DotNetToolList()
    .WithGlobal(true)
    .Run().EnsureSuccess();
```

### Printing all configured NuGet sources

``` CSharp
using HostApi;

new DotNetNuGetListSource()
    .WithFormat(NuGetListFormat.Short)
    .Run().EnsureSuccess();
```

### Printing all projects in a solution file

``` CSharp
using HostApi;

var lines = new List<string>();
new DotNetSlnList()
    .WithSolution("MySolution.sln")
    .Run(output => lines.Add(output.Line))
    .EnsureSuccess();
```

### Printing available templates to be run using dotnet new

``` CSharp
using HostApi;

new DotNetNewList()
    .Run().EnsureSuccess();
```

### Printing installed workloads

``` CSharp
using HostApi;

new DotNetWorkloadList()
    .Run().EnsureSuccess();
```

### Printing nuget configuration files currently being applied to a directory

``` CSharp
using HostApi;

var configPaths = new List<string>();
new DotNetNuGetConfigPaths()
    .Run(output => configPaths.Add(output.Line)).EnsureSuccess();
```

### Printing NuGet packages for a project

``` CSharp
using HostApi;

new DotNetAddPackage()
    .WithWorkingDirectory("MyLib")
    .WithPackage("Pure.DI")
    .Run().EnsureSuccess();

var lines = new List<string>();
new DotNetListPackage()
    .WithProject(Path.Combine("MyLib", "MyLib.csproj"))
    .WithVerbosity(DotNetVerbosity.Minimal)
    .Run(output => lines.Add(output.Line));

lines.Any(i => i.Contains("Pure.DI")).ShouldBeTrue();
```

### Printing project references for a project

``` CSharp
using HostApi;

new DotNetAddReference()
    .WithProject(Path.Combine("MyTests", "MyTests.csproj"))
    .WithReferences(Path.Combine("MyLib", "MyLib.csproj"))
    .Run().EnsureSuccess();

var lines = new List<string>();
new DotNetListReference()
    .WithProject(Path.Combine("MyTests", "MyTests.csproj"))
    .Run(output => lines.Add(output.Line));

lines.Any(i => i.Contains("MyLib.csproj")).ShouldBeTrue();
```

### Printing the latest available version of the .NET SDK and .NET Runtime, for each feature band

``` CSharp
using HostApi;

var sdks = new List<Sdk>();
new DotNetSdkCheck()
    .Run(output =>
    {
        if (output.Line.StartsWith("Microsoft."))
        {
            var data = output.Line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (data.Length >= 2)
            {
                sdks.Add(new Sdk(data[0], NuGetVersion.Parse(data[1])));
            }
        }
    })
    .EnsureSuccess();

sdks.Count.ShouldBeGreaterThan(0);

record Sdk(string Name, NuGetVersion Version);
```

### Printing the location of the specified NuGet cache type

``` CSharp
using HostApi;

new DotNetNuGetLocalsList()
    .WithCacheLocation(NuGetCacheLocation.GlobalPackages)
    .Run().EnsureSuccess();
```

### Publishing an application and its dependencies to a folder for deployment to a hosting system

``` CSharp
using HostApi;

new DotNetPublish()
    .WithWorkingDirectory("MyLib")
    .WithFramework(framework)
    .WithOutput("bin")
    .Build().EnsureSuccess();
```

### Pushing a NuGet package to the server

``` CSharp
using HostApi;

new DotNetNuGetPush()
    .WithWorkingDirectory("MyLib")
    .WithPackage(Path.Combine("packages", "MyLib.1.0.0.nupkg"))
    .WithSource(repoUrl)
    .Run().EnsureSuccess();
```

### Removing a NuGet package

``` CSharp
using HostApi;

new DotNetAddPackage()
    .WithWorkingDirectory("MyLib")
    .WithPackage("Pure.DI")
    .Run().EnsureSuccess();

new DotNetRemovePackage()
    .WithWorkingDirectory("MyLib")
    .WithPackage("Pure.DI")
    .Run().EnsureSuccess();
```

### Removing a project or multiple projects from the solution file

``` CSharp
using HostApi;

new DotNetSlnRemove()
    .WithSolution("MySolution.sln")
    .AddProjects(
        Path.Combine("MyLib", "MyLib.csproj"))
    .Run().EnsureSuccess();
```

### Removing an existing source from your NuGet configuration files

``` CSharp
using HostApi;

new DotNetNuGetRemoveSource()
    .WithName("TestSource")
    .Run().EnsureSuccess(); 
```

### Repairing workloads installations

``` CSharp
using HostApi;

new DotNetWorkloadRepair()
    .Run().EnsureSuccess();
```

### Restoring the dependencies and tools of a project

``` CSharp
using HostApi;

new DotNetRestore()
    .WithProject(Path.Combine("MyLib", "MyLib.csproj"))
    .Build().EnsureSuccess();
```

### Running a .NET application

``` CSharp
// Adds the namespace "HostApi" to use .NET build API
using HostApi;

new DotNet()
    .WithPathToApplication(Path.Combine(path, "MyApp.dll"))
    .Run().EnsureSuccess();
```

### Running a custom .NET command

``` CSharp
using HostApi;

// Gets the dotnet version, running a command like: "dotnet --version"
NuGetVersion? version = null;
new DotNetCustom("--version")
    .Run(message => NuGetVersion.TryParse(message.Line, out version))
    .EnsureSuccess();

version.ShouldNotBeNull();
```

### Running source code without any explicit compile or launch commands

``` CSharp
using HostApi;

var stdOut = new List<string>();
new DotNetRun()
    .WithProject(Path.Combine("MyApp", "MyApp.csproj"))
    .Build(message => stdOut.Add(message.Text))
    .EnsureSuccess();
```

### Running tests from the specified assemblies

``` CSharp
using HostApi;

// Runs tests
var result = new VSTest()
    .AddTestFileNames(Path.Combine("bin", "MyTests.dll"))
    .WithWorkingDirectory(path)
    .Build().EnsureSuccess();

// The "result" variable provides details about build and tests
result.ExitCode.ShouldBe(0, result.ToString());
result.Summary.Tests.ShouldBe(1, result.ToString());
result.Tests.Count(test => test.State == TestState.Finished).ShouldBe(1, result.ToString());
```

### Searching all .NET tools that are published to NuGet

``` CSharp
using HostApi;

new DotNetToolSearch()
    .WithPackage("dotnet-csi")
    .WithDetail(true)
    .Run().EnsureSuccess();
```

### Searching for a NuGet package

``` CSharp
using System.Text;
using System.Text.Json;
using HostApi;

var packagesJson = new StringBuilder();
new DotNetPackageSearch()
    .WithSearchTerm("Pure.DI")
    .WithFormat(DotNetPackageSearchResultFormat.Json)
    .Run(output => packagesJson.AppendLine(output.Line)).EnsureSuccess();

var result = JsonSerializer.Deserialize<Result>(
    packagesJson.ToString(),
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

result.ShouldNotBeNull();
result.SearchResult.SelectMany(i => i.Packages).Count(i => i.Id == "Pure.DI").ShouldBeGreaterThan(0);

record Result(int Version, IReadOnlyCollection<Source> SearchResult);

record Source(string SourceName, IReadOnlyCollection<Package> Packages);

record Package(
    string Id,
    string LatestVersion,
    int TotalDownloads,
    string Owners);
```

### Searching for optional workloads

``` CSharp
using HostApi;

new DotNetWorkloadSearch()
    .WithSearchString("maui")
    .Run().EnsureSuccess();
```

### Searching for the templates

``` CSharp
using HostApi;

new DotNetNewSearch()
    .WithTemplateName("build")
    .Run().EnsureSuccess();
```

### Setting the value of a specified NuGet configuration setting

``` CSharp
using HostApi;

new DotNetNuGetConfigSet()
    .WithConfigFile(configFile)
    .WithConfigKey("repositoryPath")
    .WithConfigValue("MyValue")
    .Run().EnsureSuccess();
```

### Signing with certificate

``` CSharp
using HostApi;

new DotNetNuGetSign()
    .AddPackages("MyLib.1.2.3.nupkg")
    .WithCertificatePath("certificate.pfx")
    .WithCertificatePassword("Abc")
    .WithTimestampingServer("http://timestamp.digicert.com/")
    .Run().EnsureSuccess();
```

### Storing the specified assemblies in the runtime package store.

``` CSharp
using HostApi;

new DotNetStore()
    .AddManifests(Path.Combine("MyLib", "MyLib.csproj"))
    .WithFramework("net8.0")
    .WithRuntime("win-x64")
    .Build();

```

### Testing a project using the MSBuild VSTest target

``` CSharp
using HostApi;

// Runs tests via a command
var result = new MSBuild()
    .WithTarget("VSTest")
    .WithWorkingDirectory("MyTests")
    .Build().EnsureSuccess();

// The "result" variable provides details about a build
result.ExitCode.ShouldBe(0, result.ToString());
result.Summary.Tests.ShouldBe(1, result.ToString());
result.Tests.Count(test => test.State == TestState.Finished).ShouldBe(1, result.ToString());
```

### Testing from the specified project

``` CSharp
using HostApi;

// Runs tests
var result = new DotNetTest()
    .WithProject("MyTests")
    .Build().EnsureSuccess();
```

### Uninstalling a specified workload

``` CSharp
using HostApi;

new DotNetWorkloadUninstall()
    .AddWorkloads("aspire")
    .Run().EnsureSuccess();
```

### Uninstalling a template package

``` CSharp
using HostApi;

new DotNetNewUninstall()
    .WithPackage("Pure.DI.Templates")
    .Run();
```

### Uninstalling the specified .NET tool

``` CSharp
using HostApi;

new DotNetToolUninstall()
    .WithPackage("dotnet-csi")
    .Run().EnsureSuccess();
```

### Unsetting the value of a specified NuGet configuration setting

``` CSharp
using HostApi;

new DotNetNuGetConfigUnset()
    .WithConfigKey("repositoryPath")
    .Run().EnsureSuccess();
```

### Updating a NuGet source

``` CSharp
using HostApi;

new DotNetNuGetUpdateSource()
    .WithName("TestSource")
    .WithSource(newSource)
    .Run().EnsureSuccess();
```

### Updating installed template packages

``` CSharp
using HostApi;

new DotNetNewUpdate()
    .Run().EnsureSuccess();
```

### Updating installed workloads

``` CSharp
using HostApi;

new DotNetWorkloadUpdate()
    .Run().EnsureSuccess();
```

### Updating the specified .NET tool

``` CSharp
using HostApi;

new DotNetToolUpdate()
    .WithLocal(true)
    .WithPackage("dotnet-csi")
    .WithVersion("1.1.2")
    .Run().EnsureSuccess();
```

### Working with development certificates

``` CSharp
using HostApi;

// Create a certificate, trust it, and export it to a PEM file.
new DotNetDevCertsHttps()
    .WithExportPath("certificate.pem")
    .WithTrust(true)
    .WithFormat(DotNetCertificateFormat.Pem)
    .WithPassword("Abc")
    .Run().EnsureSuccess();
```

### Running C# script

``` CSharp
using HostApi;

var script = Path.GetTempFileName();
File.WriteAllText(script, "Console.WriteLine($\"Hello, {Args[0]}!\");");

var stdOut = new List<string>();
new DotNetCsi()
    .WithScript(script)
    .AddArgs("World")
    .Run(output => stdOut.Add(output.Line))
    .EnsureSuccess();

// Checks stdOut
stdOut.Contains("Hello, World!").ShouldBeTrue();
```

### Shutting down build servers

``` CSharp
using HostApi;

// Shuts down all build servers that are started from dotnet.
new DotNetBuildServerShutdown()
    .Run().EnsureSuccess();
```

## Git CLI

### Committing the changes

``` CSharp
using HostApi;

// Creates a repository in the current directory
new GitInit()
    .WithInitialBranch("main")
    .Run().EnsureSuccess();

// Sets the committer identity for this repository
new GitConfig()
    .WithName("user.name")
    .WithValue("John Doe")
    .Run().EnsureSuccess();

new GitConfig()
    .WithName("user.email")
    .WithValue("john.doe@example.com")
    .Run().EnsureSuccess();

// Stages all the changes, including the new files
new GitAdd()
    .WithAll(true)
    .Run().EnsureSuccess();

// Commits the staged changes
new GitCommit()
    .WithMessages("Initial commit")
    .Run().EnsureSuccess();

// Shows the last commit in a compact form
new GitLog()
    .WithOneline(true)
    .WithMaxCount(1)
    .Run().EnsureSuccess();
```

### Getting the version and running a custom command

``` CSharp
using HostApi;

// Prints the installed git version
new GitVersion()
    .Run().EnsureSuccess();

// Any git command that has no typed command line runs through GitCustom,
// for example the current branch name
var branch = "";
new GitCustom("rev-parse", "--abbrev-ref", "HEAD")
    .Run(o => branch = o.Line.Trim())
    .EnsureSuccess();
Info($"The current branch is {branch}");
```

## GitHub CLI

### Checking the GitHub CLI state and requesting the API

``` CSharp
using HostApi;

// Prints the authentication state of every known GitHub host
new GhAuthStatus()
    .Run().EnsureSuccess();

// Requests any GitHub API endpoint and selects a value with jq
var repository = "";
new GhApi("repos/cli/cli")
    .WithJq(".full_name")
    .Run(o => repository = o.Line.Trim())
    .EnsureSuccess();
Info($"The repository is {repository}");

// Shows the status of the issues of the current repository
new GhStatus()
    .Run().EnsureSuccess();
```

## Unity CLI

### Building and testing a Unity project

``` CSharp
using HostApi;

// Prints the Unity CLI version and its diagnostics
new UnityVersion().Run().EnsureSuccess();
new UnityDoctor().Run().EnsureSuccess();

// Installs the editor with the Android and WebGL modules
new UnityInstall()
    .WithVersion("6000.3.8f1")
    .WithModule("android", "webgl")
    .Run().EnsureSuccess();

Info("The editor is installed with the required modules");

// Builds the project for the Windows standalone target
new UnityBuild()
    .WithProject(".")
    .WithTarget("StandaloneWindows64")
    .WithOutput("build/MyApp.exe")
    .Run().EnsureSuccess();

// Runs the EditMode tests and writes a JUnit report
new UnityTest()
    .WithProject(".")
    .WithMode("EditMode")
    .WithOutput("build/tests.xml")
    .Run().EnsureSuccess();

// Opens the project in the matching editor, shows the connected editors and closes it
new UnityOpen()
    .WithProject(".")
    .WithWait(true)
    .Run().EnsureSuccess();
new UnityStatus().Run().EnsureSuccess();
new UnityClose()
    .WithProject(".")
    .Run().EnsureSuccess();
```

## Java CLI

### Compiling, packaging and running a Java application

``` CSharp
using HostApi;

// Writes a minimal application and compiles it with the JDK compiler
File.WriteAllText("Main.java", "public class Main { public static void main(String[] args) { System.out.println(\"Hello from Java\"); } }");
new Javac()
    .WithDestination("classes")
    .AddArgs("Main.java")
    .Run().EnsureSuccess();

// Packages the compiled classes into an executable JAR file
new Jar()
    .WithCreate(true)
    .WithFile("app.jar")
    .WithMainClass("Main")
    .AddArgs("-C", "classes", ".")
    .Run().EnsureSuccess();

// Runs the application from the JAR file with a system property and a limited heap
new Java()
    .AddProperties("greeting=Hello")
    .WithMaxHeapSize("256m")
    .AddArgs("-jar", "app.jar")
    .Run().EnsureSuccess();

// Any JDK tool runs through JavaCustom, for example the installed version
new JavaCustom("--version")
    .Run().EnsureSuccess();
```

## Maven CLI

### Running a Maven build

``` CSharp
using HostApi;

// Prints the installed Maven version
new Maven()
    .WithVersion(true)
    .Run().EnsureSuccess();

// Creates the minimal project to build
File.WriteAllText(
    "pom.xml",
    """
    <project xmlns="http://maven.apache.org/POM/4.0.0">
      <modelVersion>4.0.0</modelVersion>
      <groupId>com.example</groupId>
      <artifactId>example</artifactId>
      <version>1.0.0</version>
    </project>
    """);

// Runs the lifecycle phase in the batch mode and without the transfer progress,
// the goals are passed positionally
new Maven()
    .WithBatchMode(true)
    .WithNoTransferProgress(true)
    .WithGoals("validate")
    .Run().EnsureSuccess();

// Any Maven command that has no typed command line runs through MavenCustom,
// for example the same phase with the options passed by hand
new MavenCustom("--batch-mode", "--no-transfer-progress", "validate")
    .Run().EnsureSuccess();
```

## Python CLI

### Running the Python interpreter and managing the Python packages with pip

``` CSharp
using HostApi;

// Prints the installed Python version
new Python()
    .WithVersion(true)
    .Run().EnsureSuccess();

// Prints the installed pip version
new Pip()
    .WithShowVersion(true)
    .Run().EnsureSuccess();

// Lists the installed packages in the JSON format
new PipList()
    .WithFormat("json")
    .Run().EnsureSuccess();

// Any Python interpreter command that has no typed command line runs through PythonCustom,
// for example the code passed as a string
var greeting = "";
new PythonCustom("-c", "print('Hello from Python')")
    .Run(o => greeting = o.Line.Trim())
    .EnsureSuccess();
Info(greeting);
```

## CMake CLI

### Configuring, building, testing and packaging a project

``` CSharp
using HostApi;

// Creates the simplest project in the current directory, ready for packaging
File.WriteAllText("CMakeLists.txt", "cmake_minimum_required(VERSION 3.25)\nproject(Sample)\nenable_testing()\nadd_test(NAME Sample COMMAND ${CMAKE_COMMAND} -E echo ok)\ninstall(FILES CMakeLists.txt DESTINATION .)\ninclude(CPack)\n");
var buildDir = Path.Combine(Directory.GetCurrentDirectory(), "build");

// Configures the project in the build directory, which is created when it does not exist
new CMake()
    .WithSourcePath(".")
    .WithBuildPath(buildDir)
    .Run().EnsureSuccess();

// Builds the default target with the native build tool
new CMakeBuild()
    .WithBuildPath(buildDir)
    .Run().EnsureSuccess();

// Runs the tests defined by the project
new CTest()
    .WithTestDir(buildDir)
    .WithOutputOnFailure(true)
    .Run().EnsureSuccess();

// Generates the source and the binary package archives
// The configuration file is written by cmake during the configuration step
new CPack()
    .WithConfigFile(Path.Combine(buildDir, "CPackConfig.cmake"))
    .WithGenerators("ZIP", "TGZ")
    .WithPackageDirectory(buildDir)
    .WithVariables("CPACK_PACKAGE_NAME=Sample", "CPACK_PACKAGE_VERSION=1.0.0")
    .Run().EnsureSuccess();

// Any cmake command that has no typed command line runs through CMakeCustom,
// for example the version of the installed CMake
var version = "";
new CMakeCustom("--version")
    .Run(o => version = o.Line.Trim())
    .EnsureSuccess();
Info($"The CMake version is {version}");
```

## PowerShell CLI

### Running the PowerShell script, the command text and the custom commands

``` CSharp
using HostApi;

// Runs the command text and passes the parameters to it, which are available in the automatic $args variable
new PowerShell()
    .WithCommand("Write-Output \"Hello from PowerShell\"")
    .Run().EnsureSuccess();

// Writes the script file and runs it with the arguments that follow the script path
File.WriteAllText("hello.ps1", "param($Name) Write-Output \"Hello, $Name\"");
new PowerShell()
    .WithFilePath("hello.ps1")
    .WithFileArguments("-Name", "Cake")
    .Run().EnsureSuccess();

// The mode option must be the last one, so the script arguments follow it
var text = "";
new PowerShell()
    .WithNoProfile(true)
    .WithNonInteractive(true)
    .WithCommand("[Console]::Out.Write('42')")
    .Run(o => text = o.Line.Trim())
    .EnsureSuccess();
Info($"The command printed {text}");

// Any pwsh command that has no typed command line runs through PowerShellCustom
new PowerShellCustom("-NoProfile", "-Command", "Get-Date -Format 'yyyy-MM-dd'")
    .Run().EnsureSuccess();
```

## Cake CLI

### Running the Cake build script with the targets and the script arguments

``` CSharp
using HostApi;

// Writes the simplest build script, which prints the value passed by the script argument
File.WriteAllText("build.cake", "var who = Argument(\"who\", \"world\");\nTask(\"Hello\").Does(() => Information($\"Hello, {who}\"));\nRunTarget(\"Hello\");\n");

// Runs the script, selects the target task and passes the script arguments
new Cake()
    .WithScript("build.cake")
    .WithTargets("Hello")
    .WithVerbosity("Minimal")
    .Run().EnsureSuccess();

// The arguments that are not modelled explicitly follow all the other ones and reach the script
(new Cake()
    .WithScript("build.cake")
    .WithTargets("Hello")
    + "--who=Cake").Run().EnsureSuccess();

// Displays the dependency tree of the script without running the tasks
new Cake()
    .WithScript("build.cake")
    .WithTree(true)
    .Run().EnsureSuccess();

// Any Cake command that has no typed command line runs through CakeCustom
var version = "";
new CakeCustom("--version")
    .Run(o => version = o.Line.Trim())
    .EnsureSuccess();
Info($"The Cake version is {version}");
```

## Paket CLI

### Creating the dependency file and checking the installed Paket version

``` CSharp
using HostApi;

// Creates an empty paket.dependencies file in the current directory
new PaketInit()
    .WithVerbose(true)
    .Run().EnsureSuccess();

// Any Paket command that has no typed command line runs through PaketCustom,
// for example the version of the installed Paket
var version = "";
new PaketCustom("--version")
    .Run(o => version = o.Line.Trim())
    .EnsureSuccess();
Info($"The Paket version is {version}");
```

## Node.js CLI

### Running the Node.js runtime and managing the packages with npm

``` CSharp
using HostApi;

// Prints the installed Node.js version
new Node("--version")
    .Run().EnsureSuccess();

// Prints the installed npm version
new Npm("--version")
    .Run().EnsureSuccess();

// Prints the configured npm registry: the subcommand and its arguments follow the options
new NpmConfig("get", "registry")
    .Run().EnsureSuccess();

// Any Node.js command that has no typed command line runs through NodeCustom,
// for example the code passed as a string
var greeting = "";
new NodeCustom("-e", "console.log('Hello from Node.js')")
    .Run(o => greeting = o.Line.Trim())
    .EnsureSuccess();
Info(greeting);
```

## Go CLI

### Printing the Go version, the build environment and the module information

``` CSharp
using HostApi;

// Prints the installed Go version
new GoVersion()
    .Run().EnsureSuccess();

// Prints the Go build environment
new GoEnv()
    .WithJson(true)
    .Run().EnsureSuccess();

// Lists the modules of the current module and of the module cache
new GoList()
    .WithModules(true)
    .Run().EnsureSuccess();

// Any Go command that has no typed command line runs through GoCustom,
// for example the environment variable query
new GoCustom("env", "GOROOT")
    .Run().EnsureSuccess();
```

## Rust CLI

### Printing the Rust toolchain versions and analysing a crate with cargo and rustc

``` CSharp
using HostApi;

// Prints the installed cargo version
new CargoVersion()
    .Run().EnsureSuccess();

// Prints the installed rustc version with the host triple
new Rustc()
    .WithVersion(true)
    .WithVerbose(true)
    .Run().EnsureSuccess();

// Creates the minimal crate to analyse
Directory.CreateDirectory("src");
File.WriteAllText(
    "Cargo.toml",
    """
    [package]
    name = "example"
    version = "0.1.0"
    edition = "2021"
    """);
File.WriteAllText(
    "src/main.rs",
    """
    fn main() {
        println!("Hello from Rust");
    }
    """);

// Displays the dependency tree of the crate
new CargoTree()
    .Run().EnsureSuccess();

// Any cargo command that has no typed command line runs through CargoCustom
new CargoCustom("metadata", "--no-deps", "--format-version", "1")
    .Run().EnsureSuccess();

// Any rustc argument that has no typed command line runs through RustcCustom
new RustcCustom("--version", "--verbose")
    .Run().EnsureSuccess();
```

## GitLab CLI

### Checking the GitLab CLI state and requesting the GitLab API

``` CSharp
using HostApi;

// Prints the installed and the latest version of the GitLab CLI
new GitLabVersion()
    .Run().EnsureSuccess();

// Requests a GitLab API endpoint and prints the response as JSON
var project = "";
new GitLabApi("projects/gitlab-org%2Fcli")
    .WithOutput("json")
    .Run(o => project = o.Line.Trim())
    .EnsureSuccess();
Info(project);

// Any glab command that has no typed command line runs through GitLabCustom
new GitLabCustom("config", "get", "host")
    .Run().EnsureSuccess();
```

## Jenkins CLI

### Running the Jenkins built-in CLI commands

``` CSharp
using HostApi;

// Prints the version of the controller
new JenkinsVersion()
    .Run().EnsureSuccess();

// Lists the built-in commands of the controller
new JenkinsHelp()
    .Run().EnsureSuccess();

// Describes the build command
new JenkinsHelp("build")
    .Run().EnsureSuccess();

// Any command and any global option that has no typed command line runs through JenkinsCustom,
// for example the server URL, which precedes the command name
new JenkinsCustom("-s", url!, "who-am-i")
    .Run().EnsureSuccess();
```

## TeamCity API

### TeamCity integration via service messages
For more details how to use TeamCity service message API please see [this](https://github.com/JetBrains/TeamCity.ServiceMessages) page. Instead of creating a root message writer like in the following example:
``` CSharp
using JetBrains.TeamCity.ServiceMessages.Write.Special;
using var writer = new TeamCityServiceMessages().CreateWriter(Console.WriteLine);
```
use this statement:
``` CSharp
using JetBrains.TeamCity.ServiceMessages.Write.Special;
using var writer = GetService<ITeamCityWriter>();
```
This sample opens a block _My Tests_ and reports about two tests:
``` CSharp
// Adds a namespace to use ITeamCityWriter
using JetBrains.TeamCity.ServiceMessages.Write.Special;

using var writer = GetService<ITeamCityWriter>();
using (var tests = writer.OpenBlock("My Tests"))
{
    using (var test = tests.OpenTest("Test1"))
    {
        test.WriteStdOutput("Hello");
        test.WriteImage("TestsResults/Test1Screenshot.jpg", "Screenshot");
        test.WriteDuration(TimeSpan.FromMilliseconds(10));
    }

    using (var test = tests.OpenTest("Test2"))
    {
        test.WriteIgnored("Some reason");
    }
}
```
For more information on TeamCity Service Messages, see [this](https://www.jetbrains.com/help/teamcity/service-messages.html) page.

## Built with

<table>
<tr>
<td width="33%" valign="top" align="center">
  <img src="https://api.nuget.org/v3-flatcontainer/pure.di/2.5.8/icon" width="72" height="72" alt="Pure.DI logo">
  <h3><a href="https://github.com/DevTeam/Pure.DI">Pure.DI</a></h3>
  <p align="left">Wires the tool and library services together at compile time.</p>
  <p><a href="https://www.nuget.org/packages/Pure.DI">NuGet</a></p>
</td>
<td width="33%" valign="top" align="center">
  <img src="https://raw.githubusercontent.com/DevTeam/Immutype/febed92edaa05dfe195c37c27a317a3dc996e15c/Docs/Images/icon.png" width="72" height="72" alt="Immutype logo">
  <h3><a href="https://github.com/DevTeam/Immutype">Immutype</a></h3>
  <p align="left">Generates methods for updating command options and build data as immutable objects.</p>
  <p><a href="https://www.nuget.org/packages/Immutype">NuGet</a></p>
</td>
<td width="33%" valign="top" align="center">
  <img src="https://raw.githubusercontent.com/DevTeam/dotnet-matrix/afa683e8565b16e24b26b6df277d3244c4d50672/readme/built-with/ai-client.svg" width="72" height="72" alt="AI Client logo">
  <h3><a href="https://github.com/DevTeam/AI.Client">AI Client</a></h3>
  <p align="left">Supports development with AI chat and MCP tools.</p>
  <p><a href="https://ai.dev-team.org/">Website</a></p>
</td>
</tr>
</table>
