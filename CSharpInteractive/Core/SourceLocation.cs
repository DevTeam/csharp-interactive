namespace CSharpInteractive.Core;

/// <summary>
/// The place in a source file a message belongs to.
/// </summary>
/// <param name="File">The path of the file, or an empty string when the message does not belong to a file.</param>
/// <param name="Line">The first line of the file, or <see langword="null"/> when it is unknown.</param>
/// <param name="Column">The start column of the first line, or <see langword="null"/> when it is unknown.</param>
/// <param name="EndLine">The last line of the file, or <see langword="null"/> when the message covers a single line.</param>
/// <param name="EndColumn">The end column of the last line, or <see langword="null"/> when it is unknown.</param>
/// <param name="Code">
/// The code of the diagnostic, for example <c>CS0103</c>, or an empty string when the message has no code.
/// It is not the <see cref="ErrorId"/> of the statistics: the same error may be reported many times by a build.
/// </param>
/// <remarks>
/// A line and a column are one-based, as a person and a CI service number them, while Roslyn and MSBuild report
/// them differently. A message of the host itself, for example one written by a script, has no location at all,
/// so <see cref="IsEmpty"/> is <see langword="true"/> for it.
/// </remarks>
internal readonly record struct SourceLocation(
    string File = "",
    int? Line = null,
    int? Column = null,
    int? EndLine = null,
    int? EndColumn = null,
    string Code = "")
{
    /// <summary>
    /// A message that does not belong to a source file.
    /// </summary>
    public static readonly SourceLocation None = new();

    /// <summary>
    /// Indicates that the message does not belong to a source file.
    /// </summary>
    /// <remarks>
    /// The code of a diagnostic is kept even without a file: a file is not always available, for example in
    /// an interactive session, while the code still names the problem in an annotation of the build log.
    /// </remarks>
    public bool IsEmpty => string.IsNullOrWhiteSpace(File);

    /// <summary>
    /// Compares two locations.
    /// </summary>
    /// <param name="other">The location to compare with.</param>
    /// <returns><see langword="true"/> when both locations point at the same place of the same file.</returns>
    /// <remarks>
    /// A location that was not given a file at all and a location with an empty file mean the same thing,
    /// so null and an empty string are compared as equal. A sink checks that before naming the file of an annotation.
    /// </remarks>
    public bool Equals(SourceLocation other) =>
        string.Equals(File ?? string.Empty, other.File ?? string.Empty, StringComparison.Ordinal)
        && Line == other.Line
        && Column == other.Column
        && EndLine == other.EndLine
        && EndColumn == other.EndColumn
        && string.Equals(Code ?? string.Empty, other.Code ?? string.Empty, StringComparison.Ordinal);

    public override int GetHashCode() =>
        HashCode.Combine(File ?? string.Empty, Line, Column, EndLine, EndColumn, Code ?? string.Empty);
}
