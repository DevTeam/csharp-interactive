namespace CSharpInteractive.Core;

internal enum CommandLineArgumentType
{
    ScriptFile,
    ScriptArgument,
    ScriptProperty,
    Help,
    Version,
    NuGetSource,
    Report,
    Log,
    Verbosity
}