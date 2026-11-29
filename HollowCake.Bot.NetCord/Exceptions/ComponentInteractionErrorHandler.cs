using Microsoft.Extensions.Logging;
using NetCord.Gateway;
using NetCord.Hosting.Services.ComponentInteractions;
using NetCord.Services;
using NetCord.Services.ComponentInteractions;

namespace HollowCake.Bot.NetCord.Exceptions;

/// <summary>Delegates component interaction results to <see cref="InteractionErrorHandler"/>.</summary>
/// <typeparam name="TContext">The component interaction context supplied by NetCord.</typeparam>
/// <param name="handler">The handler that logs failures and sends error responses.</param>
public sealed class ComponentInteractionErrorHandler<TContext>(InteractionErrorHandler handler) :
    IComponentInteractionResultHandler<TContext> where TContext : IComponentInteractionContext
{
    /// <inheritdoc cref="InteractionErrorHandler.HandleResultAsync(IExecutionResult, global::NetCord.Services.ApplicationCommands.ApplicationCommandContext, GatewayClient, ILogger, IServiceProvider)"/>
    public ValueTask HandleResultAsync(
        IExecutionResult result, 
        TContext context, 
        GatewayClient? client, 
        ILogger logger,
        IServiceProvider services)
        => handler.HandleAsync(
            result,
            context.Interaction,
            logger);
}