namespace CSharpInteractive.Core;

using HostApi;

/// <summary>
/// A message registered in the statistics.
/// </summary>
/// <param name="Type">The kind of the message.</param>
/// <param name="Text">The text of the message.</param>
/// <param name="IsShown">
/// Indicates that the message was already shown to the user when it was registered, so the summary must not
/// repeat its text. The message is still counted.
/// </param>
internal readonly record struct StatisticsItem(StatisticsType Type, Text[] Text, bool IsShown = false)
{
    public bool Equals(StatisticsItem other) =>
        Type == other.Type && IsShown == other.IsShown && Text.SequenceEqual(other.Text);

    public override int GetHashCode() =>
        Text.Aggregate(HashCode.Combine((int)Type, IsShown), HashCode.Combine);
}
