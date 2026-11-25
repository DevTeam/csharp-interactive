using Build.HostApi;
using Build.HostApi.Targets;

if (args is ["--help"] or ["-h"])
{
    PrintUsage();
    return 0;
}

if (args is not (["generate"] or ["check"]))
{
    PrintUsage();
    return 1;
}

try
{
    using var generation = new HostApiGeneration(Directory.GetCurrentDirectory());
    ITarget target = args[0] == "generate"
        ? new GenerateTarget(generation)
        : new CheckTarget(generation);
    return await target.RunAsync();
}
catch (Exception exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}

static void PrintUsage() => Console.WriteLine("Usage: dotnet run --project ./Build/HostApi -- <generate|check>");
