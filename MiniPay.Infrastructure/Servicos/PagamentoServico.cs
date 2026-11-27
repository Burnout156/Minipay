using Microsoft.EntityFrameworkCore;
using MiniPay.Application.Contratos;
using MiniPay.Application.Excecoes;
using MiniPay.Domain.Entidades;
using MiniPay.Domain.Enumeracoes;
using MiniPay.Infrastructure.Persistencia;

namespace MiniPay.Infrastructure.Servicos;

/// <summary>Aplica as regras de pagamento e mantém cobrança, tentativa e eventos consistentes.</summary>
public sealed class PagamentoServico(ContextoBancoDados contexto, IGatewayPagamento gateway) : IPagamentoServico
{
    public async Task<IReadOnlyList<Pagamento>> ListarAsync(CancellationToken cancelamento = default) =>
        await contexto.Pagamentos.AsNoTracking().Include(pagamento => pagamento.Cobranca)
            .ThenInclude(cobranca => cobranca.Cliente)
            .OrderByDescending(pagamento => pagamento.CriadoEm).ToListAsync(cancelamento);

    public Task<Pagamento?> ObterAsync(Guid id, CancellationToken cancelamento = default) =>
        contexto.Pagamentos.AsNoTracking().Include(pagamento => pagamento.Cobranca)
            .ThenInclude(cobranca => cobranca.Cliente).Include(pagamento => pagamento.Eventos)
            .FirstOrDefaultAsync(pagamento => pagamento.Id == id, cancelamento);

    public async Task<Pagamento> IniciarPixAsync(Guid cobrancaId, CancellationToken cancelamento = default)
    {
        var cobranca = await contexto.Cobrancas.Include(item => item.Cliente)
            .FirstOrDefaultAsync(item => item.Id == cobrancaId, cancelamento)
            ?? throw new RegraNegocioException("A cobrança informada não existe.");

        if (cobranca.Situacao != SituacaoCobranca.Pendente)
            throw new RegraNegocioException("Somente cobranças pendentes podem receber pagamentos.");

        var existeTentativaAtiva = await contexto.Pagamentos.AnyAsync(
            pagamento => pagamento.CobrancaId == cobrancaId &&
                (pagamento.Situacao == SituacaoPagamento.Pendente || pagamento.Situacao == SituacaoPagamento.Processando),
            cancelamento);
        if (existeTentativaAtiva)
            throw new RegraNegocioException("Já existe uma tentativa de pagamento ativa para esta cobrança.");

        var pagamento = new Pagamento
        {
            CobrancaId = cobranca.Id,
            Cobranca = cobranca,
            Gateway = GatewayPagamento.JuntosSeFaz,
            Metodo = MetodoPagamento.Pix,
            Valor = cobranca.Valor,
            Moeda = cobranca.Moeda
        };
        contexto.Pagamentos.Add(pagamento);
        contexto.EventosPagamento.Add(CriarEvento(pagamento, null, SituacaoPagamento.Pendente, "Pagamento criado."));

        try
        {
            await contexto.SaveChangesAsync(cancelamento);
        }
        catch (DbUpdateException excecao)
        {
            throw new RegraNegocioException($"Não foi possível criar a tentativa: {excecao.GetBaseException().Message}");
        }

        try
        {
            var resultado = await gateway.CriarPixAsync(pagamento, cancelamento);
            var situacaoAnterior = pagamento.Situacao;
            pagamento.PagamentoExternoId = resultado.IdentificadorExterno;
            pagamento.Situacao = resultado.Situacao;
            pagamento.UrlCheckout = resultado.UrlCheckout;
            pagamento.CodigoPix = resultado.CodigoPix;
            pagamento.ImagemCodigoPix = resultado.ImagemCodigoPix;
            pagamento.AtualizadoEm = DateTime.UtcNow;
            if (resultado.Situacao == SituacaoPagamento.Pago)
            {
                pagamento.PagoEm = DateTime.UtcNow;
                pagamento.Cobranca.Situacao = SituacaoCobranca.Paga;
            }
            contexto.EventosPagamento.Add(CriarEvento(
                pagamento, situacaoAnterior, resultado.Situacao, "Pagamento enviado ao Sandbox Juntos Se Faz."));
            await contexto.SaveChangesAsync(cancelamento);
            return pagamento;
        }
        catch (FalhaGatewayException excecao) when (excecao.InnerException is TaskCanceledException or HttpRequestException)
        {
            // O resultado externo é incerto; a tentativa permanece ativa para evitar um POST duplicado.
            pagamento.Situacao = SituacaoPagamento.Processando;
            pagamento.MotivoFalha = "Resultado externo incerto; é necessário reconciliar antes de tentar novamente.";
            pagamento.AtualizadoEm = DateTime.UtcNow;
            await contexto.SaveChangesAsync(cancelamento);
            throw;
        }
        catch
        {
            pagamento.Situacao = SituacaoPagamento.Falhou;
            pagamento.MotivoFalha = "Não foi possível iniciar o pagamento.";
            pagamento.AtualizadoEm = DateTime.UtcNow;
            await contexto.SaveChangesAsync(cancelamento);
            throw;
        }
    }

