using NetCord;

namespace HollowCake.Bot.NetCord.Exceptions;

/// <summary>Configures the title and fallback messages used by <see cref="InteractionErrorHandler"/>.</summary>
public sealed class InteractionErrorOptions
{
    /// <summary>Gets or sets the title of every interaction error embed. Defaults to <c>Error</c>.</summary>
    public string Title { get; set; } = "Error";
    
    /// <summary>Gets or sets the message shown for an exception other than a <see cref="HollowCake.Bot.Core.Exceptions.BotException"/>.</summary>
    public string UnexpectedErrorMessage { get; set; } = "An unexpected error occurred. Please try again later.";
    /// <summary>Gets or sets the message shown when execution fails without an exception result.</summary>
    public string ExecutionFailedMessage { get; set; } = "Unable to complete this interaction. Please try again later.";
}