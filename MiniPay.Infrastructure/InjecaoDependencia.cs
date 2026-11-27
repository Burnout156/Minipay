using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniPay.Infrastructure.Persistencia;
using Microsoft.Extensions.Configuration;
using MiniPay.Application.Contratos;
using MiniPay.Infrastructure.Pagamentos;
using MiniPay.Infrastructure.Servicos;

namespace MiniPay.Infrastructure;

/// <summary>
/// Centraliza o registro dos serviços pertencentes à camada de infraestrutura.
/// </summary>
public static class InjecaoDependencia
{
    /// <summary>
    /// Registra o contexto do banco de dados configurado para utilizar SQLite.
    /// </summary>
    /// <param name="servicos">Coleção de serviços da aplicação.</param>
    /// <param name="stringConexao">String de conexão com o banco SQLite.</param>
    /// <returns>A mesma coleção para permitir chamadas encadeadas.</returns>
    public static IServiceCollection AdicionarInfraestrutura(
        this IServiceCollection servicos,
        string stringConexao,
        IConfiguration configuracao)
    {
        servicos.AddDbContext<ContextoBancoDados>(opcoes => opcoes.UseSqlite(stringConexao));
        servicos.AddScoped<IClienteServico, ClienteServico>();
        servicos.AddScoped<ICobrancaServico, CobrancaServico>();
        servicos.AddScoped<IPagamentoServico, PagamentoServico>();
        servicos.Configure<JuntosSeFazOpcoes>(configuracao.GetSection(JuntosSeFazOpcoes.Secao));
        servicos.AddHttpClient<IGatewayPagamento, JuntosSeFazGateway>((provedor, cliente) =>
        {
            var opcoes = provedor.GetRequiredService<Microsoft.Extensions.Options.IOptions<JuntosSeFazOpcoes>>().Value;
            cliente.BaseAddress = new Uri(opcoes.BaseUrl);
            cliente.Timeout = TimeSpan.FromSeconds(20);
        });
        return servicos;
    }
}
