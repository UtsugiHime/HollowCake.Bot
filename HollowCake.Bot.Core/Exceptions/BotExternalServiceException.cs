namespace HollowCake.Bot.Core.Exceptions;

/// <summary>Represents a failure in an external service used by the bot.</summary>
/// <param name="message">The diagnostic message available through <see cref="Exception.Message"/>.</param>
/// <param name="inner">The exception that caused this failure, or <see langword="null"/> if none is supplied.</param>
public sealed class BotExternalServiceException(string message = "An external service failed.", Exception? inner = null)
    : BotException(message, inner)
{
    /// <inheritdoc />
    protected override string DefaultUserMessage => "An external service encountered an error. Please try again later.";
}