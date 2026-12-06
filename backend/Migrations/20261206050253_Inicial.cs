using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Disc.Api.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "disc_questoes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    ordem = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_disc_questoes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "empresas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    cnpj = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_empresas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "perfis",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    descricao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_perfis", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    login = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    senha_hash = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usuarios", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "disc_alternativas",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    questao_id = table.Column<int>(type: "integer", nullable: false),
                    ordem = table.Column<int>(type: "integer", nullable: false),
                    texto = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    fator = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_disc_alternativas", x => x.id);
                    table.ForeignKey(
                        name: "fk_disc_alternativas_disc_questoes_questao_id",
                        column: x => x.questao_id,
                        principalTable: "disc_questoes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "departamentos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    empresa_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_departamentos", x => x.id);
                    table.ForeignKey(
                        name: "fk_departamentos_empresas_empresa_id",
                        column: x => x.empresa_id,
                        principalTable: "empresas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "usuario_perfis",
                columns: table => new
                {
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    perfil_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usuario_perfis", x => new { x.usuario_id, x.perfil_id });
                    table.ForeignKey(
                        name: "fk_usuario_perfis_perfis_perfil_id",
                        column: x => x.perfil_id,
                        principalTable: "perfis",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_usuario_perfis_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "colaboradores",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    empresa_id = table.Column<Guid>(type: "uuid", nullable: false),
                    departamento_id = table.Column<Guid>(type: "uuid", nullable: true),
                    nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    cpf = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    telefone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    cargo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_colaboradores", x => x.id);
                    table.ForeignKey(
                        name: "fk_colaboradores_departamentos_departamento_id",
                        column: x => x.departamento_id,
                        principalTable: "departamentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_colaboradores_empresas_empresa_id",
                        column: x => x.empresa_id,
                        principalTable: "empresas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "avaliacoes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    colaborador_id = table.Column<Guid>(type: "uuid", nullable: false),
                    token = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    expira_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    concluida_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    criado_por = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    pontos_d = table.Column<int>(type: "integer", nullable: true),
                    pontos_i = table.Column<int>(type: "integer", nullable: true),
                    pontos_s = table.Column<int>(type: "integer", nullable: true),
                    pontos_c = table.Column<int>(type: "integer", nullable: true),
                    perfil = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_avaliacoes", x => x.id);
                    table.ForeignKey(
                        name: "fk_avaliacoes_colaboradores_colaborador_id",
                        column: x => x.colaborador_id,
                        principalTable: "colaboradores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "avaliacao_respostas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    avaliacao_id = table.Column<Guid>(type: "uuid", nullable: false),
                    questao_id = table.Column<int>(type: "integer", nullable: false),
                    mais_alternativa_id = table.Column<int>(type: "integer", nullable: false),
                    menos_alternativa_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_avaliacao_respostas", x => x.id);
                    table.ForeignKey(
                        name: "fk_avaliacao_respostas_avaliacoes_avaliacao_id",
                        column: x => x.avaliacao_id,
                        principalTable: "avaliacoes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_avaliacao_respostas_disc_alternativas_mais_alternativa_id",
                        column: x => x.mais_alternativa_id,
                        principalTable: "disc_alternativas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_avaliacao_respostas_disc_alternativas_menos_alternativa_id",
                        column: x => x.menos_alternativa_id,
                        principalTable: "disc_alternativas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_avaliacao_respostas_disc_questoes_questao_id",
                        column: x => x.questao_id,
                        principalTable: "disc_questoes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "disc_questoes",
                columns: new[] { "id", "ordem" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 },
                    { 3, 3 },
                    { 4, 4 },
                    { 5, 5 },
                    { 6, 6 },
                    { 7, 7 },
                    { 8, 8 },
                    { 9, 9 },
                    { 10, 10 },
                    { 11, 11 },
                    { 12, 12 },
                    { 13, 13 },
                    { 14, 14 },
                    { 15, 15 },
                    { 16, 16 },
                    { 17, 17 },
                    { 18, 18 },
                    { 19, 19 },
                    { 20, 20 },
                    { 21, 21 },
                    { 22, 22 },
                    { 23, 23 },
                    { 24, 24 }
                });

            migrationBuilder.InsertData(
                table: "disc_alternativas",
                columns: new[] { "id", "fator", "ordem", "questao_id", "texto" },
                values: new object[,]
                {
                    { 11, "D", 1, 1, "Decidido" },
                    { 12, "I", 2, 1, "Comunicativo" },
                    { 13, "S", 3, 1, "Paciente" },
                    { 14, "C", 4, 1, "Cuidadoso" },
                    { 21, "D", 2, 2, "Ousado" },
                    { 22, "I", 3, 2, "Entusiasmado" },
                    { 23, "S", 4, 2, "Leal" },
                    { 24, "C", 1, 2, "Preciso" },
                    { 31, "D", 3, 3, "Competitivo" },
                    { 32, "I", 4, 3, "Persuasivo" },
                    { 33, "S", 1, 3, "Calmo" },
                    { 34, "C", 2, 3, "Analítico" },
                    { 41, "D", 4, 4, "Direto" },
                    { 42, "I", 1, 4, "Sociável" },
                    { 43, "S", 2, 4, "Prestativo" },
                    { 44, "C", 3, 4, "Organizado" },
                    { 51, "D", 1, 5, "Determinado" },
                    { 52, "I", 2, 5, "Otimista" },
                    { 53, "S", 3, 5, "Constante" },
                    { 54, "C", 4, 5, "Detalhista" },
                    { 61, "D", 2, 6, "Assertivo" },
                    { 62, "I", 3, 6, "Animado" },
                    { 63, "S", 4, 6, "Tranquilo" },
                    { 64, "C", 1, 6, "Disciplinado" },
                    { 71, "D", 3, 7, "Independente" },
                    { 72, "I", 4, 7, "Inspirador" },
                    { 73, "S", 1, 7, "Compreensivo" },
                    { 74, "C", 2, 7, "Criterioso" },
                    { 81, "D", 4, 8, "Corajoso" },
                    { 82, "I", 1, 8, "Expressivo" },
                    { 83, "S", 2, 8, "Cooperativo" },
                    { 84, "C", 3, 8, "Sistemático" },
                    { 91, "D", 1, 9, "Firme" },
                    { 92, "I", 2, 9, "Carismático" },
                    { 93, "S", 3, 9, "Bom ouvinte" },
                    { 94, "C", 4, 9, "Perfeccionista" },
                    { 101, "D", 2, 10, "Objetivo" },
                    { 102, "I", 3, 10, "Espontâneo" },
                    { 103, "S", 4, 10, "Gentil" },
                    { 104, "C", 1, 10, "Metódico" },
                    { 111, "D", 3, 11, "Exigente" },
                    { 112, "I", 4, 11, "Divertido" },
                    { 113, "S", 1, 11, "Previsível" },
                    { 114, "C", 2, 11, "Cauteloso" },
                    { 121, "D", 4, 12, "Ambicioso" },
                    { 122, "I", 1, 12, "Popular" },
                    { 123, "S", 2, 12, "Equilibrado" },
                    { 124, "C", 3, 12, "Lógico" },
                    { 131, "D", 1, 13, "Enérgico" },
                    { 132, "I", 2, 13, "Falante" },
                    { 133, "S", 3, 13, "Conciliador" },
                    { 134, "C", 4, 13, "Reservado" },
                    { 141, "D", 2, 14, "Impaciente" },
                    { 142, "I", 3, 14, "Impulsivo" },
                    { 143, "S", 4, 14, "Acomodado" },
                    { 144, "C", 1, 14, "Crítico" },
                    { 151, "D", 3, 15, "Líder" },
                    { 152, "I", 4, 15, "Motivador" },
                    { 153, "S", 1, 15, "Apoiador" },
                    { 154, "C", 2, 15, "Planejador" },
                    { 161, "D", 4, 16, "Pioneiro" },
                    { 162, "I", 1, 16, "Encantador" },
                    { 163, "S", 2, 16, "Confiável" },
                    { 164, "C", 3, 16, "Correto" },
                    { 171, "D", 1, 17, "Desafiador" },
                    { 172, "I", 2, 17, "Extrovertido" },
                    { 173, "S", 3, 17, "Sereno" },
                    { 174, "C", 4, 17, "Formal" },
                    { 181, "D", 2, 18, "Prático" },
                    { 182, "I", 3, 18, "Criativo" },
                    { 183, "S", 4, 18, "Dedicado" },
                    { 184, "C", 1, 18, "Rigoroso" },
                    { 191, "D", 3, 19, "Autoconfiante" },
                    { 192, "I", 4, 19, "Envolvente" },
                    { 193, "S", 1, 19, "Modesto" },
                    { 194, "C", 2, 19, "Ponderado" },
                    { 201, "D", 4, 20, "Realizador" },
                    { 202, "I", 1, 20, "Alegre" },
                    { 203, "S", 2, 20, "Harmonioso" },
                    { 204, "C", 3, 20, "Exato" },
                    { 211, "D", 1, 21, "Arrojado" },
                    { 212, "I", 2, 21, "Influente" },
                    { 213, "S", 3, 21, "Persistente" },
                    { 214, "C", 4, 21, "Diplomático" },
                    { 221, "D", 2, 22, "Dominante" },
                    { 222, "I", 3, 22, "Amigável" },
                    { 223, "S", 4, 22, "Atencioso" },
                    { 224, "C", 1, 22, "Investigativo" },
                    { 231, "D", 3, 23, "Rápido" },
                    { 232, "I", 4, 23, "Convincente" },
                    { 233, "S", 1, 23, "Estável" },
                    { 234, "C", 2, 23, "Precavido" },
                    { 241, "D", 4, 24, "Focado em resultados" },
                    { 242, "I", 1, 24, "Focado em pessoas" },
                    { 243, "S", 2, 24, "Focado em harmonia" },
                    { 244, "C", 3, 24, "Focado em qualidade" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_avaliacao_respostas_avaliacao_id_questao_id",
                table: "avaliacao_respostas",
                columns: new[] { "avaliacao_id", "questao_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_avaliacao_respostas_mais_alternativa_id",
                table: "avaliacao_respostas",
                column: "mais_alternativa_id");

            migrationBuilder.CreateIndex(
                name: "ix_avaliacao_respostas_menos_alternativa_id",
                table: "avaliacao_respostas",
                column: "menos_alternativa_id");

            migrationBuilder.CreateIndex(
                name: "ix_avaliacao_respostas_questao_id",
                table: "avaliacao_respostas",
                column: "questao_id");

            migrationBuilder.CreateIndex(
                name: "ix_avaliacoes_colaborador_id",
                table: "avaliacoes",
                column: "colaborador_id");

            migrationBuilder.CreateIndex(
                name: "ix_avaliacoes_status",
                table: "avaliacoes",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_avaliacoes_token",
                table: "avaliacoes",
                column: "token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_colaboradores_cpf",
                table: "colaboradores",
                column: "cpf",
                unique: true,
                filter: "cpf IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_colaboradores_departamento_id",
                table: "colaboradores",
                column: "departamento_id");

            migrationBuilder.CreateIndex(
                name: "ix_colaboradores_email",
                table: "colaboradores",
                column: "email");

            migrationBuilder.CreateIndex(
                name: "ix_colaboradores_empresa_id",
                table: "colaboradores",
                column: "empresa_id");

            migrationBuilder.CreateIndex(
                name: "ix_departamentos_empresa_id",
                table: "departamentos",
                column: "empresa_id");

            migrationBuilder.CreateIndex(
                name: "ix_disc_alternativas_questao_id",
                table: "disc_alternativas",
                column: "questao_id");

            migrationBuilder.CreateIndex(
                name: "ix_empresas_cnpj",
                table: "empresas",
                column: "cnpj",
                unique: true,
                filter: "cnpj IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_perfis_nome",
                table: "perfis",
                column: "nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_usuario_perfis_perfil_id",
                table: "usuario_perfis",
                column: "perfil_id");

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_email",
                table: "usuarios",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_login",
                table: "usuarios",
                column: "login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "avaliacao_respostas");

            migrationBuilder.DropTable(
                name: "usuario_perfis");

            migrationBuilder.DropTable(
                name: "avaliacoes");

            migrationBuilder.DropTable(
                name: "disc_alternativas");

            migrationBuilder.DropTable(
                name: "perfis");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "colaboradores");

            migrationBuilder.DropTable(
                name: "disc_questoes");

            migrationBuilder.DropTable(
                name: "departamentos");

            migrationBuilder.DropTable(
                name: "empresas");
        }
    }
}
