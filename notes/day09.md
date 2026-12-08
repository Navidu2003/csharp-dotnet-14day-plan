# Day 09 — Full CRUD Operations, EF Core Filtering, Guid Keys & Global Exception Handling

**Project Folder:** `Day09_StudentManagementCrudGuid/`

## What Was Built
1. **Full CRUD Endpoints (`CoursesController` & `StudentsController`):**
   - `GET`, `GET {id:guid}`, `POST`, `PUT {id:guid}`, `PATCH {id:guid}/marks`, `DELETE {id:guid}`.
2. **Globally Unique Identifiers (`Guid`):**
   - Migrated `Course.Id`, `Student.Id`, and `Student.CourseId` from `int` to `Guid` mapped to PostgreSQL native `uuid` columns (`InitialGuidSchema`).
3. **EF Core Query Filtering (`EfStudentRepository`):**
   - Server-side `IQueryable<Student>` filtering by `courseId` and `passedOnly` with `.AsNoTracking()` for read queries and change tracking (`trackChanges: true`) for writes.
4. **Global Exception Handling (`GlobalExceptionMiddleware`):**
   - Standardized RFC 7807 `ProblemDetails` JSON responses mapping `DomainException` (`400`), `KeyNotFoundException` (`404`), `InvalidOperationException` (`409`), and PostgreSQL SQL errors `23503` (Foreign Key `Restrict`) and `23505` (Unique Constraint) to `409 Conflict`.
