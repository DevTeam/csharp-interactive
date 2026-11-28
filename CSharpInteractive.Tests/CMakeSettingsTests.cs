namespace CSharpInteractive.Tests;

public class CMakeSettingsTests
{
    private readonly Mock<ICMakeEnvironment> _cMakeEnvironment = new();

    [Fact]
    public void ShouldGetExecutablePaths()
    {
        // Given
        var settings = CreateInstance();

        // When
        _cMakeEnvironment.SetupGet(i => i.CMakePath).Returns("CMake");
        _cMakeEnvironment.SetupGet(i => i.CTestPath).Returns("CTest");
        _cMakeEnvironment.SetupGet(i => i.CPackPath).Returns("CPack");

        // Then
        settings.CMakeExecutablePath.ShouldBe("CMake");
        settings.CTestExecutablePath.ShouldBe("CTest");
        settings.CPackExecutablePath.ShouldBe("CPack");
    }

    private CMakeSettings CreateInstance() =>
        new(_cMakeEnvironment.Object);
}
