namespace HollowCake.Bot.Core.Exceptions;

/// <summary>Represents an operation that conflicts with the current resource state.</summary>
/// <param name="message">The diagnostic message available through <see cref="Exception.Message"/>.</param>
/// <param name="inner">The exception that caused this failure, or <see langword="null"/> if none is supplied.</param>
public sealed class BotConflictException(string message = "A resource conflict occurred.", Exception? inner = null)
    : BotException(message, inner)
{
    /// <inheritdoc />
    protected override string DefaultUserMessage => "This operation conflicts with the current state.";
}