using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Compartilhar.Migrations
{
    /// <inheritdoc />
    public partial class adicionandonovocampoimagem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "CodigoRetirada",
                table: "TabelaDoacoes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<byte[]>(
                name: "ImagemDados",
                table: "TabelaDoacoes",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImagemTipo",
                table: "TabelaDoacoes",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagemDados",
                table: "TabelaDoacoes");

            migrationBuilder.DropColumn(
                name: "ImagemTipo",
                table: "TabelaDoacoes");

            migrationBuilder.AlterColumn<string>(
                name: "CodigoRetirada",
                table: "TabelaDoacoes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
