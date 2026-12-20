namespace CSharpInteractive.Core;

using Microsoft.CodeAnalysis.Scripting;

internal interface IScriptStateHolder
{
    ScriptState<object>? State { get; set; }
}
