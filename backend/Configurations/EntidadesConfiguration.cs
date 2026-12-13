using Disc.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Disc.Api.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> b)
    {
        b.ToTable("usuarios");
        b.Property(x => x.Nome).IsRequired().HasMaxLength(150);
        b.Property(x => x.Login).IsRequired().HasMaxLength(100);
        b.Property(x => x.Email).IsRequired().HasMaxLength(150);
        b.Property(x => x.SenhaHash).IsRequired().HasMaxLength(100);
        b.Property(x => x.RecuperacaoHash).HasMaxLength(64);
        b.HasIndex(x => x.Login).IsUnique();
        b.HasIndex(x => x.Email).IsUnique();
    }
}

public class PerfilConfiguration : IEntityTypeConfiguration<Perfil>
{
    public void Configure(EntityTypeBuilder<Perfil> b)
    {
        b.ToTable("perfis");
        b.Property(x => x.Nome).IsRequired().HasMaxLength(50);
        b.Property(x => x.Descricao).HasMaxLength(500);
        b.HasIndex(x => x.Nome).IsUnique();
    }
}

public class UsuarioPerfilConfiguration : IEntityTypeConfiguration<UsuarioPerfil>
{
    public void Configure(EntityTypeBuilder<UsuarioPerfil> b)
    {
        b.ToTable("usuario_perfis");
        b.HasKey(x => new { x.UsuarioId, x.PerfilId });
        b.HasOne(x => x.Usuario).WithMany(u => u.Perfis).HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Perfil).WithMany().HasForeignKey(x => x.PerfilId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class EmpresaConfiguration : IEntityTypeConfiguration<Empresa>
{
    public void Configure(EntityTypeBuilder<Empresa> b)
    {
        b.ToTable("empresas");
        b.Property(x => x.Nome).IsRequired().HasMaxLength(150);
        b.Property(x => x.Cnpj).HasMaxLength(14);
        b.HasIndex(x => x.Cnpj).IsUnique().HasFilter("cnpj IS NOT NULL");
    }
}

public class DepartamentoConfiguration : IEntityTypeConfiguration<Departamento>
{
    public void Configure(EntityTypeBuilder<Departamento> b)
    {
        b.ToTable("departamentos");
        b.Property(x => x.Nome).IsRequired().HasMaxLength(100);
        b.HasOne(x => x.Empresa).WithMany(e => e.Departamentos).HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ColaboradorConfiguration : IEntityTypeConfiguration<Colaborador>
{
    public void Configure(EntityTypeBuilder<Colaborador> b)
    {
        b.ToTable("colaboradores");
        b.Property(x => x.Nome).IsRequired().HasMaxLength(150);
        b.Property(x => x.Email).IsRequired().HasMaxLength(150);
        b.Property(x => x.Cpf).HasMaxLength(11);
        b.Property(x => x.Telefone).HasMaxLength(20);
        b.Property(x => x.Cargo).HasMaxLength(100);
        b.Property(x => x.Tipo).IsRequired().HasMaxLength(20);
        b.HasIndex(x => x.Email);
        b.HasIndex(x => x.Cpf).IsUnique().HasFilter("cpf IS NOT NULL");
        b.HasOne(x => x.Empresa).WithMany().HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Departamento).WithMany().HasForeignKey(x => x.DepartamentoId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class AvaliacaoConfiguration : IEntityTypeConfiguration<Avaliacao>
{
    public void Configure(EntityTypeBuilder<Avaliacao> b)
    {
        b.ToTable("avaliacoes");
        b.Property(x => x.Token).IsRequired().HasMaxLength(64);
        b.Property(x => x.Status).IsRequired().HasMaxLength(20);
        b.Property(x => x.CriadoPor).HasMaxLength(100);
        b.Property(x => x.Perfil).HasMaxLength(4);
        b.HasIndex(x => x.Token).IsUnique();
        b.HasIndex(x => x.Status);
        b.HasOne(x => x.Colaborador).WithMany(c => c.Avaliacoes).HasForeignKey(x => x.ColaboradorId).OnDelete(DeleteBehavior.Restrict);
        b.HasMany(x => x.Respostas).WithOne().HasForeignKey(r => r.AvaliacaoId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class AvaliacaoRespostaConfiguration : IEntityTypeConfiguration<AvaliacaoResposta>
{
    public void Configure(EntityTypeBuilder<AvaliacaoResposta> b)
    {
        b.ToTable("avaliacao_respostas");
        b.HasIndex(x => new { x.AvaliacaoId, x.QuestaoId }).IsUnique();
        b.HasOne<DiscQuestao>().WithMany().HasForeignKey(x => x.QuestaoId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<DiscAlternativa>().WithMany().HasForeignKey(x => x.MaisAlternativaId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<DiscAlternativa>().WithMany().HasForeignKey(x => x.MenosAlternativaId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class CargoConfiguration : IEntityTypeConfiguration<Cargo>
{
    public void Configure(EntityTypeBuilder<Cargo> b)
    {
        b.ToTable("cargos");
        b.Property(x => x.Nome).IsRequired().HasMaxLength(100);
        b.Property(x => x.Descricao).HasMaxLength(500);
        b.HasIndex(x => new { x.EmpresaId, x.Nome });
        b.HasOne(x => x.Empresa).WithMany().HasForeignKey(x => x.EmpresaId).OnDelete(DeleteBehavior.Restrict);
    }
}
