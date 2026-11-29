using System.Globalization;

namespace HollowCake.Bot.NetCord.Components;

/// <summary>Builds Discord component identifiers from an action and optional arguments.</summary>
public static class CustomId
{
    /// <summary>The maximum length of a complete identifier, including separators, in UTF-16 code units.</summary>
    public const int MaxLength = 100;
    /// <summary>The reserved character used to separate the action and arguments.</summary>
    private const char Separator = ':';

    /// <summary>Joins an action and its arguments using <see cref="Separator"/>.</summary>
    /// <param name="action">The first segment of the identifier.</param>
    /// <param name="args">The additional segments, in order. Omit them for an action-only identifier.</param>
    /// <returns>The segments joined verbatim, with no trailing separator.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="action"/> or an element of <paramref name="args"/> is null.</exception>
    /// <exception cref="ArgumentException">
    /// A segment is empty, consists only of whitespace, or contains <see cref="Separator"/>,
    /// or the complete identifier exceeds <see cref="MaxLength"/>.
    /// </exception>
    public static string Create(string action, params string[] args)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        
        ValidateSegment(action);
        
        var segments = new List<string> { action };

        foreach (var arg in args)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(arg);
            var value = Convert.ToString(arg, CultureInfo.InvariantCulture);
            ValidateSegment(value);
            segments.Add(value);
        }
        
        var customId = string.Join(Separator, segments);
        return customId.Length > MaxLength 
            ? throw new ArgumentException($"Custom ID '{customId}' exceeds {MaxLength} characters.") 
            : customId;
    }
    
    private static void ValidateSegment(string segment)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(segment);
        if (segment.Contains(Separator))
            throw new ArgumentException($"Custom ID segment '{segment} contains a reserved separator character.");
    }
}