// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using Microsoft.CodeAnalysis.Scripting;

internal class ScriptStateHolder : IScriptStateHolder
{
    private ScriptState<object>? _state;

    public ScriptState<object>? State
    {
        get => _state;
        set => _state = value;
    }
}
