using Microsoft.EntityFrameworkCore;
using SegurosVida.Domain.Entities;
using SegurosVida.Domain.ValueObjects;
using SegurosVida.Domain.Enums;
using System.Text.Json;

namespace SegurosVida.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Persona> Personas { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de Persona para SQLite
        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(p => p.Id);
            
            entity.Property(p => p.NombreCompleto)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.Identificacion)
                .IsRequired()
                .HasMaxLength(20);

            entity.HasIndex(p => p.Identificacion)
                .IsUnique();

            // Configurar Genero como enum para SQLite
            entity.Property(p => p.Genero)
                .IsRequired()
                .HasConversion(
                    v => v.ToString(),
                    v => (Genero)Enum.Parse(typeof(Genero), v)
                )
                .HasMaxLength(10);

            // Configurar Estado como INTEGER para SQLite (SQLite no tiene BIT)
            entity.Property(p => p.Estado)
                .IsRequired()
                .HasConversion<int>(); // Convertir bool a int (0/1)

            // Configurar AtributosAdicionales como TEXT para SQLite
            entity.Property(p => p.AtributosAdicionales)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<AtributosAdicionales>(v, (JsonSerializerOptions?)null) ?? new AtributosAdicionales()
                )
                .HasColumnType("TEXT"); // Cambiar nvarchar(max) por TEXT
        });

        // Configuración de Usuario para SQLite
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(u => u.Id);
            
            entity.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.Rol)
                .IsRequired()
                .HasMaxLength(20);

            entity.HasIndex(u => u.Username)
                .IsUnique();

            // Seed data
            entity.HasData(
                new Usuario { Id = 1, Username = "admin", PasswordHash = "admin123", Rol = "Admin" },
                new Usuario { Id = 2, Username = "consultor", PasswordHash = "consultor123", Rol = "Consultor" }
            );
        });
    }
}