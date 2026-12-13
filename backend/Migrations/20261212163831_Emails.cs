using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Disc.Api.Migrations
{
    /// <inheritdoc />
    public partial class Emails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "recuperacao_expira_em",
                table: "usuarios",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "recuperacao_hash",
                table: "usuarios",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "convite_enviado_em",
                table: "avaliacoes",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "lembrete_enviado_em",
                table: "avaliacoes",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "recuperacao_expira_em",
                table: "usuarios");

            migrationBuilder.DropColumn(
                name: "recuperacao_hash",
                table: "usuarios");

            migrationBuilder.DropColumn(
                name: "convite_enviado_em",
                table: "avaliacoes");

            migrationBuilder.DropColumn(
                name: "lembrete_enviado_em",
                table: "avaliacoes");
        }
    }
}
