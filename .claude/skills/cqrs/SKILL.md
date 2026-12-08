---
name: cqrs
description: Transform vertical slice CRUD operations into CQRS (Commands, Queries, Handlers, Request/Response, Result pattern).
---

# CQRS Skill

Instructions for refactoring vertical slices into CQRS.

## Rules
  - Create, Update, Delete are commands (they change state).
  - GetById, GetAll are queries (they don't change state).
  - Write simple handler interfaces (`ICommandHandler<TCommand, TResult>`, `IQueryHandler<TQuery, TResult>`) resolved through DI.
  - Handlers must return a `Result` for expected failures (validation -> 400, not found -> 404, conflict -> 409). Do not throw exceptions from handlers.
  - Endpoints only map the result to an HTTP status code (`TypedResults`).
  - Each use case has its own folder containing separate files:
    - `<Name>Command.cs` or `<Name>Query.cs`
    - `<Name>Handler.cs`
    - `<Name>Request.cs` (if request body exists)
    - `<Name>Response.cs` (if response body exists)
    - `<Name>Endpoint.cs` (only routes and status code mapping)

## Example: Slice 'UpdateListing' with separate files:
- `UpdateListingCommand.cs`
- `UpdateListingRequest.cs`
- `UpdateListingResponse.cs`
- `UpdateListingHandler.cs`
- `UpdateListingEndpoint.cs`