namespace HollowCake.Bot.Core.Exceptions;

/// <summary>Represents a bot failure with separate diagnostic and user-facing messages.</summary>
/// <param name="message">The diagnostic message available through <see cref="Exception.Message"/>.</param>
/// <param name="inner">The exception that caused this failure, or <see langword="null"/> if none is supplied.</param>
public abstract class BotException(string message, Exception? inner = null) : Exception(message, inner)
{
    /// <summary>Gets the message to show the user when no custom message has been set.</summary>
    protected abstract string DefaultUserMessage { get; }

    /// <summary>Gets the text to show the user, falling back to <see cref="DefaultUserMessage"/>.</summary>
    public string UserMessage
    {
        get => field ?? DefaultUserMessage;
        internal set;
    }
}