namespace CSharpInteractive.Core;

internal interface ICMakeEnvironment
{
    string CMakePath { get; }

    string CTestPath { get; }

    string CPackPath { get; }
}
