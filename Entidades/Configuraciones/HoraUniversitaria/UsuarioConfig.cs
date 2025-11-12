using Microsoft.EntityFrameworkCore;
using Entidades.Modelos.HoraUniversitaria;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Entidades.Configuraciones.HoraUniversitaria
{
    public class UsuarioConfig : IEntityTypeConfiguration<E_Usuario>
    {
        public void Configure(EntityTypeBuilder<E_Usuario> builder)
        {
            builder.ToTable("Usuario");

            builder.HasKey(u => u.IdUsuario);
            builder.Property(u => u.IdUsuario).ValueGeneratedOnAdd();

            // Relación con Rol
            builder.HasOne<E_Rol>()
                .WithMany(r => r.Usuarios)
                .HasForeignKey("IdRol")
                .IsRequired();
        }
    }
}
