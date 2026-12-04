using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RaizesDoNordeste.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PagamentoFormaECodigoTransacao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CodigoTransacao",
                table: "Pagamentos",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FormaPagamento",
                table: "Pagamentos",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "PIX");

            migrationBuilder.AddColumn<int>(
                name: "Tentativas",
                table: "Pagamentos",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodigoTransacao",
                table: "Pagamentos");

            migrationBuilder.DropColumn(
                name: "FormaPagamento",
                table: "Pagamentos");

            migrationBuilder.DropColumn(
                name: "Tentativas",
                table: "Pagamentos");
        }
    }
}
