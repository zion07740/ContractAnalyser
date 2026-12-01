namespace ContractAnalyzer;

public class RiskAnalyzer
{
    public AnalysisReport Analyze(List<Clause> clauses)
    {
        var report = new AnalysisReport { Clauses = clauses };

        // 1. Pattern-based risks inside each clause
        foreach (var clause in clauses)
        {
            foreach (var rule in RiskRules.All)
            {
                foreach (System.Text.RegularExpressions.Match m in rule.Pattern.Matches(clause.Text))
                {
                    if (rule.Condition is not null && !rule.Condition(m)) continue;

                    clause.Risks.Add(new RiskFinding(
                        rule.Name, rule.Level, rule.Description, rule.Recommendation, m.Value.Trim()));
                    break; // one finding per rule per clause
                }
            }
        }

        // 2. Missing-clause detection
        var present = clauses.Select(c => c.Type).ToHashSet();
        foreach (var (type, level, advice) in RiskRules.Required)
        {
            if (!present.Contains(type))
            {
                report.MissingClauses.Add(new RiskFinding(
                    $"Missing {type} clause", level,
                    $"No {type} clause was detected in the contract.", advice, ""));
            }
        }

        // 3. Overall score
        int score = clauses.SelectMany(c => c.Risks).Concat(report.MissingClauses)
                           .Sum(r => Weight(r.Level));

        report.RiskScore = score;
        report.OverallRisk = score >= 20 ? RiskLevel.High
                           : score >= 8 ? RiskLevel.Medium
                           : RiskLevel.Low;
        return report;
    }

    private static int Weight(RiskLevel level) => level switch
    {
        RiskLevel.High => 10,
        RiskLevel.Medium => 5,
        _ => 1
    };
}

