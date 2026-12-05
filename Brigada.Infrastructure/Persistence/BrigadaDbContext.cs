using Brigada.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Brigada.Infrastructure.Persistence;

public class BrigadaDbContext : DbContext
{
    public BrigadaDbContext(DbContextOptions<BrigadaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Paciente> Pacientes => Set<Paciente>();

    public DbSet<Atencion> Atenciones => Set<Atencion>();

    public DbSet<Comunidad> Comunidades => Set<Comunidad>();

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Atencion>()
            .Ignore(a => a.TieneAlerta);

        // Precisión de los valores clínicos
        modelBuilder.Entity<Atencion>()
            .Property(a => a.TemperaturaC)
            .HasPrecision(4, 1);

        modelBuilder.Entity<Atencion>()
            .Property(a => a.PesoKg)
            .HasPrecision(5, 2);


        // Comunidad - Pacientes
        modelBuilder.Entity<Paciente>()
            .HasOne(p => p.Comunidad)
            .WithMany(c => c.Pacientes)
            .HasForeignKey(p => p.ComunidadId)
            .OnDelete(DeleteBehavior.Restrict);

        // Paciente - Atenciones
        modelBuilder.Entity<Atencion>()
            .HasOne(a => a.Paciente)
            .WithMany(p => p.Atenciones)
            .HasForeignKey(a => a.PacienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Usuario - Atenciones
        modelBuilder.Entity<Atencion>()
            .HasOne(a => a.AtendidoPor)
            .WithMany(u => u.Atenciones)
            .HasForeignKey(a => a.AtendidoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configuración de Paciente
        modelBuilder.Entity<Paciente>()
            .HasKey(p => p.Id);

        modelBuilder.Entity<Paciente>()
            .Property(p => p.Dni)
            .HasMaxLength(15);

        modelBuilder.Entity<Paciente>()
            .HasIndex(p => p.Dni)
            .IsUnique()
            .HasFilter("[Dni] IS NOT NULL");

        modelBuilder.Entity<Paciente>()
            .Property(p => p.NombreCompleto)
            .HasMaxLength(120)
            .IsRequired();

        modelBuilder.Entity<Paciente>()
            .Property(p => p.Telefono)
            .HasMaxLength(9);

        modelBuilder.Entity<Paciente>()
            .Property(p => p.Alergias)
            .HasMaxLength(300);

        modelBuilder.Entity<Paciente>()
            .Property(p => p.FotoBase64)
            .IsRequired();

        // Configuración de Comunidad
        modelBuilder.Entity<Comunidad>()
            .HasKey(c => c.Id);

        modelBuilder.Entity<Comunidad>()
            .Property(c => c.Nombre)
            .HasMaxLength(100)
            .IsRequired();

        modelBuilder.Entity<Comunidad>()
            .HasIndex(c => c.Nombre)
            .IsUnique();

        // Configuración de Atención
        modelBuilder.Entity<Atencion>()
            .HasKey(a => a.Id);

        modelBuilder.Entity<Atencion>()
            .Property(a => a.Motivo)
            .HasMaxLength(300)
            .IsRequired();

        modelBuilder.Entity<Atencion>()
            .Property(a => a.Diagnostico)
            .HasMaxLength(500)
            .IsRequired();

        modelBuilder.Entity<Atencion>()
            .Property(a => a.Tratamiento)
            .HasMaxLength(500)
            .IsRequired();

        // Configuración de Usuario
        modelBuilder.Entity<Usuario>()
            .HasKey(u => u.Id);

        modelBuilder.Entity<Usuario>()
            .Property(u => u.NombreCompleto)
            .HasMaxLength(120)
            .IsRequired();

        modelBuilder.Entity<Usuario>()
            .Property(u => u.NombreUsuario)
            .HasMaxLength(50)
            .IsRequired();

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.NombreUsuario)
            .IsUnique();

        modelBuilder.Entity<Usuario>()
            .Property(u => u.PasswordHash)
            .IsRequired();

        modelBuilder.Entity<Usuario>()
            .Property(u => u.Rol)
            .IsRequired();



    }

}
