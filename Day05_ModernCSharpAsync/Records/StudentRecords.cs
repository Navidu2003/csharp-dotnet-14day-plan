// ============================================================================
// 4. IMMUTABLE C# RECORDS & GENERIC RECORD WRAPPER (Records/StudentRecords.cs)
// Concepts: Positional records, value equality, read-only DTOs, OperationResult<T>
// ============================================================================
namespace Day05_ModernCSharpAsync.Records;

public record StudentDto(
    int Id,
    string Name,
    string CourseName,
    double Marks,
    string Grade,
    bool IsPassed,
    string ContactEmail
);

public record CourseAnalyticsRecord(
    string CourseName,
    int StudentCount,
    double AverageMarks,
    double HighestMarks
);

public record OperationResult<T>(
    bool Success,
    string Message,
    T? Data = default
);
