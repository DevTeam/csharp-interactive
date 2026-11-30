namespace CSharpInteractive.Core;

internal interface INodeEnvironment
{
    string NodePath { get; }

    string NpmPath { get; }
}
