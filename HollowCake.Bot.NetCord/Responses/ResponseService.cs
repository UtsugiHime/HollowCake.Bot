using NetCord;
using NetCord.Rest;

namespace HollowCake.Bot.NetCord.Responses;

/// <summary>Sends initial responses and manages original and follow-up messages for Discord interactions.</summary>
/// <param name="rest">The client used to access original responses and follow-up messages.</param>
/// <remarks>
/// An interaction accepts one initial acknowledgement. Respond or defer within three seconds, then use the
/// interaction token to edit the original response or send follow-ups during its 15-minute lifetime.
/// Discord API errors propagate to the caller as <see cref="RestException" />.
/// </remarks>
/// <seealso href="https://docs.discord.com/developers/interactions/receiving-and-responding">Discord interaction responses</seealso>
public sealed class ResponseService(RestClient rest)
{
    private readonly InteractionResponseStateTracker _tracker = new();
    
    internal InteractionResponseState GetState(Interaction interaction) 
        => _tracker.GetState(interaction);
    
    // Raw methods
    /// <summary>Acknowledges the interaction with an initial message.</summary>
    /// <param name="interaction">The interaction awaiting its initial response.</param>
    /// <param name="message">The response payload, including content, attachments, and flags as applicable.</param>
    /// <returns>A task that completes when Discord acknowledges the response.</returns>
    /// <exception cref="RestException">Discord rejects the initial response, for example because the interaction was already acknowledged.</exception>
    public async Task RespondAsync(Interaction interaction, InteractionMessageProperties message)
    {
        await interaction.SendResponseAsync(InteractionCallback.Message(message));
        _tracker.SetState(interaction, InteractionResponseState.Acknowledged);
    }

    /// <summary>Acknowledges the interaction with a loading message so the original response can be edited later.</summary>
    /// <param name="interaction">The interaction awaiting its initial response.</param>
    /// <param name="ephemeral"><see langword="true" /> to make the deferred response visible only to the invoking user.</param>
    /// <returns>A task that completes when Discord accepts the deferral.</returns>
    /// <exception cref="RestException">Discord rejects the initial response, for example because the interaction was already acknowledged.</exception>
    public async Task DeferAsync(Interaction interaction, bool ephemeral = false)
    {
        await interaction.SendResponseAsync(
            InteractionCallback.DeferredMessage(ephemeral ? MessageFlags.Ephemeral : null));
        _tracker.SetState(interaction, InteractionResponseState.DeferredMessage);
    }

    /// <summary>Acknowledges a component interaction for a later edit to its source message without displaying a loading message.</summary>
    /// <param name="interaction">The component interaction awaiting acknowledgement.</param>
    /// <returns>A task that completes when Discord accepts the deferred update.</returns>
    /// <exception cref="RestException">Discord rejects the initial response, for example because the interaction was already acknowledged.</exception>
    public async Task DeferUpdateAsync(ComponentInteraction interaction)
    {
        await interaction.SendResponseAsync(InteractionCallback.DeferredModifyMessage);
        _tracker.SetState(interaction, InteractionResponseState.DeferredUpdate);
    }

    /// <summary>Edits the original response, completing a pending deferral if present.</summary>
    /// <param name="interaction">The acknowledged interaction.</param>
    /// <param name="modify">A callback that sets the message fields to edit.</param>
    /// <returns>A task whose result is the edited original response.</returns>
    /// <exception cref="RestException">Discord rejects the edit, for example because the response was deleted.</exception>
    public async Task<RestMessage> ModifyResponseAsync(Interaction interaction, Action<MessageOptions> modify)
    {
        var message = await rest.ModifyInteractionResponseAsync(interaction.ApplicationId, interaction.Token, modify);
        CompleteDeferral(interaction);
        return message;
    }

