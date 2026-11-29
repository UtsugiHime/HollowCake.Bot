namespace HollowCake.Bot.Core.Exceptions;

/// <summary>Provides methods for customizing the message a bot displays for an exception.</summary>
public static class BotExceptionExtensions
{
    /// <summary>Sets the user-facing message on the given exception.</summary>
    /// <typeparam name="TException">The type of bot exception being updated.</typeparam>
    /// <param name="exception">The exception whose <see cref="BotException.UserMessage"/> will be replaced.</param>
    /// <param name="message">The text to show the user.</param>
    /// <returns>The same exception instance, with the supplied user-facing message.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="message"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="message"/> is empty or consists only of whitespace.</exception>
    public static TException WithUserMessage<TException>(this TException exception, string message)
        where TException : BotException
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        exception.UserMessage = message;
        return exception;
    }
}