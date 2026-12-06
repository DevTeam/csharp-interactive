namespace CSharpInteractive.Tests;

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using CSharpInteractive.Core;

[SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments")]
public class CommandTimeProfileTests
{
    [Fact]
    public void ShouldNotCreateProfileWhenNoCommandHasRun()
    {
        // When
        var profile = CommandTimeProfile.Create([], TimeSpan.FromSeconds(1));

        // Then
        profile.ShouldBeNull();
    }

    [Fact]
    public void ShouldSumRepeatedCommandsIntoOneRow()
    {
        // Given
        CommandLineInfo[] commands =
        [
            CreateCommand("git rev-parse HEAD", 20),
            CreateCommand("git rev-parse HEAD", 30),
            CreateCommand("dotnet build MyLib.csproj", 950)
        ];

        // When
        var profile = CommandTimeProfile.Create(commands, TimeSpan.FromSeconds(1));

        // Then
        var rows = GetRows(profile);
        rows.Length.ShouldBe(2);
        rows[0].ShouldStartWith("dotnet build MyLib.csproj");
        rows[1].ShouldStartWith("git rev-parse HEAD");
        rows[1].ShouldContain("2x");
    }

    [Fact]
    public void ShouldOrderRowsByTimeAndCountShareFromSumOfCommands()
    {
        // Given
        CommandLineInfo[] commands =
        [
            CreateCommand("build", 500),
            CreateCommand("test", 300),
            CreateCommand("pack", 200)
        ];

        // When
        var profile = CommandTimeProfile.Create(commands, TimeSpan.FromSeconds(2));

        // Then
        var rows = GetRows(profile);
        rows.Length.ShouldBe(3);
        rows[0].ShouldStartWith("build");
        rows[0].ShouldContain("50%");
        rows[1].ShouldStartWith("test");
        rows[1].ShouldContain("30%");
        rows[2].ShouldStartWith("pack");
        rows[2].ShouldContain("20%");

        // The header shows the sum of the command times next to the time of the whole run.
        profile!.Header.Value.ShouldContain("3 commands");
        profile.Header.Value.ShouldContain("of");
    }

    [Fact]
    public void ShouldCutDescriptionAndLongName()
    {
        // Given
        CommandLineInfo[] commands =
        [
            CreateCommand("dotnet build MyLib.csproj - Builds a project and all of its dependencies.", 10),
            CreateCommand("dotnet test MyLib.IntegrationTests.WithAVeryLongName.csproj", 10)
        ];

        // When
        var profile = CommandTimeProfile.Create(commands, TimeSpan.FromSeconds(1));

        // Then
        var rows = GetRows(profile);
        GetName(rows[0]).ShouldBe("dotnet build MyLib.csproj");
        GetName(rows[1]).ShouldStartWith("dotnet test MyLib.IntegrationTests");
        GetName(rows[1]).ShouldEndWith("...");
        GetName(rows[1]).Length.ShouldBe(CommandTimeProfile.MaxNameWidth);
    }

    [Fact]
    public void ShouldSumRestIntoOneRow()
    {
        // Given
        CommandLineInfo[] commands =
        [
            ..Enumerable.Range(0, 10).Select(i => CreateCommand($"command{i}", i + 1))
        ];

        // When
        var profile = CommandTimeProfile.Create(commands, TimeSpan.FromSeconds(1));

        // Then
        var rows = GetRows(profile);
        rows.Length.ShouldBe(CommandTimeProfile.MaxRows + 1);
        rows[^1].ShouldStartWith("2 more commands");
        rows[^1].ShouldContain("3");
    }

    [Theory]
    [InlineData(ProcessState.Finished, 1, "failed")]
    [InlineData(ProcessState.Canceled, 0, "canceled")]
    [InlineData(ProcessState.FailedToStart, null, "failed to start")]
    public void ShouldMarkCommandOfTheWorstState(ProcessState state, int? exitCode, string expected)
    {
        // Given
        CommandLineInfo[] commands = [CreateCommand("build", 10, state, exitCode)];

        // When
        var profile = CommandTimeProfile.Create(commands, TimeSpan.FromSeconds(1));

        // Then
        var rows = GetRows(profile);
        rows.ShouldHaveSingleItem().ShouldEndWith(expected);
    }

    [Fact]
    public void ShouldNotShowShareWhenEveryCommandHasNoTime()
    {
        // Given
        CommandLineInfo[] commands = [CreateCommand("build", 0)];

        // When
        var profile = CommandTimeProfile.Create(commands, TimeSpan.FromSeconds(1));

        // Then
        var rows = GetRows(profile);
        rows.ShouldHaveSingleItem().ShouldNotContain("%");
    }

    [Fact]
    public void ShouldShowTotalOfTheSameFormatAsTimeElapsed()
    {
        // Given
        CommandLineInfo[] commands = [CreateCommand("build", 10)];
        var timeElapsed = TimeSpan.FromMilliseconds(94_076.9459);

        // When
        var profile = CommandTimeProfile.Create(commands, timeElapsed);

        // Then
        profile.ShouldNotBeNull();
        profile.Header.Value.ShouldContain(TimeText.Format(timeElapsed));
        profile.Header.Value.ShouldNotContain("9459");
    }

    [Fact]
    public void ShouldNotCutNameOfTheUsualLength()
    {
        // Given
        CommandLineInfo[] commands = [CreateCommand("dotnet test CSharpInteractive.Tests.csproj", 10)];

        // When
        var profile = CommandTimeProfile.Create(commands, TimeSpan.FromSeconds(1));

        // Then
        var rows = GetRows(profile);
        GetName(rows[0]).ShouldBe("dotnet test CSharpInteractive.Tests.csproj");
    }

    [Fact]
    public void ShouldFormatTimeWithFixedFraction()
    {
        // The fraction always has three digits, so a column of times lines up, and the separator follows the culture.
        var separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

        // Then
        TimeText.Format(TimeSpan.Zero).ShouldBe($"0:00:00{separator}000");
        TimeText.Format(TimeSpan.FromMilliseconds(44_010)).ShouldBe($"0:00:44{separator}010");
        TimeText.Format(TimeSpan.FromMilliseconds(94_076.9459)).ShouldBe($"0:01:34{separator}077");
        TimeText.Format(TimeSpan.FromHours(1) + TimeSpan.FromMinutes(2.5)).ShouldBe($"1:02:30{separator}000");
    }

    [Fact]
    public void ShouldNotLeaveTrailingSpacesWhenLaunchColumnIsUsed()
    {
        // Given
        CommandLineInfo[] commands =
        [
            CreateCommand("build", 500),
            CreateCommand("test", 400),
            CreateCommand("test", 100)
        ];

        // When
        var profile = CommandTimeProfile.Create(commands, TimeSpan.FromSeconds(1));

        // Then
        var rows = profile.ShouldNotBeNull().Rows.Select(i => i.ToSimpleString()).ToArray();
        rows.ShouldNotContain(i => i.EndsWith(' '));
        rows.ShouldContain(i => i.EndsWith("2x", StringComparison.Ordinal));
    }

    private static string[] GetRows(CommandTimeProfile? profile)
    {
        profile.ShouldNotBeNull();
        return profile.Rows.Select(i => i.ToSimpleString().TrimEnd()).ToArray();
    }

    private static string GetName(string row) =>
        row.Split("  ")[0].TrimEnd();

    private static CommandLineInfo CreateCommand(
        string shortName,
        long elapsedMilliseconds,
        ProcessState state = ProcessState.Finished,
        int? exitCode = 0)
    {
        var startInfo = new Mock<IStartInfo>();
        startInfo.SetupGet(i => i.ShortName).Returns(shortName);
        startInfo.SetupGet(i => i.ExecutablePath).Returns("tool");
        var commandLineResult = new CommandLineResult(
            Mock.Of<IStartInfoDescription>(),
            startInfo.Object,
            state,
            elapsedMilliseconds,
            exitCode);
        var processResult = new ProcessResult(
            new ProcessInfo(startInfo.Object, Mock.Of<IProcessMonitor>(), 1),
            state,
            elapsedMilliseconds,
            [],
            exitCode);
        return new CommandLineInfo(commandLineResult, processResult);
    }
}
