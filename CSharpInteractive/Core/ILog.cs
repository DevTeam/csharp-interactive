// ReSharper disable UnusedTypeParameter

namespace CSharpInteractive.Core;

using HostApi;

internal interface ILog<T>
{
    void Error(ErrorId id, params Text[] error);

    /// <summary>
    /// Writes an error that belongs to a place in a source file.
    /// </summary>
    /// <param name="id">The identifier of the error.</param>
    /// <param name="location">The place the error belongs to.</param>
    /// <param name="error">The text of the error.</param>
    void Error(ErrorId id, SourceLocation location, params Text[] error);

    void Warning(params Text[] warning);

    /// <summary>
    /// Writes a warning that belongs to a place in a source file.
    /// </summary>
    /// <param name="location">The place the warning belongs to.</param>
    /// <param name="warning">The text of the warning.</param>
    void Warning(SourceLocation location, params Text[] warning);

    void Summary(params Text[] summary);

    void Info(params Text[] message);

    void Trace(Func<Text[]> traceMessagesFactory, string origin = "");
}
