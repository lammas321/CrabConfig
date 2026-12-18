using BepInEx.Configuration;
using System.Text.RegularExpressions;

namespace CrabConfig;

internal static class EntryNames
{
    private const string Separators = @"_+|(?<=\p{L})\.(?=\p{L})";
    private const string BetweenWords = @"(?<=\p{Ll})(?=\p{Lu})|(?<=[\p{Lu}\d])(?=\p{Lu}\p{Ll}{2})";


    /// <summary>Turns names like "maxPlayers" and "MAX_PLAYERS" into words. Names with spaces stay as their mod wrote them.</summary>
    public static string ToLabel(ConfigEntryBase entry)
    {
        string key = entry.Definition.Key;
        if (key.Contains(' '))
            return key;

        string words = Regex.Replace(Regex.Replace(key, Separators, " "), BetweenWords, " ").Trim();
        if (words.Length == 0)
            return key;

        return Regex.Replace(words, @"(?<=^| )\p{Ll}", letter => letter.Value.ToUpperInvariant());
    }
}