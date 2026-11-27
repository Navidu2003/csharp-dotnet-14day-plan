using Day03_StudentManagementOOP.Models;

namespace Day03_StudentManagementOOP.Interfaces;

public interface IStudentService
{
    void AddStudent(Student student);
    List<Student> GetAllStudents();
    Student? GetStudentById(int id);
    List<Student> SearchStudentsByName(string name);
    bool UpdateStudent(int id, string? newName, double? newMarks, string? newCourse);
    (int Total, double Average, int Passed, int Failed) GetStatistics();
}
