namespace CSharpInteractive.Core;

using System.Globalization;

/// <summary>
/// Formats a time for the summary.
/// </summary>
/// <remarks>
/// The general format of <see cref="TimeSpan"/> prints as many digits of the fractional part as it needs, so
/// <c>0:00:44,01</c> stands next to <c>0:00:00,558</c> in one column, where the first reads as either 44,01 seconds or
/// 44 seconds and a millisecond. The fractional part always has three digits here: the columns line up, and the total of
/// the time profile and the <c>Time Elapsed</c> line below it are the same number even when a stopwatch reports the
/// seventh digit of a tick.
/// </remarks>
internal static class TimeText
{
    /// <summary>
    /// Formats a time rounded to milliseconds, for example <c>1:34:04,076</c> in the Russian culture.
    /// </summary>
    /// <param name="time">The time to format.</param>
    /// <returns>The formatted time.</returns>
    public static string Format(TimeSpan time)
    {
        var rounded = TimeSpan.FromMilliseconds(Math.Round(time.TotalMilliseconds, MidpointRounding.AwayFromZero));
        var sign = rounded < TimeSpan.Zero ? "-" : string.Empty;
        rounded = rounded.Duration();
        var separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        return string.Create(
            CultureInfo.CurrentCulture,
            $"{sign}{(long)rounded.TotalHours}:{rounded.Minutes:00}:{rounded.Seconds:00}{separator}{rounded.Milliseconds:000}");
    }
}
