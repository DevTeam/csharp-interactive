namespace CSharpInteractive.Tests;

public class ReportFactoryTests
{
    private static readonly Output Output = new(Mock.Of<IStartInfo>(), false, "", 0);
    private readonly Mock<IStatistics> _statistics = new();

    public ReportFactoryTests()
    {
        _statistics.SetupGet(i => i.Items).Returns([]);
        _statistics.SetupGet(i => i.CommandLines).Returns([]);
        _statistics.SetupGet(i => i.TimeElapsed).Returns(TimeSpan.FromSeconds(2));
    }

    [Fact]
    public void ShouldDescribeSucceededRun()
    {
        // Given
        var factory = CreateInstance();

        // When
        var report = factory.Create(_statistics.Object, new Summary(true, 0));

        // Then
        report.SchemaVersion.ShouldBe(ReportFactory.SchemaVersion);
        report.Tool.Name.ShouldBe(typeof(ReportFactory).Assembly.GetName().Name);
        report.Run.Success.ShouldBe(true);
        report.Run.ExitCode.ShouldBe(0);
        report.Run.Verdict.ShouldBe(RunVerdicts.SucceededText);
        report.Run.ElapsedMilliseconds.ShouldBe(2000);
    }

    [Fact]
    public void ShouldDescribeFailedRun()
    {
        // Given
        var factory = CreateInstance();
        _statistics.SetupGet(i => i.Items).Returns([new StatisticsItem(StatisticsType.Error, [new Text("err")], true)]);

        // When
        var report = factory.Create(_statistics.Object, new Summary(true, 1));

        // Then
        report.Run.Success.ShouldBe(false);
        report.Run.ExitCode.ShouldBe(1);
        report.Run.Verdict.ShouldBe(RunVerdicts.FailedText);
        report.Counts.Errors.ShouldBe(1);
    }

    [Fact]
    public void ShouldDescribeRunWithWarnings()
    {
        // Given
        var factory = CreateInstance();
        _statistics.SetupGet(i => i.Items).Returns(
        [
            new StatisticsItem(StatisticsType.Warning, [new Text("warn")]),
            new StatisticsItem(StatisticsType.Summary, [new Text("summary")])
        ]);

        // When
        var report = factory.Create(_statistics.Object, new Summary(true, 0));

        // Then
        report.Run.Success.ShouldBe(true);
        report.Run.Verdict.ShouldBe(RunVerdicts.SucceededWithWarningsText);
        report.Counts.Warnings.ShouldBe(1);
        report.Counts.Errors.ShouldBe(0);
        report.Messages.ShouldBe(
        [
            new ReportMessage(nameof(StatisticsType.Warning), "warn", false),
            new ReportMessage(nameof(StatisticsType.Summary), "summary", false)
        ]);
    }

    [Fact]
    public void ShouldDescribeInterruptedRunWithoutOutcome()
    {
        // Given
        var factory = CreateInstance();
        _statistics.SetupGet(i => i.Items).Returns([new StatisticsItem(StatisticsType.Error, [new Text("err")], true)]);

        // When
        var report = factory.Create(_statistics.Object, Summary.Empty);

        // Then
        report.Run.Success.ShouldBeNull();
        report.Run.ExitCode.ShouldBeNull();
        report.Run.Verdict.ShouldBeEmpty();
        report.Counts.Errors.ShouldBe(1);
    }

