using Microsoft.EntityFrameworkCore;
using MiniPay.Application.Contratos;
using MiniPay.Application.Excecoes;
using MiniPay.Application.Modelos;
using MiniPay.Domain.Entidades;
using MiniPay.Infrastructure.Persistencia;

namespace MiniPay.Infrastructure.Servicos;

/// <summary>Implementa as regras de criação e consulta de cobranças.</summary>
public sealed class CobrancaServico(ContextoBancoDados contexto) : ICobrancaServico
{
    public async Task<IReadOnlyList<Cobranca>> ListarAsync(CancellationToken cancelamento = default) =>
        await contexto.Cobrancas.AsNoTracking().Include(cobranca => cobranca.Cliente)
            .OrderByDescending(cobranca => cobranca.CriadaEm).ToListAsync(cancelamento);

    public Task<Cobranca?> ObterAsync(Guid id, CancellationToken cancelamento = default) =>
        contexto.Cobrancas.AsNoTracking().Include(cobranca => cobranca.Cliente)
            .Include(cobranca => cobranca.Pagamentos)
            .FirstOrDefaultAsync(cobranca => cobranca.Id == id, cancelamento);

    public async Task<Cobranca> CriarAsync(CobrancaEntrada entrada, CancellationToken cancelamento = default)
    {
        if (!await contexto.Clientes.AnyAsync(cliente => cliente.Id == entrada.ClienteId, cancelamento))
            throw new RegraNegocioException("O cliente informado não existe.");

        if (decimal.Round(entrada.Valor, 2) != entrada.Valor)
            throw new RegraNegocioException("O valor deve possuir no máximo duas casas decimais.");

        if (entrada.VencimentoEm is not null && entrada.VencimentoEm.Value.Date < DateTime.UtcNow.Date)
            throw new RegraNegocioException("A data de vencimento não pode estar no passado.");

        var cobranca = new Cobranca
        {
            ClienteId = entrada.ClienteId,
            Descricao = entrada.Descricao.Trim(),
            Valor = entrada.Valor,
            VencimentoEm = entrada.VencimentoEm?.Date.ToUniversalTime()
        };

        contexto.Cobrancas.Add(cobranca);
        await contexto.SaveChangesAsync(cancelamento);
        return cobranca;
    }
}
