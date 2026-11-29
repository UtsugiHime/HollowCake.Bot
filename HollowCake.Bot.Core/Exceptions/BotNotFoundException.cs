namespace HollowCake.Bot.Core.Exceptions;

/// <summary>Represents a failure to find a requested resource.</summary>
/// <param name="message">The diagnostic message available through <see cref="Exception.Message"/>.</param>
/// <param name="inner">The exception that caused this failure, or <see langword="null"/> if none is supplied.</param>
public sealed class BotNotFoundException(string message = "The requested resource was not found.", Exception? inner = null)
    : BotException(message, inner)
{
    /// <inheritdoc />
    protected override string DefaultUserMessage => "The requested resource could not be found.";
}