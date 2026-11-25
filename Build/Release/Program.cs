using Build.Core;
using Build.Release;
using Pure.DI;
using System.CommandLine;

DI.Setup(nameof(ReleaseComposition))
    .Hint(Hint.Resolve, "Off")
    .Root<ReleaseRootTarget>(nameof(ReleaseComposition.Root))
    .Bind<RootCommand>().To(_ => new RootCommand("CSharpInteractive release targets"))
    .PerResolve<Commands, ReleaseEnvironment, ReleaseProcess, ReleasePackages>()
    .PerResolve<ResolveReleaseTarget, StagePackagesTarget, ValidatePackagesTarget, PublishPackagesTarget>(Tag.Type);

return await new ReleaseComposition().Root.RunAsync(args, CancellationToken.None);
