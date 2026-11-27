using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniPay.Infrastructure.Persistencia;

namespace MiniPay.Tests.Servicos;

/// <summary>Mantém uma conexão SQLite em memória durante cada teste.</summary>
internal sealed class AmbienteBanco : IAsyncDisposable
{
    private readonly SqliteConnection conexao;
    public ContextoBancoDados Contexto { get; }

    private AmbienteBanco(SqliteConnection conexao, ContextoBancoDados contexto)
    {
        this.conexao = conexao;
        Contexto = contexto;
    }

    public static async Task<AmbienteBanco> CriarAsync()
    {
        var conexao = new SqliteConnection("Data Source=:memory:");
        await conexao.OpenAsync();
        var opcoes = new DbContextOptionsBuilder<ContextoBancoDados>().UseSqlite(conexao).Options;
        var contexto = new ContextoBancoDados(opcoes);
        await contexto.Database.EnsureCreatedAsync();
        return new AmbienteBanco(conexao, contexto);
    }

    public async ValueTask DisposeAsync()
    {
        await Contexto.DisposeAsync();
        await conexao.DisposeAsync();
    }
}
