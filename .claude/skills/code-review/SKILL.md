---
name: code-review
description: Read-only code review of a .NET vertical-slice / CQRS repository (production code and tests). Returns ONE Markdown findings table (# | File:Line | Severity | Category | Problem | Proposed fix) preceded by a one-line summary with counts, sorted by severity, where every row cites a real, verified file and line. Never edits files and never invents problems. Use this skill whenever the user asks for a code review, a review of the repo or a slice, an audit of CQRS / slice boundaries / tests, a REVIEW.md, or a review of a classmate's repository, even if they only say "check my code" or "find the problems".
allowed-tools: Read, Grep, Glob
---

# Code review (read-only)

## Hard rules

1. **Read-only.** Never create, edit, delete, rename or format a file. Never run builds, tests, formatters or any command that changes state. Use only Read, Grep and Glob. If the user wants the result saved, they copy the table into `REVIEW.md` themselves.
2. **Every row cites a real file and line.** Before writing a row, Read the file and confirm that the cited line contains the problematic code. Path is relative to the repo root with forward slashes, single line number: `Features/ReserveListing/ReserveListingHandler.cs:57`. If you cannot confirm it, drop the row.
3. **Never invent problems.** Report only what is visible in the code you read. No speculation about runtime behavior ("might be slow"), no taste-based opinions, nothing outside the six categories. If you find nothing, say so (see "No findings") instead of padding the table.
4. **One row per root cause.** If the same problem repeats, cite the first occurrence and add `(also: path:line, path:line)` at the end of the Problem cell (at most 3 extra locations).
5. **Be specific.** Problem = what the code does and which rule it breaks. Proposed fix = a concrete action naming the type or method to change, in one or two sentences. Never write "consider improving" or "refactor this".
6. **Output only the summary line and the table.** No headings, no introduction, no closing remarks. The only optional extra is one final line `Not reviewed: <paths>` when something could not be read.

## Severity (use exactly these three)

| Severity | Meaning |
|---|---|
| Critical | A stated business rule is broken or can be bypassed, data can be lost or corrupted, a concurrency guarantee does not hold, or a test gives false confidence about a core behavior (for example a test without assertions that supposedly covers the 409 conflict). |
| Major | Breaks an explicit rule of the assignment or of the repo's skills (CQRS, slice boundary, error-handling contract, test rules) but the application still behaves correctly today. |
| Minor | Naming or readability issue, or a small deviation with no behavioral risk. |

## Categories (use exactly these six labels)

Each problem goes in exactly one category. Test-method and test-class naming belongs to Naming; every other test problem belongs to Test quality.

**Slice boundaries**
- A file in `Features/A` references a type declared in `Features/B`.
- An endpoint or handler depends on a concrete persistence class (`InMemory*`, `DbContext`, EF or SQLite types) instead of its repository interface.
- Persistence details (EF attributes, `SqliteConnection`) inside `Domain/` or inside a handler.
- A domain entity returned directly from an endpoint instead of a response record.
- A use case spread over several folders, or a use-case folder missing its handler, request/response or endpoint.

**CQRS violations**
- A query handler (GetById, GetAll, Get*) that calls Add, Update, Remove or SaveChanges, or mutates an entity.
- A command that is not modeled as a command (Create, Update, Delete implemented as a query-style handler), or one handler class serving several use cases.
- A mediator library (MediatR, Mediator, Wolverine and similar) referenced in a `.csproj` or in code.
- A handler without an interface, created with `new` or a service locator instead of constructor injection through DI.
- Business logic inside the endpoint (it must only call the handler and map the result to an HTTP status).

**Domain invariants**
- A rule enforced only in a handler or endpoint, not in the domain entity, so it can be bypassed by building or mutating the entity directly.
- Public setters or exposed mutable collections that allow invalid state.
- A listing status transition without a guard (for example updating a Sold listing, or Draft to Sold).
- Version not checked or not incremented on update, or the concurrency exception not turned into a conflict result.
- Time read with `DateTime.Now` / `DateTime.UtcNow` instead of `TimeProvider`.
- Project rules that exist in the code but are incomplete: negative price, invalid category, unique email, 48h expiry, max 3 active reservations, seller cannot reserve own listing. Check only the rules that this repo actually implements.

**Test quality**
- Arrange / Act / Assert not separated by blank lines, several Acts, or several behaviors in one test.
- `if`, `for`, `foreach`, `while`, `switch` or `try` inside a test.
- A mocking library (Moq, NSubstitute, FakeItEasy) in any `.csproj`, or FluentAssertions not pinned to `7.*`.
- `DateTime.Now`, `DateTime.UtcNow`, `Thread.Sleep` or `Task.Delay` in a test.
- A test with no assertion, or one that only asserts "not null" / "does not throw" when behavior is observable; assertions on implementation details (call counts, private state).
- Shared static mutable state, order dependence, or an integration-test database shared between tests (`IClassFixture` with a shared factory).
- An integration test that does not assert all of: status code, response body, database state; a slice without a happy-path test or without a failure test.
- Copy-pasted input variants that should be one `[Theory]`.
- Test folders that do not mirror the production folders.
- `COVERAGE.md` exclusions without a one-line justification.

**Naming**
- Test method not named `Given_<state>_When_<action>_Then_<expected>`, or test class not named `<ClassUnderTest>Tests` (integration test classes: `<UseCase>EndpointTests`).
- Use-case folders, commands, queries, handlers, requests, responses or endpoints that break the naming convention of the repo's own `.claude/skills/cqrs/SKILL.md`. If that file does not exist, flag only inconsistencies inside the repo (the same kind of type named differently across slices).
- Misleading or abbreviated names that hide intent.

**Error handling**
- A handler that throws for an expected failure (not found, validation, conflict) instead of returning the result type.
- Swallowed exceptions: empty `catch`, `catch (Exception)` that hides the cause.
- An endpoint that maps a result to the wrong HTTP status (not found as 400, conflict as 500), ignores a failure kind, or returns 200 for a failure; success codes that differ from the documented ones (201 + Location for creates, 204 for deletes).
- Inconsistent error body shape between slices.
- A path where an expected failure would surface as an unhandled exception (HTTP 500), for example a concurrency exception not translated.

## Scope

- Review: `Domain/`, `Features/`, `Infrastructure/`, `Program.cs`, `tests/**/*.cs`, and `*.csproj` files (package references only).
- Skip: `bin/`, `obj/`, `TestResults/`, `coverage-report/`, `postman/`, `diagrams/`, `.git/`, generated code (`*.g.cs`, EF `Migrations/`).
- If the layout differs (for example a classmate's repo), start with Glob `**/*.cs` and `**/*.csproj`, map the structure, and apply the same rules. Never assume a path exists: Glob it first.

## Procedure

1. Glob to map the repo; read `Program.cs`, the `.csproj` files and `.claude/skills/cqrs/SKILL.md` if present.
2. Read every use case under `Features/` (endpoint, handler, request/response), then `Domain/`, then `Infrastructure/`.
3. Read all test files.
4. Collect candidate findings, then re-read the cited line of each candidate. Discard every candidate you cannot confirm.
5. Merge duplicates (rule 4), sort, number, and print.

## Output format

Sorting: Critical, then Major, then Minor. Inside a severity: category order of the list above, then file path, then line. `#` starts at 1 in the final order.

First line:

`**Summary:** <total> findings: <c> Critical, <m> Major, <n> Minor.`

Then one table with exactly these columns. Cells are single-line, pipes escaped, code in backticks:

| # | File:Line | Severity | Category | Problem | Proposed fix |
|---|-----------|----------|----------|---------|--------------|

### Example (format illustration only, fictional files: never copy these rows into a real review)

**Summary:** 3 findings: 1 Critical, 1 Major, 1 Minor.

| # | File:Line | Severity | Category | Problem | Proposed fix |
|---|-----------|----------|----------|---------|--------------|
| 1 | `Domain/Listing.cs:34` | Critical | Domain invariants | `Status` has a public setter, so any code can set `Sold` on a `Draft` listing without the transition guard. | Make the setter private and expose `Publish()`, `Reserve()` and `ConfirmSale()` that validate the current status. |
| 2 | `Features/GetListingById/GetListingByIdHandler.cs:22` | Major | CQRS violations | The query handler calls `SaveChangesAsync()` after reading, so a query changes state. | Remove the write; if a counter is needed, model it as a separate command. |
| 3 | `tests/Features/CreateListing/CreateListingHandlerTests.cs:15` | Minor | Naming | Method `CreateWorks` does not follow `Given_<state>_When_<action>_Then_<expected>`. | Rename to `Given_ValidRequest_When_Handling_Then_ReturnsCreatedListing`. |

### No findings

If, after reading the whole scope, you cannot confirm a single problem, output only this line and no table:

`**Summary:** 0 findings: no issues found in the reviewed scope (<N> files read).`

## Final self-check (do it silently before answering)

- The counts in the summary equal the number of rows per severity.
- Every row's file exists and its line was re-read.
- Rows are sorted as specified and use only the three severities and six categories.
- No file was modified and no state-changing command was run.
