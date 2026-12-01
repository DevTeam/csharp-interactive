namespace CSharpInteractive.Tests;

using System.Text;

public class ProcessOutputEncodingTests
{
    private static readonly Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    // The OEM and ANSI code pages are not available on .NET without this provider.
    private static readonly Encoding Cp866 = CreateCp866();

    [Theory]
    [InlineData("utf-8")]
    [InlineData("utf8")]
    [InlineData(" UTF-8 ")]
    [InlineData("65001")]
    public void ShouldResolveUtf8(string value) =>
        ProcessOutputEncoding.TryParse(value)?.WebName.ShouldBe(Utf8.WebName);

    [Theory]
    [InlineData("oem")]
    [InlineData("console")]
    public void ShouldResolveOemCodePage(string value) =>
        ProcessOutputEncoding.TryParse(value)?.CodePage.ShouldBe(ProcessOutputEncoding.GetOemEncoding().CodePage);

    // The ANSI code page of the current culture, for example 1251 in a Russian culture and 1252 in an English one.
    [Fact]
    public void ShouldResolveAnsiCodePage() =>
        ProcessOutputEncoding.TryParse("ansi")?.CodePage.ShouldBe(System.Globalization.CultureInfo.CurrentCulture.TextInfo.ANSICodePage);

    // A code page number is resolved as that very code page, whatever the current culture is.
    [Theory]
    [InlineData("1251")]
    [InlineData("1252")]
    public void ShouldResolveCodePageNumberOfAnsiCandidate(string value) =>
        ProcessOutputEncoding.TryParse(value)?.CodePage.ShouldBe(int.Parse(value, System.Globalization.CultureInfo.InvariantCulture));

    [Fact]
    public void ShouldResolveCodePageNumber() =>
        ProcessOutputEncoding.TryParse("866")?.CodePage.ShouldBe(Cp866.CodePage);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("unknown")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("99999")]
    public void ShouldNotResolveUnknownValue(string value) =>
        ProcessOutputEncoding.TryParse(value).ShouldBeNull();

    [Fact]
    public void ShouldReturnAutoDetectByDefault() =>
        ProcessOutputEncoding.Resolve(null).ShouldBeOfType<AutoDetectEncoding>();

    [Fact]
    public void ShouldReturnAutoDetectWhenOverrideIsUnknown() =>
        ProcessOutputEncoding.Resolve("unknown").ShouldBeOfType<AutoDetectEncoding>();

    [Fact]
    public void ShouldReturnUtf8WhenOverridden() =>
        ProcessOutputEncoding.Resolve("utf8").WebName.ShouldBe(Utf8.WebName);

    [Fact]
    public void ShouldDecodeUtf8Text()
    {
        // Given
        var encoding = ProcessOutputEncoding.Resolve(null);
        var bytes = Utf8.GetBytes("Привет-мир");

        // When
        var actual = encoding.GetString(bytes);

        // Then
        actual.ShouldBe("Привет-мир");
    }

    [Fact]
    public void ShouldDecodeOemTextWhenItIsNotValidUtf8()
    {
        // Given
        // The OEM code page output of 'echo Привет-мир' in cmd.
        var encoding = new AutoDetectEncoding(Cp866);
        var bytes = new byte[] {0x8F, 0xE0, 0xA8, 0xA2, 0xA5, 0xE2, 0x2D, 0xAC, 0xA8, 0xE0};

        // When
        var actual = encoding.GetString(bytes);

        // Then
        actual.ShouldBe("Привет-мир");
    }

    [Fact]
    public void ShouldDecodeMixedUtf8AndOemText()
    {
        // Given
        var encoding = new AutoDetectEncoding(Cp866);
        var utf8Part = Utf8.GetBytes("Путь: ");
        var oemPart = new byte[] {0x8F, 0xE0, 0xA8, 0xA2, 0xA5, 0xE2};
        var bytes = utf8Part.Concat(oemPart).ToArray();

        // When
        var actual = encoding.GetString(bytes);

        // Then
        actual.ShouldBe("Путь: Привет");
    }

    [Fact]
    public void ShouldDecodeIncompleteUtf8SequenceAcrossBlocks()
    {
        // Given
        var decoder = Utf8.GetDecoder();
        var bytes = Utf8.GetBytes("Привет");
        var builder = new StringBuilder();

        // When
        // Every byte comes in its own block, so every UTF-8 sequence is split.
        for (var i = 0; i < bytes.Length; i++)
        {
            var chunk = new char[4];
            var count = decoder.GetChars(bytes, i, 1, chunk, 0, flush: false);
            builder.Append(chunk, 0, count);
        }

        var tail = new char[4];
        var tailCount = decoder.GetChars([], 0, 0, tail, 0, flush: true);
        builder.Append(tail, 0, tailCount);

        // Then
        builder.ToString().ShouldBe("Привет");
    }

    [Fact]
    public void ShouldDecodeSplitSequenceAcrossBlocks()
    {
        // Given
        var encoding = new AutoDetectEncoding(Cp866);
        var decoder = encoding.GetDecoder();
        var bytes = Utf8.GetBytes("Привет");
        var builder = new StringBuilder();

        // When
        for (var i = 0; i < bytes.Length; i++)
        {
            var chunk = new char[4];
            var count = decoder.GetChars(bytes, i, 1, chunk, 0, flush: false);
            builder.Append(chunk, 0, count);
        }

        var tail = new char[4];
        var tailCount = decoder.GetChars([], 0, 0, tail, 0, flush: true);
        builder.Append(tail, 0, tailCount);

        // Then
        builder.ToString().ShouldBe("Привет");
    }

    [Fact]
    public void ShouldDecodeFourByteUtf8Sequence()
    {
        // Given
        var encoding = ProcessOutputEncoding.Resolve("utf-8");
        var bytes = Utf8.GetBytes("😀");

        // When
        var actual = encoding.GetString(bytes);

        // Then
        actual.ShouldBe("😀");
    }

    [Fact]
    public void ShouldDecodeEmptyText() =>
        ProcessOutputEncoding.Resolve(null).GetString([]).ShouldBeEmpty();

    private static Encoding CreateCp866()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding(866);
    }
}
