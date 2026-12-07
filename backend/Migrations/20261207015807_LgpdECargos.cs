using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Disc.Api.Migrations
{
    /// <inheritdoc />
    public partial class LgpdECargos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "anonimizado_em",
                table: "colaboradores",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "inativado_em",
                table: "colaboradores",
                type: "timestamp with time zone",
                nullable: true);

            // Quem já estava inativo começa a contar o prazo de retenção a partir de hoje.
            migrationBuilder.Sql("UPDATE colaboradores SET inativado_em = now() WHERE NOT ativo;");

            migrationBuilder.AddColumn<DateTime>(
                name: "consentimento_em",
                table: "avaliacoes",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "cargos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    empresa_id = table.Column<Guid>(type: "uuid", nullable: true),
                    nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    descricao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ideal_d = table.Column<int>(type: "integer", nullable: false),
                    ideal_i = table.Column<int>(type: "integer", nullable: false),
                    ideal_s = table.Column<int>(type: "integer", nullable: false),
                    ideal_c = table.Column<int>(type: "integer", nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cargos", x => x.id);
                    table.ForeignKey(
                        name: "fk_cargos_empresas_empresa_id",
                        column: x => x.empresa_id,
                        principalTable: "empresas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_cargos_empresa_id_nome",
                table: "cargos",
                columns: new[] { "empresa_id", "nome" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cargos");

            migrationBuilder.DropColumn(
                name: "anonimizado_em",
                table: "colaboradores");

            migrationBuilder.DropColumn(
                name: "inativado_em",
                table: "colaboradores");

            migrationBuilder.DropColumn(
                name: "consentimento_em",
                table: "avaliacoes");
        }
    }
}
