using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniPay.Infrastructure.Persistencia.Migracoes
{
    /// <inheritdoc />
    public partial class EstruturaInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 254, nullable: false),
                    Documento = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Telefone = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cobrancas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ClienteId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Valor = table.Column<long>(type: "INTEGER", nullable: false),
                    Moeda = table.Column<string>(type: "TEXT", maxLength: 3, nullable: false),
                    Situacao = table.Column<int>(type: "INTEGER", nullable: false),
                    CriadaEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    VencimentoEm = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cobrancas", x => x.Id);
                    table.CheckConstraint("CK_Cobrancas_Valor_Positivo", "\"Valor\" > 0");
                    table.ForeignKey(
                        name: "FK_Cobrancas_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pagamentos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CobrancaId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PagamentoExternoId = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    Gateway = table.Column<int>(type: "INTEGER", nullable: false),
                    Metodo = table.Column<int>(type: "INTEGER", nullable: false),
                    Situacao = table.Column<int>(type: "INTEGER", nullable: false),
                    Valor = table.Column<long>(type: "INTEGER", nullable: false),
                    Moeda = table.Column<string>(type: "TEXT", maxLength: 3, nullable: false),
                    UrlCheckout = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: true),
                    MotivoFalha = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "TEXT", nullable: true),
                    PagoEm = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pagamentos", x => x.Id);
                    table.CheckConstraint("CK_Pagamentos_Valor_Positivo", "\"Valor\" > 0");
                    table.ForeignKey(
                        name: "FK_Pagamentos_Cobrancas_CobrancaId",
                        column: x => x.CobrancaId,
                        principalTable: "Cobrancas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EventosPagamento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    PagamentoId = table.Column<Guid>(type: "TEXT", nullable: false),
                    TipoEvento = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    SituacaoAnterior = table.Column<int>(type: "INTEGER", nullable: true),
                    NovaSituacao = table.Column<int>(type: "INTEGER", nullable: false),
                    EventoExternoId = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    Descricao = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventosPagamento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventosPagamento_Pagamentos_PagamentoId",
                        column: x => x.PagamentoId,
                        principalTable: "Pagamentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Email",
                table: "Clientes",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Cobrancas_ClienteId",
                table: "Cobrancas",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Cobrancas_Situacao",
                table: "Cobrancas",
                column: "Situacao");

            migrationBuilder.CreateIndex(
                name: "IX_EventosPagamento_PagamentoId",
                table: "EventosPagamento",
                column: "PagamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_EventosPagamento_PagamentoId_EventoExternoId",
                table: "EventosPagamento",
                columns: new[] { "PagamentoId", "EventoExternoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pagamentos_CobrancaId",
                table: "Pagamentos",
                column: "CobrancaId",
                unique: true,
                filter: "\"Situacao\" IN (0, 1)");

            migrationBuilder.CreateIndex(
                name: "IX_Pagamentos_Gateway_PagamentoExternoId",
                table: "Pagamentos",
                columns: new[] { "Gateway", "PagamentoExternoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pagamentos_Situacao",
                table: "Pagamentos",
                column: "Situacao");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventosPagamento");

            migrationBuilder.DropTable(
                name: "Pagamentos");

            migrationBuilder.DropTable(
                name: "Cobrancas");

            migrationBuilder.DropTable(
                name: "Clientes");
        }
    }
}
