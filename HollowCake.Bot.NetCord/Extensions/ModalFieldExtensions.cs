using HollowCake.Bot.Core.Enums;
using HollowCake.Bot.Core.Exceptions;
using NetCord;

namespace HollowCake.Bot.NetCord.Extensions;

/// <summary>Reads submitted text, selections, and uploads from a modal interaction.</summary>
/// <remarks>
/// Readers use the first component of the expected type with a matching custom ID inside a top-level
/// <see cref="Label"/>. Custom IDs are case-sensitive. Missing components are treated as unanswered fields.
/// Enum readers match declared member names without regard to case.
/// </remarks>
public static class ModalFieldExtensions
{
    /// <summary>Reads the fields submitted with a modal.</summary>
    /// <param name="interaction">The modal submission containing the field values.</param>
    extension(ModalInteraction interaction)
    {
        // Text Fields
        /// <summary>Reads a required text input.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The submitted text, including any surrounding whitespace.</returns>
        /// <exception cref="BotInvalidInputException">
        /// The input is missing, empty, or contains only whitespace.
        /// </exception>
        public string GetText(string customId)
            => interaction.GetOptionalText(customId)
               ?? throw new BotInvalidInputException($"Required modal field '{customId}' is empty or missing.")
                   .WithUserMessage("Please fill out all required fields.");

        /// <summary>Reads an optional text input.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>
        /// The submitted text as entered, or <see langword="null"/> if the input is missing, empty, or whitespace.
        /// </returns>
        public string? GetOptionalText(string customId)
        {
            var input = FindComponent<TextInput>(interaction, customId);
            return string.IsNullOrWhiteSpace(input?.Value) ? null : input.Value;
        }

        // String Menus
        /// <summary>Reads all selected values from a string menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected option values, or an empty list if the field is missing or unanswered.</returns>
        public IReadOnlyList<string> GetOptionalStrings(string customId)
            => FindComponent<StringMenu>(interaction, customId)?.SelectedValues ?? [];

        /// <summary>Reads one or more selected values from a string menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected option values.</returns>
        /// <exception cref="BotInvalidInputException">The field is missing or no values were selected.</exception>
        public IReadOnlyList<string> GetStrings(string customId)
            => RequireValues(interaction.GetOptionalStrings(customId), customId);

        /// <summary>Reads an optional single value from a string menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>
        /// The selected option value, or <see langword="null"/> if the field is missing or unanswered.
        /// </returns>
        /// <exception cref="BotInvalidInputException">The menu contains multiple selections.</exception>
        public string? GetOptionalString(string customId)
            => GetSingleValue(interaction.GetOptionalStrings(customId), customId);

        /// <summary>Reads exactly one value from a string menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected option value.</returns>
        /// <exception cref="BotInvalidInputException">
        /// The field is missing or contains zero or multiple selections.
        /// </exception>
        public string GetString(string customId)
            => RequireSingleValue(interaction.GetOptionalStrings(customId), customId);

        /// <summary>Reads exactly one string-menu selection as an enum member.</summary>
        /// <typeparam name="TEnum">The enum whose member names identify the options.</typeparam>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The enum value corresponding to the selected name.</returns>
        /// <exception cref="BotInvalidInputException">
        /// The menu does not have exactly one selection, or the value is not a declared member name.
        /// </exception>
        public TEnum GetString<TEnum>(string customId)
            where TEnum : struct, Enum
            => ParseEnum<TEnum>(interaction.GetString(customId), customId);

        /// <summary>Reads an optional single string-menu selection as an enum member.</summary>
        /// <typeparam name="TEnum">The enum whose member names identify the options.</typeparam>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The matching enum value, or <see langword="null"/> if the menu is missing or unanswered.</returns>
        /// <exception cref="BotInvalidInputException">
        /// The menu has multiple selections, or the value is not a declared member name.
        /// </exception>
        public TEnum? GetOptionalString<TEnum>(string customId)
            where TEnum : struct, Enum
            => ParseOptionalEnum<TEnum>(
                interaction.GetOptionalString(customId), customId);

        /// <summary>Reads one or more string-menu selections as enum members.</summary>
        /// <typeparam name="TEnum">The enum whose member names identify the options.</typeparam>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The enum values in the order supplied by the menu.</returns>
        /// <exception cref="BotInvalidInputException">
        /// The menu is missing or unanswered, or a selected value is not a declared member name.
        /// </exception>
        public IReadOnlyList<TEnum> GetStrings<TEnum>(string customId)
            where TEnum : struct, Enum
            =>
            [
                .. interaction.GetStrings(customId)
                    .Select(value => ParseEnum<TEnum>(value, customId))
            ];

