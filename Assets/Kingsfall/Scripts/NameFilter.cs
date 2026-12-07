using System;
using System.Collections.Generic;
using System.Text;

namespace Kingsfall
{
    /// <summary>
    /// Leaderboard names. Letters are lower-cased, look-alikes folded, then
    /// repeated runs collapsed. A slur match is rejected. A short exact allow-list
    /// keeps real names that merely contain one (Dickens, Scunthorpe, Hancock).
    /// Shown swaps a rude name for "Player" and leaves every other string as typed.
    /// </summary>
    public static class NameFilter
    {
        // Whole typed name, after the same folding as IsRude. Not a prefix.
        static readonly string[] Allow = {
            "Dick", "Dickens", "Dickinson", "Dickson",
            "Cockburn", "Cocker", "Cockroft", "Hancock", "Hitchcock", "Peacock",
            "Scunthorpe", "Kuntz", "Kunte", "Fukuda", "Fukushima",
            "Shital", "Swank", "Peniston", "Fagan", "Fagundes",
            "Cooney", "Wogan", "Arsenault", "Arsenio", "Prickett", "Willy"
        };

        // Already collapsed to one of each run, and ph already folded to f.
        // "boob", "gook" and "coon" are not here: one-of-each would be bob/gok/con.
        static readonly string[] Needles = {
            "fuck", "fuk", "fck", "fcuk", "fukc", "fvck", "fvk",
            "shit", "shyt", "cunt", "cnut",
            "bitch", "biatch", "bastard",
            "wank", "kunt", "twat", "pusy", "slut", "whore",
            "porn", "nazi", "hitler",
            "fag", "rapist", "paedo", "pedo", "jiz", "nonce",
            "belend", "retard", "spastic", "bolock", "trany",
            "horny", "sexy", "nude", "spic", "wetback",
            "penis", "prick", "minge", "arse", "cock", "dick",
            "vagina", "dildo", "kike", "chink",
            "paki", "wog", "knob", "tits",
            "shag", "milf", "spaz", "ashole", "cumshot", "raping"
        };

        static readonly HashSet<string> ExactWords = new HashSet<string> {
            "sex", "cum", "hoe", "nig", "anal", "crap", "poo", "bum", "poop"
        };

        static readonly HashSet<string> Safe = BuildSafe();

        static HashSet<string> BuildSafe()
        {
            var set = new HashSet<string>();
            foreach (var name in Allow)
            {
                var raw = Letters(name);
                set.Add(Ph(raw));
                set.Add(Ph(Collapse(raw, 1)));
                set.Add(Ph(Collapse(raw, 2)));
            }
            return set;
        }

        public static bool IsRude(string name)
        {
            var raw = Letters(name);
            if (raw.Length == 0) return false;
            var letters = Ph(raw);
            var flat1 = Ph(Collapse(raw, 1));
            var flat2 = Ph(Collapse(raw, 2));
            if (Safe.Contains(letters) || Safe.Contains(flat1) || Safe.Contains(flat2)) return false;
            if (Hit(flat1)) return true;
            if (flat2.Contains("coon") || letters.Contains("coon")) return true;
            if (flat2.Contains("boob") || letters.Contains("boob")) return true;
            if (flat2.Contains("gook") || letters.Contains("gook")) return true;
            if (flat1.Contains("niga")) return true;
            if (HasNigger(letters)) return true;
            if (HasPiss(letters) || HasPiss(flat2)) return true;
            if (HasKkk(letters)) return true;
            if (WholeAss(letters)) return true;
            if (ExactWords.Contains(flat1) || ExactWords.Contains(flat2) || ExactWords.Contains(letters)) return true;
            // "rape" only as the whole name or a prefix, so Grape, Draper and Scrape stay.
            if (flat1.StartsWith("rape") || flat2.StartsWith("rape") || letters.StartsWith("rape")) return true;
            return false;
        }

        public static string Shown(string name) => IsRude(name) ? "Player" : name;

