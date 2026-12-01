using Day05_ModernCSharpAsync.Exceptions;
using Day05_ModernCSharpAsync.Interfaces;
using Day05_ModernCSharpAsync.Models;
using Day05_ModernCSharpAsync.Records;
using Day05_ModernCSharpAsync.Repositories;
using Day05_ModernCSharpAsync.Services;

IRepository<int, Student> repository = new InMemoryRepository<int, Student>();
IStudentAsyncService studentService = new StudentAsyncService(repository);

await SeedAsync(studentService);

bool running = true;
while (running)
{
    Console.WriteLine("\n=== Student Management System (Day 05: Generics, Records, Nullability & Async/Await) ===");
    Console.WriteLine("1. Register Student (Async)");
    Console.WriteLine("2. View All Student DTO Records (Async)");
    Console.WriteLine("3. Find Student by ID (Nullable Lookup + Record 'with' Demo)");
    Console.WriteLine("4. Update Student Marks (Async)");
    Console.WriteLine("5. Remove Student (Async)");
    Console.WriteLine("6. Parallel Course Analytics Report (Task.WhenAll)");
    Console.WriteLine("7. Exit");
    Console.Write("Select an option (1-7): ");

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
                Console.Write("Enter Email (optional, press Enter to skip): ");
                string? email = Console.ReadLine();
                Console.Write("Enter Marks (0-100): ");
                double marks = double.Parse(Console.ReadLine() ?? "");

                var result = await studentService.RegisterStudentAsync(new Student(id, name, marks, course, email));
                Console.WriteLine($"[OK] {result.Message} -> {result.Data}");
                break;

            case "2":
                Console.WriteLine("Fetching records asynchronously...");
                var list = await studentService.GetAllStudentsAsync();
                Console.WriteLine($"\n--- All Students ({list.Count}) ---");
                foreach (var dto in list)
                    Console.WriteLine(dto);
                break;

            case "3":
                Console.Write("Enter Student ID: ");
                int searchId = int.Parse(Console.ReadLine() ?? "");
                StudentDto found = await studentService.GetStudentDtoByIdAsync(searchId);
                Console.WriteLine($"Original Record : {found}");

                // Non-destructive mutation using C# Record 'with' expression
                StudentDto honorsPreview = found with { Name = $"{found.Name} (Preview Copy)" };
                Console.WriteLine($"Cloned ('with') : {honorsPreview}");
                break;

            case "4":
                Console.Write("Enter Student ID to update: ");
                int updateId = int.Parse(Console.ReadLine() ?? "");
                Console.Write("Enter New Marks (0-100): ");
                double newMarks = double.Parse(Console.ReadLine() ?? "");
                var updated = await studentService.UpdateMarksAsync(updateId, newMarks);
                Console.WriteLine($"[OK] {updated.Message} -> {updated.Data}");
                break;

            case "5":
                Console.Write("Enter Student ID to remove: ");
                int deleteId = int.Parse(Console.ReadLine() ?? "");
                var removed = await studentService.RemoveStudentAsync(deleteId);
                Console.WriteLine($"[OK] {removed.Message}");
                break;

            case "6":
                Console.WriteLine("Running parallel analytics tasks via Task.WhenAll...");
                var analytics = await studentService.GenerateParallelCourseAnalyticsAsync();
                Console.WriteLine("\n--- Parallel Course Analytics ---");
                foreach (var item in analytics)
                    Console.WriteLine(item);
                break;

            case "7":
                running = false;
                break;

            default:
                Console.WriteLine("Invalid option. Please choose 1-7.");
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
    catch (ArgumentException ex)
    {
        Console.WriteLine($"[Validation Error] {ex.Message}");
    }
}

static async Task SeedAsync(IStudentAsyncService service)
{
    await service.RegisterStudentAsync(new Student(101, "Navidu", 88, "Computer Engineering", "navidu@univ.jfn.ac.lk"));
    await service.RegisterStudentAsync(new Student(102, "Kamal", 76, "Software Engineering", null));
    await service.RegisterStudentAsync(new Student(103, "Nimal", 38, "Computer Engineering", "nimal@example.com"));
    await service.RegisterStudentAsync(new Student(104, "Kasuni", 92, "Data Science", null));
}
