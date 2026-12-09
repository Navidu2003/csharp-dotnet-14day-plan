using StudentManagement.Domain.Exceptions;

namespace StudentManagement.Domain.Entities;

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Student = "Student";

    public static bool IsValid(string role) =>
        string.Equals(role, Admin, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, Student, StringComparison.OrdinalIgnoreCase);

    public static string Normalize(string role)
    {
        if (string.Equals(role, Admin, StringComparison.OrdinalIgnoreCase)) return Admin;
        if (string.Equals(role, Student, StringComparison.OrdinalIgnoreCase)) return Student;
        throw new DomainException($"Invalid role '{role}'. Allowed roles: Admin, Student.");
    }
}

public class AppUser
{
    public Guid Id { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string Role { get; private set; } = UserRoles.Student;
    public DateTime CreatedAtUtc { get; private set; }

    private AppUser() { }

    public AppUser(string fullName, string email, string passwordHash, string role = UserRoles.Student)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Full name is required.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainException("A valid email address is required.");
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Password hash cannot be empty.");

        Id = Guid.NewGuid();
        FullName = fullName.Trim();
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        Role = UserRoles.Normalize(role);
        CreatedAtUtc = DateTime.UtcNow;
    }
}
