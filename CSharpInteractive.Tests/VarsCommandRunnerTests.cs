namespace CSharpInteractive.Tests;

using HostApi;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using Environment = System.Environment;

public class VarsCommandRunnerTests
{
    private readonly Mock<IScriptStateHolder> _scriptStateHolder = new();
    private readonly Mock<HostApi.IProperties> _properties = new();
    private readonly Mock<IStdOut> _stdOut = new();
    private readonly List<string> _out = [];

    public VarsCommandRunnerTests()
    {
        _properties.Setup(i => i.GetEnumerator()).Returns(() => Enumerable.Empty<KeyValuePair<string, string>>().GetEnumerator());
        _stdOut.Setup(i => i.WriteLine(It.IsAny<Text[]>())).Callback<Text[]>(text => _out.Add(string.Join(string.Empty, text.Select(i => i.Value))));
    }

    [Fact]
    public async Task ShouldShowVariablesDefinedInTheRepl()
    {
        // Given
        var state = await CSharpScript.RunAsync<object>("var x = 42;", ScriptOptions.Default);
        _scriptStateHolder.SetupGet(i => i.State).Returns(state);
        var runner = CreateInstance();

        // When
        var result = runner.TryRun(VarsCommand.Shared);

        // Then
        result.Success.ShouldBe(true);
        _out.ShouldContain("Variables:");
        _out.Any(i => i.Contains("Int32 x = 42")).ShouldBeTrue();
    }

    [Fact]
    public void ShouldShowPropertiesDefinedInTheRepl()
    {
        // Given
        _scriptStateHolder.SetupGet(i => i.State).Returns((ScriptState<object>?)null);
        _properties.Setup(i => i.GetEnumerator()).Returns(() =>
            new Dictionary<string, string> {["abc"] = "123"}.GetEnumerator());
        var runner = CreateInstance();

        // When
        var result = runner.TryRun(VarsCommand.Shared);

        // Then
        result.Success.ShouldBe(true);
        _out.ShouldContain("Properties:");
        _out.Any(i => i.Contains("Props[\"abc\"] = \"123\"")).ShouldBeTrue();
    }

    [Fact]
    public void ShouldReportWhenNoVariablesAreDefined()
    {
        // Given
        _scriptStateHolder.SetupGet(i => i.State).Returns((ScriptState<object>?)null);
        var runner = CreateInstance();

        // When
        var result = runner.TryRun(VarsCommand.Shared);

        // Then
        result.Success.ShouldBe(true);
        _out.ShouldContain("No variables defined.");
    }

    [Fact]
    public void ShouldSkipOtherCommand()
    {
        // Given
        var runner = CreateInstance();

        // When
        var result = runner.TryRun(HelpCommand.Shared);

        // Then
        result.Success.ShouldBeNull();
    }

    private VarsCommandRunner CreateInstance() =>
        new(_scriptStateHolder.Object, _properties.Object, _stdOut.Object);
}
