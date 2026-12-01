// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

internal sealed class OutputGate : IOutputGate
{
#if NET9_0_OR_GREATER
    private readonly Lock _lockObject = new();
#else
    private readonly object _lockObject = new();
#endif

    public void Write(Action write)
    {
        lock (_lockObject)
        {
            write();
        }
    }

    public T Write<T>(Func<T> write)
    {
        lock (_lockObject)
        {
            return write();
        }
    }
}
