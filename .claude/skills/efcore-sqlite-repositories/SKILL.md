---
name: efcore-sqlite-repositories
description: Replaces the in-memory repositories with EF Core and SQLite implementations for integration testing.
---
# Efcore-sqlite-repositories

Rules:
1. Use `Microsoft.EntityFrameworkCore.Sqlite`. Create an `AppDbContext` in the `Infrastructure/Sqlite` folder.
2. Create `EfListingRepository` and `EfMemberRepository` implementing exactly the existing `IListingRepository` and `IMemberRepository` interfaces.
3. CRITICAL CONSTRAINT: Do not modify, rename, or touch any domain classes, vertical slices, or handlers.
4. Update `Program.cs` to register `AppDbContext` and replace the `AddSingleton` in-memory repositories with `AddScoped` EF Core repositories.