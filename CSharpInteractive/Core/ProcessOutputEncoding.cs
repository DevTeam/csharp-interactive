namespace CSharpInteractive.Core;

using System.Globalization;
using System.Text;

/// <summary>
/// Resolves the encoding used to read the output of a child process.
/// </summary>
/// <remarks>
/// The encoding is resolved in the following order:
/// <list type="number">
/// <item>the value of the <see cref="OverrideVariableName"/> environment variable, when it is set;</item>
/// <item>otherwise an auto-detected encoding that decodes UTF-8 and falls back to the OEM code page of
/// the current culture for the bytes that are not valid UTF-8.</item>
/// </list>
/// </remarks>
internal static class ProcessOutputEncoding
{
    /// <summary>
    /// An environment variable that overrides the encoding of a child process output.
    /// </summary>
    /// <remarks>
    /// The following values are supported: <c>utf-8</c> (or <c>utf8</c>), <c>oem</c> (or <c>console</c>),
    /// <c>ansi</c>, and any code page number, for example <c>1251</c>. An unknown value is ignored and traced.
    /// </remarks>
    public const string OverrideVariableName = "CSI_CHILD_OUTPUT_ENCODING";

    private static readonly Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    static ProcessOutputEncoding() => RegisterCodePagesEncodingProvider();

    public static Encoding Resolve(string? overrideValue)
    {
        if (!string.IsNullOrWhiteSpace(overrideValue))
        {
            var encoding = TryParse(overrideValue.Trim());
            if (encoding != null)
            {
                return encoding;
            }
        }

        return new AutoDetectEncoding(GetOemEncoding());
    }

    internal static Encoding? TryParse(string value)
    {
        switch (value.ToLowerInvariant())
        {
            case "utf-8":
            case "utf8":
                return Utf8;

            case "oem":
            case "console":
                return GetOemEncoding();

            case "ansi":
                return GetCodePageEncoding(CultureInfo.CurrentCulture.TextInfo.ANSICodePage);

            default:
                return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var codePage)
                    ? GetCodePageEncoding(codePage)
                    : null;
        }
    }

    internal static Encoding GetOemEncoding() =>
        GetCodePageEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage) ?? Utf8;

    internal static Encoding? GetCodePageEncoding(int codePage)
    {
        if (codePage <= 0)
        {
            return null;
        }

        try
        {
            return Encoding.GetEncoding(codePage);
        }
        catch (ArgumentException)
        {
            return null;
        }
        catch (NotSupportedException)
        {
            return null;
        }
    }

    private static void RegisterCodePagesEncodingProvider()
    {
        try
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }
        catch (Exception)
        {
            // The provider is registered already or is not available on this platform.
            // The auto-detected encoding still decodes UTF-8, while the OEM fallback degrades to it.
        }
    }
}
