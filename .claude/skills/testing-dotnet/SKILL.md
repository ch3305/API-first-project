---
name: testing-dotnet
description: Add and maintain focused .NET 10 tests for this store project. Use for unit, integration, controller/API, repository, service, mapping, validation, DTO, mock, EF Core test database, and test project work.
---

# Testing .NET Projects

Use this skill for any test added or changed in this solution, including unit, integration, controller/API, repository, service, mapping, validation, and infrastructure tests.

## Test Strategy

- Use xUnit as the test framework.
- Test public behavior, not private implementation details.
- Keep unit tests isolated from SQL Server and external services.
- Use Moq for interfaces and dependencies whose behavior is not the subject of the test.
- Use EF Core InMemory or SQLite for repository and persistence-focused tests when provider-independent behavior is sufficient.
- Use `WebApplicationFactory<Program>` or the established ASP.NET Core test host for HTTP integration tests.
- Use descriptive test names: `MethodName_Scenario_ExpectedResult`.
- Follow Arrange, Act, Assert and keep each test focused on one behavior.
- Cover successful behavior and meaningful failure branches: null, not-found, invalid input, conflict, unauthorized, and unexpected dependency failures where applicable.

## Controller and API Tests

- Mock service interfaces for controller unit tests.
- Assert HTTP status codes and response types, not controller implementation details.
- Verify `201 Created`, `204 NoContent`, `400 BadRequest`, `401 Unauthorized`, `404 NotFound`, and `409 Conflict` where those branches apply.
- Test route binding and validation separately or through the API test host.
- Exercise real HTTP requests for integration tests when routing, model binding, filters, JSON, or middleware are part of the behavior.
- Never make integration tests depend on developer-local SQL Server state.

## Mapping and DTO Tests

- Test mapping with a real `MapperConfiguration` when mapping behavior is the subject.
- Reference `MappingProfile.cs` for entity/DTO mappings.
- Verify record values and nested mappings, including null handling.
- Test DTO validation data annotations when request validation is public behavior.
- Do not hide mapping defects by mocking `IMapper` unless the service's mapping result is not under test.

## Validation and Password Tests

- Test required fields, ranges, whitespace, and malformed values at the layer that owns validation.
- Test service password behavior only with deterministic inputs and a stable implementation.
- Keep password hashing, strength, and login rules in service tests rather than duplicating them across controller tests.

## Repository Tests

- Create a fresh `StoreDbContext` with a unique InMemory database name for every test.
- Seed only the entities needed by the test.
- Verify filtering, null/not-found results, updates, deletes, and persistence.
- Verify order totals and `DateOnly` behavior in `OrderRepository` tests.
- Do not mock `DbSet` or `DbContext` for repository tests.
- Confirm database state after update and delete operations.

## Service Tests

- Mock repository interfaces and `IMapper` where mapping is the behavior under test.
- Prefer a real `MapperConfiguration` with `MappingProfile` for mapping tests.
- Verify the service delegates to the repository with the expected input.
- Verify null/not-found behavior is converted consistently.
- Do not test implementation details such as private field names.
- Test password behavior only when the external zxcvbn implementation is stable and the scenario is deterministic.

## Project Setup

- Place tests in a `Tests` project at the repository root unless an existing test layout requires otherwise.
- Reference only the projects needed for the test type.
- Add xUnit, `Microsoft.NET.Test.Sdk`, `xunit.runner.visualstudio`, Moq, and EF Core InMemory or SQLite packages only when needed.
- Add `Microsoft.AspNetCore.Mvc.Testing` for ASP.NET Core integration tests.
- Add coverlet only when coverage is explicitly required.
- Add the test project to `WebApi.slnx`.
- Keep test package versions compatible with .NET 10 and existing project package conventions.
- Use a fresh database or test host per test fixture or test class where isolation requires it.

## Validation

Run from the repository root:

```powershell
dotnet restore .\WebApi.slnx
dotnet build .\WebApi.slnx
dotnet test .\WebApi.slnx --no-build
```

For a narrow test run:

```powershell
dotnet test Tests\Tests.csproj --filter FullyQualifiedName~Product
```

## Test Review Checklist

- Does the test target public behavior rather than private implementation?
- Is the test isolated and repeatable?
- Is the database or external dependency isolated by test scope?
- Does every test have one clear expectation?
- Are happy paths and meaningful failure paths covered?
- Are service and repository tests independent of local SQL Server?
- Are controller/API tests checking the correct HTTP contract?
- Are real mappings used for mapping tests where mapping is the behavior under test?
- Are cancellation tokens propagated if async contracts expose them?
- Did `dotnet test` pass without an external database or secret configuration?
