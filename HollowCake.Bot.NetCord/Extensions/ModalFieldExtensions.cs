using HollowCake.Bot.Core.Enums;
using HollowCake.Bot.Core.Exceptions;
using NetCord;

namespace HollowCake.Bot.NetCord.Extensions;

public static class ModalFieldExtensions
{
    extension(ModalInteraction interaction)
    {
        // Text Fields
        public string GetText(string customId)
            => interaction.GetOptionalText(customId)
               ?? throw new BotInvalidInputException($"Required modal field '{customId}' is empty or missing.")
                   .WithUserMessage("Please fill out all required fields.");

        public string? GetOptionalText(string customId)
        {
            var input = FindComponent<TextInput>(interaction, customId);
            return string.IsNullOrWhiteSpace(input?.Value) ? null : input.Value;
        }

        // String Menus
        public IReadOnlyList<string> GetOptionalStrings(string customId)
            => FindComponent<StringMenu>(interaction, customId)?.SelectedValues ?? [];

        public IReadOnlyList<string> GetStrings(string customId)
            => RequireValues(interaction.GetOptionalStrings(customId), customId);

        public string? GetOptionalString(string customId)
            => GetSingleValue(interaction.GetOptionalStrings(customId), customId);

        public string GetString(string customId)
            => RequireSingleValue(interaction.GetOptionalStrings(customId), customId);

        public TEnum GetString<TEnum>(string customId)
            where TEnum : struct, Enum
            => ParseEnum<TEnum>(interaction.GetString(customId), customId);

        public TEnum? GetOptionalString<TEnum>(string customId)
            where TEnum : struct, Enum
            => ParseOptionalEnum<TEnum>(
                interaction.GetOptionalString(customId), customId);

        public IReadOnlyList<TEnum> GetStrings<TEnum>(string customId)
            where TEnum : struct, Enum
            =>
            [
                .. interaction.GetStrings(customId)
                    .Select(value => ParseEnum<TEnum>(value, customId))
            ];

        public IReadOnlyList<TEnum> GetOptionalStrings<TEnum>(string customId)
            where TEnum : struct, Enum
            =>
            [
                .. interaction.GetOptionalStrings(customId)
                    .Select(value => ParseEnum<TEnum>(value, customId))
            ];

        // Channels
        public IReadOnlyList<Channel> GetOptionalChannels(string customId)
            => FindComponent<ChannelMenu>(interaction, customId)?.SelectedValues ?? [];

        public IReadOnlyList<Channel> GetChannels(string customId)
            => RequireValues(interaction.GetOptionalChannels(customId), customId);

        public Channel? GetOptionalChannel(string customId)
            => GetSingleValue(interaction.GetOptionalChannels(customId), customId);

        public Channel GetChannel(string customId)
            => RequireSingleValue(interaction.GetOptionalChannels(customId), customId);

        public TChannel? GetOptionalChannel<TChannel>(string customId)
            where TChannel : Channel
        {
            var channel = interaction.GetOptionalChannel(customId);
            return channel is null ? null : RequireChannelType<TChannel>(interaction.GetChannel(customId), customId);
        }

        public TChannel GetChannel<TChannel>(string customId)
            where TChannel : Channel
            => RequireChannelType<TChannel>(interaction.GetChannel(customId), customId);

        public IReadOnlyList<TChannel> GetOptionalChannels<TChannel>(string customId)
            where TChannel : Channel
            =>
            [
                .. interaction.GetOptionalChannels(customId)
                    .Select(channel => RequireChannelType<TChannel>(channel, customId))
            ];

        public IReadOnlyList<TChannel> GetChannels<TChannel>(string customId)
            where TChannel : Channel
            => RequireValues(interaction.GetOptionalChannels<TChannel>(customId), customId);

        // Users
        public IReadOnlyList<User> GetOptionalUsers(string customId)
            => FindComponent<UserMenu>(interaction, customId)?.SelectedValues ?? [];

        public IReadOnlyList<User> GetUsers(string customId)
            => RequireValues(interaction.GetOptionalUsers(customId), customId);

        public User? GetOptionalUser(string customId)
            => GetSingleValue(interaction.GetOptionalUsers(customId), customId);

        public User GetUser(string customId)
            => RequireSingleValue(interaction.GetOptionalUsers(customId), customId);

        // Roles
        public IReadOnlyList<Role> GetOptionalRoles(string customId)
            => FindComponent<RoleMenu>(interaction, customId)?.SelectedValues ?? [];

        public IReadOnlyList<Role> GetRoles(string customId)
            => RequireValues(interaction.GetOptionalRoles(customId), customId);

        public Role? GetOptionalRole(string customId)
            => GetSingleValue(interaction.GetOptionalRoles(customId), customId);

        public Role GetRole(string customId)
            => RequireSingleValue(interaction.GetOptionalRoles(customId), customId);

        // Mentionables
        public IReadOnlyList<Mentionable> GetOptionalMentionables(string customId)
            => FindComponent<MentionableMenu>(interaction, customId)?.SelectedValues ?? [];

        public IReadOnlyList<Mentionable> GetMentionables(string customId)
            => RequireValues(interaction.GetOptionalMentionables(customId), customId);

