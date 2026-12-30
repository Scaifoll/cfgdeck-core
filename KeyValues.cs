using System.Text.RegularExpressions;

namespace CfgDeck;

static class KV
{
    internal static readonly Regex Pair = new Regex(@"(?m)^[ \t]*""((?:\\.|[^""\\\r\n])+)""[ \t]+""((?:\\.|[^""\\\r\n])*)""[ \t]*\r?$", RegexOptions.Compiled);
    public static IEnumerable<Match> Pairs(string text) => Pair.Matches(text).Cast<Match>();
    public static string Get(string text, string key) => Pairs(text).FirstOrDefault(m => m.Groups[1].Value.Equals(key, StringComparison.OrdinalIgnoreCase))?.Groups[2].Value ?? "";
    public static bool Private(Match m) => Regex.IsMatch(m.Groups[1].Value, @"(?i)^(name|.*(?:password|passwd|token|secret|authkey|challengekey|apikey|rcon|steamid|lastserver|connect_address).*)$") || Regex.IsMatch(m.Groups[2].Value, @"(?i)\b(?:\w*password|rcon|authkey|connect|sv_setsteamaccount)\b");
    public static string Clean(string text) => Pair.Replace(text, m => Private(m) ? "" : m.Value);
    public static string Set(string text, string key, string v)
    {
        var m = Pairs(text).FirstOrDefault(x => x.Groups[1].Value.Equals(key, StringComparison.OrdinalIgnoreCase));
        if (m != null) { var g = m.Groups[2]; return text.Substring(0, g.Index) + v + text.Substring(g.Index + g.Length); }
        int i = text.IndexOf('}');
        if (i < 0) throw new InvalidDataException("Missing closing brace");
        return text.Insert(i, "\t\"" + key + "\"\t\t\"" + v + "\"\r\n\t");
    }
}
