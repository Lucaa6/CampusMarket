# Coverage

Scope of the 100% target: everything under `Domain/**` and every `Features/**/*Handler` class.
Configured in `tests/coverage.runsettings` (coverlet `Include` filter), so the report only lists in-scope code.

## Exclusions (everything outside the target, with the reason)

| Excluded | Why |
| :--- | :--- |
| `Program.cs` | Composition root / top-level statements; cannot be unit-tested, exercised by the integration tests. |
| `Features/**/*Endpoint.cs`, `*Endpoints.cs` | Only route registration and HTTP status mapping; covered by the integration tests (real HTTP calls). |
| `Features/Shared/CqrsExtensions.cs`, `ProblemResults.cs` | DI registration and HTTP problem helpers; covered by the integration tests. |
| `Infrastructure/**` (EF Core + SQLite, in-memory repositories) | Persistence adapters; covered by the integration tests against a real SQLite database. |
| `Features/**/*Command.cs`, `*Query.cs`, `*Request.cs`, `*Response.cs` | Plain records with no behavior of their own (the `From` mappers run through the handler tests). |
| Compiler-generated members (`record` Equals/GetHashCode/PrintMembers/`<Clone>$`, lambda closures) | Marked `[CompilerGenerated]`; filtered by `ExcludeByAttribute` in the runsettings. |

No production code carries `[ExcludeFromCodeCoverage]`.

## How to produce the report

```
dotnet test tests/CampusMarket.Tests --settings tests/coverage.runsettings --collect:"XPlat Code Coverage" --results-directory tests/TestResults
dotnet tool install --global dotnet-reportgenerator-globaltool
reportgenerator -reports:"tests/TestResults/**/coverage.cobertura.xml" -targetdir:coverage-report -reporttypes:"Html;TextSummary;MarkdownSummaryGithub"
```

The generated report goes to `coverage-report/` (commit it for the delivery).
