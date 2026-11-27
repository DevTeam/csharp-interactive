namespace CSharpInteractive.Core;

internal class StreamReader(Stream stream) : IStreamReader
{
#if NET9_0_OR_GREATER
    private readonly Lock _lockObject = new();
#else
    private readonly object _lockObject = new();
#endif

    public int Read(Memory<byte> buffer)
    {
        lock (_lockObject)
        {
            return stream.Read(buffer.Span);
        }
    }

    public int Read(Memory<byte> buffer, long offset)
    {
        lock (_lockObject)
        {
            stream.Seek(offset, SeekOrigin.Begin);
            return stream.Read(buffer.Span);
        }
    }

    public void Dispose()
    {
        lock (_lockObject)
        {
            stream.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}