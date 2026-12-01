using System.Text.Json;

namespace ContractAnalyzer;

public static class Program
{
    public static int Main(string[] args)
    {
        string contractPath = args.Length > 0 && args[0] != "--json"
            ? args[0]
            : Path.Combine(AppContext.BaseDirectory, "SampleData", "sample_contract.txt");

        string? jsonPath = null;
        int jsonIndex = Array.IndexOf(args, "--json");
        if (jsonIndex >= 0)
        {
            if (jsonIndex + 1 >= args.Length)
            {
                Console.Error.WriteLine("Missing output path after --json.");
                return 1;
            }
            jsonPath = args[jsonIndex + 1];
        }

        if (!File.Exists(contractPath))
        {
            Console.Error.WriteLine($"Contract file not found: {contractPath}");
            return 1;
        }

        var clauses = new ClauseExtractor().Extract(File.ReadAllText(contractPath));
        var report = new RiskAnalyzer().Analyze(clauses);
        ReportPrinter.Print(report);

        if (jsonPath is not null)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(jsonPath, JsonSerializer.Serialize(report, options));
            Console.WriteLine($"\nJSON report written to {jsonPath}");
        }

        return 0;
    }
}
