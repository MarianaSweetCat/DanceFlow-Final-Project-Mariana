// Mariana Alejandra López Rodríguez 2026-0911

namespace DanceFlow.Entities;

public abstract class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    protected Person()
    {
    }

    protected Person(int id, string name, string phone, string email)
    {
        Id = id;
        Name = name;
        Phone = phone;
        Email = email;
    }

    // Método abstracto: cada clase hija lo define a su manera
    public abstract string GetSummary();
}