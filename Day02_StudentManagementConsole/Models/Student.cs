namespace Day02_StudentManagementConsole.Models;

public class Student : Person
{
    private double _marks;

    public double Marks
    {
        get => _marks;
        set
        {
            if (value < 0 || value > 100)
                throw new ArgumentException("Marks must be between 0 and 100.");
            _marks = value;
        }
    }

    public string CourseName { get; set; }

    public Student(int id, string name, double marks, string courseName = "Computer Engineering")
        : base(id, name)
    {
        Marks = marks;
        CourseName = string.IsNullOrWhiteSpace(courseName) ? "Computer Engineering" : courseName.Trim();
    }

    public string GetGrade() => Marks switch
    {
        >= 75 => "A",
        >= 65 => "B",
        >= 50 => "C",
        >= 35 => "S",
        _ => "F"
    };

    public bool IsPassed(double passMark = 50.0) => Marks >= passMark;

    public override string GetSummary()
    {
        string status = IsPassed() ? "PASS" : "FAIL";
        return $"ID: {Id} | Name: {Name} | Course: {CourseName} | Marks: {Marks:F1} | Grade: {GetGrade()} | Status: {status}";
    }
}
