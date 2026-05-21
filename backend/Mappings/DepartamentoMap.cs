using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Mappings
{
    public class DepartamentoMap : IEntityTypeConfiguration<Departamento>
    {
        public void Configure(EntityTypeBuilder<Departamento> builder)
        {
            builder.ToTable("departamentos");
            builder.HasKey(d => d.Id);
            builder.Property(d => d.Nome).IsRequired().HasMaxLength(100);
            builder.Property(d => d.Ativo).IsRequired().HasDefaultValue(true);
            builder.Property(d => d.CriadoEm).IsRequired().HasDefaultValueSql("NOW()");
            builder.HasOne(d => d.Empresa)
                   .WithMany(e => e.Departamentos)
                   .HasForeignKey(d => d.EmpresaId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("fk_departamento_empresa");
        }
    }
}