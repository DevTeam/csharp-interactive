// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("CMake", "True")]
public class CMakeCliScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [SkippableFact]
    public void Run()
    {
        Skip.IfNot(HasExecutable("cmake"));
        Skip.IfNot(HasExecutable("ctest"));
        Skip.IfNot(HasExecutable("cpack"));

        // $visible=true
        // $tag=14 CMake CLI
        // $priority=01
        // $description=Configuring, building, testing and packaging a project
        // {
        // ## using HostApi;

        // Creates the simplest project in the current directory, ready for packaging
        File.WriteAllText("CMakeLists.txt", "cmake_minimum_required(VERSION 3.25)\nproject(Sample)\nenable_testing()\nadd_test(NAME Sample COMMAND ${CMAKE_COMMAND} -E echo ok)\ninstall(FILES CMakeLists.txt DESTINATION .)\ninclude(CPack)\n");
        var buildDir = Path.Combine(Directory.GetCurrentDirectory(), "build");

        // Configures the project in the build directory, which is created when it does not exist
        new CMake()
            .WithSourcePath(".")
            .WithBuildPath(buildDir)
            .Run().EnsureSuccess();

        // Builds the default target with the native build tool
        new CMakeBuild()
            .WithBuildPath(buildDir)
            .Run().EnsureSuccess();

        // Runs the tests defined by the project
        new CTest()
            .WithTestDir(buildDir)
            .WithOutputOnFailure(true)
            .Run().EnsureSuccess();

        // Generates the source and the binary package archives
        // The configuration file is written by cmake during the configuration step
        new CPack()
            .WithConfigFile(Path.Combine(buildDir, "CPackConfig.cmake"))
            .WithGenerators("ZIP", "TGZ")
            .WithPackageDirectory(buildDir)
            .WithVariables("CPACK_PACKAGE_NAME=Sample", "CPACK_PACKAGE_VERSION=1.0.0")
            .Run().EnsureSuccess();

        // Any cmake command that has no typed command line runs through CMakeCustom,
        // for example the version of the installed CMake
        var version = "";
        new CMakeCustom("--version")
            .Run(o => version = o.Line.Trim())
            .EnsureSuccess();
        Info($"The CMake version is {version}");
        // }
    }
}
