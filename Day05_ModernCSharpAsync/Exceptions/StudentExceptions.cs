// ============================================================================
// 1. CUSTOM EXCEPTIONS (Exceptions/StudentExceptions.cs)
// Purpose: Handle domain-specific errors cleanly without crashing the app
// ============================================================================
namespace Day05_ModernCSharpAsync.Exceptions;

public class StudentNotFoundException : Exception
{
    public StudentNotFoundException(int id)
        : base($"Student with ID {id} was not found.") { }
}

public class DuplicateStudentException : Exception
{
    public DuplicateStudentException(int id)
        : base($"A student with ID {id} already exists.") { }
}
