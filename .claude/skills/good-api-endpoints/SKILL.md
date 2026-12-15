---
name: good-api-endpoints
description: Design and implement high-quality ASP.NET Core Web API endpoints in this .NET 10 store project. Use when adding, changing, or reviewing controllers, routes, HTTP methods, status codes, DTO contracts, validation, or endpoint tests.
---

# Good API Endpoints

Use this skill for endpoint work in `WebApi/Controllers` and the matching service, repository, DTO, entity, and AutoMapper layers.

## Workflow

1. Identify the resource and operation.
2. Trace the existing controller, service interface, repository interface, DTO, entity, and mapping paths.
3. Define the endpoint contract before implementation:
   - route
   - HTTP method
   - request DTO
   - response DTO
   - success status
   - not-found, conflict, validation, unauthorized, and server-error behavior
4. Implement the smallest change through the existing architecture:
   - controller handles HTTP concerns only
   - service owns business and password logic
   - repository owns EF Core access
   - DTOs define API input and output
5. Register a new service or repository in `WebApi/Program.cs` when required.
6. Verify the solution and exercise the endpoint in Swagger or `WebApi/WebApi.http`.

## Route and Method Rules

- Keep controllers on `api/[controller]` or an explicit API resource route.
- Use nouns for resource paths and HTTP methods for operations.
- Use path IDs for identity: `GET api/products/{id}`.
- Use `POST` for resource creation and `PUT` or `PATCH` for updates.
- Use `DELETE` for removal.
- Prefer one clear operation per action.
- For non-resource actions, use a short action name under the resource, such as `POST api/users/login`.
- Avoid leaking entity classes or database details in public DTOs.

## Controller Rules

- Keep controllers thin and constructor-inject interfaces.
- Keep `[ApiController]` and attribute routing consistent.
- Use `[FromRoute]`, `[FromQuery]`, `[FromBody]`, and `[FromServices]` only where the binding is not obvious.
- Use explicit `ActionResult<T>` or `IActionResult` return types.
- Return DTOs, never EF entities, except while mapping inside application code.
- Map request DTOs to entities in the Web API or a service, consistently with the current project.
- Set created resource IDs with `CreatedAtAction` and include a route value.
- Return `NoContent` for successful updates or deletes with no response body.
- Pass `CancellationToken` through service and repository calls for new or revised async APIs.

## Status Codes

- `200 OK`: successful read or action with a response body.
- `201 Created`: successful creation with a body.
- `204 NoContent`: successful update or delete with no body.
- `400 BadRequest`: malformed or invalid input.
- `401 Unauthorized`: authentication failure.
- `403 Forbidden`: authenticated but not allowed.
- `404 NotFound`: the requested resource does not exist.
- `409 Conflict`: the operation conflicts with current state or uniqueness constraints.
- `422 UnprocessableEntity`: only when the project needs validation distinct from malformed input.
- `500` or framework problem responses: unexpected server failures, not normal domain branches.

Do not return `200 OK` for missing resources or `500` for expected client errors.

## Validation

- Add validation using DTO data annotations or an established validation mechanism before domain work.
- Validate required strings, IDs, ranges, and enum values.
- Reject whitespace-only strings.
- Return a consistent error shape for validation and API errors.
- Keep password rules in `IPasswordService` and the service layer, not duplicated across controllers.
- Preserve record-based DTO conventions in the `DTO's` project.

## Async and EF Core

- Use `async`/`await` for EF and other I/O operations.
- Use async EF methods such as `ToListAsync`, `FirstOrDefaultAsync`, `AnyAsync`, and `SaveChangesAsync`.
- Do not expose `DbContext` outside the repository project.
- Do not perform N+1 queries or stream tracked entities into the response.
- Return mapped DTOs or projected read models.

## Existing Project Conventions

- `.NET 10` with nullable reference types enabled.
- Projects: `WebApi`, `Services`, `Repositories`, `DTO's`, and `Enitition`.
- `StoreDbContext` owns SQL Server and entity mappings.
- AutoMapper configuration is in `WebApi/MappingProfile.cs`.
- Dependencies flow `WebApi -> Services -> Repositories -> Enitition` and `WebApi -> DTO's`.
- Register scoped implementations in `WebApi/Program.cs`.
- Keep static frontend code in `WebApi/wwwroot`.

## Endpoint Review Checklist

- Is the route resource-oriented and unique?
- Is the HTTP method correct?
- Does the action use the right bind source?
- Is request input represented by a DTO record?
- Is response output represented by a DTO record?
- Are validation and not-found branches explicit?
- Is the success status code correct?
- Is `CreatedAtAction` used for creation where possible?
- Are async and cancellation paths complete?
- Are service and repository interfaces updated?
- Is DI registration present?
- Did the solution build?
- Was the endpoint exercised in Swagger or `WebApi/WebApi.http`?

## Validation Commands

Run from the repository root:

```powershell
dotnet build .\WebApi.slnx
dotnet run --project .\WebApi\WebApi.csproj
```

Then test through Swagger at the development `/swagger` or `/swagger-ui` route, or add HTTP requests to `WebApi/WebApi.http`.
