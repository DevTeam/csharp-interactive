// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

/// <summary>
/// The real terminal behind <see cref="IOutputDevice"/>.
/// </summary>
/// <remarks>
/// Every console call is guarded: with the output redirected to a file or to a pipe there is no console, and
/// <see cref="System.Console"/> throws <see cref="IOException"/> on any attempt to read or change a color.
/// Such a call reports a failure instead of breaking the output of the host.
/// </remarks>
[ExcludeFromCodeCoverage]
internal class ConsoleDevice : IOutputDevice
{
    public TextWriter Out => System.Console.Out;

    public TextWriter Error => System.Console.Error;

    public bool IsOutRedirected => System.Console.IsOutputRedirected;

    public bool IsErrorRedirected => System.Console.IsErrorRedirected;

    public ConsoleColor? BackgroundColor
    {
        get
        {
            try
            {
                return System.Console.BackgroundColor;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }

    public bool TryGetForegroundColor(out ConsoleColor color)
    {
        color = default;
        try
        {
            color = System.Console.ForegroundColor;
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public bool TrySetForegroundColor(ConsoleColor color)
    {
        try
        {
            System.Console.ForegroundColor = color;
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