        public Mentionable? GetOptionalMentionable(string customId)
            => GetSingleValue(interaction.GetOptionalMentionables(customId), customId);

        public Mentionable GetMentionable(string customId)
            => RequireSingleValue(interaction.GetOptionalMentionables(customId), customId);

        // Checkboxes
        public bool? GetOptionalCheckbox(string customId)
            => FindComponent<Checkbox>(interaction, customId)?.Checked;

        public bool GetCheckbox(string customId)
            => interaction.GetOptionalCheckbox(customId)
               ?? throw new BotInvalidInputException($"Modal checkbox '{customId}' is missing.")
                   .WithUserMessage("A required checkbox is missing.");

        // Checkbox Groups
        public IReadOnlyList<string> GetOptionalCheckboxValues(string customId)
            => FindComponent<CheckboxGroup>(interaction, customId)?.CheckedValues ?? [];

        public IReadOnlyList<string> GetCheckboxValues(string customId)
            => RequireValues(interaction.GetOptionalCheckboxValues(customId), customId);

        public IReadOnlyList<TEnum> GetCheckboxValues<TEnum>(string customId)
            where TEnum : struct, Enum
            =>
            [
                .. interaction.GetCheckboxValues(customId)
                    .Select(value => ParseEnum<TEnum>(value, customId))
            ];

        public IReadOnlyList<TEnum> GetOptionalCheckboxValues<TEnum>(string customId)
            where TEnum : struct, Enum
            =>
            [
                .. interaction.GetOptionalCheckboxValues(customId)
                    .Select(value => ParseEnum<TEnum>(value, customId))
            ];

        // Radio Groups
        public string? GetOptionalRadioValue(string customId)
            => FindComponent<RadioGroup>(interaction, customId)?.SelectedValue;

        public string GetRadioValue(string customId)
            => interaction.GetOptionalRadioValue(customId)
               ?? throw new BotInvalidInputException($"Modal radio group '{customId}' has no selected value.")
                   .WithUserMessage("Please select an option.");

        public TEnum GetRadioValue<TEnum>(string customId)
            where TEnum : struct, Enum
            => ParseEnum<TEnum>(interaction.GetRadioValue(customId), customId);

        public TEnum? GetOptionalRadioValue<TEnum>(string customId)
            where TEnum : struct, Enum
            => ParseOptionalEnum<TEnum>(interaction.GetOptionalRadioValue(customId), customId);

        // File Uploads
        public IReadOnlyList<Attachment> GetOptionalAttachments(string customId)
            => FindComponent<FileUpload>(interaction, customId)?.Attachments ?? [];

        public IReadOnlyList<Attachment> GetAttachments(string customId)
            => RequireValues(interaction.GetOptionalAttachments(customId), customId);

        public Attachment? GetOptionalAttachment(string customId)
            => GetSingleValue(interaction.GetOptionalAttachments(customId), customId);

        public Attachment GetAttachment(string customId)
            => RequireSingleValue(interaction.GetOptionalAttachments(customId), customId);
    }

    private static TComponent? FindComponent<TComponent>(ModalInteraction interaction, string customId)
        where TComponent : class, IInteractiveComponent
        => interaction.Data.Components
            .OfType<Label>()
            .Select(label => label.Component)
            .OfType<TComponent>()
            .FirstOrDefault(component => component.CustomId == customId);

    private static IReadOnlyList<T> RequireValues<T>(IReadOnlyList<T> values, string customId)
    {
        if (values.Count == 0)
            throw new BotInvalidInputException($"Required modal field '{customId}' has no selected values.")
                .WithUserMessage("Please select at least one option.");
        return values;
    }

    private static T? GetSingleValue<T>(IReadOnlyList<T> values, string customId)
        where T : class
        => values.Count switch
        {
            0 => null,
            1 => values.First(),
            _ => throw new BotInvalidInputException(
                    $"Required modal field '{customId}' has multiple selected values.")
                .WithUserMessage("Please select only one option.")
        };

    private static T RequireSingleValue<T>(IReadOnlyList<T> values, string customId)
        where T : class
        => GetSingleValue(values, customId)
           ?? throw new BotInvalidInputException(
                   $"Required modal field '{customId}' has no selected value.")
               .WithUserMessage("Please select an option.");

    private static TChannel RequireChannelType<TChannel>(Channel channel, string customId)
        where TChannel : Channel
        => channel as TChannel ?? throw new BotInvalidInputException(
                $"Required modal field '{customId}' expected channel type " +
                $"'{typeof(TChannel).Name}', but received '{channel.GetType().Name}'.")
            .WithUserMessage("Please select a valid channel type.");

    private static TEnum ParseEnum<TEnum>(string value, string customId)
        where TEnum : struct, Enum
    {
        if (EnumParser.TryParseName(value, out TEnum result))
            return result;

        throw new BotInvalidInputException(
                $"Required modal field '{customId}' contains invalid enum value " +
                $"'{value}' for enum type '{typeof(TEnum).Name}'.")
            .WithUserMessage("Please select a valid option.");
    }

    private static TEnum? ParseOptionalEnum<TEnum>(string? value, string customId)
        where TEnum : struct, Enum
        => value is null ? null : ParseEnum<TEnum>(value, customId);
}