using StudentManagement.Domain.Exceptions;

namespace StudentManagement.Domain.Entities;

public class Course
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public int Credits { get; private set; }
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

    private readonly List<Student> _students = new();
    public IReadOnlyCollection<Student> Students => _students.AsReadOnly();

    private Course() { }

    public Course(string code, string name, int credits)
    {
        Id = Guid.NewGuid();
        UpdateDetails(code, name, credits);
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateDetails(string code, string name, int credits)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("Course code cannot be empty.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Course name cannot be empty.");
        if (credits < 1 || credits > 10)
            throw new DomainException("Credits must be between 1 and 10.");

        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        Credits = credits;
    }
}
