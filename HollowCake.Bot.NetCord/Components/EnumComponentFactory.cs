using HollowCake.Bot.Core.Enums;
using NetCord.Rest;

namespace HollowCake.Bot.NetCord.Components;

/// <summary>Creates Discord selection components from named enum members.</summary>
/// <remarks>
/// Each option submits the declared member name and uses the display name and optional description
/// from <see cref="EnumMetadata"/>. The included members must have distinct underlying values
/// and nonblank labels. Labels, declared names, and descriptions are limited to 100 characters each.
/// </remarks>
public static class EnumComponentFactory
{
    /// <summary>Creates a string menu with one option for each included enum member.</summary>
    /// <typeparam name="TEnum">The enum that supplies the options.</typeparam>
    /// <param name="customId">The identifier returned with the component interaction.</param>
    /// <param name="selected">The values to mark as selected among the included options, or <see langword="null"/> for no defaults.</param>
    /// <param name="filter">A predicate that includes matching members, or <see langword="null"/> to include all members.</param>
    /// <returns>The string menu properties with 1 to 25 options.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="customId"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="customId"/> is blank or longer than 100 characters.</exception>
    /// <exception cref="InvalidOperationException">
    /// The filtered option count is outside the range of 1 to 25, two included members have the same value,
    /// or an option's label, name, or description violates the text limits of <see cref="EnumComponentFactory"/>.
    /// </exception>
    public static StringMenuProperties CreateStringMenu<TEnum>(
        string customId,
        IEnumerable<TEnum>? selected = null,
        Func<TEnum, bool>? filter = null)
        where TEnum : struct, Enum
    {
        var members = GetValidatedMembers(customId, filter, 1, 25);

        var selectedValues = selected?.ToHashSet() ?? [];

        var options = members
            .Select(member => new StringMenuSelectOptionProperties(member.DisplayName, member.Name)
                .WithDescription(member.Description)
                .WithDefault(selectedValues.Contains(member.Value)))
            .ToArray();

        return new StringMenuProperties(customId, options);
    }

    /// <summary>Creates a radio group with one option for each included enum member.</summary>
    /// <typeparam name="TEnum">The enum that supplies the options.</typeparam>
    /// <param name="customId">The identifier returned with the component interaction.</param>
    /// <param name="selected">The value to mark as selected among the included options, or <see langword="null"/> for no defaults.</param>
    /// <param name="filter">A predicate that includes matching members, or <see langword="null"/> to include all members.</param>
    /// <returns>The radio group properties with 2 to 10 options.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="customId"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="customId"/> is blank or longer than 100 characters.</exception>
    /// <exception cref="InvalidOperationException">
    /// The filtered option count is outside the range of 2 to 10, two included members have the same value,
    /// or an option's label, name, or description violates the text limits of <see cref="EnumComponentFactory"/>.
    /// </exception>
    public static RadioGroupProperties CreateRadioGroup<TEnum>(
        string customId,
        TEnum? selected = null,
        Func<TEnum, bool>? filter = null)
        where TEnum : struct, Enum
    {
        var members = GetValidatedMembers(customId, filter, 2, 10);

        var options = members
            .Select(member => new RadioGroupOptionProperties(member.DisplayName, member.Name)
                .WithDescription(member.Description)
                .WithDefault(selected.HasValue && EqualityComparer<TEnum>.Default.Equals(member.Value, selected.Value)))
            .ToArray();

        return new RadioGroupProperties(customId, options);
    }

    /// <summary>Creates a checkbox group with one option for each included enum member.</summary>
    /// <typeparam name="TEnum">The enum that supplies the options.</typeparam>
    /// <param name="customId">The identifier returned with the component interaction.</param>
    /// <param name="selected">The values to mark as selected among the included options, or <see langword="null"/> for no defaults.</param>
    /// <param name="filter">A predicate that includes matching members, or <see langword="null"/> to include all members.</param>
    /// <returns>The checkbox group properties with 1 to 10 options.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="customId"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="customId"/> is blank or longer than 100 characters.</exception>
    /// <exception cref="InvalidOperationException">
    /// The filtered option count is outside the range of 1 to 10, two included members have the same value,
    /// or an option's label, name, or description violates the text limits of <see cref="EnumComponentFactory"/>.
    /// </exception>
    public static CheckboxGroupProperties CreateCheckboxGroup<TEnum>(
        string customId,
        IEnumerable<TEnum>? selected = null,
        Func<TEnum, bool>? filter = null)
        where TEnum : struct, Enum
    {
        var members = GetValidatedMembers(customId, filter, 1, 10);

        var selectedValues = selected?.ToHashSet() ?? [];

        var options = members
            .Select(member => new CheckboxGroupOptionProperties(member.DisplayName, member.Name)
                .WithDescription(member.Description)
                .WithDefault(selectedValues.Contains(member.Value)))
            .ToArray();

        return new CheckboxGroupProperties(customId, options);
    }

    private static IReadOnlyList<EnumMember<TEnum>> GetValidatedMembers<TEnum>(
        string customId,
        Func<TEnum, bool>? filter,
        int minOptions,
        int maxOptions)
        where TEnum : struct, Enum
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customId);

        if (customId.Length > 100)
            throw new ArgumentException("Custom IDs cannot exceed 100 characters.", nameof(customId));

        var members = EnumMetadata.GetMembers<TEnum>()
            .Where(member => filter is null || filter(member.Value))
            .ToArray();

        if (members.Length < minOptions || members.Length > maxOptions)
            throw new InvalidOperationException(
                $"Component '{customId}' requires between {minOptions} and {maxOptions} options, " +
                $"but received {members.Length}.");

        var values = new HashSet<TEnum>();

        foreach (var member in members)
        {
            if (string.IsNullOrWhiteSpace(member.DisplayName) || member.DisplayName.Length > 100)
                throw new InvalidOperationException($"Enum member '{member.Name}' has an invalid display name.");

            if (member.Name.Length > 100)
                throw new InvalidOperationException($"Enum member '{member.Name}' exceeds the value length limit.");

            if (member.Description is { Length: > 100 })
                throw new InvalidOperationException($"Description of enum member '{member.Name}' exceeds the limit.");

            if (!values.Add(member.Value))
                throw new InvalidOperationException($"Enum member '{member.Name}' has a duplicate value.");
        }

        return members;
    }
}