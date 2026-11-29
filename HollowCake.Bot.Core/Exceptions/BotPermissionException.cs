namespace HollowCake.Bot.Core.Exceptions;

/// <summary>Represents a failure caused by insufficient permissions.</summary>
/// <param name="message">The diagnostic message available through <see cref="Exception.Message"/>.</param>
/// <param name="inner">The exception that caused this failure, or <see langword="null"/> if none is supplied.</param>
public sealed class BotPermissionException(string message = "Insufficient permissions.", Exception? inner = null)
    : BotException(message, inner)
{
    /// <inheritdoc />
    protected override string DefaultUserMessage => "You do not have permission to perform this operation.";
}