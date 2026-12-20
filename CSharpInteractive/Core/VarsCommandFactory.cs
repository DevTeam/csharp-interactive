// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using System.Text.RegularExpressions;
using HostApi;

[SuppressMessage("Performance", "SYSLIB1045:Convert to 'GeneratedRegexAttribute'.")]
internal class VarsCommandFactory(ILog<VarsCommandFactory> log) : ICommandFactory<string>
{
    private static readonly Regex Regex = new(@"^#vars\s*$", RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);

    public int Order => 0;

    public IEnumerable<ICommand> Create(string replCommand)
    {
        if (!Regex.IsMatch(replCommand))
        {
            yield break;
        }

        log.Trace(() => [new Text("REPL vars")]);
        yield return VarsCommand.Shared;
    }
}
