// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Rust", "True")]
public class RustCliScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [SkippableFact]
    public void Run()
    {
        Skip.IfNot(HasExecutable("cargo"));

        // $visible=true
        // $tag=20 Rust CLI
        // $priority=01
        // $description=Printing the Rust toolchain versions and analysing a crate with cargo and rustc
        // {
        // ## using HostApi;

        // Prints the installed cargo version
        new CargoVersion()
            .Run().EnsureSuccess();

        // Prints the installed rustc version with the host triple
        new Rustc()
            .WithVersion(true)
            .WithVerbose(true)
            .Run().EnsureSuccess();

        // Creates the minimal crate to analyse
        Directory.CreateDirectory("src");
        File.WriteAllText(
            "Cargo.toml",
            """
            [package]
            name = "example"
            version = "0.1.0"
            edition = "2021"
            """);
        File.WriteAllText(
            "src/main.rs",
            """
            fn main() {
                println!("Hello from Rust");
            }
            """);

        // Displays the dependency tree of the crate
        new CargoTree()
            .Run().EnsureSuccess();

        // Any cargo command that has no typed command line runs through CargoCustom
        new CargoCustom("metadata", "--no-deps", "--format-version", "1")
            .Run().EnsureSuccess();

        // Any rustc argument that has no typed command line runs through RustcCustom
        new RustcCustom("--version", "--verbose")
            .Run().EnsureSuccess();
        // }
    }
}
