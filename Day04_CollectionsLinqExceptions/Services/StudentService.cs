using Day04_CollectionsLinqExceptions.Exceptions;
using Day04_CollectionsLinqExceptions.Interfaces;
using Day04_CollectionsLinqExceptions.Models;

namespace Day04_CollectionsLinqExceptions.Services;

public class StudentService : IStudentService
{
    private readonly Dictionary<int, Student> _studentMap = new();
    private readonly HashSet<string> _courses = new(StringComparer.OrdinalIgnoreCase);

    public void AddStudent(Student student)
    {
        if (_studentMap.ContainsKey(student.Id))
            throw new DuplicateStudentException(student.Id);

        _studentMap[student.Id] = student;
        _courses.Add(student.CourseName);
    }

    public Student GetStudentById(int id)
    {
        if (!_studentMap.TryGetValue(id, out var student))
            throw new StudentNotFoundException(id);

        return student;
    }

    public List<Student> GetAllSortedByMarks() =>
        _studentMap.Values
            .OrderByDescending(s => s.Marks)
            .ThenBy(s => s.Name)
            .ToList();

    public List<Student> GetTopPerformers(double minMarks) =>
        _studentMap.Values
            .Where(s => s.Marks >= minMarks)
            .OrderByDescending(s => s.Marks)
            .ToList();

    public List<Student> SearchByName(string keyword) =>
        _studentMap.Values
            .Where(s => s.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .OrderBy(s => s.Name)
            .ToList();

    public Dictionary<string, List<Student>> GroupStudentsByCourse() =>
        _studentMap.Values
            .GroupBy(s => s.CourseName)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(s => s.Marks).ToList());

    public HashSet<string> GetUniqueCourses() => new(_courses, StringComparer.OrdinalIgnoreCase);

    public void UpdateStudentMarks(int id, double newMarks)
    {
        var student = GetStudentById(id);
        student.Marks = newMarks;
    }

    public void DeleteStudent(int id)
    {
        if (!_studentMap.Remove(id))
            throw new StudentNotFoundException(id);

        _courses.Clear();
        foreach (var s in _studentMap.Values)
            _courses.Add(s.CourseName);
    }

    public (int Total, double Average, double Highest, double Lowest, int Passed, int Failed) GetLinqStatistics()
    {
        if (_studentMap.Count == 0)
            return (0, 0, 0, 0, 0, 0);

        var values = _studentMap.Values;
        int total = values.Count;
        double avg = values.Average(s => s.Marks);
        double max = values.Max(s => s.Marks);
        double min = values.Min(s => s.Marks);
        int passed = values.Count(s => s.IsPassed());
        int failed = total - passed;

        return (total, avg, max, min, passed, failed);
    }
}
