namespace Day06_AspNetCoreWebApi.Models;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CourseName { get; set; } = "Computer Engineering";
    public double Marks { get; set; }
    public string? Email { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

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
