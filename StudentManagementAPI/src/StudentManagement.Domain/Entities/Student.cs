using StudentManagement.Domain.Exceptions;

namespace StudentManagement.Domain.Entities;

public class Student
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public double Marks { get; private set; }
    public DateTime EnrolledAtUtc { get; private set; }

    // Foreign Key & Navigation Property
    public int CourseId { get; private set; }
    public Course? Course { get; private set; }

    private Student() { } // EF Core සඳහා අවශ්‍යයි

    public Student(string name, string email, double marks, int courseId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Student name cannot be empty.");
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email cannot be empty.");
        if (marks < 0 || marks > 100)
            throw new DomainException("Marks must be between 0 and 100.");
        if (courseId <= 0)
            throw new DomainException("Valid CourseId is required.");

        Name = name.Trim();
        Email = email.Trim().ToLowerInvariant();
        Marks = marks;
        CourseId = courseId;
        EnrolledAtUtc = DateTime.UtcNow;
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
