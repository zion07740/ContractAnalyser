using System.Globalization;
using System.Text.RegularExpressions;

namespace ContractAnalyzer;

public record RiskRule(
    string Name,
    Regex Pattern,
    RiskLevel Level,
    string Description,
    string Recommendation,
    Func<Match, bool>? Condition = null);

public static class RiskRules
{
    private const RegexOptions Opts = RegexOptions.IgnoreCase | RegexOptions.Compiled;

    public static readonly IReadOnlyList<RiskRule> All = new List<RiskRule>
    {
        new("Unlimited liability",
            new Regex(@"unlimited\s+liability|without\s+(?:any\s+)?limit(?:ation)?\s+(?:of|on)\s+liability|liable\s+for\s+all\s+(?:damages|losses)", Opts),
            RiskLevel.High,
            "Liability is uncapped, exposing a party to unlimited financial loss.",
            "Negotiate a liability cap (e.g. total fees paid in the last 12 months)."),

        new("Broad indemnification",
            new Regex(@"indemnif\w*[^.]{0,120}any\s+and\s+all|any\s+and\s+all[^.]{0,120}indemnif\w*", Opts),
            RiskLevel.High,
            "Indemnity covers 'any and all' claims with no carve-outs.",
            "Limit indemnity to third-party claims arising from your breach or negligence."),

        new("Unilateral amendment",
            new Regex(@"may\s+(?:amend|modify|change|revise)\s+(?:this\s+agreement|these\s+terms)[^.]{0,60}(?:at\s+any\s+time|unilaterally|without\s+(?:prior\s+)?notice)", Opts),
            RiskLevel.High,
            "One party can change the contract without the other's agreement.",
            "Require written amendments signed by both parties."),

        new("Excessive interest rate",
            new Regex(@"interest\s+(?:at\s+)?(?:a\s+rate\s+of\s+)?(\d+(?:\.\d+)?)\s*%", Opts),
            RiskLevel.High,
            "Late-payment interest appears unusually high.",
            "Reduce to a commercially reasonable rate permitted by law.",
            m => double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) >= 18),

        new("Termination for convenience / sole discretion",
            new Regex(@"terminate[^.]{0,80}(?:for\s+convenience|without\s+cause|sole\s+discretion)", Opts),
            RiskLevel.Medium,
            "A party may exit the contract at will, creating uncertainty.",
            "Make termination rights mutual or require cause and a cure period."),

        new("Short termination notice",
            new Regex(@"\b(\d+)\s*(?:\(\d+\)\s*)?days?'?\s*(?:prior\s+)?(?:written\s+)?notice", Opts),
            RiskLevel.Medium,
            "Notice period is very short (7 days or less).",
            "Seek at least 30 days' written notice.",
            m => int.Parse(m.Groups[1].Value) <= 7),

        new("Automatic renewal",
            new Regex(@"automatically\s+renew|auto-?renew", Opts),
            RiskLevel.Medium,
            "Contract renews automatically and may lock you in.",
            "Add a clear opt-out window and renewal reminder obligation."),

        new("Non-compete / restrictive covenant",
            new Regex(@"non-?compete|shall\s+not[^.]{0,40}\bcompete|shall\s+not\s+(?:directly\s+or\s+indirectly\s+)?solicit", Opts),
            RiskLevel.Medium,
            "Restricts future business activity; may be unenforceable if too broad.",
            "Limit scope, geography and duration of the restriction."),

        new("Perpetual confidentiality",
            new Regex(@"confidential[^.]{0,150}(?:in\s+perpetuity|indefinitely|perpetual)", Opts),
            RiskLevel.Medium,
            "Confidentiality obligations never expire.",
            "Limit to a defined term (e.g. 3-5 years) except for trade secrets."),

        new("Broad IP assignment",
            new Regex(@"(?:hereby\s+)?assigns?[^.]{0,80}\ball\b[^.]{0,60}(?:intellectual\s+property|rights|work\s+product)", Opts),
            RiskLevel.Medium,
            "All IP is assigned, possibly including pre-existing materials.",
            "Carve out background IP and limit assignment to deliverables."),

        new("Assignment without consent",
            new Regex(@"may\s+assign\s+(?:this\s+agreement\s+)?(?:at\s+any\s+time\s+)?without\s+(?:prior\s+)?(?:written\s+)?(?:notice|consent)", Opts),
            RiskLevel.Medium,
            "A party can transfer the contract to a third party freely.",
            "Require the other party's prior written consent."),

        new("Waiver of jury / class action",
            new Regex(@"waive[^.]{0,80}(?:jury|class\s+action)", Opts),
            RiskLevel.Medium,
            "Waives important procedural rights.",
            "Review with counsel; consider removing the waiver."),

        new("Vague obligations",
            new Regex(@"best\s+efforts|reasonable\s+efforts|as\s+(?:it\s+)?deems?\s+appropriate|from\s+time\s+to\s+time", Opts),
            RiskLevel.Low,
            "Ambiguous wording can lead to disputes over performance.",
            "Define measurable standards, deadlines and deliverables.")
    };

    /// <summary>Clause types that a well-formed commercial contract should normally contain.</summary>
    public static readonly IReadOnlyList<(ClauseType Type, RiskLevel Level, string Advice)> Required = new List<(ClauseType, RiskLevel, string)>
    {
        (ClauseType.Termination, RiskLevel.Medium, "Add a termination clause covering notice, cause and consequences."),
        (ClauseType.Confidentiality, RiskLevel.Medium, "Add confidentiality obligations to protect sensitive information."),
        (ClauseType.Liability, RiskLevel.High, "Add a limitation-of-liability clause to cap exposure."),
        (ClauseType.GoverningLaw, RiskLevel.Medium, "Specify governing law and jurisdiction."),
        (ClauseType.DisputeResolution, RiskLevel.Low, "Define how disputes are resolved (negotiation, mediation, arbitration or courts).")
    };
}
