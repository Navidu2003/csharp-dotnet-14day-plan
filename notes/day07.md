# Day 07 — Dependency Injection (DI) & Layered Application Structure

## Key Concepts Covered
- **Multi-Project Clean Layered Architecture:** Separated solution (`Day07_LayeredDiArchitecture`) into `Day07.Domain`, `Day07.Application`, `Day07.Infrastructure`, and `Day07.Api` with strict compile-time dependency rules.
- **Modular DI Extension Methods:** Encapsulated service registrations in `AddApplication()` and `AddInfrastructure()` extension methods to keep `Program.cs` clean.
- **Options Pattern (`IOptions<T>`):** Bound `AcademicSettings` (`InstitutionName`, `PassMark`) from `appsettings.json` into strongly typed configuration classes.
- **Captive Dependency Prevention (`IServiceScopeFactory`):** Safely resolved the scoped `IStudentService` inside the singleton `StudentHealthMonitorWorker` background service using `CreateScope()`.
- **Keyed Services (`.NET 8+`):** Registered multiple `INotificationService` implementations (`"email"` and `"sms"`) via `AddKeyedScoped` and resolved them dynamically at runtime.
