using StudentManagement.Domain.Exceptions;

namespace StudentManagement.Domain.Entities;

public class Course
{
    public int Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public int Credits { get; private set; }

    // Navigation Property (1 Course -> Many Students)
    public ICollection<Student> Students { get; private set; } = new List<Student>();

    private Course() { } // EF Core සඳහා අවශ්‍යයි

    public Course(string code, string name, int credits)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("Course code is required.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Course name is required.");
        if (credits <= 0 || credits > 10)
            throw new DomainException("Credits must be between 1 and 10.");

        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        Credits = credits;
    }
}
