namespace CSharpInteractive.Core;

using System.Text;

/// <summary>
/// An encoding for reading the output of a child process.
/// </summary>
/// <remarks>
/// A block of bytes is decoded as UTF-8 as far as it is a valid UTF-8 sequence, and the rest of the block
/// is decoded using the fallback encoding, usually the OEM code page of the current culture. So the output
/// of modern tools that write UTF-8, such as <c>dotnet</c>, and the output of console tools that write the
/// OEM code page, such as <c>cmd</c>, are both decoded correctly.
/// <para>
/// The detection is a heuristic, while the OEM text is identical to a valid UTF-8 sequence no text can be
/// distinguished. It holds because the OEM code pages cannot produce a long valid UTF-8 sequence by chance.
/// </para>
/// <para>
/// The fallback decodes a single byte at a time, so it is exact for single-byte code pages. An incomplete
/// UTF-8 sequence at the end of a block is decoded together with the next block, or by the fallback
/// encoding when the stream is over.
/// </para>
/// </remarks>
internal sealed class AutoDetectEncoding(Encoding fallbackEncoding) : Encoding
{
    private static readonly Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    public override int GetMaxByteCount(int charCount) =>
        throw new NotSupportedException("The auto-detected encoding is used for reading only.");

    public override int GetByteCount(char[] chars, int index, int count) =>
        throw new NotSupportedException("The auto-detected encoding is used for reading only.");

    public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) =>
        throw new NotSupportedException("The auto-detected encoding is used for reading only.");

    public override int GetMaxCharCount(int byteCount) => byteCount + 3;

    public override string GetString(byte[] bytes) =>
        new AutoDetectDecoder(fallbackEncoding).Decode(bytes.AsSpan(), flush: true);

    public override string GetString(byte[] bytes, int index, int count) =>
        new AutoDetectDecoder(fallbackEncoding).Decode(bytes.AsSpan(index, count), flush: true);

    public override int GetCharCount(byte[] bytes, int index, int count) =>
        GetString(bytes, index, count).Length;

    public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) =>
        Copy(GetString(bytes, byteIndex, byteCount), chars, charIndex);

    public override Decoder GetDecoder() => new AutoDetectDecoder(fallbackEncoding);

    private static int Copy(string text, char[] chars, int charIndex)
    {
        var count = Math.Min(text.Length, chars.Length - charIndex);
        text.CopyTo(0, chars, charIndex, count);
        return count;
    }

    private sealed class AutoDetectDecoder(Encoding fallbackEncoding) : Decoder
    {
        private readonly byte[] _pending = new byte[4];
        private readonly Decoder _fallbackDecoder = fallbackEncoding.GetDecoder();
        private int _pendingCount;

        public override int GetCharCount(byte[] bytes, int index, int count) =>
            Decode(bytes.AsSpan(index, count), flush: true).Length;

        public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) =>
            GetChars(bytes, byteIndex, byteCount, chars, charIndex, flush: false);

        public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, bool flush) =>
            Copy(Decode(bytes.AsSpan(byteIndex, byteCount), flush), chars, charIndex);

        public override void Reset()
        {
            _pendingCount = 0;
            _fallbackDecoder.Reset();
        }

        internal string Decode(ReadOnlySpan<byte> bytes, bool flush)
        {
            // The incomplete sequence carried over from the previous block is decoded with the new bytes.
            var source = new byte[_pendingCount + bytes.Length];
            _pending.AsSpan(0, _pendingCount).CopyTo(source);
            bytes.CopyTo(source.AsSpan(_pendingCount));

            var (utf8Length, isTruncated) = GetUtf8PrefixLength(source);
            if (isTruncated && !flush)
            {
                // The rest of the sequence can come with the next block.
                _pendingCount = source.Length - utf8Length;
                source.AsSpan(utf8Length, _pendingCount).CopyTo(_pending);
                return Utf8.GetString(source, 0, utf8Length);
            }

            _pendingCount = 0;
            var text = Utf8.GetString(source, 0, utf8Length);
            return utf8Length == source.Length ? text : text + DecodeFallback(source.AsSpan(utf8Length));
        }

        private string DecodeFallback(ReadOnlySpan<byte> bytes)
        {
            var chars = new char[bytes.Length];
            for (var i = 0; i < bytes.Length; i++)
            {
                var count = _fallbackDecoder.GetChars(bytes.Slice(i, 1), chars.AsSpan(i, 1), flush: false);
                if (count == 0)
                {
                    chars[i] = '\uFFFD';
                }
            }

            return new string(chars);
        }

        /// <summary>
        /// Returns the length of the prefix that is a valid UTF-8 sequence.
        /// </summary>
        /// <param name="source">The bytes.</param>
        /// <returns>
        /// The length of the valid prefix, and whether the rest is an incomplete sequence at the end of the source.
        /// </returns>
        private static (int Length, bool IsTruncated) GetUtf8PrefixLength(ReadOnlySpan<byte> source)
        {
            var position = 0;
            while (position < source.Length)
            {
                var lead = source[position];
                if (lead < 0x80)
                {
                    position++;
                    continue;
                }

                var length = lead switch
                {
                    >= 0xC2 and <= 0xDF => 2,
                    >= 0xE0 and <= 0xEF => 3,
                    >= 0xF0 and <= 0xF4 => 4,
                    _ => 0
                };

                if (length == 0)
                {
                    return (position, false);
                }

                if (position + length > source.Length)
                {
                    return (position, true);
                }

                if (!IsValidSequence(source.Slice(position, length)))
                {
                    return (position, false);
                }

                position += length;
            }

            return (position, false);
        }

        private static bool IsValidSequence(ReadOnlySpan<byte> sequence)
        {
            var codePoint = sequence[0] & (sequence.Length switch
            {
                2 => 0x1F,
                3 => 0x0F,
                _ => 0x07
            });

            for (var i = 1; i < sequence.Length; i++)
            {
                if (sequence[i] is < 0x80 or > 0xBF)
                {
                    return false;
                }

                codePoint = (codePoint << 6) | (sequence[i] & 0x3F);
            }

            var minimum = sequence.Length switch
            {
                2 => 0x80,
                3 => 0x800,
                _ => 0x10000
            };

            return codePoint >= minimum
                && codePoint is < 0xD800 or > 0xDFFF
                && codePoint <= 0x10FFFF;
        }
    }
}
