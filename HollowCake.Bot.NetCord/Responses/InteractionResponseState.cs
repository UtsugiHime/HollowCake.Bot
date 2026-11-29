namespace HollowCake.Bot.NetCord.Responses;

/// <summary>Identifies the acknowledgement last recorded for an interaction by the response service.</summary>
internal enum InteractionResponseState
{
    /// <summary>The service has no record of acknowledging this interaction.</summary>
    Unknown,
    /// <summary>A message response was deferred and awaits completion.</summary>
    DeferredMessage,
    /// <summary>An update to the originating component message was deferred.</summary>
    DeferredUpdate,
    /// <summary>The initial response was sent or the service completed a deferral.</summary>
    Acknowledged
}