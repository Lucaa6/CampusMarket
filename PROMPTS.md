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