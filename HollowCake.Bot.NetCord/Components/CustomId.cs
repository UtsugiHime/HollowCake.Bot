using System.Globalization;

namespace HollowCake.Bot.NetCord.Components;

public class CustomId
{
    public const int MaxLength = 100;
    public const char Separator = ':';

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