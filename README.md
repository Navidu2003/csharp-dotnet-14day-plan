# C# & .NET 14-Day Intensive Study Plan

A focused roadmap from C# fundamentals to a production-minded ASP.NET Core Web API backed by PostgreSQL, EF Core, Clean Architecture, and CQRS.

## Roadmap

| Day | Focus | Status |
| :--- | :--- | :--- |
| 01 | Introduction to C# and .NET, environment setup, and 4 basic exercises | Completed - `Day01_Basics` |
| 02 | Control flow, methods, and menu-driven Student Management console app | Completed - `Day02_StudentManagementConsole` |
| 03 | Object-Oriented Programming (OOP), classes, interfaces, and SOLID basics | Completed - `Day03_StudentManagementOOP` |
| 04 | Collections, exception handling, and LINQ | Completed - `Day04_CollectionsLinqExceptions` |
| 05 | Modern & intermediate C#: generics, records, nullable types, and async/await | Completed - `Day05_ModernCSharpAsync` |
| 06 | ASP.NET Core and Web API fundamentals | Completed - `Day06_AspNetCoreWebApi` |
| 07 | Dependency Injection (DI) and layered application structure | Completed - `Day07_LayeredDiArchitecture` |
| 08 | PostgreSQL and Entity Framework Core (Code-First & migrations) | Completed - `StudentManagementAPI` |
| 09 | Complete CRUD operations with EF Core | Completed - `Day09_StudentManagementCrudGuid` |
| 10 | DTO validation, JWT authentication, and authorization | Completed - `Day10_ValidationJwtAuth` |
| 11 | Production API features: global error handling, logging, pagination, and CORS | Completed - `Day11_StudentManagement` |
| 12 | Clean Architecture, CQRS, and automated testing (xUnit & Moq) | Completed - `Day12_StudentManagementCqrs` |
| 13 | Deployment, Docker, Docker Compose, and GitHub Actions CI/CD | Completed - `Day13_StudentManagementDocker` |
| 14 | Capstone - Task Management Web API integration and review | Completed - Day14_TaskManagementCapstone |

## Projects

- **`Day01_Basics`**: C# fundamentals and 4 starter console exercises.
- **`Day02_StudentManagementConsole`**: Menu-driven console Student Management app with methods and 8 logic exercises.
- **`Day03_StudentManagementOOP`**: Refactored OOP & SOLID Student Management console app with Update Student feature.
- **`Day04_CollectionsLinqExceptions`**: Student Management app using `Dictionary`, `HashSet`, custom exceptions, and LINQ analytics.
- **`Day05_ModernCSharpAsync`**: Async Student Management app using Generic Repository, immutable C# Records, Nullable Reference Types, and `Task.WhenAll`.
- **`Day06_AspNetCoreWebApi`**: RESTful ASP.NET Core Web API with CRUD, query filtering, LINQ analytics, DTO validation, DI lifetimes (`Singleton`/`Scoped`/`Transient`), custom middlewares, and Swagger UI.
- **`Day07_LayeredDiArchitecture`**: Multi-project Clean Layered Web API (`Domain`, `Application`, `Infrastructure`, `Api`) featuring modular DI extensions, `IOptions`, `IServiceScopeFactory` background worker, and .NET 8 Keyed Services.
- **`StudentManagementAPI`**: ASP.NET Core Web API backed by PostgreSQL and Entity Framework Core 8 (Code-First migrations, Fluent API configurations, and 1-to-Many Course–Student relationships).
- **`Day09_StudentManagementCrudGuid`**: Clean Architecture Student Management Web API with `Guid`/`UUID` primary and foreign keys, full CRUD (`PUT`, `PATCH`, `DELETE`), EF Core query filtering, and Global Exception Handling middleware.
- **`Day10_ValidationJwtAuth`**: Clean Architecture Student Management Web API with Data Annotations DTO validation, password hashing, HMAC-SHA256 JWT authentication (`register`/`login`), role-based authorization (`Admin` and `Student`), and Swagger Bearer token support.
- **`Day11_StudentManagement`**: Production-minded 4-layer Clean Architecture Student Management Web API (.NET 10 & PostgreSQL 17) with database-level pagination, `ILIKE` search filtering, sorting, RFC 7807 `ProblemDetails` global exception middleware, `IMemoryCache` with invalidation, fixed-window rate limiting, CORS, `/health` check, and background health monitor worker.
- **`Day12_StudentManagementCqrs`**: Clean Architecture Student Management Web API refactored to the CQRS pattern (`ICommandHandler`/`IQueryHandler`) with isolated command/query handlers and automated unit tests using xUnit and Moq.
- **`Day13_StudentManagementDocker`**: Containerized .NET 10 CQRS Web API and PostgreSQL 17 stack with multi-stage `Dockerfile`, `docker-compose.yml` health checks and persistent volumes, plus automated GitHub Actions CI/CD (build, xUnit/Moq tests, and Docker image verification).
- **`TaskManagementCapstone`**: Upcoming final capstone project.

## Notes

Daily study notes are documented in the `notes/` directory (`day01.md`, `day02.md`, `day03.md`, `day04.md`, `day05.md`, `day06.md`, `day07.md`, `day08.md`, `day09.md`, `day10.md`,`day11.md`,`day12.md`,`day13.md` etc.).




