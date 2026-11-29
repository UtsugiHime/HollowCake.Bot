using System.Globalization;

namespace HollowCake.Bot.Core.Colors;

/// <summary>Parses hexadecimal RGB color strings.</summary>
public static class ColorParser
{
    /// <summary>Attempts to parse a six-digit hexadecimal RGB color.</summary>
    /// <param name="input">The text in <c>RRGGBB</c> or <c>#RRGGBB</c> form. Surrounding whitespace is ignored.</param>
    /// <param name="result">The packed 24-bit RGB value on success, or zero on failure.</param>
    /// <returns><see langword="true"/> on success, or <see langword="false"/> for null or malformed input.</returns>
    /// <remarks>Each RGB digit must be an ASCII character in <c>0-9</c>, <c>A-F</c>, or <c>a-f</c>.</remarks>
    public static bool TryParseHex(string? input, out uint result)
    {
        result = 0;

        if (string.IsNullOrWhiteSpace(input))
            return false;

        var value = input.Trim();

        if (value.StartsWith('#')) value = value[1..];

        return value.Length == 6 &&
               value.All(char.IsAsciiHexDigit) &&
               uint.TryParse(value, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out result);
    }
}