    public async Task<bool> AtualizarPorNotificacaoAsync(
        string referenciaInterna,
        string identificadorExterno,
        string situacaoExterna,
        decimal valor,
        string moeda,
        string? eventoExternoId,
        CancellationToken cancelamento = default)
    {
        if (!Guid.TryParse(referenciaInterna, out var pagamentoId)) return false;

        await using var transacao = await contexto.Database.BeginTransactionAsync(cancelamento);
        var pagamento = await contexto.Pagamentos.Include(item => item.Cobranca)
            .FirstOrDefaultAsync(item => item.Id == pagamentoId, cancelamento);
        if (pagamento is null || pagamento.Valor != valor || pagamento.Moeda.Codigo != moeda ||
            (!string.IsNullOrEmpty(pagamento.PagamentoExternoId) && pagamento.PagamentoExternoId != identificadorExterno))
            return false;

        if (!string.IsNullOrEmpty(eventoExternoId) && await contexto.EventosPagamento.AnyAsync(
                evento => evento.PagamentoId == pagamento.Id && evento.EventoExternoId == eventoExternoId, cancelamento))
            return true;

        var novaSituacao = MapearSituacao(situacaoExterna);
        if (novaSituacao is null) return false;

        var situacaoAnterior = pagamento.Situacao;
        pagamento.PagamentoExternoId ??= identificadorExterno;
        pagamento.Situacao = novaSituacao.Value;
        pagamento.AtualizadoEm = DateTime.UtcNow;
        if (novaSituacao == SituacaoPagamento.Pago)
        {
            pagamento.PagoEm ??= DateTime.UtcNow;
            pagamento.Cobranca.Situacao = SituacaoCobranca.Paga;
        }

        contexto.EventosPagamento.Add(CriarEvento(
            pagamento, situacaoAnterior, novaSituacao.Value, $"Notificação Pagsmile: {situacaoExterna}.", eventoExternoId));
        await contexto.SaveChangesAsync(cancelamento);
        await transacao.CommitAsync(cancelamento);
        return true;
    }

    private static SituacaoPagamento? MapearSituacao(string situacao) => situacao.ToUpperInvariant() switch
    {
        "SUCCESS" => SituacaoPagamento.Pago,
        "AUTHORIZED" or "PROCESSING" or "RISK_CONTROLLING" => SituacaoPagamento.Processando,
        "CANCEL" => SituacaoPagamento.Cancelado,
        "EXPIRED" => SituacaoPagamento.Expirado,
        "REFUSED" or "REFUSE_FAILED" => SituacaoPagamento.Falhou,
        "REFUNDED" => SituacaoPagamento.Reembolsado,
        _ => null
    };

    private static EventoPagamento CriarEvento(
        Pagamento pagamento,
        SituacaoPagamento? anterior,
        SituacaoPagamento nova,
        string descricao,
        string? eventoExternoId = null) => new()
    {
        PagamentoId = pagamento.Id,
        Pagamento = pagamento,
        TipoEvento = "ALTERACAO_SITUACAO",
        SituacaoAnterior = anterior,
        NovaSituacao = nova,
        EventoExternoId = eventoExternoId,
        Descricao = descricao
    };
}
