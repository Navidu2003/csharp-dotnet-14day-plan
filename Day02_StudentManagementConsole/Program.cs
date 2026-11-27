using Day02_StudentManagementConsole.Interfaces;
using Day02_StudentManagementConsole.Models;
using Day02_StudentManagementConsole.Services;

IStudentService studentService = new StudentService();
bool isRunning = true;

do
{
    ShowMenu();
    Console.Write("Select an option (1-7): ");
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            HandleAddStudent();
            break;
        case "2":
            HandleListStudents();
            break;
        case "3":
            HandleSearchStudent();
            break;
        case "4":
            HandleUpdateStudent();
            break;
        case "5":
            HandleStatistics();
            break;
        case "6":
            RunLogicExercises();
            break;
        case "7":
            isRunning = false;
            Console.WriteLine("Exiting Student Management System. Goodbye!");
            break;
        default:
            Console.WriteLine("Invalid option! Please enter a number between 1 and 7.\n");
            break;
    }
} while (isRunning);

void ShowMenu()
{
    Console.WriteLine("\n====================================================");
    Console.WriteLine("   STUDENT MANAGEMENT SYSTEM (DAY 03 - OOP EDITION) ");
    Console.WriteLine("====================================================");
    Console.WriteLine("1. Add New Student");
    Console.WriteLine("2. List All Students");
    Console.WriteLine("3. Search Student by Name");
    Console.WriteLine("4. Update Student Details (New)");
    Console.WriteLine("5. Calculate Class Average & Pass/Fail Report");
    Console.WriteLine("6. Run Logic Exercises (8 Exercises)");
    Console.WriteLine("7. Exit");
    Console.WriteLine("----------------------------------------------------");
}

void HandleAddStudent()
{
    try
    {
        Console.Write("\nEnter Student ID (number): ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID! Must be a number.");
            return;
        }

        Console.Write("Enter Student Name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter Course (leave blank for Computer Engineering): ");
        string course = Console.ReadLine() ?? "";

        Console.Write("Enter Student Marks (0 - 100): ");
        if (!double.TryParse(Console.ReadLine(), out double marks))
        {
            Console.WriteLine("Invalid marks! Must be a number.");
            return;
        }

        var student = new Student(id, name, marks, course);
        studentService.AddStudent(student);
        Console.WriteLine($"Student '{student.Name}' added successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

void HandleListStudents()
{
    Console.WriteLine("\n--- Enrolled Students ---");
    var students = studentService.GetAllStudents();
    if (students.Count == 0)
    {
        Console.WriteLine("No students found in the system.");
        return;
    }

    foreach (var student in students)
    {
        Console.WriteLine(student.GetSummary());
    }
}

void HandleSearchStudent()
{
    Console.Write("\nEnter name to search: ");
    string? query = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(query)) return;

    var matches = studentService.SearchStudentsByName(query);
    if (matches.Count == 0)
    {
        Console.WriteLine($"No student matched '{query}'.");
        return;
    }

    foreach (var student in matches)
    {
        Console.WriteLine($"Found -> {student.GetSummary()}");
    }
}

void HandleUpdateStudent()
{
    Console.Write("\nEnter Student ID to update: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID! Must be a number.");
        return;
    }

    var existing = studentService.GetStudentById(id);
    if (existing == null)
    {
        Console.WriteLine($"No student found with ID {id}.");
        return;
    }

    Console.WriteLine($"Current Details -> {existing.GetSummary()}");
    Console.WriteLine("(Press Enter to keep existing value)");

    try
    {
        Console.Write($"New Name [{existing.Name}]: ");
        string? newName = Console.ReadLine();

        Console.Write($"New Course [{existing.CourseName}]: ");
        string? newCourse = Console.ReadLine();

        Console.Write($"New Marks [{existing.Marks}]: ");
        string? marksInput = Console.ReadLine();
        double? newMarks = null;

        if (!string.IsNullOrWhiteSpace(marksInput))
        {
            if (!double.TryParse(marksInput, out double parsedMarks))
            {
                Console.WriteLine("Invalid marks format! Update cancelled.");
                return;
            }
            newMarks = parsedMarks;
        }

        bool updated = studentService.UpdateStudent(id, newName, newMarks, newCourse);
        Console.WriteLine(updated ? "Student updated successfully!" : "Failed to update student.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Update Error: {ex.Message}");
    }
}

void HandleStatistics()
{
    Console.WriteLine("\n--- Class Performance Summary ---");
    var stats = studentService.GetStatistics();
    if (stats.Total == 0)
    {
        Console.WriteLine("No data available to calculate statistics.");
        return;
    }

    Console.WriteLine($"Total Students : {stats.Total}");
    Console.WriteLine($"Class Average  : {stats.Average:F2}");
    Console.WriteLine($"Passed (>= 50) : {stats.Passed}");
    Console.WriteLine($"Failed (< 50)  : {stats.Failed}");
}

void RunLogicExercises()
{
    Console.WriteLine("\n=== 8 Logic Exercises ===");
    Console.Write("1. FizzBuzz (1-15): ");
    for (int i = 1; i <= 15; i++)
    {
        string res = (i % 3 == 0, i % 5 == 0) switch
        {
            (true, true) => "FizzBuzz",
            (true, false) => "Fizz",
            (false, true) => "Buzz",
            _ => i.ToString()
        };
        Console.Write($"{res} ");
    }
    Console.WriteLine();
    Console.WriteLine($"2. Factorial of 5: {CalculateFactorial(5)}");
    Console.WriteLine($"3. Is 17 Prime?: {IsPrime(17)}");
    Console.WriteLine($"4. Reverse of 'Navidu': {ReverseString("Navidu")}");
    Console.WriteLine($"5. Is 'level' Palindrome?: {IsPalindrome("level")}");
    Console.WriteLine($"6. Sum of digits (1234): {SumOfDigits(1234)}");
    Console.Write("7. Fibonacci (7 terms): ");
    PrintFibonacci(7);
    Console.Write("8. Multiplication Table of 5: ");
    for (int i = 1; i <= 5; i++) Console.Write($"{5 * i} ");
    Console.WriteLine();
}

int CalculateFactorial(int n)
{
    int result = 1;
    for (int i = 2; i <= n; i++) result *= i;
    return result;
}

bool IsPrime(int n)
{
    if (n <= 1) return false;
    for (int i = 2; i <= Math.Sqrt(n); i++)
        if (n % i == 0) return false;
    return true;
}

string ReverseString(string text)
{
    char[] chars = text.ToCharArray();
    Array.Reverse(chars);
    return new string(chars);
}

bool IsPalindrome(string text) =>
    text.Equals(ReverseString(text), StringComparison.OrdinalIgnoreCase);

int SumOfDigits(int num)
{
    int sum = 0;
    while (num > 0) { sum += num % 10; num /= 10; }
    return sum;
}

void PrintFibonacci(int count)
{
    int a = 0, b = 1;
    for (int i = 0; i < count; i++) { Console.Write($"{a} "); int next = a + b; a = b; b = next; }
    Console.WriteLine();
}
