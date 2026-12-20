// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using System.Diagnostics;
using HostApi;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

[ExcludeFromCodeCoverage]
internal class CSharpScriptRunner(
    ILog<CSharpScriptRunner> log,
    IPresenter<ScriptState<object>> scriptStatePresenter,
    IPresenter<CompilationDiagnostics> diagnosticsPresenter,
    // ReSharper disable once ParameterTypeCanBeEnumerable.Local
    IReadOnlyCollection<IScriptOptionsFactory> scriptOptionsFactories,
    IExitCodeParser exitCodeParser,
    ISettings settings,
    IScriptStateHolder scriptStateHolder,
    ISettingGetter<PrintTime> printTime,
    IStdOut stdOut) : ICSharpScriptRunner
{
    private ScriptState<object>? ScriptState
    {
        get => scriptStateHolder.State;
        set => scriptStateHolder.State = value;
    }

    public CommandResult Run(ICommand sourceCommand, string script)
    {
        var success = true;
        try
        {
            var options = scriptOptionsFactories.Aggregate(ScriptOptions.Default, (current, scriptOptionsFactory) => scriptOptionsFactory.Create(current));
            var stopwatch = new Stopwatch();
            stopwatch.Start();

            ScriptState =
                (ScriptState ?? CSharpScript.RunAsync(string.Empty, options).Result)
                .ContinueWithAsync(
                    script,
                    options,
                    exception =>
                    {
                        success = false;
                        log.Trace(() => [new Text($"Exception: {exception}.")]);
                        log.Error(ErrorId.Exception, exception);
                        return true;
                    })
                .Result;

            stopwatch.Stop();
            log.Trace(() => [new Text($"Time Elapsed {stopwatch.Elapsed:g}")]);
            if (printTime.GetSetting() == PrintTime.On)
            {
                stdOut.WriteLine(new Text($"Time Elapsed {TimeText.Format(stopwatch.Elapsed)}", Color.Details));
            }
            diagnosticsPresenter.Show(new CompilationDiagnostics(sourceCommand, ScriptState.Script.GetCompilation().GetDiagnostics().ToList().AsReadOnly()));
            if (ScriptState.ReturnValue != null)
            {
                if (settings.InteractionMode == InteractionMode.NonInteractive
                    && success
                    && exitCodeParser.TryParse(ScriptState.ReturnValue, out var exitCode))
                {
                    return new CommandResult(sourceCommand, success, exitCode);
                }

                log.Trace(() => [new Text("The return value is \""), new Text(ScriptState.ReturnValue.ToString() ?? "empty"), new Text("\".")]);
            }
            else
            {
                log.Trace(() => [new Text("The return value is \"null\".")]);
            }
        }
        catch (CompilationErrorException e)
        {
            diagnosticsPresenter.Show(new CompilationDiagnostics(sourceCommand, e.Diagnostics.ToList().AsReadOnly()));
            success = false;
        }
        finally
        {
            if (ScriptState != null)
            {
                scriptStatePresenter.Show(ScriptState);
            }
        }

        return new CommandResult(sourceCommand, success);
    }

    public void Reset()
    {
        log.Trace(() => [new Text("Reset state.")]);
        ScriptState = null;
    }
}