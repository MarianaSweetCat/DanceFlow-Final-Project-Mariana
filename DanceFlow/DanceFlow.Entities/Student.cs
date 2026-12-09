// Mariana Alejandra López Rodríguez 2026-0911

namespace DanceFlow.Entities;

public class Student : Person
{
    public int Age { get; set; }

    public List<Inscription> Inscriptions { get; set; } = new();

    // Constructor vacío (lo necesita Entity Framework)
    public Student()
    {
    }

    public Student(int id, string name, int age, string phone, string email)
        : base(id, name, phone, email)
    {
        Age = age;
    }

    public override string GetSummary()
    {
        return $"{Name} ({Age} años) - {Email}";
    }
}
