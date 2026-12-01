namespace Day05_ModernCSharpAsync.Records;

// Immutable Positional Record for read-only student presentation
public record StudentDto(
    int Id,
    string Name,
    string CourseName,
    double Marks,
    string Grade,
    bool IsPassed,
    string ContactEmail
);

// Immutable Record for LINQ + Async Course Summary
public record CourseAnalyticsRecord(
    string CourseName,
    int StudentCount,
    double AverageMarks,
    double HighestMarks
);

// Generic Immutable Record wrapping async operation results
public record OperationResult<T>(
    bool Success,
    string Message,
    T? Data = default
);
