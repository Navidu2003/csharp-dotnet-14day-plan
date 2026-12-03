using Day07.Domain.Exceptions;

namespace Day07.Domain.Entities;

public class Student
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string CourseName { get; private set; } = string.Empty;
    public double Marks { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public DateTime UpdatedAtUtc { get; private set; }

    public Student(int id, string name, string courseName, double marks, string email)
    {
        if (id <= 0) throw new DomainException("Student ID must be a positive integer.");
        UpdateDetails(name, courseName, marks, email);
        Id = id;
    }

    public void UpdateDetails(string name, string courseName, double marks, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Student name cannot be empty.");
        if (marks < 0 || marks > 100)
            throw new DomainException("Marks must be between 0 and 100.");

        Name = name.Trim();
        CourseName = courseName.Trim();
        Marks = marks;
        Email = email.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateMarks(double newMarks)
    {
        if (newMarks < 0 || newMarks > 100)
            throw new DomainException("Marks must be between 0 and 100.");

        Marks = newMarks;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public string GetGrade(double passMark = 40.0) => Marks switch
    {
        >= 75 => "A",
        >= 65 => "B",
        >= 55 => "C",
        _ when Marks >= passMark => "S",
        _ => "F"
    };

    public bool IsPassed(double passMark = 40.0) => Marks >= passMark;
}
