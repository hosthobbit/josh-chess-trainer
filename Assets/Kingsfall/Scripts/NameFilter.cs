using System.Text;

namespace Kingsfall
{
    /// <summary>Keeps rude names off the leaderboard: blocked when typed, hidden when shown.</summary>
    public static class NameFilter
    {
        // compared against the name with spaces/symbols removed and look-alikes undone (0->o, 1->i, 3->e, 4->a, 5->s, $->s, @->a)
        static readonly string[] Anywhere = { "fuck", "fuk", "shit", "cunt", "kunt", "bitch", "biatch", "bastard", "wank", "twat", "pussy", "slut", "whore",
            "penis", "vagina", "dildo", "porn", "nazi", "hitler", "nigger", "nigga", "faggot", "rapist", "paedo", "pedo", "jizz", "nonce", "bellend",
            "retard", "spastic", "bollock", "tranny", "minge" };
        // only at the start of a name, so Hancock, Dickens or Peacock are fine
        static readonly string[] AtStart = { "cock", "dick", "knob", "prick", "piss", "arse", "tits", "boob", "fag", "rape", "shag", "milf", "chink",
            "gook", "kike", "coon", "wog", "paki", "spaz" };
        static readonly string[] Whole = { "sex", "ass", "cum", "hoe", "nig", "anal", "crap", "poo", "willy", "bum" };

        static string Squash(string s)
        {
            var sb = new StringBuilder();
            foreach (char c0 in (s ?? "").ToLowerInvariant())
            {
                char c = c0 switch { '0' => 'o', '1' => 'i', '!' => 'i', '3' => 'e', '4' => 'a', '@' => 'a', '5' => 's', '$' => 's', '7' => 't', _ => c0 };
                if (c >= 'a' && c <= 'z') sb.Append(c);
            }
            return sb.ToString();
        }

        public static bool IsRude(string name)
        {
            var s = Squash(name);
            foreach (var b in Anywhere) if (s.Contains(b)) return true;
            foreach (var b in AtStart) if (s.StartsWith(b)) return true;
            foreach (var b in Whole) if (s == b) return true;
            return false;
        }

        public static string Shown(string name) => IsRude(name) ? "Player" : name;
    }
}