        /// <summary>Reads all string-menu selections as enum members.</summary>
        /// <typeparam name="TEnum">The enum whose member names identify the options.</typeparam>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The matching enum values, or an empty list if the menu is missing or unanswered.</returns>
        /// <exception cref="BotInvalidInputException">A selected value is not a declared member name.</exception>
        public IReadOnlyList<TEnum> GetOptionalStrings<TEnum>(string customId)
            where TEnum : struct, Enum
            =>
            [
                .. interaction.GetOptionalStrings(customId)
                    .Select(value => ParseEnum<TEnum>(value, customId))
            ];

        // Channels
        /// <summary>Reads all selected channels from a channel menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected channels, or an empty list if the field is missing or unanswered.</returns>
        public IReadOnlyList<Channel> GetOptionalChannels(string customId)
            => FindComponent<ChannelMenu>(interaction, customId)?.SelectedValues ?? [];

        /// <summary>Reads one or more selected channels from a channel menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected channels.</returns>
        /// <exception cref="BotInvalidInputException">The field is missing or no channels were selected.</exception>
        public IReadOnlyList<Channel> GetChannels(string customId)
            => RequireValues(interaction.GetOptionalChannels(customId), customId);

        /// <summary>Reads an optional single channel from a channel menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected channel, or <see langword="null"/> if the field is missing or unanswered.</returns>
        /// <exception cref="BotInvalidInputException">The menu contains multiple selections.</exception>
        public Channel? GetOptionalChannel(string customId)
            => GetSingleValue(interaction.GetOptionalChannels(customId), customId);

        /// <summary>Reads exactly one channel from a channel menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected channel.</returns>
        /// <exception cref="BotInvalidInputException">
        /// The field is missing or contains zero or multiple selections.
        /// </exception>
        public Channel GetChannel(string customId)
            => RequireSingleValue(interaction.GetOptionalChannels(customId), customId);

        /// <summary>Reads an optional single channel of the requested type.</summary>
        /// <typeparam name="TChannel">The expected channel type.</typeparam>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>
        /// The selected channel, or <see langword="null"/> if the channel menu is missing or unanswered.
        /// </returns>
        /// <exception cref="BotInvalidInputException">
        /// The menu has multiple selections, or the selected channel is not assignable to
        /// <typeparamref name="TChannel"/>.
        /// </exception>
        public TChannel? GetOptionalChannel<TChannel>(string customId)
            where TChannel : Channel
        {
            var channel = interaction.GetOptionalChannel(customId);
            return channel is null ? null : RequireChannelType<TChannel>(interaction.GetChannel(customId), customId);
        }

        /// <summary>Reads exactly one channel of the requested type.</summary>
        /// <typeparam name="TChannel">The expected channel type.</typeparam>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected channel.</returns>
        /// <exception cref="BotInvalidInputException">
        /// The menu does not have exactly one selection, or the channel is not assignable to
        /// <typeparamref name="TChannel"/>.
        /// </exception>
        public TChannel GetChannel<TChannel>(string customId)
            where TChannel : Channel
            => RequireChannelType<TChannel>(interaction.GetChannel(customId), customId);

        /// <summary>Reads all selections from a channel menu, checking each channel type.</summary>
        /// <typeparam name="TChannel">The expected channel type.</typeparam>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected channels, or an empty list if the menu is missing or unanswered.</returns>
        /// <exception cref="BotInvalidInputException">
        /// A selected channel is not assignable to <typeparamref name="TChannel"/>.
        /// </exception>
        public IReadOnlyList<TChannel> GetOptionalChannels<TChannel>(string customId)
            where TChannel : Channel
            =>
            [
                .. interaction.GetOptionalChannels(customId)
                    .Select(channel => RequireChannelType<TChannel>(channel, customId))
            ];

        /// <summary>Reads one or more selections from a channel menu, checking each channel type.</summary>
        /// <typeparam name="TChannel">The expected channel type.</typeparam>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected channels.</returns>
        /// <exception cref="BotInvalidInputException">
        /// The menu is missing or unanswered, or a selected channel is not assignable to
        /// <typeparamref name="TChannel"/>.
        /// </exception>
        public IReadOnlyList<TChannel> GetChannels<TChannel>(string customId)
            where TChannel : Channel
            => RequireValues(interaction.GetOptionalChannels<TChannel>(customId), customId);

        // Users
        /// <summary>Reads all selected users from a user menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected users, or an empty list if the field is missing or unanswered.</returns>
        public IReadOnlyList<User> GetOptionalUsers(string customId)
            => FindComponent<UserMenu>(interaction, customId)?.SelectedValues ?? [];

