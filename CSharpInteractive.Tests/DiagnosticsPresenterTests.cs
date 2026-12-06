namespace CSharpInteractive.Tests;

using System.Collections.ObjectModel;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

public class DiagnosticsPresenterTests
{
    private const string Text = "class A\r\n{\r\n    void M() {}\r\n}\r\n";

    private readonly Mock<ILog<DiagnosticsPresenter>> _log = new();
    private readonly Mock<IErrorContext> _errorContext = new();

    [Fact]
    public void ShouldPassTheLocationOfAnError()
    {
        // Given
        var presenter = CreateInstance();
        // The identifier of the type on the second line, starting from ten characters from the line start.
        var start = Text.IndexOf("void", StringComparison.Ordinal);
        var diagnostics = GetDiagnostics(DiagnosticSeverity.Error, "CS0103", start, 4);

        // When
        presenter.Show(new CompilationDiagnostics(Mock.Of<ICommand>(), diagnostics));

        // Then
        _log.Verify(i => i.Error(
            It.IsAny<ErrorId>(),
            new SourceLocation("a.cs", 3, 5, null, 9, "CS0103"),
            It.IsAny<Text[]>()));
    }

    [Fact]
    public void ShouldPassTheLocationOfAWarning()
    {
        // Given
        var presenter = CreateInstance();
        var diagnostics = GetDiagnostics(DiagnosticSeverity.Warning, "CS0219", 0, 5);

        // When
        presenter.Show(new CompilationDiagnostics(Mock.Of<ICommand>(), diagnostics));

        // Then
        _log.Verify(i => i.Warning(
            new SourceLocation("a.cs", 1, 1, null, 6, "CS0219"),
            It.IsAny<Text[]>()));
    }

    [Fact]
    public void ShouldPassTheEndLineOfAMultiLineDiagnostic()
    {
        // Given
        var presenter = CreateInstance();
        var diagnostics = GetDiagnostics(DiagnosticSeverity.Error, "CS1513", 0, Text.Length);

        // When
        presenter.Show(new CompilationDiagnostics(Mock.Of<ICommand>(), diagnostics));

        // Then
        _log.Verify(i => i.Error(
            It.IsAny<ErrorId>(),
            It.Is<SourceLocation>(location => location.Line == 1 && location.EndLine == 5),
            It.IsAny<Text[]>()));
    }

    [Fact]
    public void ShouldNotPassALocationWhenTheDiagnosticHasNoFile()
    {
        // Given
        var presenter = CreateInstance();
        var diagnostics = new List<Diagnostic>
        {
            Diagnostic.Create(
                new DiagnosticDescriptor("CS0001", "Title", "Abc", "Category", DiagnosticSeverity.Warning, true),
                null)
        }.AsReadOnly();

        // When
        presenter.Show(new CompilationDiagnostics(Mock.Of<ICommand>(), diagnostics));

        // Then
        _log.Verify(i => i.Warning(
            It.Is<SourceLocation>(location => location.IsEmpty && location.Code == "CS0001"),
            It.IsAny<Text[]>()));
    }

    private static ReadOnlyCollection<Diagnostic> GetDiagnostics(
        DiagnosticSeverity severity,
        string id,
        int start,
        int length)
    {
        var tree = CSharpSyntaxTree.ParseText(Text, new CSharpParseOptions(), "a.cs");
        var location = tree.GetLocation(TextSpan.FromBounds(start, start + length));
        var descriptor = new DiagnosticDescriptor(id, "Title", "Abc", "Category", severity, true);
        return new List<Diagnostic> { Diagnostic.Create(descriptor, location) }.AsReadOnly();
    }

    private DiagnosticsPresenter CreateInstance() => new(_log.Object, _errorContext.Object);
}
