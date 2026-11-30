namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

[SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments")]
public class RustEnvironmentTests
{
    private readonly Mock<IEnvironment> _environment = new();
    private readonly Mock<IFileExplorer> _fileExplorer = new();

    [Theory]
    [InlineData("Windows", "cargo.exe", "rustc.exe")]
    [InlineData("Linux", "cargo", "rustc")]
    [InlineData("FreeBSD", "cargo", "rustc")]
    [InlineData("Unknown", "cargo", "rustc")]
    public void ShouldFindPaths(string platform, string defaultCargoPath, string defaultRustcPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(defaultCargoPath, "RUSTUP_HOME", "CARGO_HOME")).Returns(["Abc", "Xyz"]);
        _fileExplorer.Setup(i => i.FindFiles(defaultRustcPath, "RUSTUP_HOME", "CARGO_HOME")).Returns(["Def"]);

        // When
        var instance = CreateInstance();

        // Then
        instance.CargoPath.ShouldBe("Abc");
        instance.RustcPath.ShouldBe("Def");
    }

    [Theory]
    [InlineData("Windows", "cargo.exe", "rustc.exe")]
    [InlineData("Linux", "cargo", "rustc")]
    [InlineData("FreeBSD", "cargo", "rustc")]
    [InlineData("Unknown", "cargo", "rustc")]
    public void ShouldProvideDefaultPathsWhenNoFiles(string platform, string defaultCargoPath, string defaultRustcPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "RUSTUP_HOME", "CARGO_HOME")).Returns([]);

        // When
        var instance = CreateInstance();

        // Then
        instance.CargoPath.ShouldBe(defaultCargoPath);
        instance.RustcPath.ShouldBe(defaultRustcPath);
    }

    [Theory]
    [InlineData("Windows", "cargo.exe", "rustc.exe")]
    [InlineData("Linux", "cargo", "rustc")]
    public void ShouldProvideDefaultPathsWhenException(string platform, string defaultCargoPath, string defaultRustcPath)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "RUSTUP_HOME", "CARGO_HOME")).Throws<Exception>();

        // When
        var instance = CreateInstance();

        // Then
        instance.CargoPath.ShouldBe(defaultCargoPath);
        instance.RustcPath.ShouldBe(defaultRustcPath);
    }

    [Fact]
    public void ShouldTracePaths()
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create("Linux"));
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "RUSTUP_HOME", "CARGO_HOME")).Returns([]);

        // When
        var instance = CreateInstance();
        var trace = instance.Trace.ToArray();

        // Then
        trace.Select(i => i.Value).ShouldBe(["CargoPath: cargo", Text.NewLine.Value, "RustcPath: rustc", Text.NewLine.Value]);
    }

    private RustEnvironment CreateInstance() =>
        new(_environment.Object, _fileExplorer.Object);
}
