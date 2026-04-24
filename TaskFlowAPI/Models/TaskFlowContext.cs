using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace TaskFlowAPI.Models;

public partial class TaskFlowContext : IdentityDbContext<IdentityUser>
{
    public TaskFlowContext()
    {
    }

    public TaskFlowContext(DbContextOptions<TaskFlowContext> options)
        : base(options)
    {
    }

    public virtual DbSet<EstadoTarea> EstadoTareas { get; set; }

    public virtual DbSet<PrioridadTarea> PrioridadTareas { get; set; }

    public virtual DbSet<Tarea> Tareas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=JG\\SQLEXPRESS01;Database=TaskFlow;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<EstadoTarea>(entity =>
        {
            entity.HasKey(e => e.IdEstadoTarea);

            entity.ToTable("EstadoTarea");

            entity.Property(e => e.Nombre).HasMaxLength(150);
        });

        modelBuilder.Entity<PrioridadTarea>(entity =>
        {
            entity.HasKey(e => e.IdPrioridadTarea);

            entity.ToTable("PrioridadTarea");

            entity.Property(e => e.Nombre).HasMaxLength(150);
        });

        modelBuilder.Entity<Tarea>(entity =>
        {
            entity.HasKey(e => e.IdTarea);

            entity.ToTable("Tarea");

            entity.Property(e => e.Nombre).HasMaxLength(150);

            entity.HasOne(d => d.IdEstadoTareaNavigation).WithMany(p => p.Tareas)
                .HasForeignKey(d => d.IdEstadoTarea)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tarea_EstadoTarea");

            entity.HasOne(d => d.IdPrioridadTareaNavigation).WithMany(p => p.Tareas)
                .HasForeignKey(d => d.IdPrioridadTarea)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tarea_PrioridadTarea");

            entity.HasOne(d => d.IdTareaPadreNavigation).WithMany(p => p.InverseIdTareaPadreNavigation)
                .HasForeignKey(d => d.IdTareaPadre)
                .HasConstraintName("FK_Tarea_Tarea");


            entity.Property(e => e.UserId)
            .HasMaxLength(450);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .HasConstraintName("FK_Tarea_AspNetUsers");


        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