        static string Letters(string s)
        {
            var sb = new StringBuilder();
            foreach (char c0 in (s ?? "").ToLowerInvariant())
            {
                char c = c0;
                if (c == '0') c = 'o';
                else if (c == '1' || c == '!' || c == '|') c = 'i';
                else if (c == '3') c = 'e';
                else if (c == '4' || c == '@') c = 'a';
                else if (c == '5' || c == '$') c = 's';
                else if (c == '7') c = 't';
                else if (c == '8') c = 'b';
                else if (c == 'q') c = 'k';
                if (c >= 'a' && c <= 'z') sb.Append(c);
            }
            return sb.ToString();
        }

        static string Collapse(string s, int keep)
        {
            var sb = new StringBuilder();
            char prev = '\0';
            int run = 0;
            foreach (char c in s)
            {
                run = c == prev ? run + 1 : 1;
                prev = c;
                if (run <= keep) sb.Append(c);
            }
            return sb.ToString();
        }

        static string Ph(string s) => s.Replace("ph", "f");

        static bool Hit(string s)
        {
            foreach (var n in Needles)
            {
                int from = 0;
                while (from < s.Length)
                {
                    int i = s.IndexOf(n, from);
                    if (i < 0) break;
                    if (!Excused(s, n, i)) return true;
                    from = i + 1;
                }
            }
            return false;
        }

        // Short needles that sit inside a real word. The allow-list is separate and exact.
        static bool Excused(string s, string n, int i)
        {
            int after = i + n.Length;
            if (n == "spic" && after < s.Length)
            {
                char c = s[after];
                if (c == 'e' || c == 'y' || c == 'i') return true;
            }
            if (n == "nazi" && after < s.Length && s[after] == 'r') return true;
            if (n == "arse" && after < s.Length && s[after] == 'n') return true;
            if (n == "horny" && i > 0 && s[i - 1] == 't') return true;
            if (n == "rapist" && i >= 3 && s.Substring(i - 3, 3) == "the") return true;
            if (n == "raping" && i > 0 && s[i - 1] == 'd') return true;
            return false;
        }

