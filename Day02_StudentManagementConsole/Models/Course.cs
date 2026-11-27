namespace Day02_StudentManagementConsole.Models;

public class Course
{
    public string Code { get; set; }
    public string Title { get; set; }
    public int Credits { get; set; }

    public Course(string code, string title, int credits)
    {
        Code = code;
        Title = title;
        Credits = credits;
    }
}
