---
description: QueueFlow ASP.NET Core Backend Feature-Based Coding Rules
globs: ["Features/**/*", "Common/**/*", "Program.cs"]
---

# QueueFlow .NET Backend Rules

- Follow **Feature-Based Architecture** (`Features/<Feature>/`: `Controllers/`, `DTOs/`, `Entities/`, `Configuration/`, `Enums/`, `Services/`, `Validators/`, `Mappings/`, `Extensions/`).
- Keep shared infrastructure in `Common/` (`Data/`, `DependencyInjection/`, `Exceptions/`, `Extensions/`, `Filters/`, `Middleware/`, `Responses/`).
- Always define explicit `.WithMany(...)` navigation properties on EF Core relationships.
- Use `AsNoTracking()` on all read-only queries and `.Select(...)` projections where appropriate.
- Protect concurrent updates with Optimistic Concurrency (`RowVersion` + retry) and concurrent inserts with SQL Server Unique / Filtered Unique Indexes.
- All controllers must be versioned (`[ApiVersion(1.0)]`, `[Route("api/v{version:apiVersion}/...")]`) and documented for Scalar OpenAPI.
- Do not add XML doc comments or `[Description]` attributes to DTO classes.
