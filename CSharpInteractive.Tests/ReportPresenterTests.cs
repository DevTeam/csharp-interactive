namespace CSharpInteractive.Tests;

public class ReportPresenterTests
{
    private readonly Mock<ISettings> _settings = new();
    private readonly Mock<IReportFactory> _reportFactory = new();
    private readonly Mock<IReportWriter> _reportWriter = new();
    private readonly Mock<ILog<ReportPresenter>> _log = new();
    private readonly Mock<IStatistics> _statistics = new();
    private readonly Mock<IPresenter<Summary>> _summaryPresenter = new();
    private readonly ReportModel _report;

    public ReportPresenterTests()
    {
        _report = new ReportModel(
            ReportFactory.SchemaVersion,
            new ReportTool("tool", "1.0.0", ".NET 11"),
            new ReportRun(true, 0, RunVerdicts.SucceededText, 0),
            new ReportCounts(0, 0, 0, 0, 0, 0, 0),
            [],
            []);

        _statistics.SetupGet(i => i.Items).Returns([]);
        _statistics.SetupGet(i => i.CommandLines).Returns([]);
        _reportFactory.Setup(i => i.Create(It.IsAny<IStatistics>(), It.IsAny<Summary>())).Returns(_report);
    }

    [Fact]
    public void ShouldShowSummaryWithoutReportWhenReportIsNotRequested()
    {
        // Given
        _settings.SetupGet(i => i.ReportPath).Returns(string.Empty);
        var presenter = CreateInstance();
        var summary = new Summary(true, 0);

        // When
        presenter.Show(summary);

        // Then
        _reportWriter.Verify(i => i.Write(It.IsAny<string>(), It.IsAny<ReportModel>()), Times.Never);
        _summaryPresenter.Verify(i => i.Show(summary));
    }

    [Fact]
    public void ShouldWriteReportBeforeShowingSummary()
    {
        // Given
        _settings.SetupGet(i => i.ReportPath).Returns("report.json");
        var presenter = CreateInstance();
        var summary = new Summary(true, 0);
        var calls = new List<string>();
        _reportWriter.Setup(i => i.Write(It.IsAny<string>(), It.IsAny<ReportModel>())).Callback(() => calls.Add("write"));
        _summaryPresenter.Setup(i => i.Show(It.IsAny<Summary>())).Callback(() => calls.Add("show"));

        // When
        presenter.Show(summary);

        // Then
        _reportFactory.Verify(i => i.Create(_statistics.Object, summary));
        _reportWriter.Verify(i => i.Write("report.json", _report));
        _summaryPresenter.Verify(i => i.Show(summary));
        calls.ShouldBe(["write", "show"]);
    }

    [Fact]
    public void ShouldReportInterruption()
    {
        // Given
        _settings.SetupGet(i => i.ReportPath).Returns("report.json");
        var presenter = CreateInstance();

        // When
        presenter.Show(Summary.Empty);

        // Then
        _reportFactory.Verify(i => i.Create(_statistics.Object, Summary.Empty));
        _reportWriter.Verify(i => i.Write("report.json", _report));
    }

    [Fact]
    public void ShouldShowErrorAndSummaryWhenReportFails()
    {
        // Given
        _settings.SetupGet(i => i.ReportPath).Returns("report.json");
        _reportWriter.Setup(i => i.Write(It.IsAny<string>(), It.IsAny<ReportModel>())).Throws(new IOException("Denied"));
        var presenter = CreateInstance();
        var summary = new Summary(true, 0);

        // When
        presenter.Show(summary);

        // Then
        _log.Verify(i => i.Error(ErrorId.Report, It.IsAny<Text[]>()));
        _summaryPresenter.Verify(i => i.Show(summary));
    }

    private ReportPresenter CreateInstance() =>
        new(
            _settings.Object,
            _reportFactory.Object,
            _reportWriter.Object,
            _log.Object,
            _statistics.Object,
            _summaryPresenter.Object);
}
