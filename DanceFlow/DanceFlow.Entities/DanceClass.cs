// Mariana Alejandra López Rodríguez 2026-0911

namespace DanceFlow.Entities;

public class DanceClass
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Instructor { get; set; } = string.Empty;
    public string Schedule { get; set; } = string.Empty;
    public int Capacity { get; set; }

    public List<Inscription> Inscriptions { get; set; } = new();

    public DanceClass()
    {
    }

    public DanceClass(int id, string name, string instructor, string schedule, int capacity)
    {
        Id = id;
        Name = name;
        Instructor = instructor;
        Schedule = schedule;
        Capacity = capacity;
    }
}