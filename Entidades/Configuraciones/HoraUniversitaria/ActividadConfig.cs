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
    public class ActividadConfig : IEntityTypeConfiguration<E_Actividad>
    {        public void Configure(EntityTypeBuilder<E_Actividad> builder)
        {
            // Configurar nombre de tabla
            builder.ToTable("Actividad");
            
            //Llave primaria y AutoIncremento
            builder.HasKey(a => a.IdActividad);
            builder.Property(a => a.IdActividad).ValueGeneratedOnAdd();

            // Configurar propiedades requeridas y longitudes
            builder.Property(a => a.NombreActividad).HasMaxLength(100);
            builder.Property(a => a.LugarAsignado).HasMaxLength(100);
            builder.Property(a => a.Horario).HasMaxLength(50);
            builder.Property(a => a.Modalidad).HasMaxLength(50);
        }
    }
}
