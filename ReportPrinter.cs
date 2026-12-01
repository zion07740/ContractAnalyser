namespace ContractAnalyzer;

public static class ReportPrinter
{
    public static void Print(AnalysisReport report)
    {
        Console.WriteLine("\nContract Analysis Report");
        Console.WriteLine($"Overall risk: {WithColor(report.OverallRisk.ToString(), report.OverallRisk)}");
        Console.WriteLine($"Risk score: {report.RiskScore}");

        Console.WriteLine("\nClauses:");
        foreach (var clause in report.Clauses)
        {
            Console.WriteLine($"{clause.Number}. {clause.Title} [{clause.Type}]");
            foreach (var risk in clause.Risks)
                Console.WriteLine($"  - {WithColor(risk.Level.ToString(), risk.Level)}: {risk.RuleName}");
        }

        if (report.MissingClauses.Count > 0)
        {
            Console.WriteLine("\nMissing clauses:");
            foreach (var finding in report.MissingClauses)
                Console.WriteLine($"  - {WithColor(finding.Level.ToString(), finding.Level)}: {finding.RuleName}");
        }
    }

    private static string WithColor(string text, RiskLevel level)
    {
        string color = level switch
        {
            RiskLevel.High => "\x1b[31m",
            RiskLevel.Medium => "\x1b[33m",
            _ => "\x1b[32m"
        };
        return $"{color}{text}\x1b[0m";
    }
}
