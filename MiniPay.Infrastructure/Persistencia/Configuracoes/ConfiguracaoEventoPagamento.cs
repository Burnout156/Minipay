using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniPay.Domain.Entidades;

namespace MiniPay.Infrastructure.Persistencia.Configuracoes;

/// <summary>Define o mapeamento da entidade <see cref="EventoPagamento"/> no SQLite.</summary>
internal sealed class ConfiguracaoEventoPagamento : IEntityTypeConfiguration<EventoPagamento>
{
    public void Configure(EntityTypeBuilder<EventoPagamento> construtor)
    {
        construtor.ToTable("EventosPagamento");
        construtor.HasKey(evento => evento.Id);
        construtor.Property(evento => evento.TipoEvento).HasMaxLength(100).IsRequired();
        construtor.Property(evento => evento.EventoExternoId).HasMaxLength(150);
        construtor.Property(evento => evento.Descricao).HasMaxLength(500);
        construtor.Property(evento => evento.CriadoEm).IsRequired();
        construtor.HasIndex(evento => evento.PagamentoId);
        construtor.HasIndex(evento => new { evento.PagamentoId, evento.EventoExternoId }).IsUnique();
        construtor.HasOne(evento => evento.Pagamento)
            .WithMany(pagamento => pagamento.Eventos)
            .HasForeignKey(evento => evento.PagamentoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
