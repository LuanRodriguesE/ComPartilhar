using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Compartilhar.Migrations
{
    /// <inheritdoc />
    public partial class AddCodigoRetiradaToTabelaDoacoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CodigoRetirada",
                table: "TabelaDoacoes",
                type: "nvarchar(6)",
                maxLength: 6,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodigoRetirada",
                table: "TabelaDoacoes");
        }
    }
}
