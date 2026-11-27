using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniPay.Domain.Entidades;
using MiniPay.Domain.ObjetosValor;

namespace MiniPay.Infrastructure.Persistencia.Configuracoes;

/// <summary>Define o mapeamento da entidade <see cref="Cobranca"/> no SQLite.</summary>
internal sealed class ConfiguracaoCobranca : IEntityTypeConfiguration<Cobranca>
{
    public void Configure(EntityTypeBuilder<Cobranca> construtor)
    {
        construtor.ToTable("Cobrancas", tabela =>
            tabela.HasCheckConstraint("CK_Cobrancas_Valor_Positivo", "\"Valor\" > 0"));
        construtor.HasKey(cobranca => cobranca.Id);
        construtor.Property(cobranca => cobranca.Descricao).HasMaxLength(200).IsRequired();
        // O SQLite armazena o valor como centavos inteiros para evitar imprecisão monetária.
        construtor.Property(cobranca => cobranca.Valor)
            .HasConversion(valor => decimal.ToInt64(valor * 100), valor => valor / 100m)
            .IsRequired();
        construtor.Property(cobranca => cobranca.Moeda)
            .HasConversion(moeda => moeda.Codigo, codigo => Moeda.Obter(codigo))
            .HasMaxLength(3).IsRequired();
        construtor.Property(cobranca => cobranca.Situacao).IsRequired();
        construtor.Property(cobranca => cobranca.CriadaEm).IsRequired();
        construtor.HasIndex(cobranca => cobranca.ClienteId);
        construtor.HasIndex(cobranca => cobranca.Situacao);
        construtor.HasOne(cobranca => cobranca.Cliente)
            .WithMany(cliente => cliente.Cobrancas)
            .HasForeignKey(cobranca => cobranca.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