        /// <summary>Reads one or more selected users from a user menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected users.</returns>
        /// <exception cref="BotInvalidInputException">The field is missing or no users were selected.</exception>
        public IReadOnlyList<User> GetUsers(string customId)
            => RequireValues(interaction.GetOptionalUsers(customId), customId);

        /// <summary>Reads an optional single user from a user menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected user, or <see langword="null"/> if the field is missing or unanswered.</returns>
        /// <exception cref="BotInvalidInputException">The menu contains multiple selections.</exception>
        public User? GetOptionalUser(string customId)
            => GetSingleValue(interaction.GetOptionalUsers(customId), customId);

        /// <summary>Reads exactly one user from a user menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected user.</returns>
        /// <exception cref="BotInvalidInputException">
        /// The field is missing or contains zero or multiple selections.
        /// </exception>
        public User GetUser(string customId)
            => RequireSingleValue(interaction.GetOptionalUsers(customId), customId);

        // Roles
        /// <summary>Reads all selected roles from a role menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected roles, or an empty list if the field is missing or unanswered.</returns>
        public IReadOnlyList<Role> GetOptionalRoles(string customId)
            => FindComponent<RoleMenu>(interaction, customId)?.SelectedValues ?? [];

        /// <summary>Reads one or more selected roles from a role menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected roles.</returns>
        /// <exception cref="BotInvalidInputException">The field is missing or no roles were selected.</exception>
        public IReadOnlyList<Role> GetRoles(string customId)
            => RequireValues(interaction.GetOptionalRoles(customId), customId);

        /// <summary>Reads an optional single role from a role menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected role, or <see langword="null"/> if the field is missing or unanswered.</returns>
        /// <exception cref="BotInvalidInputException">The menu contains multiple selections.</exception>
        public Role? GetOptionalRole(string customId)
            => GetSingleValue(interaction.GetOptionalRoles(customId), customId);

        /// <summary>Reads exactly one role from a role menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected role.</returns>
        /// <exception cref="BotInvalidInputException">
        /// The field is missing or contains zero or multiple selections.
        /// </exception>
        public Role GetRole(string customId)
            => RequireSingleValue(interaction.GetOptionalRoles(customId), customId);

        // Mentionables
        /// <summary>Reads all selected mentionables from a mentionable menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected mentionables, or an empty list if the field is missing or unanswered.</returns>
        public IReadOnlyList<Mentionable> GetOptionalMentionables(string customId)
            => FindComponent<MentionableMenu>(interaction, customId)?.SelectedValues ?? [];

        /// <summary>Reads one or more selected mentionables from a mentionable menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected mentionables.</returns>
        /// <exception cref="BotInvalidInputException">
        /// The field is missing or no mentionables were selected.
        /// </exception>
        public IReadOnlyList<Mentionable> GetMentionables(string customId)
            => RequireValues(interaction.GetOptionalMentionables(customId), customId);

        /// <summary>Reads an optional single mentionable from a mentionable menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>
        /// The selected mentionable, or <see langword="null"/> if the field is missing or unanswered.
        /// </returns>
        /// <exception cref="BotInvalidInputException">The menu contains multiple selections.</exception>
        public Mentionable? GetOptionalMentionable(string customId)
            => GetSingleValue(interaction.GetOptionalMentionables(customId), customId);

        /// <summary>Reads exactly one mentionable from a mentionable menu.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected mentionable.</returns>
        /// <exception cref="BotInvalidInputException">
        /// The field is missing or contains zero or multiple selections.
        /// </exception>
        public Mentionable GetMentionable(string customId)
            => RequireSingleValue(interaction.GetOptionalMentionables(customId), customId);

        // Checkboxes
        /// <summary>Reads the checked state of an optional checkbox.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The submitted checked state, or <see langword="null"/> if the checkbox supplies no state.</returns>
        public bool? GetOptionalCheckbox(string customId)
            => FindComponent<Checkbox>(interaction, customId)?.Checked;

        /// <summary>Reads the checked state of a required checkbox.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns><see langword="true"/> if checked, or <see langword="false"/> if unchecked.</returns>
        /// <exception cref="BotInvalidInputException">The checkbox is missing or supplies no state.</exception>
        public bool GetCheckbox(string customId)
            => interaction.GetOptionalCheckbox(customId)
               ?? throw new BotInvalidInputException($"Modal checkbox '{customId}' is missing.")
                   .WithUserMessage("A required checkbox is missing.");

        // Checkbox Groups
        /// <summary>Reads all checked values from a checkbox group.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The checked option values, or an empty list if the group is missing or unanswered.</returns>
        public IReadOnlyList<string> GetOptionalCheckboxValues(string customId)
            => FindComponent<CheckboxGroup>(interaction, customId)?.CheckedValues ?? [];

