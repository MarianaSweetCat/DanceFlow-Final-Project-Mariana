// Mariana Alejandra López Rodríguez 2026-0911

namespace DanceFlow.Entities;

public class Inscription
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student? Student { get; set; }

    public int DanceClassId { get; set; }
    public DanceClass? DanceClass { get; set; }

    public DateTime InscriptionDate { get; set; }

    public Inscription()
    {
    }

    public Inscription(int id, int studentId, int danceClassId, DateTime inscriptionDate)
    {
        Id = id;
        StudentId = studentId;
        DanceClassId = danceClassId;
        InscriptionDate = inscriptionDate;
    }
}