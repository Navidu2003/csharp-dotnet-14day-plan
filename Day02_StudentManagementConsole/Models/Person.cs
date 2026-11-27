namespace Day02_StudentManagementConsole.Models;

public abstract class Person
{
    public int Id { get; protected set; }
    public string Name { get; set; } = string.Empty;

    protected Person(int id, string name)
    {
        if (id <= 0) throw new ArgumentException("ID must be greater than zero.");
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.");

        Id = id;
        Name = name.Trim();
    }

    public virtual string GetSummary() => $"ID: {Id} | Name: {Name}";
}
