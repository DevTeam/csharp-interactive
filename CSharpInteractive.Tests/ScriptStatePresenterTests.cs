namespace CSharpInteractive.Tests;

using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

public class ScriptStatePresenterTests
{
    private readonly Mock<ILog<ScriptStatePresenter>> _log = new();
    private readonly Mock<IProperties> _properties = new();
    private readonly Mock<ISettings> _settings = new();
    private readonly Mock<IStdOut> _stdOut = new();
    private readonly List<Text> _out = [];

    public ScriptStatePresenterTests()
    {
        _properties.Setup(i => i.GetEnumerator()).Returns(() => Enumerable.Empty<KeyValuePair<string, string>>().GetEnumerator());
        _stdOut.Setup(i => i.WriteLine(It.IsAny<Text[]>())).Callback<Text[]>(_out.AddRange);
        _stdOut.Setup(i => i.Write(It.IsAny<Text[]>())).Callback<Text[]>(_out.AddRange);
    }

    [Fact]
    public void ShouldShowTheValueOfAnExpressionInTheRepl()
    {
        // Given
        _settings.SetupGet(i => i.InteractionMode).Returns(InteractionMode.Interactive);
        var presenter = CreateInstance();

        // When
        presenter.Show(GetState("1 + 1"));

        // Then
        _out.ShouldBe([new Text("2", Color.Highlighted)]);
    }

    [Fact]
    public void ShouldNotShowTheValueOutsideTheRepl()
    {
        // Given
        // The value of a script is its exit code, so the script run must not print it as an answer.
        _settings.SetupGet(i => i.InteractionMode).Returns(InteractionMode.NonInteractive);
        var presenter = CreateInstance();

        // When
        presenter.Show(GetState("1 + 1"));

        // Then
        _out.ShouldBeEmpty();
    }

    [Fact]
    public void ShouldKeepSilentWhenTheSubmissionHasNoValue()
    {
        // Given
        _settings.SetupGet(i => i.InteractionMode).Returns(InteractionMode.Interactive);
        var presenter = CreateInstance();

        // When
        presenter.Show(GetState("var i = 10;"));

        // Then
        _out.ShouldBeEmpty();
    }

    private ScriptStatePresenter CreateInstance() =>
        new(_log.Object, _properties.Object, _settings.Object, _stdOut.Object);

    private static ScriptState<object> GetState(string code) =>
        CSharpScript.RunAsync<object>(code, ScriptOptions.Default).Result;
}
