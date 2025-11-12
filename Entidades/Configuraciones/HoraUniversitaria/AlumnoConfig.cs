using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades.Modelos.HoraUniversitaria;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entidades.Configuraciones.HoraUniversitaria
{
    public class AlumnoConfig : IEntityTypeConfiguration<E_Alumno>
    {
        public void Configure(EntityTypeBuilder<E_Alumno> builder)
        {
            // Configurar tabla
            builder.ToTable("Alumno");

            // Llave primaria
            builder.HasKey(a => a.IdAlumno);
            builder.Property(a => a.IdAlumno).ValueGeneratedOnAdd();

            // Configurar propiedades específicamente para evitar problemas de nomenclatura
            builder.Property(a => a.IdUsuario)
                .HasColumnName("IdUsuario")
                .IsRequired();

            builder.Property(a => a.Matricula)
                .HasColumnName("Matricula")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(a => a.Facultad)
                .HasColumnName("Facultad")
                .HasMaxLength(100);

            builder.Property(a => a.Carrera)
                .HasColumnName("Carrera")
                .HasMaxLength(100);            builder.Property(a => a.Semestre)
                .HasColumnName("Semestre")
                .IsRequired();

            // Configurar relación con Usuario
            builder.HasOne(a => a.Usuario)
                .WithOne(u => u.Alumno)
                .HasForeignKey<E_Alumno>(a => a.IdUsuario)
                .HasConstraintName("FK_Alumno_Usuario")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}