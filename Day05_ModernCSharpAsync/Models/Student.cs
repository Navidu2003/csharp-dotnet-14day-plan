// ============================================================================
// 2. DOMAIN MODEL, NULLABILITY & PATTERN MATCHING (Models/Student.cs)
// Concepts: Nullable Reference Type (string? Email) & switch expression
// ============================================================================
namespace Day05_ModernCSharpAsync.Models;

public class Student
{
    private double _marks;

    public int Id { get; }
    public string Name { get; set; }
    public string CourseName { get; set; }
    public string? Email { get; set; }

    public double Marks
    {
        get => _marks;
        set
        {
            if (value < 0 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(Marks), "Marks must be between 0 and 100.");
            _marks = value;
        }
    }

    public Student(int id, string name, double marks, string courseName = "Computer Engineering", string? email = null)
    {
        if (id <= 0) throw new ArgumentException("Student ID must be greater than zero.");
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Student name cannot be empty.");

        Id = id;
        Name = name.Trim();
        Marks = marks;
        CourseName = string.IsNullOrWhiteSpace(courseName) ? "Computer Engineering" : courseName.Trim();
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
    }

    public string GetGrade() => Marks switch
    {
        >= 75 => "A",
        >= 65 => "B",
        >= 55 => "C",
        >= 40 => "S",
        _ => "F"
    };

    public bool IsPassed() => Marks >= 40;
}
