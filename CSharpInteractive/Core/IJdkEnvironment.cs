namespace CSharpInteractive.Core;

internal interface IJdkEnvironment
{
    string JavaPath { get; }

    string JavacPath { get; }

    string JarPath { get; }

    string JavadocPath { get; }

    string JshellPath { get; }
}
