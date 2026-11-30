# Day 04 Study Notes: Collections, Exception Handling, and LINQ

## 1. Generic Collections (`System.Collections.Generic`)
- **`List<T>`**: Ordered, index-accessible dynamic array used for returning sorted and filtered query results.
- **`Dictionary<TKey, TValue>`**: Key-value hash map (`Dictionary<int, Student>`) providing $O(1)$ average-time lookup by Student ID and preventing duplicate keys.
- **`HashSet<T>`**: Unordered collection of unique elements (`HashSet<string>` with `StringComparer.OrdinalIgnoreCase`) used to track distinct enrolled courses.

## 2. Exception Handling (`try` / `catch` / `finally`)
- **Custom Domain Exceptions**: Created `StudentNotFoundException` and `DuplicateStudentException` inheriting from `Exception` for clear domain error semantics.
- **Specific Catch Blocks**: Handled `FormatException`, `DuplicateStudentException`, `StudentNotFoundException`, `ArgumentOutOfRangeException`, and `ArgumentException` cleanly in `Program.cs` without crashing the application.

## 3. Language Integrated Query (LINQ)
- **Filtering (`Where`)**: Filtered top performers (`Marks >= threshold`) and case-insensitive name searches.
- **Sorting (`OrderByDescending`, `ThenBy`)**: Ranked students by marks descending, then alphabetically by name.
- **Grouping (`GroupBy`)**: Grouped students by `CourseName` into a `Dictionary<string, List<Student>>`.
- **Aggregations (`Average`, `Max`, `Min`, `Count`)**: Computed real-time class analytics in `GetLinqStatistics()`.
