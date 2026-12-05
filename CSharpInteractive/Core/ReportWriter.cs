// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using System.Text.Json;

/// <summary>
/// Writes the report as JSON.
/// </summary>
/// <remarks>
/// The file is written through <see cref="IFileSystem"/> so that a test substitutes the file system instead of
/// touching a disk. The report is indented and keeps the name casing of the model, because it is read by a person
/// as often as by a tool. A missing parent directory is created: the report is a result of the run, and the run
/// should not fail because the directory of its report is absent.
/// </remarks>
internal class ReportWriter(IFileSystem fileSystem) : IReportWriter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true
    };

    public void Write(string file, ReportModel report)
    {
        var fullPath = Path.GetFullPath(file);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            fileSystem.CreateDirectory(directory);
        }

        fileSystem.WriteAllText(fullPath, JsonSerializer.Serialize(report, Options));
    }
}
