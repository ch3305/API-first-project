# Clean and Correct Code Rule

Apply this rule to every code change in this repository.

## Correctness

- Make the smallest implementation that fully satisfies the request.
- Trace the request through the owning controller, service, repository, DTO, entity, and database model.
- Preserve existing behavior unless the request explicitly changes it.
- Handle nulls and not-found, invalid, conflict, unauthorized, and unexpected cases explicitly.
- Use cancellation tokens for new or changed async I/O operations.
- Keep entity and schema changes synchronized across the entity, `StoreDbContext`, SQL scripts, and public DTO contracts.
- Do not leave commented-out code, debug output, secrets, or temporary code in a completed change.

## Clarity

- Use descriptive names for classes, methods, parameters, variables, and routes.
- Keep methods focused on one responsibility and controllers thin.
- Prefer existing abstractions and project conventions over new framework patterns.
- Put HTTP concerns in controllers, business rules in services, and EF Core access in repositories.
- Add comments only for non-obvious domain rules or technical constraints.
- Keep public contracts consistent and avoid exposing entities as API response types.

## C# and ASP.NET Core

- Target .NET 10 and nullable reference types correctly.
- Use `async`/`await` for I/O and use the async EF Core methods where applicable.
- Use DTO records for API request and response contracts.
- Use interfaces for service and repository boundaries and update implementations and registrations together.
- Validate input before mapping or mutating domain data.
- Use the appropriate `ActionResult` and HTTP status code for every success and failure branch.
- Use `CreatedAtAction` for successful creation and `NoContent` for successful updates or deletes without a response body.
- Validate dependency flow: `WebApi -> Services -> Repositories -> Enitition`, with Web API also depending on DTOs.

## EF Core and Data Access

- Never expose `DbContext` outside the repository project.
- Use parameterized LINQ and async EF Core methods.
- Avoid unnecessary tracking, N+1 queries, and loading entities that can be projected to DTOs.
- Save changes only when persistence is required.
- Do not embed database-specific behavior in controllers or services.

## Changes and Validation

- Make focused edits and avoid unrelated refactoring or formatting churn.
- Update corresponding interfaces when public service or repository methods change.
- Register new scoped implementations in `WebApi/Program.cs`.
- Build `WebApi.slnx` after code changes.
- For controller or service changes, run the API and verify the affected endpoint through Swagger or `WebApi/WebApi.http`.
- Review the final diff for accidental generated files, credentials, and unrelated changes.
