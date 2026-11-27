using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MiniPay.Application.Excecoes;
using MiniPay.Application.Modelos;
using MiniPay.Domain.Entidades;
using MiniPay.Infrastructure.Persistencia;
using MiniPay.Infrastructure.Servicos;

namespace MiniPay.Tests.Servicos;

/// <summary>Testa as regras essenciais da criação de cobranças.</summary>
public sealed class CobrancaServicoTests
{
    [Fact]
    public async Task Criar_deve_persistir_cobranca_com_descricao_normalizada()
    {
        await using var ambiente = await AmbienteBanco.CriarAsync();
        var cliente = new Cliente { Nome = "Cliente", Email = "cliente@teste.com" };
        ambiente.Contexto.Clientes.Add(cliente);
        await ambiente.Contexto.SaveChangesAsync();
        var servico = new CobrancaServico(ambiente.Contexto);

        var cobranca = await servico.CriarAsync(new CobrancaEntrada
        {
            ClienteId = cliente.Id, Descricao = "  Serviço mensal  ", Valor = 25.90m
        });

        Assert.Equal("Serviço mensal", cobranca.Descricao);
        Assert.Equal(25.90m, cobranca.Valor);
        Assert.NotEqual(Guid.Empty, cobranca.Id);
        Assert.Single(ambiente.Contexto.Cobrancas);
    }

    [Fact]
    public async Task Criar_deve_rejeitar_cliente_inexistente()
    {
        await using var ambiente = await AmbienteBanco.CriarAsync();
        var servico = new CobrancaServico(ambiente.Contexto);

        await Assert.ThrowsAsync<RegraNegocioException>(() => servico.CriarAsync(new CobrancaEntrada
        {
            ClienteId = Guid.NewGuid(), Descricao = "Serviço", Valor = 10m
        }));
    }

    [Fact]
    public async Task Criar_deve_rejeitar_mais_de_duas_casas_decimais()
    {
        await using var ambiente = await AmbienteBanco.CriarAsync();
        var cliente = new Cliente { Nome = "Cliente", Email = "cliente@teste.com" };
        ambiente.Contexto.Clientes.Add(cliente);
        await ambiente.Contexto.SaveChangesAsync();
        var servico = new CobrancaServico(ambiente.Contexto);

        await Assert.ThrowsAsync<RegraNegocioException>(() => servico.CriarAsync(new CobrancaEntrada
        {
            ClienteId = cliente.Id, Descricao = "Serviço", Valor = 10.999m
        }));
    }

    [Fact]
    public async Task Criar_deve_rejeitar_vencimento_no_passado()
    {
        await using var ambiente = await AmbienteBanco.CriarAsync();
        var cliente = new Cliente { Nome = "Cliente", Email = "cliente@teste.com" };
        ambiente.Contexto.Clientes.Add(cliente);
        await ambiente.Contexto.SaveChangesAsync();
        var servico = new CobrancaServico(ambiente.Contexto);

        await Assert.ThrowsAsync<RegraNegocioException>(() => servico.CriarAsync(new CobrancaEntrada
        {
            ClienteId = cliente.Id,
            Descricao = "Serviço",
            Valor = 10m,
            VencimentoEm = DateTime.UtcNow.Date.AddDays(-1)
        }));
    }
}
