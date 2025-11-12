using Entidades.Configuraciones.HoraUniversitaria;
using Entidades.Configuraciones.PlanesDeEstudio;
using Entidades.Modelos.HoraUniversitaria;
using Entidades.Modelos.PlanesDeEstudio.Carreras;
using Entidades.Modelos.PlanesDeEstudio.Etapas;
using Entidades.Modelos.PlanesDeEstudio.Materias;
using Entidades.Modelos.PlanesDeEstudio.PlanEstudios;
using Entidades.Modelos.PlanesDeEstudio.AreasDeConocimiento;
using Microsoft.EntityFrameworkCore;

namespace Datos
{
    public class D_ContextoBD(DbContextOptions<D_ContextoBD> options) : DbContext(options)
    {
        //Horas Universitarias
        public DbSet<E_Actividad> Actividades { get; set; }
        public DbSet<E_Alumno> Alumnos { get; set; }
        public DbSet<E_Asistencia> Asistencias { get; set; }
        public DbSet<E_ConstanciaCreditoOptativo> ConstanciasCreditosOptativos { get; set; }
        public DbSet<E_HoraUniversitaria> HoraUniversitaria { get; set; }
        public DbSet<E_Rol> Roles { get; set; }
        public DbSet<E_Usuario> Usuarios { get; set; }

        
        //PlanesDeEstudio ** otro proyecto **
        public DbSet<E_Carrera> Carreras { get; set; }
        public DbSet<E_Materia> Materias { get; set; }
        public DbSet<E_Etapa> Etapas { get; set; }
        public DbSet<E_PlanEstudio> PlanEstudios { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aplicar configuraciones específicas
            modelBuilder.ApplyConfiguration(new CarreraConfig());
            modelBuilder.ApplyConfiguration(new ActividadConfig());

            // =========================
            // Configurar entidades de base de datos
            // =========================

            // Tabla Rol
            modelBuilder.Entity<E_Rol>(entity =>
            {
                entity.ToTable("Rol");
                entity.HasKey(e => e.IdRol);
                entity.Property(e => e.IdRol).ValueGeneratedOnAdd();
                entity.Property(e => e.Nombre).HasMaxLength(50).IsRequired();

                entity.HasMany(r => r.Usuarios)
                      .WithOne(u => u.Rol);
            });

            // Tabla Usuario  
            modelBuilder.Entity<E_Usuario>(entity =>
            {
                entity.ToTable("Usuario");
                entity.HasKey(e => e.IdUsuario);
                entity.Property(e => e.IdUsuario).ValueGeneratedOnAdd();
                entity.Property(e => e.IdRol).IsRequired();
                entity.Property(e => e.Correo).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Contraseña).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Nombre).HasMaxLength(100).IsRequired();

                entity.HasOne(u => u.Rol) 
                      .WithMany(r => r.Usuarios)
                      .HasForeignKey(u => u.IdRol)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Tabla Alumno
            modelBuilder.Entity<E_Alumno>(entity =>
            {
                entity.ToTable("Alumno");
                entity.HasKey(e => e.IdAlumno);
                entity.Property(e => e.IdAlumno).ValueGeneratedOnAdd();
                entity.Property(e => e.IdUsuario).IsRequired();
                entity.Property(e => e.Matricula).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Facultad).HasMaxLength(100);
                entity.Property(e => e.Carrera).HasMaxLength(100);
                entity.Property(e => e.Semestre).IsRequired();

                // Relación Alumno -> Usuario
                entity.HasOne(a => a.Usuario)
                      .WithOne(u => u.Alumno)  // Un Usuario tiene un Alumno
                      .HasForeignKey<E_Alumno>(a => a.IdUsuario)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Tabla HoraUniversitaria
            modelBuilder.Entity<E_HoraUniversitaria>(entity =>
            {
                entity.ToTable("HoraUniversitaria");
                entity.HasKey(e => e.IdHoraUniversitaria);
                entity.Property(e => e.IdHoraUniversitaria).ValueGeneratedOnAdd();
                entity.Property(e => e.Nombre).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Fecha).IsRequired();
                entity.Property(e => e.Periodo).HasMaxLength(20).IsRequired();
            });

            // Tabla Actividad
            modelBuilder.Entity<E_Actividad>(entity =>
            {
                entity.ToTable("Actividad");
                entity.HasKey(e => e.IdActividad);
                entity.Property(e => e.IdActividad).ValueGeneratedOnAdd();
                entity.Property(e => e.IdHoraUniversitaria).IsRequired();
                entity.Property(e => e.IdUsuario).IsRequired();
                entity.Property(e => e.NombreActividad).HasMaxLength(200).IsRequired();
                entity.Property(e => e.LugarAsignado).HasMaxLength(100);
                entity.Property(e => e.Horario).HasMaxLength(50);
                entity.Property(e => e.Modalidad).HasMaxLength(50);
                entity.Property(e => e.DatosPonente).HasMaxLength(500);
                entity.Property(e => e.Link).HasMaxLength(500);

                // Relaciones
                entity.HasOne(a => a.HoraUniversitaria)
                      .WithMany(h => h.Actividades)
                      .HasForeignKey(a => a.IdHoraUniversitaria)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Usuario)
                      .WithMany(d => d.Actividades)
                      .HasForeignKey(a => a.IdUsuario)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Tabla Asistencia
            modelBuilder.Entity<E_Asistencia>(entity =>
            {
                entity.ToTable("Asistencia");
                entity.HasKey(e => e.IdAsistencia);
                entity.Property(e => e.IdAsistencia).ValueGeneratedOnAdd();
                entity.Property(e => e.IdActividad).IsRequired();
                entity.Property(e => e.IdAlumno).IsRequired();

                // Relaciones
                entity.HasOne(a => a.Actividad)
                      .WithMany(act => act.Asistencias)
                      .HasForeignKey(a => a.IdActividad)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Alumno)
                      .WithMany(al => al.Asistencias)
                      .HasForeignKey(a => a.IdAlumno)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Tabla ConstanciaCreditoOptativo
            modelBuilder.Entity<E_ConstanciaCreditoOptativo>(entity =>
            {
                entity.ToTable("ConstanciaCreditoOptativo");
                entity.HasKey(e => e.IdCreditoOptativo);
                entity.Property(e => e.IdCreditoOptativo).ValueGeneratedOnAdd();
                entity.Property(e => e.IdAlumno).IsRequired();
                entity.Property(e => e.Semestre).IsRequired();
                entity.Property(e => e.FechaEmision).IsRequired();

                // Relación
                entity.HasOne(c => c.Alumno)
                      .WithMany(a => a.Constancias)
                      .HasForeignKey(c => c.IdAlumno)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================
            // Claves primarias: PlanesDeEstudio
            // =========================
            modelBuilder.Entity<E_Carrera>().HasKey(c => c.IdCarrera);
            modelBuilder.Entity<E_Materia>().HasKey(m => m.IdMateria);
            modelBuilder.Entity<E_Etapa>().HasKey(e => e.IdEtapa);
            modelBuilder.Entity<E_PlanEstudio>().HasKey(p => p.IdPlanEstudio);
            modelBuilder.Entity<E_PlanEstudioMateria>().HasKey(pm => pm.IdPlanEstudioMateria);
            modelBuilder.Entity<E_AreaConocimiento>().HasKey(a => a.IdAreaConocimiento);
        }
    }
}
