using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace HollowCake.Bot.Core.Enums;

public static class EnumMetadata
{
    public static IReadOnlyList<EnumMember<TEnum>> GetMembers<TEnum>()
        where TEnum : struct, Enum
        => Cache<TEnum>.Members;

    private static class Cache<TEnum> where TEnum : struct, Enum
    {
        internal static readonly IReadOnlyList<EnumMember<TEnum>> Members =
            Array.AsReadOnly([
                .. Enum.GetNames<TEnum>()
                    .Select(name =>
                    {
                        var display = typeof(TEnum)
                            .GetField(name)?
                            .GetCustomAttribute<DisplayAttribute>();

                        return new EnumMember<TEnum>(
                            Enum.Parse<TEnum>(name),
                            name,
                            display?.GetName() ?? name,
                            display?.GetDescription());
                    })
            ]);
    }
}