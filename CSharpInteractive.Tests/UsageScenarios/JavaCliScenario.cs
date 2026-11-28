// ReSharper disable StringLiteralTypo
// ReSharper disable ObjectCreationAsStatement
// ReSharper disable ReturnValueOfPureMethodIsNotUsed
namespace CSharpInteractive.Tests.UsageScenarios;

using System.Diagnostics.CodeAnalysis;

[CollectionDefinition("Integration", DisableParallelization = true)]
[Trait("Integration", "True")]
[Trait("Java", "True")]
public class JavaCliScenario(ITestOutputHelper output) : BaseScenario(output)
{
    [SuppressMessage("Usage", "xUnit1004:Test methods should not be skipped")]
    [Fact(Skip = "")]
    public void Run()
    {
        // $visible=true
        // $tag=11 Java CLI
        // $priority=01
        // $description=Compiling, packaging and running a Java application
        // {
        // ## using HostApi;

        // Writes a minimal application and compiles it with the JDK compiler
        File.WriteAllText("Main.java", "public class Main { public static void main(String[] args) { System.out.println(\"Hello from Java\"); } }");
        new Javac()
            .WithDestination("classes")
            .AddArgs("Main.java")
            .Run().EnsureSuccess();

        // Packages the compiled classes into an executable JAR file
        new Jar()
            .WithCreate(true)
            .WithFile("app.jar")
            .WithMainClass("Main")
            .AddArgs("-C", "classes", ".")
            .Run().EnsureSuccess();

        // Runs the application from the JAR file with a system property and a limited heap
        new Java()
            .AddProperties("greeting=Hello")
            .WithMaxHeapSize("256m")
            .AddArgs("-jar", "app.jar")
            .Run().EnsureSuccess();

        // Any JDK tool runs through JavaCustom, for example the installed version
        new JavaCustom("--version")
            .Run().EnsureSuccess();
        // }
    }
}
