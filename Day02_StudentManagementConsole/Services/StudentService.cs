using Day02_StudentManagementConsole.Interfaces;
using Day02_StudentManagementConsole.Models;

namespace Day02_StudentManagementConsole.Services;

public class StudentService : IStudentService
{
    private readonly List<Student> _students = new();

    public void AddStudent(Student student)
    {
        if (_students.Any(s => s.Id == student.Id))
            throw new InvalidOperationException($"A student with ID {student.Id} already exists.");

        _students.Add(student);
    }

    public List<Student> GetAllStudents() => _students;

    public Student? GetStudentById(int id) =>
        _students.FirstOrDefault(s => s.Id == id);

    public List<Student> SearchStudentsByName(string name) =>
        _students.Where(s => s.Name.Contains(name.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

    public bool UpdateStudent(int id, string? newName, double? newMarks, string? newCourse)
    {
        var student = GetStudentById(id);
        if (student == null) return false;

        if (!string.IsNullOrWhiteSpace(newName))
            student.Name = newName.Trim();

        if (newMarks.HasValue)
            student.Marks = newMarks.Value;

        if (!string.IsNullOrWhiteSpace(newCourse))
            student.CourseName = newCourse.Trim();

        return true;
    }

    public (int Total, double Average, int Passed, int Failed) GetStatistics()
    {
        if (_students.Count == 0) return (0, 0, 0, 0);

        double avg = _students.Average(s => s.Marks);
        int passed = _students.Count(s => s.IsPassed());
        int failed = _students.Count - passed;

        return (_students.Count, avg, passed, failed);
    }
}
