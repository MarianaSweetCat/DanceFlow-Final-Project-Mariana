// Mariana Alejandra López Rodríguez 2026-0911

using DanceFlow.Entities;
using Microsoft.EntityFrameworkCore;

namespace DanceFlow.Data;

public class DanceFlowDbContext : DbContext
{
    public DanceFlowDbContext(DbContextOptions<DanceFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<DanceClass> DanceClasses => Set<DanceClass>();
    public DbSet<Inscription> Inscriptions => Set<Inscription>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Students");
            entity.Property(s => s.Name).IsRequired().HasMaxLength(100);
            entity.Property(s => s.Phone).IsRequired().HasMaxLength(10);
            entity.Property(s => s.Email).IsRequired().HasMaxLength(150);
            entity.HasIndex(s => s.Email).IsUnique();
        });

        modelBuilder.Entity<DanceClass>(entity =>
        {
            entity.ToTable("DanceClasses");
            entity.Property(d => d.Name).IsRequired().HasMaxLength(100);
            entity.Property(d => d.Instructor).IsRequired().HasMaxLength(100);
            entity.Property(d => d.Schedule).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Inscription>(entity =>
        {
            entity.ToTable("Inscriptions");
            entity.Property(i => i.InscriptionDate).HasColumnType("date");

            // Un estudiante no puede inscribirse dos veces en la misma clase
            entity.HasIndex(i => new { i.StudentId, i.DanceClassId }).IsUnique();

            entity.HasOne(i => i.Student)
                  .WithMany(s => s.Inscriptions)
                  .HasForeignKey(i => i.StudentId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(i => i.DanceClass)
                  .WithMany(d => d.Inscriptions)
                  .HasForeignKey(i => i.DanceClassId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}