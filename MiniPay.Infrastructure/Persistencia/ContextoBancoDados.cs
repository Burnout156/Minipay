using Microsoft.EntityFrameworkCore;
using MiniPay.Domain.Entidades;

namespace MiniPay.Infrastructure.Persistencia;

/// <summary>
/// Representa a sessão do Entity Framework Core com o banco SQLite do MiniPay.
/// </summary>
public sealed class ContextoBancoDados(DbContextOptions<ContextoBancoDados> opcoes)
    : DbContext(opcoes)
{
    /// <summary>Clientes armazenados no banco de dados.</summary>
    public DbSet<Cliente> Clientes => Set<Cliente>();

    /// <summary>Cobranças armazenadas no banco de dados.</summary>
    public DbSet<Cobranca> Cobrancas => Set<Cobranca>();

    /// <summary>Pagamentos armazenados no banco de dados.</summary>
    public DbSet<Pagamento> Pagamentos => Set<Pagamento>();

    /// <summary>Eventos de pagamento armazenados no banco de dados.</summary>
    public DbSet<EventoPagamento> EventosPagamento => Set<EventoPagamento>();

    protected override void OnModelCreating(ModelBuilder construtorModelo)
    {
        construtorModelo.ApplyConfigurationsFromAssembly(typeof(ContextoBancoDados).Assembly);
    }
}
