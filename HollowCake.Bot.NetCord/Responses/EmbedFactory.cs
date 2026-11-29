using NetCord;
using NetCord.Rest;

namespace HollowCake.Bot.NetCord.Responses;

/// <summary>Creates Discord embeds for bot responses.</summary>
/// <param name="options">The options that supply the color each time a status embed is created.</param>
public sealed class EmbedFactory(ResponseOptions options)
{
    /// <summary>Creates a success embed using <see cref="ResponseOptions.SuccessColor" />.</summary>
    /// <param name="title">The embed title.</param>
    /// <param name="description">The embed body.</param>
    /// <returns>A new embed with the supplied title and description.</returns>
    public EmbedProperties Success(string title, string description) 
        => Create(title, description, options.SuccessColor);
    
    /// <summary>Creates an error embed using <see cref="ResponseOptions.ErrorColor" />.</summary>
    /// <param name="title">The embed title.</param>
    /// <param name="description">The embed body.</param>
    /// <returns>A new embed with the supplied title and description.</returns>
    public EmbedProperties Error(string title, string description) 
        => Create(title, description, options.ErrorColor);
    
    /// <summary>Creates a warning embed using <see cref="ResponseOptions.WarningColor" />.</summary>
    /// <param name="title">The embed title.</param>
    /// <param name="description">The embed body.</param>
    /// <returns>A new embed with the supplied title and description.</returns>
    public EmbedProperties Warning(string title, string description) 
        => Create(title, description, options.WarningColor);
    
    /// <summary>Creates an informational embed using <see cref="ResponseOptions.InfoColor" />.</summary>
    /// <param name="title">The embed title.</param>
    /// <param name="description">The embed body.</param>
    /// <returns>A new embed with the supplied title and description.</returns>
    public EmbedProperties Info(string title, string description) 
        => Create(title, description, options.InfoColor);
    
    /// <summary>Creates an embed with an explicit color.</summary>
    /// <param name="title">The embed title.</param>
    /// <param name="description">The embed body.</param>
    /// <param name="color">The embed accent color.</param>
    /// <returns>A new embed with the supplied title, description, and color.</returns>
    public EmbedProperties Create(string title, string description, Color color)
        => new EmbedProperties().WithTitle(title).WithDescription(description).WithColor(color);
}