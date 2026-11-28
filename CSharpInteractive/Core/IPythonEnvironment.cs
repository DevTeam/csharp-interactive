namespace CSharpInteractive.Core;

internal interface IPythonEnvironment
{
    string PythonPath { get; }

    string PipPath { get; }
}
