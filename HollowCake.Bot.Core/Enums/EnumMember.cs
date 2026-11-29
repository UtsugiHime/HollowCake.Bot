namespace HollowCake.Bot.Core.Enums;

public sealed record EnumMember<TEnum>(
    TEnum Value,
    string Name,
    string DisplayName,
    string? Description = null)
    where TEnum : struct, Enum;