        static bool HasNigger(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] != 'n') continue;
                int j = i;
                while (j < s.Length && s[j] == 'n') j++;
                if (j >= s.Length || s[j] != 'i') continue;
                while (j < s.Length && s[j] == 'i') j++;
                int g0 = j;
                while (j < s.Length && s[j] == 'g') j++;
                if (j - g0 < 2) continue;
                int e0 = j;
                while (j < s.Length && s[j] == 'e') j++;
                if (j == e0) continue;
                if (j < s.Length && s[j] == 'r') return true;
            }
            return false;
        }

        static bool HasPiss(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] != 'p') continue;
                int j = i;
                while (j < s.Length && s[j] == 'p') j++;
                if (j >= s.Length || s[j] != 'i') continue;
                while (j < s.Length && s[j] == 'i') j++;
                int s0 = j;
                while (j < s.Length && s[j] == 's') j++;
                if (j - s0 < 2) continue;
                if (j + 2 < s.Length && s[j] == 'a' && s[j + 1] == 'r' && s[j + 2] == 'r') continue;
                return true;
            }
            return false;
        }

        static bool HasKkk(string s)
        {
            int run = 0;
            foreach (char c in s)
            {
                run = c == 'k' ? run + 1 : 0;
                if (run >= 3) return true;
            }
            return false;
        }

        // The whole name is a/s/z only, like ass, azz, aaasss. Not bass or classic.
        static bool WholeAss(string s)
        {
            int i = 0;
            while (i < s.Length && s[i] == 'a') i++;
            if (i == 0 || i == s.Length) return false;
            int n = 0;
            for (; i < s.Length; i++)
            {
                if (s[i] != 's' && s[i] != 'z') return false;
                n++;
            }
            return n >= 2;
        }

        public static List<string> SelfTest()
        {
            var extra = new[] {
                "Josh", "Sam", "Alex", "Mary", "Emma", "Noah", "Lily", "Owen", "Jack", "Ruby",
                "Theo", "Grace", "Henry", "Sofia", "James", "Oliver", "Nigel", "Sarah", "Pedro", "Mike",
                "Smith", "Ashton", "Patrick", "Richard", "Patricia", "Titus", "Penny", "Horn", "Horne", "China",
                "Parker", "Spike", "Spencer", "Queen", "Phoebe", "Philip", "Joseph", "Stephen", "Walker", "Frank",
                "Dixon", "Spicer", "Nazir", "Therapist", "Psychotherapist", "Cummings", "Cumberbatch", "Raphael",
                "Bass", "Classic", "Assistant", "Book", "Pass", "Glass", "Cass", "Passage", "Sassafras", "Bookkeeper",
                "Christopher", "Sophie", "Poole", "Pool", "Pop", "Draper", "Grape", "Scrape", "Bumble", "Shoe",
                "Document", "Analog", "Draping", "Pissarro", "Piiissarro", "Spice", "Spicy", "Arsenal", "Connor", "Bob", "Bobby",
                "Cook", "Google", "Goku", "Wagon", "Niger", "Nigeria", "Niggle", "Essex", "Sussex", "Mississippi",
                "Thorny", "Coney", "Wily", "O'Connor", "Asa", "Player", "Al", "Nightingale", "Antigua", "Species",
                "DICKENS", "peacock", "DiCkEnS", "Diiickens", "Wiilly", "Fuukuda", "Scuunthorpe", "hancockk", "coooney"
            };
            var rude = new[] {
                "fuck", "fuuck", "fuuuck", "fuq", "FuQ", "phuck", "PHUK", "phuuck", "phuk", "fck",
                "fcuk", "fukc", "fvck", "fvk", "f.u.c.k", "fu ck", "f u c k", "f*ck", "pphhuck", "phck",
                "shit", "shiiit", "sh1t", "sh!t", "$hit", "shyt",
                "cunt", "cnut", "cuunt",
                "bitch", "bi7ch", "b1tch", "8itch", "biatch",
                "bastard", "wanker", "wank", "swanker", "twat", "pussy", "puussy", "pu$$y", "slut", "whore", "wh0re",
                "porn", "p0rn", "nazi", "nazis", "hitler",
                "nigger", "nigga", "n1gga", "niiiggerr", "nigg", "snigger",
                "faggot", "f4g", "fag",
                "dickhead", "d!ckhead", "cock", "c0ck", "cockhead", "cockk", "arsehole", "asshole", "a55hole",
                "minge", "Minge", "horny", "sexy", "sexx", "nude", "spic", "wetback",
                "kunt", "fuk", "fukyou", "fuuuq", "penis", "prick", "wog",
                "rapist", "retard", "bollocks", "tranny", "bellend",
                "xscunthorpe", "scunthorpefuck", "xhancock", "xfukuda", "xpeniston",
                "motherfucker", "willyfuck", "therapistfuck", "jizz", "nonce",
                "wetb4ck", "s3xy", "h0rny", "nud3", "sp1c",
                "coon", "coooon", "c00n", "arse", "anal", "cum", "cumshot", "ass", "a55", "4ss", "@ss", "rape", "raping", "raper", "raped",
                "boob", "booob", "b00b", "8oob", "tits", "knob", "milf", "shag", "paki", "chink", "gook", "goook",
                "kike", "spaz", "spastic", "piss", "pissing", "sex", "hoe", "nig", "crap", "poo", "poop", "bum",
                "kkk", "paedo", "pedo", "dildo", "vagina", "FUCK"
            };

            var fails = new List<string>();
            Console.WriteLine("checked allow=" + Allow.Length + " extraClean=" + extra.Length + " rude=" + rude.Length);
            foreach (var n in Allow)
                if (IsRude(n)) fails.Add("clean blocked: " + n);
            foreach (var n in extra)
                if (IsRude(n)) fails.Add("clean blocked: " + n);
            foreach (var n in rude)
                if (!IsRude(n)) fails.Add("rude allowed: " + n);
            if (Shown("Dickens") != "Dickens") fails.Add("Shown Dickens");
            if (Shown("DiCkEnS") != "DiCkEnS") fails.Add("Shown DiCkEnS");
            if (Shown("Minge") != "Player") fails.Add("Shown Minge");
            if (Shown("fuck") != "Player") fails.Add("Shown fuck");
            if (Shown("FUCK") != "Player") fails.Add("Shown FUCK");
            if (Shown(null) != null) fails.Add("Shown null");
            if (IsRude(null)) fails.Add("null rude");
            if (IsRude("")) fails.Add("empty rude");
            if (IsRude("...")) fails.Add("symbols rude");
            if (IsRude("a")) fails.Add("a rude");
            return fails;
        }
    }
}