    /// <summary>Sends a follow-up message for an acknowledged interaction.</summary>
    /// <param name="interaction">The acknowledged interaction.</param>
    /// <param name="message">The follow-up payload, including any visibility flag.</param>
    /// <returns>A task whose result is the message returned by Discord.</returns>
    /// <remarks>A follow-up sent immediately after <see cref="DeferAsync" /> can complete the original response with the visibility selected at deferral.</remarks>
    public async Task<RestMessage> FollowupAsync(Interaction interaction, InteractionMessageProperties message)
    {
        var response = await rest.SendInteractionFollowupMessageAsync(
            interaction.ApplicationId, interaction.Token, message);
        
        if (_tracker.GetState(interaction) is InteractionResponseState.DeferredMessage)
            CompleteDeferral(interaction);
        
        return response;
    }

    /// <summary>Retrieves the original interaction response from Discord.</summary>
    /// <param name="interaction">The interaction associated with the requested response.</param>
    /// <returns>A task whose result is the original response message.</returns>
    /// <exception cref="RestException">Discord rejects the request, for example because the response was deleted.</exception>
    public Task<RestMessage> GetResponseAsync(Interaction interaction)
        => rest.GetInteractionResponseAsync(interaction.ApplicationId, interaction.Token);
    
    /// <summary>Deletes the original interaction response.</summary>
    /// <param name="interaction">The interaction associated with the response to delete.</param>
    /// <returns>A task that completes when Discord deletes the message.</returns>
    /// <exception cref="RestException">Discord rejects the deletion, for example because the response no longer exists.</exception>
    public async Task DeleteResponseAsync(Interaction interaction)
    {
        await rest.DeleteInteractionResponseAsync(interaction.ApplicationId, interaction.Token);
        CompleteDeferral(interaction);
    }

    // Convenience methods
    /// <summary>Sends an embed as the initial interaction response.</summary>
    /// <param name="interaction">The interaction awaiting its initial response.</param>
    /// <param name="embed">The embed to include in the message.</param>
    /// <param name="ephemeral"><see langword="true" /> to request a response visible only to the invoking user.</param>
    /// <returns>A task that completes when Discord acknowledges the response.</returns>
    public Task RespondAsync(Interaction interaction, EmbedProperties embed, bool ephemeral = false)
        => RespondAsync(interaction, new InteractionMessageProperties()
            .AddEmbeds(embed)
            .WithFlags(ephemeral ? MessageFlags.Ephemeral : null));

    /// <summary>Sends text as the initial interaction response.</summary>
    /// <param name="interaction">The interaction awaiting its initial response.</param>
    /// <param name="content">The text of the message.</param>
    /// <param name="ephemeral"><see langword="true" /> to request a response visible only to the invoking user.</param>
    /// <returns>A task that completes when Discord acknowledges the response.</returns>
    public Task RespondAsync(Interaction interaction, string content, bool ephemeral = false)
        => RespondAsync(interaction, new InteractionMessageProperties()
            .WithContent(content)
            .WithFlags(ephemeral ? MessageFlags.Ephemeral : null));

    /// <summary>Sends attachments as the initial interaction response.</summary>
    /// <param name="interaction">The interaction awaiting its initial response.</param>
    /// <param name="attachments">The attachments to send.</param>
    /// <param name="ephemeral"><see langword="true" /> to request a response visible only to the invoking user.</param>
    /// <returns>A task that completes when Discord acknowledges the response.</returns>
    public Task RespondAsync(Interaction interaction, IEnumerable<AttachmentProperties> attachments,
        bool ephemeral = false)
        => RespondAsync(interaction, new InteractionMessageProperties()
            .AddAttachments(attachments)
            .WithFlags(ephemeral ? MessageFlags.Ephemeral : null));

