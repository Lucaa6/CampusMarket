# PROMPTS

## CQRS Skill

### Prompt 1
* **Prompt:** Implement the first assignment task (CQRS) using the skill defined in `.claude/skills/cqrs/SKILL.md`.
* **Issue:** It kept Request/Response inside the endpoints as they were written for the previous assignment.

### Prompt 2
* **Prompt:** Reimplement the skill in `.claude/skills/cqrs/SKILL.md`, separating Request and Response into their own files as mentioned in the skill.


### Prompt 3
* **Prompt:** Read the attached SKILL.md file. I have provided my current interfaces, domain models, and Program.cs. Generate the complete C# code for AppDbContext, EfListingRepository, and EfMemberRepository using EF Core SQLite. Also, provide the updated Program.cs code. Strictly follow the critical constraint: DO NOT modify the provided domain models
* **Issue:** Claude could not generate the AppDbContext schema correctly because it lacked visibility into related domain entities. I initially forgot to provide  Money.cs, and FavoriteListing.cs, which are required by EF Core to map foreign keys and value objects properly

### Prompt 4
* **Prompt:** Reimplement the previos task correctly using the attached files : `Money.cs` and `FavoriteListing.cs`

## Unit-testing Skill

### Prompt 5
* **Prompt:** Parts 1 and 2 are done. Do part 3: write the `unit-testing` skill in `.claude/skills/unit-testing/SKILL.md` (xUnit + FluentAssertions 7.*, Given_When_Then naming, AAA, fakes, fake clock, 100% coverage of Domain and handlers) and then generate the unit tests by following it.
* **Skill that ran:** `unit-testing`.
* **Issue:** _(fill in after the first `dotnet test` run on your machine: failing tests, coverage gaps, naming violations, and what you changed in the skill)_
* **Skill change:** _(before/after of the SKILL.md rule you fixed)_
