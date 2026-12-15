using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Disc.Api.Migrations
{
    /// <inheritdoc />
    public partial class SessaoUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "versao_sessao",
                table: "usuarios",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "versao_sessao",
                table: "usuarios");
        }
    }
}