    /// <summary>Sends an embed and attachments as the initial interaction response.</summary>
    /// <param name="interaction">The interaction awaiting its initial response.</param>
    /// <param name="embed">The embed to include in the message.</param>
    /// <param name="attachments">The attachments to send.</param>
    /// <param name="ephemeral"><see langword="true" /> to request a response visible only to the invoking user.</param>
    /// <returns>A task that completes when Discord acknowledges the response.</returns>
    public Task RespondAsync(Interaction interaction, EmbedProperties embed, IEnumerable<AttachmentProperties> attachments,
        bool ephemeral = false)
        => RespondAsync(interaction, new InteractionMessageProperties()
            .AddEmbeds(embed)
            .AddAttachments(attachments)
            .WithFlags(ephemeral ? MessageFlags.Ephemeral : null));

    /// <summary>Sends text and attachments as the initial interaction response.</summary>
    /// <param name="interaction">The interaction awaiting its initial response.</param>
    /// <param name="content">The text of the message.</param>
    /// <param name="attachments">The attachments to send.</param>
    /// <param name="ephemeral"><see langword="true" /> to request a response visible only to the invoking user.</param>
    /// <returns>A task that completes when Discord acknowledges the response.</returns>
    public Task RespondAsync(Interaction interaction, string content, IEnumerable<AttachmentProperties> attachments,
        bool ephemeral = false)
        => RespondAsync(interaction, new InteractionMessageProperties()
            .WithContent(content)
            .AddAttachments(attachments)
            .WithFlags(ephemeral ? MessageFlags.Ephemeral : null));

    /// <summary>Sets the embed of the original response.</summary>
    /// <param name="interaction">The acknowledged interaction.</param>
    /// <param name="embed">The embed to set on the original response.</param>
    /// <param name="attachments">The attachments to include in the edit, or <see langword="null" /> to leave attachments unchanged.</param>
    /// <returns>A task whose result is the edited original response.</returns>
    public Task<RestMessage> ModifyResponseAsync(Interaction interaction, EmbedProperties embed,
        IEnumerable<AttachmentProperties>? attachments = null)
        => ModifyResponseAsync(interaction, message =>
            {
                message.AddEmbeds(embed);
                if (attachments is not null) message.AddAttachments(attachments);
            });

    /// <summary>Sets the text of the original response.</summary>
    /// <param name="interaction">The acknowledged interaction.</param>
    /// <param name="content">The new message text.</param>
    /// <param name="attachments">The attachments to include in the edit, or <see langword="null" /> to leave attachments unchanged.</param>
    /// <returns>A task whose result is the edited original response.</returns>
    public Task<RestMessage> ModifyResponseAsync(Interaction interaction, string content,
        IEnumerable<AttachmentProperties>? attachments = null)
        => ModifyResponseAsync(interaction, message =>
            {
                message.WithContent(content);
                if (attachments is not null) message.AddAttachments(attachments);
            });
    
    /// <summary>Sets the attachments of the original response.</summary>
    /// <param name="interaction">The acknowledged interaction.</param>
    /// <param name="attachments">The attachments to include in the edited response.</param>
    /// <returns>A task whose result is the edited original response.</returns>
    public Task<RestMessage> ModifyResponseAsync(Interaction interaction, IEnumerable<AttachmentProperties> attachments) 
        => ModifyResponseAsync(interaction, message => message.AddAttachments(attachments));

    /// <summary>Sends an embed in a follow-up message.</summary>
    /// <param name="interaction">The acknowledged interaction.</param>
    /// <param name="embed">The embed to include in the message.</param>
    /// <param name="ephemeral"><see langword="true" /> to request a follow-up visible only to the invoking user.</param>
    /// <param name="attachments">The attachments to send, or <see langword="null" /> to send none.</param>
    /// <returns>A task whose result is the message returned by Discord.</returns>
    /// <inheritdoc cref="FollowupAsync(Interaction, InteractionMessageProperties)" path="/remarks" />
    public Task<RestMessage> FollowupAsync(Interaction interaction, EmbedProperties embed, bool ephemeral = false,
        IEnumerable<AttachmentProperties>? attachments = null)
        => FollowupAsync(interaction, new InteractionMessageProperties()
            .AddEmbeds(embed)
            .WithFlags(ephemeral ? MessageFlags.Ephemeral : null)
            .AddAttachments(attachments ?? []));

