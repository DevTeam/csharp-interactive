namespace CSharpInteractive.Tests;

public class ColorPolicyTests
{
    private readonly FakeOutputDevice _device = new();
    private readonly Dictionary<string, string> _variables = [];

    [Fact]
    public void ShouldSupportColorOnTerminal()
    {
        // Given
        var policy = CreateInstance();

        // When
        var consoleColor = policy.SupportsConsoleColor(StandardStream.Out);
        var ansiColor = policy.SupportsAnsiColor(StandardStream.Out);

        // Then
        consoleColor.ShouldBeTrue();
        ansiColor.ShouldBeTrue();
    }

    [Fact]
    public void ShouldNotSupportConsoleColorOnRedirectedStream()
    {
        // Given
        _device.WithRedirectedStreams();
        var policy = CreateInstance();

        // When
        var actual = policy.SupportsConsoleColor(StandardStream.Out);

        // Then
        actual.ShouldBeFalse();
    }

    [Fact]
    public void ShouldNotSupportAnsiColorOnRedirectedStream()
    {
        // Given
        _device.WithRedirectedStreams();
        var policy = CreateInstance();

        // When
        var actual = policy.SupportsAnsiColor(StandardStream.Error);

        // Then
        actual.ShouldBeFalse();
    }

    [Fact]
    public void ShouldSupportAnsiColorOnRedirectedStreamWhenForced()
    {
        // Given
        _device.WithRedirectedStreams();
        _variables[ColorPolicy.ForceColorVariableName] = "1";
        var policy = CreateInstance();

        // When
        var actual = policy.SupportsAnsiColor(StandardStream.Out);

        // Then
        actual.ShouldBeTrue();
    }

    [Theory]
    [InlineData(ColorPolicy.NoColorVariableName)]
    [InlineData(ColorPolicy.NoColorVariableName, ColorPolicy.ForceColorVariableName)]
    internal void ShouldNotSupportAnyColorWhenNoColor(params string[] definedVariables)
    {
        // Given
        foreach (var name in definedVariables)
        {
            _variables[name] = "1";
        }

        var policy = CreateInstance();

        // When
        var consoleColor = policy.SupportsConsoleColor(StandardStream.Out);
        var ansiColor = policy.SupportsAnsiColor(StandardStream.Out);

        // Then
        consoleColor.ShouldBeFalse();
        ansiColor.ShouldBeFalse();
    }

    [Fact]
    public void ShouldIgnoreEmptyNoColor()
    {
        // Given
        _variables[ColorPolicy.NoColorVariableName] = "  ";
        var policy = CreateInstance();

        // When
        var actual = policy.SupportsAnsiColor(StandardStream.Out);

        // Then
        actual.ShouldBeTrue();
    }

    [Fact]
    public void ShouldNotSupportAnsiColorForDumbTerminal()
    {
        // Given
        _variables[ColorPolicy.TermVariableName] = "dumb";
        var policy = CreateInstance();

        // When
        var actual = policy.SupportsAnsiColor(StandardStream.Out);

        // Then
        actual.ShouldBeFalse();
    }

    [Fact]
    public void ShouldKeepConsoleColorForDumbTerminal()
    {
        // Given
        _variables[ColorPolicy.TermVariableName] = "dumb";
        var policy = CreateInstance();

        // When
        var actual = policy.SupportsConsoleColor(StandardStream.Out);

        // Then
        actual.ShouldBeTrue();
    }

    private ColorPolicy CreateInstance()
    {
        var hostEnvironment = new Mock<IHostEnvironment>();
        hostEnvironment.Setup(i => i.GetEnvironmentVariable(It.IsAny<string>()))
            .Returns<string>(name => _variables.TryGetValue(name, out var value) ? value : null);
        return new ColorPolicy(hostEnvironment.Object, _device);
    }
}
