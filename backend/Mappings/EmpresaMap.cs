using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Mappings
{
    public class EmpresaMap : IEntityTypeConfiguration<Empresa>
    {
        public void Configure(EntityTypeBuilder<Empresa> builder)
        {
            builder.ToTable("empresas");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Nome).IsRequired().HasMaxLength(150);
            builder.Property(e => e.Cnpj).HasMaxLength(20);
            builder.Property(e => e.Ativo).IsRequired().HasDefaultValue(true);
            builder.Property(e => e.CriadoEm).IsRequired().HasDefaultValueSql("NOW()");
        }
    }
}