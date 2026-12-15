# CLAUDE.md

## Project Overview

This is a .NET 10 ASP.NET Core Web API layered project for a store. It uses SQL Server through Entity Framework Core, repository and service abstractions, DTO records, and AutoMapper. The Web API also serves a small static HTML/JavaScript frontend from `WebApi/wwwroot`.

The solution is `WebApi.slnx` and contains these projects:

- `WebApi/`: ASP.NET Core API host, controllers, mapping profile, static files, startup configuration
- `Services/`: application/business services and service interfaces
- `Repositories/`: repository implementations, repository interfaces, and `StoreDbContext`
- `DTO's/`: request and response DTO records
- `Enitition/`: entity classes

## Build and Run

From the repository root:

```powershell
dotnet restore .\WebApi.slnx
dotnet build .\WebApi.slnx
dotnet run --project .\WebApi\WebApi.csproj
```

For the development database connection, configure the `home` connection string in `WebApi/appsettings.Development.json` or user secrets. Do not commit credentials or local connection details.

The SQL setup scripts are at the repository root:

- `add-the-tables.sql`: create or seed database objects
- `delete the tables.sql`: remove database objects

## Architecture

Keep dependencies flowing inward in this order:

```text
WebApi -> Services -> Repositories -> Enitition
WebApi -> DTO's
Services -> DTO's and Enitition
Repositories -> Enitition
```

- Controllers handle HTTP concerns and delegate work to service interfaces.
- Services contain business logic and password/validation behavior.
- Repositories encapsulate Entity Framework data access.
- Entities represent persistence models.
- DTO records define API input/output contracts.
- `MappingProfile.cs` is the AutoMapper configuration for entity/DTO conversions.

Register dependencies in `WebApi/Program.cs` with the existing scoped service/repository pattern.

## Coding Conventions

- Target .NET 10 with nullable reference types enabled in the Web API project.
- Use C# interfaces for service and repository boundaries.
- Keep controllers thin and use dependency injection.
- Preserve existing record-based DTO patterns for API contracts.
- Use `async`/`await` for asynchronous database work.
- Use cancellation tokens for repository/service operations when extending existing APIs.
- Keep EF Core entity mappings in `StoreDbContext.OnModelCreating` or add them consistently nearby.
- Add or update the corresponding interface when changing a service or repository public contract.
- Keep static frontend code in `WebApi/wwwroot` and server endpoints in `WebApi/Controllers`.

## API Configuration

`WebApi/Program.cs` currently configures:

- MVC controllers
- SQL Server via `StoreDbContext`
- AutoMapper
- Dependency injection for repositories and services
- OpenAPI and Swagger UI in Development
- Strict JSON number handling
- Static files
- HTTPS redirection and authorization middleware

## Database

SQL Server is the configured database provider. The main DbContext is `Repositories/StoreDbContext.cs`. It exposes `Categories`, `Orders`, `OrderItems`, `Products`, and `Users`.

Entity property and table mappings are explicit. When changing entity properties or database schema, keep the entity, DbContext mapping, SQL scripts, and DTO/API contracts synchronized.

## Frontend

The static frontend lives in `WebApi/wwwroot`:

- `Index.js` and `home.html`
- `Update.js` and `Update.html`

Serve it through ASP.NET Core static-file middleware. Keep API URL assumptions consistent with the controller route templates.

## Skills

- Use `.claude/skills/good-api-endpoints/SKILL.md` when designing, implementing, or reviewing API endpoints.
- Use `.claude/skills/testing-dotnet/SKILL.md` when adding or maintaining repository, service, or xUnit tests.

## Rules

- Follow `.claude/rules/clean-code.md` for every code change.

## DAB MCP Read Access

- Use Data API Builder (DAB) MCP for database read workflows that need the store schema and data.
- The DAB configuration is in `dab-config.json` and the VS Code MCP endpoint is in `.vscode/mcp.json`.
- Keep DAB read-only: expose only `Categories` and `Products`, and grant `read` actions only.
- Never enable MCP, REST, or GraphQL writes for `Users`, `Orders`, or `OrderItem` entities.
- Supply the SQL connection through the `MSSQL_CONNECTION_STRING` environment variable. Never commit credentials.
- Before using DAB MCP, start DAB on `http://localhost:5000` and verify only the intended read tools are enabled.

## Validation

After code changes, run the relevant focused build or test command first:

```powershell
dotnet build .\WebApi.slnx
```

For controller or service changes, start the API and verify the affected endpoint through Swagger or `WebApi/WebApi.http`.
