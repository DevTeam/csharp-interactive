namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

[SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments")]
public class CMakeEnvironmentTests
{
    private readonly Mock<IEnvironment> _environment = new();
    private readonly Mock<IFileExplorer> _fileExplorer = new();

    [Theory]
    [InlineData("Windows", "cmake.exe", "ctest.exe", "cpack.exe")]
    [InlineData("Linux", "cmake", "ctest", "cpack")]
    [InlineData("FreeBSD", "cmake", "ctest", "cpack")]
    public void ShouldFindPaths(string platform, string cmake, string ctest, string cpack)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(cmake, "CMAKE_HOME")).Returns(["Abc"]);
        _fileExplorer.Setup(i => i.FindFiles(ctest, "CMAKE_HOME")).Returns(["Ctest"]);
        _fileExplorer.Setup(i => i.FindFiles(cpack, "CMAKE_HOME")).Returns(["Cpack"]);

        // When
        var instance = CreateInstance();

        // Then
        instance.CMakePath.ShouldBe("Abc");
        instance.CTestPath.ShouldBe("Ctest");
        instance.CPackPath.ShouldBe("Cpack");
    }

    [Theory]
    [InlineData("Windows", "cmake.exe", "ctest.exe", "cpack.exe")]
    [InlineData("Linux", "cmake", "ctest", "cpack")]
    public void ShouldProvideDefaultPathsWhenNoFiles(string platform, string cmake, string ctest, string cpack)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "CMAKE_HOME")).Returns([]);

        // When
        var instance = CreateInstance();

        // Then
        instance.CMakePath.ShouldBe(cmake);
        instance.CTestPath.ShouldBe(ctest);
        instance.CPackPath.ShouldBe(cpack);
    }

    [Theory]
    [InlineData("Windows", "cmake.exe", "ctest.exe", "cpack.exe")]
    [InlineData("Linux", "cmake", "ctest", "cpack")]
    public void ShouldProvideDefaultPathsWhenException(string platform, string cmake, string ctest, string cpack)
    {
        // Given
        _environment.SetupGet(i => i.OperatingSystemPlatform).Returns(OSPlatform.Create(platform));
        _fileExplorer.Setup(i => i.FindFiles(It.IsAny<string>(), "CMAKE_HOME")).Throws<Exception>();

        // When
        var instance = CreateInstance();

        // Then
        instance.CMakePath.ShouldBe(cmake);
        instance.CTestPath.ShouldBe(ctest);
        instance.CPackPath.ShouldBe(cpack);
    }

    private CMakeEnvironment CreateInstance() =>
        new(_environment.Object, _fileExplorer.Object);
}
