using System;

Console.WriteLine("=== Day 1: C# Fundamentals Exercises ===\n");

// 1. Simple Calculator (සරල ගණක යන්ත්‍රය)
Console.WriteLine("--- 1. Simple Calculator ---");
Console.Write("Enter first number: ");
double num1 = double.Parse(Console.ReadLine()!);

Console.Write("Enter second number: ");
double num2 = double.Parse(Console.ReadLine()!);

Console.WriteLine($"Addition (+): {num1 + num2}");
Console.WriteLine($"Subtraction (-): {num1 - num2}");
Console.WriteLine($"Multiplication (*): {num1 * num2}");
Console.WriteLine($"Division (/): {(num2 != 0 ? (num1 / num2).ToString("F2") : "Cannot divide by zero")}\n");

// 2. Even/Odd Checker (ඔත්තේ / ඉරට්ටේ සංඛ්‍යා බැලීම)
Console.WriteLine("--- 2. Even or Odd Checker ---");
Console.Write("Enter an integer: ");
int number = int.Parse(Console.ReadLine()!);

if (number % 2 == 0)
{
    Console.WriteLine($"{number} is an EVEN number.\n");
}
else
{
    Console.WriteLine($"{number} is an ODD number.\n");
}

// 3. Temperature Converter (Celsius to Fahrenheit)
Console.WriteLine("--- 3. Temperature Converter ---");
Console.Write("Enter temperature in Celsius: ");
double celsius = double.Parse(Console.ReadLine()!);
double fahrenheit = (celsius * 9 / 5) + 32;
Console.WriteLine($"{celsius}°C is equal to {fahrenheit:F2}°F\n");

// 4. Largest of Three Numbers (සංඛ්‍යා 3කින් විශාලම සංඛ්‍යාව)
Console.WriteLine("--- 4. Largest of Three Numbers ---");
Console.Write("Enter number A: ");
double a = double.Parse(Console.ReadLine()!);
Console.Write("Enter number B: ");
double b = double.Parse(Console.ReadLine()!);
Console.Write("Enter number C: ");
double c = double.Parse(Console.ReadLine()!);

double largest = Math.Max(a, Math.Max(b, c));
Console.WriteLine($"The largest number is: {largest}");