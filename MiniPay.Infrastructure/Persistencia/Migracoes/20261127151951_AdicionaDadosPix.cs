using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniPay.Infrastructure.Persistencia.Migracoes
{
    /// <inheritdoc />
    public partial class AdicionaDadosPix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CodigoPix",
                table: "Pagamentos",
                type: "TEXT",
                maxLength: 1024,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImagemCodigoPix",
                table: "Pagamentos",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodigoPix",
                table: "Pagamentos");

            migrationBuilder.DropColumn(
                name: "ImagemCodigoPix",
                table: "Pagamentos");
        }
    }
}
