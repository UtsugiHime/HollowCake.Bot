using HollowCake.Bot.Core.Colors;
using HollowCake.Bot.Core.Exceptions;
using NetCord;

namespace HollowCake.Bot.NetCord.Extensions;

public static class ColorExtensions
{
    extension(string? hex)
    {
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

        public Color ToDiscordColor
            => hex.TryToDiscordColor(out var color)
                ? color
                : throw new BotInvalidInputException($"Invalid color hex code: {hex}.")
                    .WithUserMessage("Please enter a valid hexadecimal color, such as `#AABBCC` or `ABC`.");
    }

    extension(Color color)
    {
        public string ToHex(bool includeHash = true)
            => ColorConverter.ToHex((uint)color.RawValue, includeHash);

        public (byte R, byte G, byte B) ToRGB()
            => (color.Red, color.Green, color.Blue);
    }
}