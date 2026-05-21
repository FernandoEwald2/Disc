using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Mappings
{
    public class UsuarioPerfilMap : IEntityTypeConfiguration<UsuarioPerfil>
    {
        public void Configure(EntityTypeBuilder<UsuarioPerfil> builder)
        {
            builder.ToTable("usuario_perfil");
            builder.HasKey(up => up.Id);
            builder.Property(up => up.UsuarioId).IsRequired().HasColumnName("usuario_id");
            builder.Property(up => up.PerfilId).IsRequired().HasColumnName("perfil_id");
            builder.Property(up => up.CriadoEm).HasColumnName("criado_em");
            builder.HasIndex(up => new { up.UsuarioId, up.PerfilId }).IsUnique().HasDatabaseName("usuario_perfil_unique");
            builder.HasOne(up => up.Usuario).WithMany().HasForeignKey(up => up.UsuarioId);
            builder.HasOne(up => up.Perfil).WithMany().HasForeignKey(up => up.PerfilId);
        }
    }
}