using System;
using System.Collections.Generic;

// In-memory storage for Day 2
List<int> studentIds = new();
List<string> studentNames = new();
List<double> studentMarks = new();

bool isRunning = true;

do
{
    ShowMenu();
    Console.Write("Select an option (1-6): ");
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddStudent();
            break;
        case "2":
            ListAllStudents();
            break;
        case "3":
            SearchStudent();
            break;
        case "4":
            ShowClassStatistics();
            break;
        case "5":
            RunLogicExercises();
            break;
        case "6":
            isRunning = false;
            Console.WriteLine("Exiting Student Management System. Goodbye!");
            break;
        default:
            Console.WriteLine("Invalid option! Please enter a number between 1 and 6.\n");
            break;
    }
} while (isRunning);

// --- Methods Separated by Responsibility ---

void ShowMenu()
{
    Console.WriteLine("\n==========================================");
    Console.WriteLine("   STUDENT MANAGEMENT SYSTEM (DAY 02)     ");
    Console.WriteLine("==========================================");
    Console.WriteLine("1. Add New Student");
    Console.WriteLine("2. List All Students");
    Console.WriteLine("3. Search Student by Name");
    Console.WriteLine("4. Calculate Class Average & Pass/Fail Report");
    Console.WriteLine("5. Run Logic Exercises (8 Exercises)");
    Console.WriteLine("6. Exit");
    Console.WriteLine("------------------------------------------");
}

void AddStudent()
{
    Console.Write("\nEnter Student ID (number): ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID! Must be a number.");
        return;
    }

    if (studentIds.Contains(id))
    {
        Console.WriteLine("A student with this ID already exists!");
        return;
    }

    Console.Write("Enter Student Name: ");
    string? name = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Name cannot be empty!");
        return;
    }

    Console.Write("Enter Student Marks (0 - 100): ");
    if (!double.TryParse(Console.ReadLine(), out double marks) || marks < 0 || marks > 100)
    {
        Console.WriteLine("Invalid marks! Enter a value between 0 and 100.");
        return;
    }

    studentIds.Add(id);
    studentNames.Add(name.Trim());
    studentMarks.Add(marks);

    Console.WriteLine($"Student '{name.Trim()}' added successfully!");
}

void ListAllStudents()
{
    Console.WriteLine("\n--- Enrolled Students ---");
    if (studentIds.Count == 0)
    {
        Console.WriteLine("No students found in the system.");
        return;
    }

    for (int i = 0; i < studentIds.Count; i++)
    {
        string grade = GetGrade(studentMarks[i]);
        string status = IsPassed(studentMarks[i]) ? "PASS" : "FAIL";
        Console.WriteLine($"ID: {studentIds[i]} | Name: {studentNames[i]} | Marks: {studentMarks[i]:F1} | Grade: {grade} | Status: {status}");
    }
}

void SearchStudent()
{
    Console.Write("\nEnter name to search: ");
    string? query = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(query)) return;

    bool found = false;
    for (int i = 0; i < studentNames.Count; i++)
    {
        if (studentNames[i].Contains(query.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine($"Found -> ID: {studentIds[i]} | Name: {studentNames[i]} | Marks: {studentMarks[i]:F1} | Grade: {GetGrade(studentMarks[i])}");
            found = true;
        }
    }

    if (!found)
    {
        Console.WriteLine($"No student matched '{query}'.");
    }
}

void ShowClassStatistics()
{
    Console.WriteLine("\n--- Class Performance Summary ---");
    if (studentMarks.Count == 0)
    {
        Console.WriteLine("No data available to calculate statistics.");
        return;
    }

    double total = 0;
    int passCount = 0;

    foreach (double mark in studentMarks)
    {
        total += mark;
        if (IsPassed(mark)) passCount++;
    }

    double average = total / studentMarks.Count;
    int failCount = studentMarks.Count - passCount;

    Console.WriteLine($"Total Students : {studentMarks.Count}");
    Console.WriteLine($"Class Average  : {average:F2}");
    Console.WriteLine($"Passed (>= 50) : {passCount}");
    Console.WriteLine($"Failed (< 50)  : {failCount}");
}

// Helper Methods (Switch Expression & Optional Parameter)
string GetGrade(double marks) => marks switch
{
    >= 75 => "A",
    >= 65 => "B",
    >= 50 => "C",
    >= 35 => "S",
    _ => "F"
};

bool IsPassed(double marks, double passMark = 50.0) => marks >= passMark;

// 8 Logic Exercises required by the Day 2 Plan
void RunLogicExercises()
{
    Console.WriteLine("\n=== 8 Logic Exercises ===");

    // 1. FizzBuzz (1 to 15)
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

    // 2. Factorial
    Console.WriteLine($"2. Factorial of 5: {CalculateFactorial(5)}");

    // 3. Prime Number Check
    Console.WriteLine($"3. Is 17 Prime?: {IsPrime(17)}");

    // 4. Reverse String
    Console.WriteLine($"4. Reverse of 'Navidu': {ReverseString("Navidu")}");

    // 5. Palindrome Check
    Console.WriteLine($"5. Is 'level' Palindrome?: {IsPalindrome("level")}");

    // 6. Sum of Digits
    Console.WriteLine($"6. Sum of digits (1234): {SumOfDigits(1234)}");

    // 7. Fibonacci Series (First 7 numbers)
    Console.Write("7. Fibonacci (7 terms): ");
    PrintFibonacci(7);

    // 8. Multiplication Table (5 times table up to 5)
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
    while (num > 0)
    {
        sum += num % 10;
        num /= 10;
    }
    return sum;
}

void PrintFibonacci(int count)
{
    int a = 0, b = 1;
    for (int i = 0; i < count; i++)
    {
        Console.Write($"{a} ");
        int next = a + b;
        a = b;
        b = next;
    }
    Console.WriteLine();
}