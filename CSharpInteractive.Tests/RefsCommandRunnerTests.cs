namespace CSharpInteractive.Tests;

using HostApi;

public class RefsCommandRunnerTests
{
    private readonly Mock<IReferenceRegistry> _referenceRegistry = new();
    private readonly Mock<IStdOut> _stdOut = new();
    private readonly List<string> _out = [];

    public RefsCommandRunnerTests()
    {
        _stdOut.Setup(i => i.WriteLine(It.IsAny<Text[]>())).Callback<Text[]>(text => _out.Add(string.Join(string.Empty, text.Select(i => i.Value))));
    }

    [Fact]
    public void ShouldShowReferences()
    {
        // Given
        _referenceRegistry.SetupGet(i => i.References).Returns(["B.dll", "A.dll"]);
        var runner = CreateInstance();

        // When
        var result = runner.TryRun(RefsCommand.Shared);

        // Then
        result.Success.ShouldBe(true);
        _out.ShouldContain("References:");
        _out.ShouldContain("  A.dll");
        _out.ShouldContain("  B.dll");
    }

    [Fact]
    public void ShouldReportWhenThereAreNoReferences()
    {
        // Given
        _referenceRegistry.SetupGet(i => i.References).Returns([]);
        var runner = CreateInstance();

        // When
        var result = runner.TryRun(RefsCommand.Shared);

        // Then
        result.Success.ShouldBe(true);
        _out.ShouldContain("No references added.");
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

    private RefsCommandRunner CreateInstance() =>
        new(_referenceRegistry.Object, _stdOut.Object);
}
