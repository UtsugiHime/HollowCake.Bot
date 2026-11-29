using HollowCake.Bot.NetCord.Exceptions;
using HollowCake.Bot.NetCord.Responses;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NetCord;
using NetCord.Hosting.Services.ApplicationCommands;
using NetCord.Hosting.Services.ComponentInteractions;
using NetCord.Services.ComponentInteractions;

namespace HollowCake.Bot.NetCord.Extensions;

/// <summary>Registers Hollow Cake response services and interaction error handling with the NetCord host.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>Configures interaction services in a dependency injection container.</summary>
    /// <param name="services">The service collection to update.</param>
    extension(IServiceCollection services)
    {
        /// <summary>Registers NetCord application commands with <see cref="InteractionErrorHandler"/> as their result handler.</summary>
        /// <returns>The service collection for further registration.</returns>
        /// <remarks>Also registers the shared error-handling and response services.</remarks>
        public IServiceCollection AddHollowCakeApplicationCommands()
        {
            services.AddHollowCakeErrorHandling();

            return services.AddApplicationCommands((options, provider) =>
            {
                options.ResultHandler = provider.GetRequiredService<InteractionErrorHandler>();
            });
        }
        
        /// <summary>Registers the singleton error handlers and the response services they use.</summary>
        /// <param name="config">
        /// An optional callback invoked immediately on a new <see cref="InteractionErrorOptions"/> instance,
        /// which replaces the options registration. Omit it to keep existing options or register the defaults.
        /// </param>
        /// <returns>The service collection for further registration.</returns>
        public IServiceCollection AddHollowCakeErrorHandling(Action<InteractionErrorOptions>? config = null)
        {
            services.AddHollowCakeResponses();

            if (config is null)
            {
                services.TryAddSingleton<InteractionErrorOptions>();
            }
            else
            {
                var options = new InteractionErrorOptions();
                config(options);
                services.Replace(ServiceDescriptor.Singleton(options));
            }
            
            services.TryAddSingleton<InteractionErrorHandler>();
            services.TryAddSingleton(typeof(ComponentInteractionErrorHandler<>));
            return services;
        }
        
        /// <summary>Registers <see cref="ResponseService"/>, <see cref="EmbedFactory"/>, and their options as singletons.</summary>
        /// <param name="config">
        /// An optional callback invoked immediately on a new <see cref="ResponseOptions"/> instance,
        /// which replaces the options registration. Omit it to keep existing options or register the defaults.
        /// </param>
        /// <returns>The service collection for further registration.</returns>
        /// <remarks>Resolving <see cref="ResponseService"/> requires a registered <see cref="global::NetCord.Rest.RestClient"/>.</remarks>
        public IServiceCollection AddHollowCakeResponses(Action<ResponseOptions>? config = null)
        {
            if (config is null)
            {
                services.TryAddSingleton<ResponseOptions>();
            }
            else
            {
                var options = new ResponseOptions();
                config(options);
                services.Replace(ServiceDescriptor.Singleton(options));
            }
            
            services.TryAddSingleton<EmbedFactory>();
            services.TryAddSingleton<ResponseService>();
            return services;
        }

        /// <summary>Registers NetCord component interactions with the shared error handler for the specified context.</summary>
        /// <typeparam name="TInteraction">The component interaction type to handle.</typeparam>
        /// <typeparam name="TContext">The context supplied for interactions of type <typeparamref name="TInteraction"/>.</typeparam>
        /// <returns>The service collection for further registration.</returns>
        /// <remarks>Also registers the shared error-handling and response services.</remarks>
        public IServiceCollection AddHollowCakeComponentInteractions<TInteraction, TContext>() 
            where TInteraction : ComponentInteraction 
            where TContext : IComponentInteractionContext
        {
            services.AddHollowCakeErrorHandling();
            
            return services.AddComponentInteractions<TInteraction, TContext>(
                (options, provider) =>
                {
                    options.ResultHandler = provider.GetRequiredService<ComponentInteractionErrorHandler<TContext>>();
                });
        }
    }
}