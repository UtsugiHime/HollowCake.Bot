using HollowCake.Bot.Core.Enums;
using NetCord.Rest;

namespace HollowCake.Bot.NetCord.Components;

public static class EnumComponentFactory
{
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