using Build.Core;
using Build.Core.Targets;
#if BUILD_COMMANDS
using Pure.DI;
using System.CommandLine;
#endif

if (!File.Exists(BuildSettings.SolutionFile))
{
    Error($"Cannot find the solution \"{BuildSettings.SolutionFile}\". Current directory is \"{Environment.CurrentDirectory}\".");
    return 1;
}

Environment.SetEnvironmentVariable("DOTNET_NUGET_SIGNATURE_VERIFICATION", "false");

#if BUILD_COMMANDS
DI.Setup(nameof(BuildComposition))
    .Hint(Hint.Resolve, "Off")
    .Root<BuildRootTarget>(nameof(BuildComposition.Root))
    .Bind<RootCommand>().To(_ => new RootCommand("CSharpInteractive build targets"))
    .PerResolve<Commands, BuildSettings>()
    .PerResolve<CheckTarget, PackTarget, TestTarget, CompatibilityTarget>(Tag.Type);

// The Host parser consumes legacy build properties before the target name.
string[] targetArgs = Args.Count == 0 && args.LastOrDefault() is "--help" or "-h" or "--version"
    ? [args[^1]]
    : Args.ToArray();
return await new BuildComposition().Root.RunAsync(targetArgs, CancellationToken.None);
#else
var settings = new BuildSettings();
return await new CheckTarget(settings, new PackTarget(settings), new TestTarget(settings), new CompatibilityTarget(settings))
    .RunAsync(CancellationToken.None);
#endif
