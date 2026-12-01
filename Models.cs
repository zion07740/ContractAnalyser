namespace ContractAnalyzer;

public enum ClauseType
{
    General,
    Termination,
    Payment,
    Confidentiality,
    Liability,
    Indemnification,
    IntellectualProperty,
    GoverningLaw,
    DisputeResolution,
    NonCompete,
    Renewal,
    ForceMajeure,
    Warranty
}

public enum RiskLevel
{
    Low = 1,
    Medium = 2,
    High = 3
}

public record RiskFinding(
    string RuleName,
    RiskLevel Level,
    string Description,
    string Recommendation,
    string MatchedText);

public class Clause
{
    public int Index { get; init; }
    public string Number { get; init; } = "";
    public string Title { get; init; } = "";
    public string Text { get; init; } = "";
    public ClauseType Type { get; set; } = ClauseType.General;
    public List<RiskFinding> Risks { get; } = new();

    public RiskLevel? HighestRisk =>
        Risks.Count == 0 ? null : Risks.Max(r => r.Level);
}

public class AnalysisReport
{
    public List<Clause> Clauses { get; init; } = new();
    public List<RiskFinding> MissingClauses { get; init; } = new();
    public int RiskScore { get; set; }
    public RiskLevel OverallRisk { get; set; }
}
