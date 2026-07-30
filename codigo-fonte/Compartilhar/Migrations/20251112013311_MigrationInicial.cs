using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Compartilhar.Migrations
{
    /// <inheritdoc />
    public partial class MigrationInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TabelaCategorias",
                columns: table => new
                {
                    CategoriaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Tipo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TabelaCategorias", x => x.CategoriaId);
                });

            migrationBuilder.CreateTable(
                name: "TabelaDoadores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeEstabelecimento = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CNPJ = table.Column<string>(type: "nvarchar(18)", maxLength: 18, nullable: false),
                    Telefone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Endereco = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Bairro = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Cidade = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Senha = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    HorarioAbertura = table.Column<TimeSpan>(type: "time", nullable: false),
                    HorarioFechamento = table.Column<TimeSpan>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TabelaDoadores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TabelaReceptores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Telefone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Endereco = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Bairro = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Cidade = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Senha = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TabelaReceptores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TabelaAvaliacoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoadorId = table.Column<int>(type: "int", nullable: false),
                    ReceptorId = table.Column<int>(type: "int", nullable: false),
                    Nota = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Comentario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataAvaliacao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TabelaAvaliacoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TabelaAvaliacoes_TabelaDoadores_DoadorId",
                        column: x => x.DoadorId,
                        principalTable: "TabelaDoadores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TabelaAvaliacoes_TabelaReceptores_ReceptorId",
                        column: x => x.ReceptorId,
                        principalTable: "TabelaReceptores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TabelaDoacoes",
                columns: table => new
                {
                    DoacaoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoadorId = table.Column<int>(type: "int", nullable: false),
                    ReceptorId = table.Column<int>(type: "int", nullable: true),
                    CategoriaId = table.Column<int>(type: "int", nullable: false),
                    TipoEstabelecimento = table.Column<int>(type: "int", nullable: false),
                    Titulo = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Quantidade = table.Column<double>(type: "float", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataExpiracao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Tamanho = table.Column<int>(type: "int", nullable: true),
                    Genero = table.Column<int>(type: "int", nullable: true),
                    FaixaEtaria = table.Column<int>(type: "int", nullable: true),
                    UnidadeMedida = table.Column<int>(type: "int", nullable: true),
                    Validade = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TabelaDoacoes", x => x.DoacaoId);
                    table.ForeignKey(
                        name: "FK_TabelaDoacoes_TabelaCategorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "TabelaCategorias",
                        principalColumn: "CategoriaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TabelaDoacoes_TabelaDoadores_DoadorId",
                        column: x => x.DoadorId,
                        principalTable: "TabelaDoadores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TabelaDoacoes_TabelaReceptores_ReceptorId",
                        column: x => x.ReceptorId,
                        principalTable: "TabelaReceptores",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TabelaAvaliacoes_DoadorId",
                table: "TabelaAvaliacoes",
                column: "DoadorId");

            migrationBuilder.CreateIndex(
                name: "IX_TabelaAvaliacoes_ReceptorId",
                table: "TabelaAvaliacoes",
                column: "ReceptorId");

            migrationBuilder.CreateIndex(
                name: "IX_TabelaDoacoes_CategoriaId",
                table: "TabelaDoacoes",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_TabelaDoacoes_DoadorId",
                table: "TabelaDoacoes",
                column: "DoadorId");

            migrationBuilder.CreateIndex(
                name: "IX_TabelaDoacoes_ReceptorId",
                table: "TabelaDoacoes",
                column: "ReceptorId");

            migrationBuilder.CreateIndex(
                name: "IX_TabelaDoadores_CNPJ",
                table: "TabelaDoadores",
                column: "CNPJ",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TabelaDoadores_Email",
                table: "TabelaDoadores",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TabelaReceptores_Email",
                table: "TabelaReceptores",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TabelaAvaliacoes");

            migrationBuilder.DropTable(
                name: "TabelaDoacoes");

            migrationBuilder.DropTable(
                name: "TabelaCategorias");

            migrationBuilder.DropTable(
                name: "TabelaDoadores");

            migrationBuilder.DropTable(
                name: "TabelaReceptores");
        }
    }
}
