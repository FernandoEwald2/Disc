using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Mappings
{
    public class PerfilMap : IEntityTypeConfiguration<Perfil>
    {
        public void Configure(EntityTypeBuilder<Perfil> builder)
        {
            builder.ToTable("perfis");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nome).IsRequired().HasColumnName("nome");
            builder.HasIndex(p => p.Nome).IsUnique();
            builder.Property(p => p.Descricao).HasColumnName("descricao");
            builder.Property(p => p.Ativo).HasColumnName("ativo");
            builder.Property(p => p.CriadoEm).HasColumnName("criado_em");
        }
    }
}