// ReSharper disable UnusedMemberInSuper.Global
// ReSharper disable UnusedMember.Global

namespace CSharpInteractive.Core;

internal interface ISettings
{
    IReadOnlyList<string> ScriptArguments { get; }

    IReadOnlyDictionary<string, string> ScriptProperties { get; }

    VerbosityLevel VerbosityLevel { get; }

    InteractionMode InteractionMode { get; }

    bool ShowHelpAndExit { get; }

    bool ShowVersionAndExit { get; }

    IEnumerable<ICodeSource> CodeSources { get; }

    IEnumerable<string> NuGetSources { get; }

    /// <summary>
    /// The path to the machine-readable report of a run, or an empty string when the report is not requested.
    /// </summary>
    string ReportPath { get; }

    /// <summary>
    /// The path to the full log of a run, or an empty string when the full log is not requested.
    /// </summary>
    string LogPath { get; }
}