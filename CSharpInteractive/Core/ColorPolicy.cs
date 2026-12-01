// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

/// <summary>
/// Decides whether the host may colorize its output, taking the environment and the redirection into account.
/// </summary>
/// <remarks>
/// The rules follow the de facto conventions of command line tools:
/// <list type="bullet">
/// <item><c>NO_COLOR</c> set to a non-empty value disables any color, including the ANSI escape sequences;</item>
/// <item>a redirected stream is not a terminal, so no ANSI escape sequence is written into a file or a pipe;</item>
/// <item><c>TERM=dumb</c> means a terminal without attributes, so no ANSI escape sequence is written either;</item>
/// <item>the <see cref="System.Console"/> color is left alone on a redirected stream too: the call would throw;</item>
/// <item><c>FORCE_COLOR</c> set to a non-empty value brings the ANSI escape sequences back for a redirected
/// stream, which is what a CI log viewer needs.</item>
/// </list>
/// The TeamCity channel is not affected: it formats its lines itself in <see cref="TeamCityLineFormatter"/>.
/// </remarks>
internal class ColorPolicy(
    IHostEnvironment hostEnvironment,
    IOutputDevice device) : IColorPolicy
{
    /// <summary>
    /// An environment variable that disables any color when it is set to a non-empty value.
    /// </summary>
    public const string NoColorVariableName = "NO_COLOR";

    /// <summary>
    /// An environment variable that enables ANSI escape sequences for a redirected stream.
    /// </summary>
    public const string ForceColorVariableName = "FORCE_COLOR";

    /// <summary>
    /// An environment variable that describes the terminal capabilities.
    /// </summary>
    public const string TermVariableName = "TERM";

    private const string DumbTerminal = "dumb";

    private readonly Lazy<bool> _forced = new(() => !string.IsNullOrWhiteSpace(hostEnvironment.GetEnvironmentVariable(ForceColorVariableName)));

    private readonly Lazy<bool> _disabled = new(() => !string.IsNullOrWhiteSpace(hostEnvironment.GetEnvironmentVariable(NoColorVariableName)));

    private readonly Lazy<bool> _dumbTerminal = new(() =>
        string.Equals(hostEnvironment.GetEnvironmentVariable(TermVariableName)?.Trim(), DumbTerminal, StringComparison.OrdinalIgnoreCase));

    public bool SupportsConsoleColor(StandardStream stream) =>
        !_disabled.Value && IsTerminal(stream);

    public bool SupportsAnsiColor(StandardStream stream) =>
        !_disabled.Value
        && (IsTerminal(stream) || _forced.Value)
        && !_dumbTerminal.Value;

    private bool IsTerminal(StandardStream stream) =>
        !(stream == StandardStream.Out ? device.IsOutRedirected : device.IsErrorRedirected);
}
