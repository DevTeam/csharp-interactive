namespace CSharpInteractive.Tests;

// ReSharper disable UnusedMember.Global

/// <summary>
/// Verifies the contracts of overload resolution for <see cref="IHost"/>:
/// text with a color must be treated as text, not as a value converted by <c>ToString()</c>.
/// These tests are compiled against the real interface, so a call that becomes ambiguous (CS0121)
/// or lands the wrong overload breaks the build or the assertion.
/// </summary>
public class HostApiContractTests
{
    private const string GenericCall = "WriteLine<T>";
    private const string TextArrayCall = "WriteLine(Text[])";
    private const string TextCall = "WriteLine(Text)";
    private const string ErrorTextArrayCall = "Error(string, Text[])";
    private const string ErrorTextCall = "Error(Text[])";
    private const string ErrorStringCall = "Error(string, string?)";
    private const string ErrorIdTextCall = "Error(string, Text)";

    [Fact]
    public void ShouldResolveWriteLineOfColoredTextAsSingleText()
    {
        // Given
        var (host, recorder) = CreateHost();

        // When
        host.WriteLine(new Text("X", Color.Highlighted));

        // Then
        recorder.Calls.ShouldBe([TextCall]);
        recorder.Lines.ShouldBe([new Text("X", Color.Highlighted)]);
    }

    [Fact]
    public void ShouldResolveWriteLineOfTextAsSingleText()
    {
        // Given
        var (host, recorder) = CreateHost();

        // When
        host.WriteLine(new Text("X"));

        // Then
        recorder.Calls.ShouldBe([TextCall]);
        recorder.Lines.ShouldBe([new Text("X")]);
    }

    [Fact]
    public void ShouldResolveWriteLineOfColoredStringAsSingleText()
    {
        // Given
        var (host, recorder) = CreateHost();

        // When
        host.WriteLine("X".WithColor(Color.Highlighted));

        // Then
        recorder.Calls.ShouldBe([TextCall]);
        recorder.Lines.ShouldBe([new Text("X", Color.Highlighted)]);
    }

    [Fact]
    public void ShouldResolveWriteLineOfSeveralTextsAsTextArray()
    {
        // Given
        var (host, recorder) = CreateHost();

        // When
        host.WriteLine(new Text("a"), new Text("b", Color.Highlighted));

        // Then
        recorder.Calls.ShouldBe([TextArrayCall]);
        recorder.Lines.ShouldBe([new Text("a"), new Text("b", Color.Highlighted)]);
    }

    [Fact]
    public void ShouldResolveWriteLineOfNumberAsGeneric()
    {
        // Given
        var (host, recorder) = CreateHost();

        // When
        host.WriteLine(42);

        // Then
        recorder.Calls.ShouldBe([GenericCall]);
        recorder.Lines.ShouldBe([new Text("42")]);
    }

    [Fact]
    public void ShouldResolveWriteLineOfStringAndColorAsGeneric()
    {
        // Given
        var (host, recorder) = CreateHost();

        // When
        host.WriteLine("Hello !!!", Color.Highlighted);

        // Then
        recorder.Calls.ShouldBe([GenericCall]);
        recorder.Lines.ShouldBe([new Text("Hello !!!", Color.Highlighted)]);
    }

    [Fact]
    public void ShouldWritePlainStringWithoutColor()
    {
        // Given
        var (host, recorder) = CreateHost();

        // When
        host.WriteLine("plain");

        // Then
        recorder.Lines.Count.ShouldBe(1);
        recorder.Lines[0].Value.ShouldBe("plain");
        recorder.Lines[0].Color.ShouldBe(Color.Default);
    }

    [Fact]
    public void ShouldResolveErrorWithIdAndTextAsIdPlusSingleText()
    {
        // Given
        var (host, recorder) = CreateHost();

        // When
        host.Error("ERR1", new Text("detail"));

        // Then
        recorder.Calls.ShouldBe([ErrorIdTextCall]);
        recorder.ErrorIds.ShouldBe(["ERR1"]);
        recorder.Lines.ShouldBe([new Text("detail")]);
    }

    [Fact]
    public void ShouldResolveErrorWithIdAndColoredStringAsIdPlusSingleText()
    {
        // Given
        var (host, recorder) = CreateHost();

        // When
        host.Error("ERR1", "detail".WithColor(Color.Error));

        // Then
        recorder.Calls.ShouldBe([ErrorIdTextCall]);
        recorder.ErrorIds.ShouldBe(["ERR1"]);
        recorder.Lines.ShouldBe([new Text("detail", Color.Error)]);
    }

    [Fact]
    public void ShouldResolveErrorWithIdAndSeveralTextsAsIdPlusTextArray()
    {
        // Given
        var (host, recorder) = CreateHost();

        // When
        host.Error("ERR1", new Text("a"), new Text("b"));

        // Then
        recorder.Calls.ShouldBe([ErrorTextArrayCall]);
        recorder.ErrorIds.ShouldBe(["ERR1"]);
        recorder.Lines.ShouldBe([new Text("a"), new Text("b")]);
    }

