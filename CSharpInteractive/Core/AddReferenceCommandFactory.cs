// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using System.Text.RegularExpressions;
using HostApi;

[SuppressMessage("Performance", "SYSLIB1045:Convert to 'GeneratedRegexAttribute'.")]
internal class AddReferenceCommandFactory(ILog<AddReferenceCommandFactory> log) : ICommandFactory<string>
{
    private static readonly Regex ReferenceRegex = new(@"^\s*#r\s+(?:""(?<quoted>[^""]+)""|(?<raw>\S+))\s*$", RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);

    public int Order => 0;

    public IEnumerable<ICommand> Create(string replCommand)
    {
        var match = ReferenceRegex.Match(replCommand);
        if (!match.Success)
        {
            yield break;
        }

        var path = match.Groups["quoted"].Success ? match.Groups["quoted"].Value : match.Groups["raw"].Value;
        path = path.Trim();
        if (string.IsNullOrWhiteSpace(path)
            || path.StartsWith("nuget:", StringComparison.OrdinalIgnoreCase)
            || (!path.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) && !path.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)))
        {
            yield break;
        }

        log.Trace(() => [new Text($"REPL #r \"{path}\"")], string.Empty);
        yield return new AddReferenceCommand(path);
    }
}
