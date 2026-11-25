# Day 01 — .NET and C# Fundamentals

## .NET 8 and .NET Framework

- **.NET 8** is a modern, open source, cross platform .NET release. It supports applications such as web APIs, services, desktop apps and cloud workloads.
- **.NET Framework** is the original .NET implementation, primarily for Windows. It remains relevant for maintaining legacy applications, but new cross platform development generally uses modern .NET.
- Both provide a managed runtime and libraries for building applications; their platform support, release model and APIs differ.

## CLR and managed code

- The **Common Language Runtime (CLR)** runs managed .NET applications. It provides services such as memory management, garbage collection, exception handling and runtime type safety.
- **Managed code** runs under a .NET runtime and receives its services. C# source is compiled to Intermediate Language (IL), which the runtime executes.
- The **JIT (Just-In-Time) compiler** compiles IL into native machine code at runtime, typically as methods are needed.

## SDK and Runtime

- The **.NET SDK** includes the tools needed to create, build and publish .NET applications. It includes a runtime.
- The **.NET Runtime** is what is needed to run an already built application; it does not include the full development toolchain.
- For example, `dotnet build` uses SDK tooling, while running a built application uses the runtime.

## Basic C# data types

- Integral types: `byte`, `short`, `int` and `long` store whole numbers with different ranges.
- Floating point types: `float` and `double` store approximate fractional values; `decimal` is useful when base 10 precision matters, such as currency.
- Other common types: `bool` stores `true` or `false`, `char` stores one character and `string` stores text.
- `var` lets the compiler infer a variable's static type from its initializer; it does not make the variable dynamically typed.

## Type conversion

- **Implicit conversion** is allowed when a conversion is considered safe, such as `int` to `double`.
- **Explicit conversion (cast)** is used when narrowing or possible data loss requires the programmer to specify the conversion, such as `(int)someDouble`.
- Parsing converts text to a value, for example `int.Parse("42")`. Use `int.TryParse` when input may be invalid so failure can be handled without an exception.
- `Convert.ToInt32(value)` is another conversion API and has behavior that can differ from a cast (for example, rounding fractional numeric values).
