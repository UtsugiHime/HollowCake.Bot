using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace HollowCake.Bot.Core.Enums;

/// <summary>Provides display metadata for named enumeration members.</summary>
public static class EnumMetadata
{
    /// <summary>Gets the names, values, and display metadata of the enumeration's members.</summary>
    /// <typeparam name="TEnum">The enumeration to inspect.</typeparam>
    /// <returns>
    /// A read-only list with one entry per declared name, including aliases, in the order returned by
    /// <see cref="Enum.GetNames{TEnum}()"/>. Members without a display name use their declared name.
    /// Members without a description have a <see langword="null"/> description.
    /// </returns>
    /// <remarks>
    /// Each call resolves resource-backed <see cref="DisplayAttribute"/> names and descriptions
    /// for the current UI culture.
    /// </remarks>
    public static IReadOnlyList<EnumMember<TEnum>> GetMembers<TEnum>()
        where TEnum : struct, Enum
        => Array.AsReadOnly([
            .. Cache<TEnum>.Members
                .Select(member => new EnumMember<TEnum>(
                    member.Value,
                    member.Name,
                    member.Display?.GetName() ?? member.Name,
                    member.Display?.GetDescription()))
        ]);

    private static class Cache<TEnum> where TEnum : struct, Enum
    {
        internal static readonly (TEnum Value, string Name, DisplayAttribute? Display)[] Members =
        [
            .. Enum.GetNames<TEnum>()
                .Select(name => (
                    Enum.Parse<TEnum>(name),
                    name,
                    typeof(TEnum).GetField(name)?.GetCustomAttribute<DisplayAttribute>()))
        ];
    }
}