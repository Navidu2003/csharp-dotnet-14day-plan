using StudentManagement.Domain.Exceptions;

namespace StudentManagement.Domain.Entities;

public class Student
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public double Marks { get; private set; }
    public Guid CourseId { get; private set; }
    public Course? Course { get; private set; }
    public DateTime EnrolledAtUtc { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; private set; } = DateTime.UtcNow;

    private Student() { }

    public Student(string name, string email, double marks, Guid courseId)
    {
        Id = Guid.NewGuid();
        EnrolledAtUtc = DateTime.UtcNow;
        UpdateDetails(name, email, marks, courseId);
    }

    public void UpdateDetails(string name, string email, double marks, Guid courseId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Student name cannot be empty.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainException("A valid student email is required.");
        if (marks < 0 || marks > 100)
            throw new DomainException("Marks must be between 0 and 100.");
        if (courseId == Guid.Empty)
            throw new DomainException("A valid CourseId is required.");

        Name = name.Trim();
        Email = email.Trim().ToLowerInvariant();
        Marks = marks;
        CourseId = courseId;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateMarks(double marks)
    {
        if (marks < 0 || marks > 100)
            throw new DomainException("Marks must be between 0 and 100.");

        Marks = marks;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public string GetGrade() => Marks switch
    {
        >= 75 => "A",
        >= 65 => "B",
        >= 55 => "C",
        >= 40 => "S",
        _ => "F"
    };

    public bool IsPassed(double passMark) => Marks >= passMark;
}
