namespace HollowCake.Bot.Core.Colors;

public static class ColorConverter
{
    public const uint MaxValue = 0xFFFFFF;

    public static uint FromRGB(byte r, byte g, byte b)
        => ((uint)r << 16) | ((uint)g << 8) | b;

    public static (byte R, byte G, byte B) ToRGB(uint color)
    {
        Validate(color);
        return ((byte)((color >> 16) & 0xFF), (byte)((color >> 8) & 0xFF), (byte)(color & 0xFF));
    }

    public static string ToHex(uint color, bool includeHash = true)
    {
        Validate(color);
        return includeHash ? $"#{color:X6}" : $"{color:X6}";
    }

    private static void Validate(uint color)
        => ArgumentOutOfRangeException.ThrowIfGreaterThan(color, MaxValue);
}