    [Fact]
    public void ShouldResolveErrorWithoutIdAsString()
    {
        // Given
        var (host, recorder) = CreateHost();

        // When
        host.Error("text");

        // Then
        recorder.Calls.ShouldBe([ErrorStringCall]);
        recorder.Lines.ShouldBe([new Text("text")]);
    }

    [Fact]
    public void ShouldResolveErrorWithSeveralTextsAsTextArray()
    {
        // Given
        var (host, recorder) = CreateHost();

        // When
        host.Error(new Text("a"), new Text("b"));

        // Then
        recorder.Calls.ShouldBe([ErrorTextCall]);
        recorder.Lines.ShouldBe([new Text("a"), new Text("b")]);
    }

    [Fact]
    public void ShouldResolveErrorWithMessageAndIdAsString()
    {
        // Given
        var (host, recorder) = CreateHost();

        // When
        host.Error("Error details", "ERR327");

        // Then
        recorder.Calls.ShouldBe([ErrorStringCall]);
        recorder.ErrorIds.ShouldBe(["ERR327"]);
    }

    [Fact]
    public void ShouldNotResolveSingleStringErrorAsStringAndText()
    {
        // Given
        // A lone string must stay a message without an identifier, not move to Error(string, Text).
        var (host, recorder) = CreateHost();

        // When
        host.Error("Error info");

        // Then
        recorder.Calls.ShouldBe([ErrorStringCall]);
        recorder.ErrorIds.ShouldBe([string.Empty]);
        recorder.Lines.ShouldBe([new Text("Error info")]);
    }

    [Fact]
    public void ShouldSendErrorWithIdAndSeveralTextsThroughRealId()
    {
        // Given
        // Two texts keep the params overload, but the identifier must still reach the log.
        var (host, recorder) = CreateHost();

        // When
        host.Error("MyId", new Text("Some "), new Text("error", Color.Error));

        // Then
        recorder.Calls.ShouldBe([ErrorTextArrayCall]);
        recorder.ErrorIds.ShouldBe(["MyId"]);
        recorder.Lines.ShouldBe([new Text("Some "), new Text("error", Color.Error)]);
    }

    [Fact]
    public void ShouldNotIncludeColorIntoTextToString()
    {
        // When
        var text = new Text("X", Color.Highlighted);

        // Then
        text.ToString().ShouldBe("X");
    }

    [Fact]
    public void ShouldNotIncludeColorIntoColoredStringToString()
    {
        // When
        var text = "X".WithColor(Color.Highlighted);

        // Then
        text.ToString().ShouldBe("X");
    }

    [Fact]
    public void ShouldNotIncludeColorWhenTextIsFormattedIntoString()
    {
        // When
        var actual = $"Value: {new Text("X", Color.Highlighted)}";

        // Then
        actual.ShouldBe("Value: X");
    }

    [Fact]
    public void ShouldConvertStringConcatenationWithTextToStringArray()
    {
        // Given
        // "prefix" is implicitly converted to Text, and Text + Text yields Text[] by design.
        Text prefix = "Value: ";

        // When
        var actual = prefix + new Text("X", Color.Highlighted);

        // Then
        actual.ShouldBe([new Text("Value: "), new Text("X", Color.Highlighted)]);
    }

    private static (IHost Host, RecordingHost Recorder) CreateHost()
    {
        var recorder = new RecordingHost();
        return (recorder, recorder);
    }

    private class RecordingHost : IHost
    {
        public List<string> Calls { get; } = [];

        public List<Text> Lines { get; } = [];

        public List<string> ErrorIds { get; } = [];

        public IReadOnlyList<string> Args { get; } = [];

        public IProperties Props { get; } = Mock.Of<IProperties>();

        public void WriteLine() => Calls.Add("WriteLine()");

        public void WriteLine<T>(T line, Color color = Color.Default)
        {
            Calls.Add(GenericCall);
            Lines.Add(new Text(line?.ToString() ?? string.Empty, color));
        }

        public void WriteLine(params Text[] line)
        {
            Calls.Add(TextArrayCall);
            Lines.AddRange(line);
        }

        public void WriteLine(Text line)
        {
            Calls.Add(TextCall);
            Lines.Add(line);
        }

        public void Error(string? error, string? errorId = null)
        {
            Calls.Add(ErrorStringCall);
            ErrorIds.Add(errorId ?? string.Empty);
            Lines.Add(new Text(error ?? string.Empty));
        }

        public void Error(params Text[] error)
        {
            Calls.Add(ErrorTextCall);
            Lines.AddRange(error);
        }

        public void Error(string errorId, params Text[] error)
        {
            Calls.Add(ErrorTextArrayCall);
            ErrorIds.Add(errorId);
            Lines.AddRange(error);
        }

        public void Error(string errorId, Text error)
        {
            Calls.Add(ErrorIdTextCall);
            ErrorIds.Add(errorId);
            Lines.Add(error);
        }

        public void Warning(string? warning) { }

        public void Warning(params Text[] warning) { }

        public void Summary(string? summary) { }

        public void Summary(params Text[] summary) { }

        public void Info(string? text) { }

        public void Info(params Text[] text) { }

        public void Trace(string? trace, string? origin = null) { }

        public void Trace(params Text[] trace) { }

        public T GetService<T>() => default!;
    }
}