    /// <summary>Sends text in a follow-up message.</summary>
    /// <param name="interaction">The acknowledged interaction.</param>
    /// <param name="content">The text of the message.</param>
    /// <param name="ephemeral"><see langword="true" /> to request a follow-up visible only to the invoking user.</param>
    /// <param name="attachments">The attachments to send, or <see langword="null" /> to send none.</param>
    /// <returns>A task whose result is the message returned by Discord.</returns>
    /// <inheritdoc cref="FollowupAsync(Interaction, InteractionMessageProperties)" path="/remarks" />
    public Task<RestMessage> FollowupAsync(Interaction interaction, string content, bool ephemeral = false,
        IEnumerable<AttachmentProperties>? attachments = null)
        => FollowupAsync(interaction, new InteractionMessageProperties()
            .WithContent(content)
            .WithFlags(ephemeral ? MessageFlags.Ephemeral : null)
            .AddAttachments(attachments ?? []));

    /// <summary>Sends attachments in a follow-up message.</summary>
    /// <param name="interaction">The acknowledged interaction.</param>
    /// <param name="attachments">The attachments to send.</param>
    /// <param name="ephemeral"><see langword="true" /> to request a follow-up visible only to the invoking user.</param>
    /// <returns>A task whose result is the message returned by Discord.</returns>
    /// <inheritdoc cref="FollowupAsync(Interaction, InteractionMessageProperties)" path="/remarks" />
    public Task<RestMessage> FollowupAsync(Interaction interaction, IEnumerable<AttachmentProperties> attachments,
        bool ephemeral = false) 
        => FollowupAsync(interaction, new InteractionMessageProperties()
            .AddAttachments(attachments)
            .WithFlags(ephemeral ? MessageFlags.Ephemeral : null));
    
    /// <summary>Retrieves a follow-up message by its ID.</summary>
    /// <param name="interaction">The interaction that owns the follow-up message.</param>
    /// <param name="messageId">The Discord ID of the follow-up message.</param>
    /// <returns>A task whose result is the requested follow-up message.</returns>
    /// <exception cref="RestException">Discord rejects the request, for example because the message was deleted.</exception>
    public Task<RestMessage> GetFollowupAsync(Interaction interaction, ulong messageId)
        => rest.GetInteractionFollowupMessageAsync(interaction.ApplicationId, interaction.Token, messageId);
    
    /// <summary>Edits a follow-up message by its ID.</summary>
    /// <param name="interaction">The interaction that owns the follow-up message.</param>
    /// <param name="messageId">The Discord ID of the follow-up message.</param>
    /// <param name="modify">A callback that sets the message fields to edit.</param>
    /// <returns>A task whose result is the edited follow-up message.</returns>
    public Task<RestMessage> ModifyFollowupAsync(Interaction interaction, ulong messageId, Action<MessageOptions> modify)
        => rest.ModifyInteractionFollowupMessageAsync(interaction.ApplicationId, interaction.Token, messageId, modify);
    
    /// <summary>Deletes a follow-up message by its ID.</summary>
    /// <param name="interaction">The interaction that owns the follow-up message.</param>
    /// <param name="messageId">The Discord ID of the follow-up message.</param>
    /// <returns>A task that completes when Discord deletes the follow-up message.</returns>
    public Task DeleteFollowupAsync(Interaction interaction, ulong messageId)
        => rest.DeleteInteractionFollowupMessageAsync(interaction.ApplicationId, interaction.Token, messageId);
    
    // Helpers
    private void CompleteDeferral(Interaction interaction)
    {
        var state = _tracker.GetState(interaction);
        if (state is InteractionResponseState.DeferredMessage or InteractionResponseState.DeferredUpdate)
            _tracker.SetState(interaction, InteractionResponseState.Acknowledged);
    }
}