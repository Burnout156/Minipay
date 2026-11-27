using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniPay.Domain.Entidades;
using MiniPay.Domain.ObjetosValor;

namespace MiniPay.Infrastructure.Persistencia.Configuracoes;

/// <summary>Define o mapeamento da entidade <see cref="Cliente"/> no SQLite.</summary>
internal sealed class ConfiguracaoCliente : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> construtor)
    {
        construtor.ToTable("Clientes");
        construtor.HasKey(cliente => cliente.Id);
        construtor.Property(cliente => cliente.Nome).HasMaxLength(150).IsRequired();
        construtor.Property(cliente => cliente.Email).HasMaxLength(254).IsRequired();
        construtor.Property(cliente => cliente.Documento)
            .HasConversion(documento => documento!.Numero, numero => DocumentoFiscal.Criar(numero))
            .HasMaxLength(14);
        construtor.Property(cliente => cliente.Telefone).HasMaxLength(20);
        construtor.Property(cliente => cliente.CriadoEm).IsRequired();
        construtor.HasIndex(cliente => cliente.Email);
    }
}
