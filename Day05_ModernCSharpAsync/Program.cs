// ============================================================================
// 9. MAIN ENTRY POINT (Program.cs)
// Concepts: Top-level await, Event subscription (+=), Record 'with' copy,
//           Nullable value type (int?), and CancellationToken timeout demo
// ============================================================================
using Day05_ModernCSharpAsync.Exceptions;
using Day05_ModernCSharpAsync.Interfaces;
using Day05_ModernCSharpAsync.Models;
using Day05_ModernCSharpAsync.Records;
using Day05_ModernCSharpAsync.Repositories;
using Day05_ModernCSharpAsync.Services;

IRepository<int, Student> repository = new InMemoryRepository<int, Student>();
var concreteService = new StudentAsyncService(repository);
concreteService.StudentRegistered += dto =>
    Console.WriteLine($"[EVENT] Registered: {dto.Name} ({dto.CourseName})");

IStudentAsyncService studentService = concreteService;

using var appCts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; appCts.Cancel(); };

await SeedAsync(studentService, appCts.Token);

bool running = true;
while (running && !appCts.Token.IsCancellationRequested)
{
    Console.WriteLine("\n=== Student Management System (Day 05: Complete Modern C# & Async/Await) ===");
    Console.WriteLine("1. Register Student (Async + Event)");
    Console.WriteLine("2. View All Student DTO Records (Async)");
    Console.WriteLine("3. Find Student by ID (int? + Record 'with' Demo)");
    Console.WriteLine("4. Update Student Marks (Async)");
    Console.WriteLine("5. Remove Student (Async)");
    Console.WriteLine("6. Parallel Course Analytics Report (Task.WhenAll)");
    Console.WriteLine("7. CancellationToken Timeout Demo");
    Console.WriteLine("8. Exit");
    Console.Write("Select an option (1-8): ");

    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                Console.Write("Enter ID: ");
                int? id = ParseId(Console.ReadLine());
                if (id is null) { Console.WriteLine("[Input Error] Invalid numeric ID."); break; }

                Console.Write("Enter Name: ");
                string name = Console.ReadLine() ?? "";
                Console.Write("Enter Course (default: Computer Engineering): ");
                string course = Console.ReadLine() ?? "";
                Console.Write("Enter Email (optional, press Enter to skip): ");
                string? email = Console.ReadLine();
                Console.Write("Enter Marks (0-100): ");
                double marks = double.Parse(Console.ReadLine() ?? "");

                var result = await studentService.RegisterStudentAsync(
                    new Student(id.Value, name, marks, course, email), appCts.Token);
                Console.WriteLine($"[OK] {result.Message} -> {result.Data}");
                break;

            case "2":
                var list = await studentService.GetAllStudentsAsync(appCts.Token);
                Console.WriteLine($"\n--- All Students ({list.Count}) ---");
                foreach (var dto in list)
                    Console.WriteLine(dto);
                break;

            case "3":
                Console.Write("Enter Student ID: ");
                int? searchId = ParseId(Console.ReadLine());
                if (searchId is null) { Console.WriteLine("[Input Error] Invalid numeric ID."); break; }

                StudentDto found = await studentService.GetStudentDtoByIdAsync(searchId.Value, appCts.Token);
                Console.WriteLine($"Original Record : {found}");
                StudentDto previewCopy = found with { Name = $"{found.Name} (Preview Copy)" };
                Console.WriteLine($"Cloned ('with') : {previewCopy}");
                break;

            case "4":
                Console.Write("Enter Student ID to update: ");
                int? updateId = ParseId(Console.ReadLine());
                if (updateId is null) { Console.WriteLine("[Input Error] Invalid numeric ID."); break; }

                Console.Write("Enter New Marks (0-100): ");
                double newMarks = double.Parse(Console.ReadLine() ?? "");
                var updated = await studentService.UpdateMarksAsync(updateId.Value, newMarks, appCts.Token);
                Console.WriteLine($"[OK] {updated.Message} -> {updated.Data}");
                break;

            case "5":
                Console.Write("Enter Student ID to remove: ");
                int? deleteId = ParseId(Console.ReadLine());
                if (deleteId is null) { Console.WriteLine("[Input Error] Invalid numeric ID."); break; }

                var removed = await studentService.RemoveStudentAsync(deleteId.Value, appCts.Token);
                Console.WriteLine($"[OK] {removed.Message}");
                break;

            case "6":
                var analytics = await studentService.GenerateParallelCourseAnalyticsAsync(appCts.Token);
                Console.WriteLine("\n--- Parallel Course Analytics ---");
                foreach (var item in analytics)
                    Console.WriteLine(item);
                break;

            case "7":
                Console.WriteLine("Starting 40ms async fetch with a 20ms CancellationToken timeout...");
                using (var demoCts = new CancellationTokenSource(TimeSpan.FromMilliseconds(20)))
                {
                    await studentService.GetAllStudentsAsync(demoCts.Token);
                }
                break;

            case "8":
                running = false;
                break;

            default:
                Console.WriteLine("Invalid option. Please choose 1-8.");
                break;
        }
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("[Cancelled] The async operation was stopped by CancellationToken.");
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

static int? ParseId(string? text) => int.TryParse(text, out int id) ? id : null;

static async Task SeedAsync(IStudentAsyncService service, CancellationToken ct)
{
    await service.RegisterStudentAsync(new Student(101, "Navidu", 88, "Computer Engineering", "navidu@univ.jfn.ac.lk"), ct);
    await service.RegisterStudentAsync(new Student(102, "Kamal", 76, "Software Engineering", null), ct);
    await service.RegisterStudentAsync(new Student(103, "Nimal", 38, "Computer Engineering", "nimal@example.com"), ct);
    await service.RegisterStudentAsync(new Student(104, "Kasuni", 92, "Data Science", null), ct);
}