    [Fact]
    public void ShouldDescribeCommandLines()
    {
        // Given
        var factory = CreateInstance();
        var startInfo = new Mock<IStartInfo>();
        startInfo.SetupGet(i => i.ShortName).Returns("Test");
        startInfo.SetupGet(i => i.ExecutablePath).Returns("test.exe");
        startInfo.SetupGet(i => i.WorkingDirectory).Returns("work");
        startInfo.SetupGet(i => i.Args).Returns(["a", "b"]);
        var commandLineResult = new CommandLineResult(Mock.Of<IStartInfoDescription>(), startInfo.Object, ProcessState.Finished, 123, 0);
        var processResult = new ProcessResult(new ProcessInfo(startInfo.Object, Mock.Of<IProcessMonitor>(), 1), ProcessState.Finished, 123, [], 0);
        _statistics.SetupGet(i => i.CommandLines).Returns([new CommandLineInfo(commandLineResult, processResult)]);

        // When
        var report = factory.Create(_statistics.Object, new Summary(true, 0));

        // Then
        var command = report.Commands.ShouldHaveSingleItem();
        command.ShortName.ShouldBe("Test");
        command.ExecutablePath.ShouldBe("test.exe");
        command.WorkingDirectory.ShouldBe("work");
        command.Args.ShouldBe(["a", "b"]);
        command.State.ShouldBe(nameof(ProcessState.Finished));
        command.ExitCode.ShouldBe(0);
        command.ElapsedMilliseconds.ShouldBe(123);
        report.Counts.Commands.ShouldBe(1);
    }

    [Fact]
    public void ShouldDescribeBuildResult()
    {
        // Given
        var factory = CreateInstance();
        var startInfo = new Mock<IStartInfo>();
        var commandLineResult = new CommandLineResult(Mock.Of<IStartInfoDescription>(), startInfo.Object, ProcessState.Finished, 123, 0);
        var buildResult = new BuildResult(commandLineResult)
        {
            Errors = [new BuildMessage(Output, BuildMessageState.BuildProblem) { Text = "err", Code = "CS0001", File = "a.cs", LineNumber = 3 }],
            Warnings = [new BuildMessage(Output, BuildMessageState.Warning) { Text = "warn", Code = "CS0168" }],
            Tests = [new TestResult(TestState.Failed, "test1")]
        };

        _statistics.SetupGet(i => i.CommandLines).Returns(
        [
            new CommandLineInfo(buildResult, new ProcessResult(new ProcessInfo(startInfo.Object, Mock.Of<IProcessMonitor>(), 1), ProcessState.Finished, 123, [], 0))
        ]);

        // When
        var report = factory.Create(_statistics.Object, new Summary(true, 0));

        // Then
        var command = report.Commands.ShouldHaveSingleItem();
        var error = command.Errors.ShouldHaveSingleItem();
        error.Text.ShouldBe("err");
        error.Code.ShouldBe("CS0001");
        error.File.ShouldBe("a.cs");
        error.LineNumber.ShouldBe(3);
        command.Warnings.ShouldHaveSingleItem().Code.ShouldBe("CS0168");
        var test = command.Tests.ShouldHaveSingleItem();
        test.State.ShouldBe(nameof(TestState.Failed));
        test.Name.ShouldBe("test1");
        report.Counts.Tests.ShouldBe(1);
        report.Counts.FailedTests.ShouldBe(1);
        report.Counts.PassedTests.ShouldBe(0);
    }

    [Fact]
    public void ShouldCountTestReportedTwiceOnce()
    {
        // Given
        var factory = CreateInstance();
        var startInfo = new Mock<IStartInfo>();
        var commandLineResult = new CommandLineResult(Mock.Of<IStartInfoDescription>(), startInfo.Object, ProcessState.Finished, 123, 0);
        var buildResult = new BuildResult(commandLineResult)
        {
            Tests =
            [
                new TestResult(TestState.Finished, "test1"),
                new TestResult(TestState.Failed, "test1"),
                new TestResult(TestState.Ignored, "test2"),
                new TestResult(TestState.Finished, "test3")
            ]
        };

        _statistics.SetupGet(i => i.CommandLines).Returns(
        [
            new CommandLineInfo(buildResult, new ProcessResult(new ProcessInfo(startInfo.Object, Mock.Of<IProcessMonitor>(), 1), ProcessState.Finished, 123, [], 0))
        ]);

        // When
        var report = factory.Create(_statistics.Object, new Summary(true, 0));

        // Then
        report.Counts.Tests.ShouldBe(3);
        report.Counts.FailedTests.ShouldBe(1);
        report.Counts.IgnoredTests.ShouldBe(1);
        report.Counts.PassedTests.ShouldBe(1);
    }

    private ReportFactory CreateInstance() => new(typeof(ReportFactory).Assembly);
}
