namespace HollowCake.Bot.Core.Colors;

/// <summary>Converts between packed 24-bit RGB values, color channels, and hexadecimal strings.</summary>
public static class ColorConverter
{
    /// <summary>The largest packed RGB value, <c>0xFFFFFF</c> (white).</summary>
    public const uint MaxValue = 0xFFFFFF;

    /// <summary>Packs the red, green, and blue channels into a 24-bit RGB value.</summary>
    /// <param name="r">The red channel intensity.</param>
    /// <param name="g">The green channel intensity.</param>
    /// <param name="b">The blue channel intensity.</param>
    /// <returns>The packed color in <c>0xRRGGBB</c> form.</returns>
    public static uint FromRGB(byte r, byte g, byte b)
        => ((uint)r << 16) | ((uint)g << 8) | b;

    /// <summary>Extracts the red, green, and blue channels from a packed RGB value.</summary>
    /// <param name="color">The color in <c>0xRRGGBB</c> form.</param>
    /// <returns>The red, green, and blue channel intensities, in that order.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="color"/> exceeds <see cref="MaxValue"/>.</exception>
    public static (byte R, byte G, byte B) ToRGB(uint color)
    {
        Validate(color);
        return ((byte)((color >> 16) & 0xFF), (byte)((color >> 8) & 0xFF), (byte)(color & 0xFF));
    }

    /// <summary>Formats a packed RGB value as a hexadecimal color string.</summary>
    /// <param name="color">The color in <c>0xRRGGBB</c> form.</param>
    /// <param name="includeHash">Whether to prefix the result with <c>#</c>. Defaults to <see langword="true"/>.</param>
    /// <returns>Six uppercase hexadecimal digits, with a leading <c>#</c> when requested.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="color"/> exceeds <see cref="MaxValue"/>.</exception>
    public static string ToHex(uint color, bool includeHash = true)
    {
        Validate(color);
        return includeHash ? $"#{color:X6}" : $"{color:X6}";
    }

    private static void Validate(uint color)
        => ArgumentOutOfRangeException.ThrowIfGreaterThan(color, MaxValue);
}