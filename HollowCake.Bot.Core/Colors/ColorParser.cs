using System.Globalization;

namespace HollowCake.Bot.Core.Colors;

public static class ColorParser
{
    public static bool TryParseHex(string? input, out uint result)
    {
        result = 0;

        if (string.IsNullOrWhiteSpace(input))
            return false;

        var value = input.Trim();

        if (value.StartsWith('#')) value = value[1..];

        return value.Length == 6 &&
               uint.TryParse(value, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out result);
    }
}