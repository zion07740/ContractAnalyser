using System.Text;
using System.Text.RegularExpressions;

namespace ContractAnalyzer;

/// <summary>
/// Splits raw contract text into numbered clauses and classifies each one
/// using weighted keyword scoring.
/// </summary>
public class ClauseExtractor
{
    // Matches lines such as "1. Term", "4.2) Payment ..." or "10. Governing Law"
    private static readonly Regex HeaderPattern = new(
        @"^\s*(?<num>\d+(?:\.\d+)*)[.)]\s+(?<rest>\S.*)$",
        RegexOptions.Compiled);

    private static readonly Dictionary<ClauseType, string[]> Keywords = new()
    {
        [ClauseType.Termination] = new[] { "terminate", "termination", "expiry", "expire", "cancel" },
        [ClauseType.Payment] = new[] { "payment", "invoice", "fee", "fees", "pay", "interest", "price", "compensation" },
        [ClauseType.Confidentiality] = new[] { "confidential", "non-disclosure", "proprietary information", "disclose" },
        [ClauseType.Liability] = new[] { "liability", "liable", "damages", "consequential", "limitation of" },
        [ClauseType.Indemnification] = new[] { "indemnify", "indemnification", "hold harmless", "defend" },
        [ClauseType.IntellectualProperty] = new[] { "intellectual property", "copyright", "patent", "trademark", "work product", "assign" },
        [ClauseType.GoverningLaw] = new[] { "governing law", "governed by", "laws of", "jurisdiction" },
        [ClauseType.DisputeResolution] = new[] { "arbitration", "dispute", "mediation", "court", "litigation" },
        [ClauseType.NonCompete] = new[] { "non-compete", "compete", "solicit", "exclusivity" },
        [ClauseType.Renewal] = new[] { "renew", "renewal", "extension", "term of this agreement" },
        [ClauseType.ForceMajeure] = new[] { "force majeure", "act of god", "beyond reasonable control" },
        [ClauseType.Warranty] = new[] { "warrant", "warranty", "representation", "as is", "disclaimer" }
    };

    public List<Clause> Extract(string contractText)
    {
        var clauses = new List<Clause>();
        string? number = null;
        string title = "";
        var body = new StringBuilder();

        void Flush()
        {
            if (number is null) return;

            string text = body.ToString().Trim();
            var clause = new Clause
            {
                Index = clauses.Count + 1,
                Number = number,
                Title = title,
                Text = text
            };
            clause.Type = Classify(title, text);
            clauses.Add(clause);

            number = null;
            title = "";
            body.Clear();
        }

        foreach (string rawLine in contractText.Replace("\r", "").Split('\n'))
        {
            string line = rawLine.Trim();
            if (line.Length == 0) continue;

            var match = HeaderPattern.Match(line);
            if (match.Success)
            {
                Flush();
                number = match.Groups["num"].Value;
                string rest = match.Groups["rest"].Value.Trim();

                // A short line without a final period is treated as a heading.
                if (rest.Length <= 60 && !rest.EndsWith('.'))
                    title = rest;
                else
                    body.Append(rest);
            }
            else if (number is not null)
            {
                if (body.Length > 0) body.Append(' ');
                body.Append(line);
            }
            // Lines before the first numbered clause (preamble) are ignored.
        }

        Flush();
        return clauses;
    }

    public static ClauseType Classify(string title, string text)
    {
        string t = title.ToLowerInvariant();
        string b = text.ToLowerInvariant();

        ClauseType best = ClauseType.General;
        int bestScore = 0;

        foreach (var (type, words) in Keywords)
        {
            int score = 0;
            foreach (string w in words)
                score += CountOccurrences(t, w) * 3 + CountOccurrences(b, w); // title weighs more

            if (score > bestScore)
            {
                bestScore = score;
                best = type;
            }
        }

        return best;
    }

    private static int CountOccurrences(string haystack, string needle)
    {
        int count = 0, pos = 0;
        while ((pos = haystack.IndexOf(needle, pos, StringComparison.Ordinal)) >= 0)
        {
            count++;
            pos += needle.Length;
        }
        return count;
    }
}
