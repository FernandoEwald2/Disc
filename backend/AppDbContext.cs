using Microsoft.EntityFrameworkCore;

namespace backend
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Models.Usuario> Usuarios { get; set; }
        public DbSet<Models.Perfil> Perfis { get; set; }
        public DbSet<Models.UsuarioPerfil> UsuarioPerfis { get; set; }
        public DbSet<Models.Empresa> Empresas { get; set; }
        public DbSet<Models.Departamento> Departamentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aplica automaticamente todas as configurações IEntityTypeConfiguration
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            // Conversores globais para DateTime/DateTime?
            var dateTimeConverter = new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<System.DateTime, System.DateTime>(
                v => v.Kind == System.DateTimeKind.Unspecified
                    ? System.DateTime.SpecifyKind(v, System.DateTimeKind.Utc)
                    : v.ToUniversalTime(),
                v => System.DateTime.SpecifyKind(v, System.DateTimeKind.Utc)
            );

            var nullableDateTimeConverter = new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<System.DateTime?, System.DateTime?>(
                v => v.HasValue
                    ? (v.Value.Kind == System.DateTimeKind.Unspecified
                        ? System.DateTime.SpecifyKind(v.Value, System.DateTimeKind.Utc)
                        : v.Value.ToUniversalTime())
                    : v,
                v => v.HasValue
                    ? System.DateTime.SpecifyKind(v.Value, System.DateTimeKind.Utc)
                    : v
            );

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(System.DateTime))
                        property.SetValueConverter(dateTimeConverter);
                    if (property.ClrType == typeof(System.DateTime?))
                        property.SetValueConverter(nullableDateTimeConverter);
                }
            }
        }
    }
}
