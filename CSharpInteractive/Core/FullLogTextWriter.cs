namespace CSharpInteractive.Core;

using System.Text;

/// <summary>
/// Sends what is written to a console writer both to the original writer and to the full log.
/// </summary>
/// <remarks>
/// The wrapper is installed through <see cref="System.Console.SetOut"/> and
/// <see cref="System.Console.SetError"/> only when a full log is requested, so the ordinary run does not pay for it.
/// The text is forwarded to the original writer first, so the console still behaves as before and a failure of the
/// log does not break the output.
/// </remarks>
internal sealed class FullLogTextWriter(TextWriter writer, IFullLog fullLog) : TextWriter
{
    public override Encoding Encoding => writer.Encoding;

    public override void Write(char value)
    {
        writer.Write(value);
        fullLog.WriteText(value.ToString());
    }

    public override void Write(string? value)
    {
        if (value is null)
        {
            return;
        }

        writer.Write(value);
        fullLog.WriteText(value);
    }

    public override void Write(char[] buffer, int index, int count)
    {
        writer.Write(buffer, index, count);
        fullLog.WriteText(new string(buffer, index, count));
    }

    public override void Write(ReadOnlySpan<char> buffer)
    {
        writer.Write(buffer);
        fullLog.WriteText(buffer.ToString());
    }

    public override void Flush() => writer.Flush();
}
