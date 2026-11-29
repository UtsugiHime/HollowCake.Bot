namespace HollowCake.Bot.Core.Enums;

public static class EnumParser
{
    public static bool TryParseName<TEnum>(string? value, out TEnum result)
        where TEnum : struct, Enum
    {
        if (value is not null && Enum.GetNames<TEnum>().Contains(value, StringComparer.OrdinalIgnoreCase))
            return Enum.TryParse(value, true, out result);
        
        result = default;
        return false;
    }
}