using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniPay.Domain.Entidades;
using MiniPay.Domain.ObjetosValor;

namespace MiniPay.Infrastructure.Persistencia.Configuracoes;

/// <summary>Define o mapeamento da entidade <see cref="Pagamento"/> no SQLite.</summary>
internal sealed class ConfiguracaoPagamento : IEntityTypeConfiguration<Pagamento>
{
    public void Configure(EntityTypeBuilder<Pagamento> construtor)
    {
        construtor.ToTable("Pagamentos", tabela =>
            tabela.HasCheckConstraint("CK_Pagamentos_Valor_Positivo", "\"Valor\" > 0"));
        construtor.HasKey(pagamento => pagamento.Id);
        construtor.Property(pagamento => pagamento.PagamentoExternoId).HasMaxLength(150);
        // O SQLite armazena o valor como centavos inteiros para evitar imprecisão monetária.
        construtor.Property(pagamento => pagamento.Valor)
            .HasConversion(valor => decimal.ToInt64(valor * 100), valor => valor / 100m)
            .IsRequired();
        construtor.Property(pagamento => pagamento.Moeda)
            .HasConversion(moeda => moeda.Codigo, codigo => Moeda.Obter(codigo))
            .HasMaxLength(3).IsRequired();
        construtor.Property(pagamento => pagamento.UrlCheckout).HasMaxLength(2048);
        construtor.Property(pagamento => pagamento.CodigoPix).HasMaxLength(1024);
        construtor.Property(pagamento => pagamento.ImagemCodigoPix);
        construtor.Property(pagamento => pagamento.MotivoFalha).HasMaxLength(500);
        construtor.Property(pagamento => pagamento.CriadoEm).IsRequired();
        construtor.HasIndex(pagamento => pagamento.CobrancaId);
        construtor.HasIndex(pagamento => pagamento.Situacao);
        construtor.HasIndex(pagamento => new { pagamento.Gateway, pagamento.PagamentoExternoId }).IsUnique();
        // Impede duas tentativas pendentes ou em processamento para a mesma cobrança.
        construtor.HasIndex(pagamento => pagamento.CobrancaId)
            .IsUnique()
            .HasFilter("\"Situacao\" IN (0, 1)");
        construtor.HasOne(pagamento => pagamento.Cobranca)
            .WithMany(cobranca => cobranca.Pagamentos)
            .HasForeignKey(pagamento => pagamento.CobrancaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
