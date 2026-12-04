# Day 08 — PostgreSQL & Entity Framework Core (Code-First & Migrations)

## Key Concepts Covered
- **Code-First Database Modeling:** Designed `Course` and `Student` domain entities with a 1-to-Many relationship (`Course` -> `Students`).
- **Fluent API (`IEntityTypeConfiguration<T>`):** Configured PostgreSQL table mappings (`courses`, `students`), column constraints (`HasMaxLength`), unique indexes (`Code`, `Email`), and foreign key delete behavior (`DeleteBehavior.Restrict`).
- **EF Core 8 & Npgsql Integration:** Configured `AppDbContext` with `UseNpgsql` and injected repository implementations (`EfCourseRepository`, `EfStudentRepository`) using `AsNoTracking()` and eager loading (`.Include()`).
- **EF Core CLI Migrations:** Generated the `InitialCreate` migration and applied it to PostgreSQL (`student_management_db`) using `dotnet ef migrations add` and `dotnet ef database update`.
