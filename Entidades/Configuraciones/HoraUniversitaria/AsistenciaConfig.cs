using Entidades.Modelos.PlanesDeEstudio.AreasDeConocimiento;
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
    public class AsistenciaConfig : IEntityTypeConfiguration<E_Asistencia>
    {
        public void Configure(EntityTypeBuilder<E_Asistencia> builder)
        {
            builder.ToTable("Asistencia");

            builder.HasKey(a => a.IdAsistencia);

            // Mapear las columnas con sus nombres reales en la BD
            builder.Property(a => a.IdAlumno).HasColumnName("IdAlumno");
            builder.Property(a => a.IdActividad).HasColumnName("IdActividad");

            // Relaciones
            builder.HasOne(a => a.Alumno)
                   .WithMany(al => al.Asistencias)  // necesitas esta propiedad en E_Alumno
                   .HasForeignKey(a => a.IdAlumno);

            builder.HasOne(a => a.Actividad)
                   .WithMany(ac => ac.Asistencias)  // necesitas esta propiedad en E_Actividad
                   .HasForeignKey(a => a.IdActividad);
        }
    }
}
