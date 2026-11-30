using Day04_CollectionsLinqExceptions.Exceptions;
using Day04_CollectionsLinqExceptions.Interfaces;
using Day04_CollectionsLinqExceptions.Models;
using Day04_CollectionsLinqExceptions.Services;

IStudentService studentService = new StudentService();
SeedInitialData(studentService);

bool running = true;
while (running)
{
    Console.WriteLine("\n=== Student Management System (Day 04: Collections, Exceptions & LINQ) ===");
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. View All Students (Sorted by Marks - LINQ)");
    Console.WriteLine("3. Find Student by ID (Dictionary Lookup)");
    Console.WriteLine("4. Filter Top Performers (LINQ Where)");
    Console.WriteLine("5. Group Students by Course (LINQ GroupBy & HashSet)");
    Console.WriteLine("6. Update Student Marks");
    Console.WriteLine("7. Delete Student");
    Console.WriteLine("8. LINQ Analytics Report (Avg, Max, Min, Pass/Fail)");
    Console.WriteLine("9. Exit");
    Console.Write("Select an option (1-9): ");

    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                Console.Write("Enter ID: ");
                int id = int.Parse(Console.ReadLine() ?? "");
                Console.Write("Enter Name: ");
                string name = Console.ReadLine() ?? "";
                Console.Write("Enter Course (default: Computer Engineering): ");
                string course = Console.ReadLine() ?? "";
                Console.Write("Enter Marks (0-100): ");
                double marks = double.Parse(Console.ReadLine() ?? "");

                studentService.AddStudent(new Student(id, name, marks, course));
                Console.WriteLine("Student added successfully.");
                break;

            case "2":
                var sorted = studentService.GetAllSortedByMarks();
                Console.WriteLine($"\n--- All Students ({sorted.Count}) ---");
                sorted.ForEach(s => Console.WriteLine(s));
                break;

            case "3":
                Console.Write("Enter Student ID: ");
                int searchId = int.Parse(Console.ReadLine() ?? "");
                var found = studentService.GetStudentById(searchId);
                Console.WriteLine(found);
                break;

            case "4":
                Console.Write("Enter minimum marks threshold (e.g. 75): ");
                double threshold = double.Parse(Console.ReadLine() ?? "");
                var top = studentService.GetTopPerformers(threshold);
                Console.WriteLine($"\n--- Students with Marks >= {threshold} ({top.Count}) ---");
                top.ForEach(s => Console.WriteLine(s));
                break;

            case "5":
                var courses = studentService.GetUniqueCourses();
                Console.WriteLine($"\nUnique Courses ({courses.Count}): {string.Join(", ", courses)}");
                var grouped = studentService.GroupStudentsByCourse();
                foreach (var group in grouped)
                {
                    Console.WriteLine($"\nCourse: {group.Key} ({group.Value.Count} students)");
                    group.Value.ForEach(s => Console.WriteLine($"  - {s}"));
                }
                break;

            case "6":
                Console.Write("Enter Student ID to update: ");
                int updateId = int.Parse(Console.ReadLine() ?? "");
                Console.Write("Enter New Marks (0-100): ");
                double newMarks = double.Parse(Console.ReadLine() ?? "");
                studentService.UpdateStudentMarks(updateId, newMarks);
                Console.WriteLine("Marks updated successfully.");
                break;

            case "7":
                Console.Write("Enter Student ID to delete: ");
                int deleteId = int.Parse(Console.ReadLine() ?? "");
                studentService.DeleteStudent(deleteId);
                Console.WriteLine("Student removed successfully.");
                break;

            case "8":
                var stats = studentService.GetLinqStatistics();
                Console.WriteLine("\n--- LINQ Analytics Summary ---");
                Console.WriteLine($"Total: {stats.Total} | Average: {stats.Average:F2} | Highest: {stats.Highest:F1} | Lowest: {stats.Lowest:F1}");
                Console.WriteLine($"Passed: {stats.Passed} | Failed: {stats.Failed}");
                break;

            case "9":
                running = false;
                break;

            default:
                Console.WriteLine("Invalid option. Please choose 1-9.");
                break;
        }
    }
    catch (FormatException)
    {
        Console.WriteLine("[Input Error] Please enter a valid numeric value.");
    }
    catch (DuplicateStudentException ex)
    {
        Console.WriteLine($"[Duplicate Error] {ex.Message}");
    }
    catch (StudentNotFoundException ex)
    {
        Console.WriteLine($"[Not Found] {ex.Message}");
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine($"[Validation Error] {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"[Validation Error] {ex.Message}");
    }
    finally
    {
    }
}

static void SeedInitialData(IStudentService service)
{
    service.AddStudent(new Student(101, "Navidu", 88, "Computer Engineering"));
    service.AddStudent(new Student(102, "Kamal", 76, "Software Engineering"));
    service.AddStudent(new Student(103, "Nimal", 38, "Computer Engineering"));
    service.AddStudent(new Student(104, "Kasuni", 92, "Data Science"));
}
