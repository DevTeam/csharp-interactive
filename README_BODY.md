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
| `--verbosity <level>` | Set the level of the console output: `Quiet`, `Normal` or `Diagnostic`. | `-l`, `/verbosity`, `/l` |
| `--property <key=value>` | Set a property exposed through `Props`. | `-p`, `/p`, `/property` |
| `--property:<key=value>` | Set properties in MSBuild style, for example `-p:key1=val1;key2=val2`. | `-p:`, `/p:`, `/property:` |

</details>

### Interactive REPL

Run `dotnet csi` without a script path to evaluate C# statements interactively. The value of an expression is printed as its result, so `1 + 1` answers `2`; a statement, such as a declaration or a call of a method that returns nothing, stays silent. The end of the standard input ends the session, so a redirected input runs the given lines and exits.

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

### Standard input

Pass the text to the `input` argument of `Run` or `RunAsync` to write it to the standard input of a child process and close the stream, so a tool that reads its input until the end finishes:

```csharp
new CommandLine("docker", "login", "--username", "me", "--password-stdin")
    .Run(input: token)
    .EnsureSuccess();
```

This is the way to pass a secret to a tool that accepts it on the input instead of in its arguments, because an argument is visible to every process of the machine. Without the `input` value the stream is inherited: a tool that asks for a keyboard sees the terminal rather than a closed stream.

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

`Run.Success` is `null` for a run that was stopped before its outcome was known. A run that is stopped by `Ctrl-C` writes the report and the summary and exits with the code `130`, the code a shell reports for an interrupted process, so a build script can tell an interruption from a failure. The tests are the distinct tests of every build, so a test reported twice counts once by its worst state — the same rule the console summary uses. The environment variables of a child process are not part of the report, because they may hold a secret. A missing parent directory of the report file is created.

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