        /// <summary>Reads one or more checked values from a checkbox group.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The checked option values.</returns>
        /// <exception cref="BotInvalidInputException">The group is missing or has no checked option.</exception>
        public IReadOnlyList<string> GetCheckboxValues(string customId)
            => RequireValues(interaction.GetOptionalCheckboxValues(customId), customId);

        /// <summary>Reads one or more checked options as enum members.</summary>
        /// <typeparam name="TEnum">The enum whose member names identify the options.</typeparam>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The enum values in the order supplied by the checkbox group.</returns>
        /// <exception cref="BotInvalidInputException">
        /// The group is missing or unanswered, or a checked value is not a declared member name.
        /// </exception>
        public IReadOnlyList<TEnum> GetCheckboxValues<TEnum>(string customId)
            where TEnum : struct, Enum
            =>
            [
                .. interaction.GetCheckboxValues(customId)
                    .Select(value => ParseEnum<TEnum>(value, customId))
            ];

        /// <summary>Reads all checked options as enum members.</summary>
        /// <typeparam name="TEnum">The enum whose member names identify the options.</typeparam>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>
        /// The matching enum values, or an empty list if the checkbox group is missing or unanswered.
        /// </returns>
        /// <exception cref="BotInvalidInputException">A checked value is not a declared member name.</exception>
        public IReadOnlyList<TEnum> GetOptionalCheckboxValues<TEnum>(string customId)
            where TEnum : struct, Enum
            =>
            [
                .. interaction.GetOptionalCheckboxValues(customId)
                    .Select(value => ParseEnum<TEnum>(value, customId))
            ];

        // Radio Groups
        /// <summary>Reads the selection from an optional radio group.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>
        /// The selected option value, or <see langword="null"/> if the group is missing or unanswered.
        /// </returns>
        public string? GetOptionalRadioValue(string customId)
            => FindComponent<RadioGroup>(interaction, customId)?.SelectedValue;

        /// <summary>Reads the selection from a required radio group.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The selected option value.</returns>
        /// <exception cref="BotInvalidInputException">The group is missing or has no selected option.</exception>
        public string GetRadioValue(string customId)
            => interaction.GetOptionalRadioValue(customId)
               ?? throw new BotInvalidInputException($"Modal radio group '{customId}' has no selected value.")
                   .WithUserMessage("Please select an option.");

        /// <summary>Reads the required radio-group selection as an enum member.</summary>
        /// <typeparam name="TEnum">The enum whose member names identify the options.</typeparam>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The enum value corresponding to the selected name.</returns>
        /// <exception cref="BotInvalidInputException">
        /// The group is missing or unanswered, or the selected value is not a declared member name.
        /// </exception>
        public TEnum GetRadioValue<TEnum>(string customId)
            where TEnum : struct, Enum
            => ParseEnum<TEnum>(interaction.GetRadioValue(customId), customId);

        /// <summary>Reads an optional radio-group selection as an enum member.</summary>
        /// <typeparam name="TEnum">The enum whose member names identify the options.</typeparam>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The matching enum value, or <see langword="null"/> if the group is missing or unanswered.</returns>
        /// <exception cref="BotInvalidInputException">The selected value is not a declared member name.</exception>
        public TEnum? GetOptionalRadioValue<TEnum>(string customId)
            where TEnum : struct, Enum
            => ParseOptionalEnum<TEnum>(interaction.GetOptionalRadioValue(customId), customId);

        // File Uploads
        /// <summary>Reads all uploaded files from a file upload.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The submitted attachments, or an empty list if the field is missing or unanswered.</returns>
        public IReadOnlyList<Attachment> GetOptionalAttachments(string customId)
            => FindComponent<FileUpload>(interaction, customId)?.Attachments ?? [];

        /// <summary>Reads one or more uploaded files from a file upload.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The submitted attachments.</returns>
        /// <exception cref="BotInvalidInputException">The field is missing or no files were uploaded.</exception>
        public IReadOnlyList<Attachment> GetAttachments(string customId)
            => RequireValues(interaction.GetOptionalAttachments(customId), customId);

        /// <summary>Reads an optional single file from a file upload.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>
        /// The submitted attachment, or <see langword="null"/> if the field is missing or unanswered.
        /// </returns>
        /// <exception cref="BotInvalidInputException">The field contains multiple files.</exception>
        public Attachment? GetOptionalAttachment(string customId)
            => GetSingleValue(interaction.GetOptionalAttachments(customId), customId);

        /// <summary>Reads exactly one file from a file upload.</summary>
        /// <param name="customId">The custom ID of the field to read.</param>
        /// <returns>The submitted attachment.</returns>
        /// <exception cref="BotInvalidInputException">
        /// The field is missing or contains zero or multiple files.
        /// </exception>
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