namespace HollowCake.Bot.Core.Exceptions;

/// <summary>Represents input that the bot cannot accept.</summary>
/// <param name="message">The diagnostic message available through <see cref="Exception.Message"/>.</param>
/// <param name="inner">The exception that caused this failure, or <see langword="null"/> if none is supplied.</param>
public sealed class BotInvalidInputException(string message = "Invalid input was provided.", Exception? inner = null)
    : BotValidationException(message, inner)
{
    /// <inheritdoc />
    protected override string DefaultUserMessage => "The provided input is invalid.";
}