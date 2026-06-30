using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public partial class HotelContext : DbContext
{
    public HotelContext()
    {
    }

    public HotelContext(DbContextOptions<HotelContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Habitacione> Habitaciones { get; set; }

    public virtual DbSet<Reservacione> Reservaciones { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=ALEEEE\\SQLEXPRESS;Database=CASO_PRACTICO_RESERVACIONES;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Habitacione>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.ToTable("HABITACIONES");

            entity.Property(e => e.CodigoDeHabitacion)
                .HasMaxLength(7)
                .IsUnicode(false);

            entity.Property(e => e.CostoDeLimpieza)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.CostoDeReserva)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.EncargadoDeLimpieza)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.FechaDeModificacion)
                .HasColumnType("datetime");

            entity.Property(e => e.FechaDeRegistro)
                .HasColumnType("datetime");

            entity.Property(e => e.NombreDeHabitacion)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.Property(e => e.Ubicacion)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Reservacione>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.ToTable("RESERVACIONES");

            entity.Property(e => e.Correo)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.Direccion)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.Property(e => e.FechaDeRegistro)
                .HasColumnType("datetime");

            entity.Property(e => e.FechaFinReserva)
                .HasColumnType("datetime");

            entity.Property(e => e.FechaInicioReserva)
                .HasColumnType("datetime");

            entity.Property(e => e.FechaNacimiento)
                .HasColumnType("datetime");

            entity.Property(e => e.Identificacion)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.Property(e => e.MontoTotal)
                .HasColumnType("decimal(18, 2)");

            entity.Property(e => e.NombreDeLaPersona)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.Property(e => e.Telefono)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}