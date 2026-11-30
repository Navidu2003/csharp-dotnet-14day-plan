namespace Day04_CollectionsLinqExceptions.Models;

public class Student
{
    private double _marks;

    public int Id { get; }
    public string Name { get; set; }
    public string CourseName { get; set; }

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

    public Student(int id, string name, double marks, string courseName = "Computer Engineering")
    {
        if (id <= 0) throw new ArgumentException("Student ID must be greater than zero.");
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Student name cannot be empty.");

        Id = id;
        Name = name.Trim();
        Marks = marks;
        CourseName = string.IsNullOrWhiteSpace(courseName) ? "Computer Engineering" : courseName.Trim();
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

    public override string ToString()
    {
        string status = IsPassed() ? "PASS" : "FAIL";
        return $"ID: {Id} | Name: {Name} | Course: {CourseName} | Marks: {Marks:F1} | Grade: {GetGrade()} | Status: {status}";
    }
}
