using System.Collections.Frozen;

namespace HollowCake.Bot.Core.Enums;

/// <summary>Parses enumeration values by their declared names.</summary>
public static class EnumParser
{
    /// <summary>Attempts to match a single declared enumeration name using ordinal case-insensitive comparison.</summary>
    /// <typeparam name="TEnum">The enumeration to search.</typeparam>
    /// <param name="value">The name to match. Leading and trailing whitespace are significant.</param>
    /// <param name="result">The matching enumeration value on success, or the default value of <typeparamref name="TEnum"/> on failure.</param>
    /// <returns><see langword="true"/> for a matching name, or <see langword="false"/> for null or unrecognized text.</returns>
    /// <remarks>Numeric strings and comma-separated flag names are rejected.</remarks>
    public static bool TryParseName<TEnum>(string? value, out TEnum result)
        where TEnum : struct, Enum
    {
        if (value is not null && Cache<TEnum>.Names.Contains(value))
            return Enum.TryParse(value, ignoreCase: true, out result);

        result = default;
        return false;
    }

    private static class Cache<TEnum> where TEnum : struct, Enum
    {
        internal static readonly FrozenSet<string> Names =
            Enum.GetNames<TEnum>().ToFrozenSet(StringComparer.OrdinalIgnoreCase);
    }
}