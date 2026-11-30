namespace CSharpInteractive.Core;

internal interface IRustEnvironment
{
    string CargoPath { get; }

    string RustcPath { get; }
}
