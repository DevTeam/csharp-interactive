namespace CSharpInteractive.Core;

using HostApi;

/// <summary>
/// A message to show.
/// </summary>
/// <param name="Level">The importance of the message.</param>
/// <param name="Category">The origin of the message.</param>
/// <param name="Text">The text with colors.</param>
/// <param name="Stream">The standard stream the message belongs to.</param>
/// <param name="ErrorId">The identifier of an error, when the message reports one.</param>
/// <remarks>
/// The stream and the level are different things: the standard error output of a child process is not a failure,
/// and a warning of the host goes to the standard output.
/// </remarks>
internal readonly record struct OutputMessage(
    OutputLevel Level,
    OutputCategory Category,
    Text[] Text,
    StandardStream Stream = StandardStream.Out,
    ErrorId? ErrorId = null)
{
    public static OutputMessage Error(ErrorId errorId, OutputCategory category, Text[] text) =>
        new(OutputLevel.Error, category, text, StandardStream.Error, errorId);

    public static OutputMessage Warning(OutputCategory category, Text[] text) =>
        new(OutputLevel.Warning, category, text);

    public static OutputMessage Info(OutputCategory category, Text[] text, StandardStream stream) =>
        new(OutputLevel.Info, category, text, stream);

    public bool Equals(OutputMessage other) =>
        Level == other.Level
        && Category == other.Category
        && Stream == other.Stream
        && ErrorId == other.ErrorId
        && Text.SequenceEqual(other.Text);

    public override int GetHashCode() =>
        Text.Aggregate(HashCode.Combine(Level, Category, Stream, ErrorId), HashCode.Combine);
}
