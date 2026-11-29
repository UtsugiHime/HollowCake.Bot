namespace HollowCake.Bot.Core.Enums;

/// <summary>Describes a named enumeration member and its display metadata.</summary>
/// <typeparam name="TEnum">The enumeration that declares the member.</typeparam>
/// <param name="Value">The member's enumeration value.</param>
/// <param name="Name">The member's declared name.</param>
/// <param name="DisplayName">The name to present to users.</param>
/// <param name="Description">An optional description of the member.</param>
public sealed record EnumMember<TEnum>(
    TEnum Value,
    string Name,
    string DisplayName,
    string? Description = null)
    where TEnum : struct, Enum;