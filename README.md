# Contract Analyzer

A simple C# (.NET 8) console app that:

1. **Extracts clauses** from a plain-text contract (numbered `1.`, `2.1)` headings).
2. **Classifies** each clause (Termination, Payment, Liability, ...) via weighted keyword scoring.
3. **Identifies risks** with regex-based rules (unlimited liability, auto-renewal, 24% interest, ...).
4. **Detects missing clauses** (e.g. no Governing Law).
5. Prints a colour-coded report and optionally exports JSON.

## Run
```
dotnet run                                  # uses SampleData/sample_contract.txt
dotnet run -- path/to/contract.txt          # your own contract
dotnet run -- contract.txt --json out.json  # also save JSON
```

## Extend
- Add rules in `RiskRules.cs`.
- Add clause types/keywords in `ClauseExtractor.cs`.
- To go "intelligent": replace `ClauseExtractor.Classify` with an ML.NET or LLM call.

Automated screening only - not legal advice.

## Web demo

The Blazor WebAssembly demo is in `ContractAnalyzer.Web/`. Run it locally with:

```bash
dotnet run --project ContractAnalyzer.Web
```

It reuses the C# clause extractor and risk analyzer from the console app. A GitHub Actions workflow
publishes the demo to GitHub Pages. After merging, enable Pages in repository settings and choose
**GitHub Actions** as the source.
