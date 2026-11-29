using HollowCake.Bot.Core.Colors;
using HollowCake.Bot.Core.Exceptions;
using NetCord;

namespace HollowCake.Bot.NetCord.Extensions;

/// <summary>Converts between NetCord colors, hexadecimal RGB strings, and individual color channels.</summary>
public static class ColorExtensions
{
    /// <summary>Parses hexadecimal RGB colors.</summary>
    /// <param name="hex">Six ASCII hexadecimal RGB digits, optionally prefixed with <c>#</c>. Surrounding whitespace is ignored.</param>
    extension(string? hex)
    {
        /// <summary>Attempts to parse the string as a Discord color.</summary>
        /// <param name="color">The parsed color on success, or the default color on failure.</param>
        /// <returns><see langword="true"/> on success, or <see langword="false"/> for null or invalid input.</returns>
        public bool TryToDiscordColor(out Color color)
        {
            if (ColorParser.TryParseHex(hex, out var result))
            {
                color = new Color((int)result);
                return true;
            }

            color = default;
            return false;
        }

        /// <summary>Parses the hexadecimal string as a Discord color.</summary>
        /// <returns>The color represented by the six RGB digits.</returns>
        /// <exception cref="BotInvalidInputException"><see cref="ColorParser.TryParseHex"/> cannot parse the string.</exception>
        public Color ToDiscordColor()
            => hex.TryToDiscordColor(out var color)
                ? color
                : throw new BotInvalidInputException($"Invalid hexadecimal color '{hex}'.")
                    .WithUserMessage("Please enter a six-digit hexadecimal RGB color, such as #FF7799.");
    }

    /// <summary>Exposes the RGB representation of a Discord color.</summary>
    /// <param name="color">The color to convert.</param>
    extension(Color color)
    {
        /// <summary>Formats the color as a hexadecimal RGB string.</summary>
        /// <param name="includeHash">Whether to prefix the digits with <c>#</c>. Defaults to <see langword="true"/>.</param>
        /// <returns>Six uppercase hexadecimal digits, with the requested prefix.</returns>
        public string ToHex(bool includeHash = true)
            => ColorConverter.ToHex((uint)color.RawValue, includeHash);

        /// <summary>Splits the color into its RGB channels.</summary>
        /// <returns>The red, green, and blue intensities, each from 0 through 255.</returns>
        public (byte R, byte G, byte B) ToRGB()
            => (color.Red, color.Green, color.Blue);
    }
}