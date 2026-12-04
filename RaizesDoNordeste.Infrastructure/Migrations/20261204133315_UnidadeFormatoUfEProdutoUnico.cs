using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RaizesDoNordeste.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UnidadeFormatoUfEProdutoUnico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Unidades_Nome",
                table: "Unidades");

            migrationBuilder.DropIndex(
                name: "IX_Produtos_UnidadeId",
                table: "Produtos");

            migrationBuilder.AddColumn<bool>(
                name: "Ativa",
                table: "Unidades",
                type: "INTEGER",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "Formato",
                table: "Unidades",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "CozinhaCompleta");

            migrationBuilder.AddColumn<string>(
                name: "Uf",
                table: "Unidades",
                type: "TEXT",
                maxLength: 2,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Unidades_Nome",
                table: "Unidades",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Unidades_Uf",
                table: "Unidades",
                column: "Uf");

            migrationBuilder.CreateIndex(
                name: "IX_Produtos_UnidadeId_Nome",
                table: "Produtos",
                columns: new[] { "UnidadeId", "Nome" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Unidades_Nome",
                table: "Unidades");

            migrationBuilder.DropIndex(
                name: "IX_Unidades_Uf",
                table: "Unidades");

            migrationBuilder.DropIndex(
                name: "IX_Produtos_UnidadeId_Nome",
                table: "Produtos");

            migrationBuilder.DropColumn(
                name: "Ativa",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "Formato",
                table: "Unidades");

            migrationBuilder.DropColumn(
                name: "Uf",
                table: "Unidades");

            migrationBuilder.CreateIndex(
                name: "IX_Unidades_Nome",
                table: "Unidades",
                column: "Nome");

            migrationBuilder.CreateIndex(
                name: "IX_Produtos_UnidadeId",
                table: "Produtos",
                column: "UnidadeId");
        }
    }
}
