namespace HollowCake.Bot.Core.Exceptions;

/// <summary>Represents a failure to meet the requirements of a bot operation.</summary>
/// <param name="message">The diagnostic message available through <see cref="Exception.Message"/>.</param>
/// <param name="inner">The exception that caused this failure, or <see langword="null"/> if none is supplied.</param>
public class BotValidationException(string message = "Validation failed.", Exception? inner = null)
    : BotException(message, inner)
{
    /// <inheritdoc />
    protected override string DefaultUserMessage => "The requirements for this operation were not met.";
}