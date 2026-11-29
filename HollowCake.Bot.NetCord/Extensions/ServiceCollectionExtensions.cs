using HollowCake.Bot.NetCord.Exceptions;
using HollowCake.Bot.NetCord.Responses;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NetCord;
using NetCord.Hosting.Services.ApplicationCommands;
using NetCord.Hosting.Services.ComponentInteractions;
using NetCord.Services.ComponentInteractions;

namespace HollowCake.Bot.NetCord.Extensions;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddHollowCakeApplicationCommands()
        {
            services.AddHollowCakeErrorHandling();

            return services.AddApplicationCommands((options, provider) =>
            {
                options.ResultHandler = provider.GetRequiredService<InteractionErrorHandler>();
            });
        }
        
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