using NetCord;

namespace HollowCake.Bot.NetCord.Responses;

/// <summary>Specifies the accent colors used by <see cref="EmbedFactory" />.</summary>
public sealed class ResponseOptions
{
    /// <summary>Gets or sets the color of success embeds. Defaults to <c>#57F287</c>.</summary>
    public Color SuccessColor { get; set; } = new(0x57F287);
    /// <summary>Gets or sets the color of error embeds. Defaults to <c>#ED4245</c>.</summary>
    public Color ErrorColor { get; set; } = new(0xED4245);
    /// <summary>Gets or sets the color of warning embeds. Defaults to <c>#FEE75C</c>.</summary>
    public Color WarningColor { get; set; } = new(0xFEE75C);
    /// <summary>Gets or sets the color of informational embeds. Defaults to <c>#5865F2</c>.</summary>
    public Color InfoColor { get; set; } = new(0x5865F2);
}