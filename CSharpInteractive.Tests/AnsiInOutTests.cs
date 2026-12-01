namespace CSharpInteractive.Tests;

public class AnsiInOutTests
{
    private readonly Mock<IColorTheme> _colorTheme = new();
    private readonly FakeOutputDevice _device = new();

    public AnsiInOutTests()
    {
        _colorTheme.Setup(i => i.GetAnsiColor(It.IsAny<Color>())).Returns<Color>(color => color switch
        {
            Color.Default => "39",
            Color.Error => "31",
            Color.Warning => "33",
            Color.Highlighted => "36",
            _ => "0"
        });
    }

    [Fact]
    public void ShouldEscapeColoredText()
    {
        // Given
        var stdOut = (IStdOut)CreateInstance();

        // When
        stdOut.WriteLine(new Text("abc", Color.Warning));

        // Then
        _device.OutText.ShouldBe($"\e[33mabc\e[39m{Text.NewLine.Value}");
    }

    [Fact]
    public void ShouldNotEscapeDefaultColor()
    {
        // Given
        var stdOut = (IStdOut)CreateInstance();

        // When
        stdOut.WriteLine(new Text("abc"));

        // Then
        _device.OutText.ShouldBe($"abc{Text.NewLine.Value}");
    }

    [Fact]
    public void ShouldUseErrorColorForStdErrWithDefaultColor()
    {
        // Given
        var stdErr = (IStdErr)CreateInstance();

        // When
        stdErr.WriteLine(new Text("err"));

        // Then
        _device.ErrorText.ShouldBe($"\e[31merr\e[39m{Text.NewLine.Value}");
        _device.OutText.ShouldBeEmpty();
    }

    [Fact]
    public void ShouldNotEscapeWhenColorIsDisabled()
    {
        // Given
        var colorPolicy = new Mock<IColorPolicy>();
        colorPolicy.Setup(i => i.SupportsAnsiColor(It.IsAny<StandardStream>())).Returns(false);
        var stdOut = (IStdOut)CreateInstance(colorPolicy.Object);

        // When
        stdOut.WriteLine(new Text("abc", Color.Warning));

        // Then
        _device.OutText.ShouldBe($"abc{Text.NewLine.Value}");
    }

    [Fact]
    public void ShouldNotEscapeOnRedirectedStream()
    {
        // Given
        _device.WithRedirectedStreams();
        var stdOut = (IStdOut)CreateInstance(CreateColorPolicy());

        // When
        stdOut.WriteLine(new Text("abc", Color.Warning));

        // Then
        _device.OutText.ShouldBe($"abc{Text.NewLine.Value}");
    }

    [Fact]
    public void ShouldEscapeOnRedirectedStreamWhenForced()
    {
        // Given
        _device.WithRedirectedStreams();
        var stdOut = (IStdOut)CreateInstance(CreateColorPolicy(ColorPolicy.ForceColorVariableName));

        // When
        stdOut.WriteLine(new Text("abc", Color.Warning));

        // Then
        _device.OutText.ShouldBe($"\e[33mabc\e[39m{Text.NewLine.Value}");
    }

    [Fact]
    public void ShouldNotEscapeWhenNoColor()
    {
        // Given
        var stdOut = (IStdOut)CreateInstance(CreateColorPolicy(ColorPolicy.NoColorVariableName));

        // When
        stdOut.WriteLine(new Text("abc", Color.Warning));

        // Then
        _device.OutText.ShouldBe($"abc{Text.NewLine.Value}");
    }

    private ColorPolicy CreateColorPolicy(params string[] definedVariables)
    {
        var variables = new Dictionary<string, string>();
        foreach (var name in definedVariables)
        {
            variables[name] = "1";
        }

        var hostEnvironment = new Mock<IHostEnvironment>();
        hostEnvironment.Setup(i => i.GetEnvironmentVariable(It.IsAny<string>()))
            .Returns<string>(name => variables.TryGetValue(name, out var value) ? value : null);
        return new ColorPolicy(hostEnvironment.Object, _device);
    }

    private AnsiInOut CreateInstance(IColorPolicy? colorPolicy = null) =>
        new(_colorTheme.Object, _device, new OutputGate(), colorPolicy ?? Mock.Of<IColorPolicy>(i => i.SupportsAnsiColor(It.IsAny<StandardStream>()) == true));
}
