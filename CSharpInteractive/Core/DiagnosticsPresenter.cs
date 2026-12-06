// ReSharper disable ClassNeverInstantiated.Global
// ReSharper disable SwitchStatementHandlesSomeKnownEnumValuesWithDefault

namespace CSharpInteractive.Core;

using HostApi;
using Microsoft.CodeAnalysis;

[ExcludeFromCodeCoverage]
internal class DiagnosticsPresenter(ILog<DiagnosticsPresenter> log, IErrorContext errorContext) : IPresenter<CompilationDiagnostics>
{
    public void Show(CompilationDiagnostics data)
    {
        var (sourceCommand, readOnlyCollection) = data;
        var prefix = Text.Empty;
        if (errorContext.TryGetSourceName(out var name))
        {
            prefix = new Text(name + " ");
        }

        foreach (var diagnostic in readOnlyCollection)
        {
            switch (diagnostic.Severity)
            {
                case DiagnosticSeverity.Hidden:
                    log.Trace(() => [prefix, new Text(diagnostic.ToString())]);
                    break;

                case DiagnosticSeverity.Info:
                    log.Info(prefix, new Text(diagnostic.ToString()));
                    break;

                case DiagnosticSeverity.Warning:
                    log.Warning(GetLocation(diagnostic), prefix, new Text(diagnostic.ToString(), Color.Warning));
                    break;

                case DiagnosticSeverity.Error:
                    var errorId = $"{GetProperty(diagnostic.Id, string.Empty)},{diagnostic.Location.SourceSpan.Start},{diagnostic.Location.SourceSpan.Length}{GetProperty(GetFileName(sourceCommand.Name))}";
                    log.Error(new ErrorId(errorId), GetLocation(diagnostic), prefix, new Text(diagnostic.ToString(), Color.Error));
                    break;
            }
        }
    }

    private static SourceLocation GetLocation(Diagnostic diagnostic)
    {
        // A diagnostic of a script that has no file, for example a reference to a missing assembly, has no
        // place to point at, so only its code is kept.
        if (!diagnostic.Location.IsInSource)
        {
            return new SourceLocation(Code: diagnostic.Id);
        }

        var lineSpan = diagnostic.Location.GetMappedLineSpan();
        var start = lineSpan.StartLinePosition;
        var end = lineSpan.EndLinePosition;

        // Roslyn counts lines and columns from zero, while a person and a CI service count them from one.
        var line = start.Line + 1;
        var endLine = end.Line + 1;
        return new SourceLocation(
            lineSpan.Path,
            line,
            start.Character + 1,
            endLine == line ? null : endLine,
            end.Character + 1,
            diagnostic.Id);
    }

    private static string GetProperty(string? value, string prefix = ",") =>
        string.IsNullOrWhiteSpace(value) ? string.Empty : $"{prefix}{value}";

    private static string GetFileName(string file)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(file))
            {
                return Path.GetFileName(file);
            }
        }
        catch
        {
            // ignored
        }

        return string.Empty;
    }
}