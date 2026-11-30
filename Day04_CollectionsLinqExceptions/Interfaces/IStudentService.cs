using Day04_CollectionsLinqExceptions.Models;

namespace Day04_CollectionsLinqExceptions.Interfaces;

public interface IStudentService
{
    void AddStudent(Student student);
    Student GetStudentById(int id);
    List<Student> GetAllSortedByMarks();
    List<Student> GetTopPerformers(double minMarks);
    List<Student> SearchByName(string keyword);
    Dictionary<string, List<Student>> GroupStudentsByCourse();
    HashSet<string> GetUniqueCourses();
    void UpdateStudentMarks(int id, double newMarks);
    void DeleteStudent(int id);
    (int Total, double Average, double Highest, double Lowest, int Passed, int Failed) GetLinqStatistics();
}
