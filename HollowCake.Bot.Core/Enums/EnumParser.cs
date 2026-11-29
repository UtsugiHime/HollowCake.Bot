using System.Collections.Frozen;

namespace HollowCake.Bot.Core.Enums;

public static class EnumParser
{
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