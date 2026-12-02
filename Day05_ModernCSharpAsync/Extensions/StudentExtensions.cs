// ============================================================================
// 3. EXTENSION METHODS (Extensions/StudentExtensions.cs)
// Concepts: static class + 'this' keyword to extend existing types
// ============================================================================
using Day05_ModernCSharpAsync.Models;

namespace Day05_ModernCSharpAsync.Extensions;

public static class StudentExtensions
{
    public static IEnumerable<Student> OnlyPassed(this IEnumerable<Student> students)
        => students.Where(s => s.IsPassed());

    public static string ToDisplayName(this string? text)
        => string.IsNullOrWhiteSpace(text) ? "N/A (No email provided)" : text.Trim();
}
