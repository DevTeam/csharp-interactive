// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using System.Text;
using HostApi;
using Microsoft.CodeAnalysis.Scripting;

[ExcludeFromCodeCoverage]
internal class ScriptStatePresenter(
    ILog<ScriptStatePresenter> log,
    IProperties properties,
    ISettings settings,
    IStdOut stdOut) : IPresenter<ScriptState<object>>
{
    private const string Tab = " ";
    private static readonly IEnumerable<Text> EmptyLine = [Text.NewLine];

    public void Show(ScriptState<object> data)
    {
        ShowReturnValue(data);

        if (data.Variables.Any())
        {
            log.Trace(() =>
            {
                var vars = GetTrace(
                    "Variables",
                    (
                        from variable in data.Variables
                        group variable by variable.Name
                        into gr
                        select gr.Last())
                    .Select(GetVariablyTrace));

                var props = GetTrace(
                    "Properties",
                    properties.Select(i => $"{Tab}Props[\"{i.Key}\"] = \"{i.Value}\""));

                return [.. EmptyLine, .. vars, .. EmptyLine, .. props];
            });
        }
        else
        {
            log.Trace(() => [new Text("No variables defined.")]);
        }
    }

    /// <summary>
    /// Shows the value of the submitted code, so an expression of the REPL answers with its result.
    /// </summary>
    /// <remarks>
    /// A value of a script is its exit code, so nothing is shown outside the REPL. A submission that is a statement
    /// has no value at all: a variable declaration or a call of a method that returns nothing stays silent.
    /// </remarks>
    private void ShowReturnValue(ScriptState<object> data)
    {
        if (settings.InteractionMode != InteractionMode.Interactive || data.ReturnValue == null)
        {
            return;
        }

        stdOut.WriteLine(new Text(data.ReturnValue.ToString() ?? string.Empty, Color.Highlighted));
    }

    private static IEnumerable<Text> GetTrace(string name, IEnumerable<string> items) =>
        new[] {new Text($"{name}:")}.Concat(items.Select(i => new[] {Text.NewLine, new Text($"{Tab}{i}")}).SelectMany(i => i));

    private static string GetVariablyTrace(ScriptVariable variable)
    {
        try
        {
            var sb = new StringBuilder(Tab);
            if (variable.IsReadOnly)
            {
                sb.Append("readonly ");
            }

            sb.Append(variable.Type.Name);
            sb.Append(' ');
            sb.Append(variable.Name);
            sb.Append(" = ");
            sb.Append(variable.Value);
            return sb.ToString();
        }
        catch
        {
            return variable.ToString() ?? "null";
        }
    }
}
