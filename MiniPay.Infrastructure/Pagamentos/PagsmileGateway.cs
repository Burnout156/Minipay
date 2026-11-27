using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using MiniPay.Application.Contratos;
using MiniPay.Application.Excecoes;
using MiniPay.Application.Modelos;
using MiniPay.Domain.Entidades;
using MiniPay.Domain.Enumeracoes;

namespace MiniPay.Infrastructure.Pagamentos;

/// <summary>Adapta a API Pix da Pagsmile para o contrato interno do MiniPay.</summary>
public sealed class PagsmileGateway(HttpClient clienteHttp, IOptions<PagsmileOpcoes> opcoes) : IGatewayPagamento
{
    public async Task<ResultadoGateway> CriarPixAsync(Pagamento pagamento, CancellationToken cancelamento = default)
    {
        var configuracao = opcoes.Value;
        if (string.IsNullOrWhiteSpace(configuracao.AppId) ||
            string.IsNullOrWhiteSpace(configuracao.ChaveSeguranca) ||
            string.IsNullOrWhiteSpace(configuracao.UrlNotificacao))
            throw new FalhaGatewayException("Configure as credenciais e a URL de notificação da Pagsmile nos User Secrets.");

        var cliente = pagamento.Cobranca.Cliente;
        var documento = cliente.Documento;
        if (documento is null)
            throw new RegraNegocioException("O cliente precisa ter um CPF ou CNPJ válido para pagar com Pix.");

        var requisicao = new RequisicaoPix
        {
            AppId = configuracao.AppId,
            Referencia = pagamento.Id.ToString("N"),
            Valor = pagamento.Valor.ToString("0.00", CultureInfo.InvariantCulture),
            Assunto = Limitar(pagamento.Cobranca.Descricao, 128),
            Conteudo = Limitar(pagamento.Cobranca.Descricao, 255),
            UrlNotificacao = configuracao.UrlNotificacao,
            CompradorId = cliente.Id.ToString("N"),
            DataHora = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            Cliente = new ClientePix
            {
                Nome = cliente.Nome,
                Email = cliente.Email,
                Telefone = cliente.Telefone,
                Identificacao = new IdentificacaoPix
                {
                    Tipo = documento.Tipo.ToString().ToUpperInvariant(),
                    Numero = documento.Numero
                }
            }
        };

        using var mensagem = new HttpRequestMessage(HttpMethod.Post, "trade/pay")
        {
            Content = JsonContent.Create(requisicao)
        };
        var credencial = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{configuracao.AppId}:{configuracao.ChaveSeguranca}"));
        mensagem.Headers.Authorization = new AuthenticationHeaderValue("Basic", credencial);

        try
        {
            using var resposta = await clienteHttp.SendAsync(mensagem, cancelamento);
            var conteudo = await resposta.Content.ReadFromJsonAsync<RespostaPix>(cancellationToken: cancelamento);
            if (!resposta.IsSuccessStatusCode || conteudo?.Codigo != "10000" || string.IsNullOrWhiteSpace(conteudo.NumeroTransacao))
                throw new FalhaGatewayException(conteudo?.SubMensagem ?? "A Pagsmile recusou a criação do pagamento.");

            return new ResultadoGateway(
                conteudo.NumeroTransacao,
                MapearSituacao(conteudo.Situacao),
                conteudo.UrlPagamento,
                conteudo.CodigoQr,
                conteudo.ImagemQr);
        }
        catch (FalhaGatewayException)
        {
            throw;
        }
        catch (Exception excecao) when (excecao is HttpRequestException or TaskCanceledException)
        {
            throw new FalhaGatewayException("Não foi possível confirmar a criação do pagamento na Pagsmile.", excecao);
        }
    }

    private static SituacaoPagamento MapearSituacao(string? situacao) => situacao?.ToUpperInvariant() switch
    {
        "SUCCESS" => SituacaoPagamento.Pago,
        "PROCESSING" => SituacaoPagamento.Processando,
        "CANCEL" => SituacaoPagamento.Cancelado,
        "EXPIRED" => SituacaoPagamento.Expirado,
        "REFUSED" => SituacaoPagamento.Falhou,
        "REFUNDED" => SituacaoPagamento.Reembolsado,
        _ => SituacaoPagamento.Pendente
    };

    private static string Limitar(string valor, int tamanho) => valor.Length <= tamanho ? valor : valor[..tamanho];

    private sealed class RequisicaoPix
    {
        [JsonPropertyName("app_id")] public string AppId { get; init; } = string.Empty;
        [JsonPropertyName("method")] public string Metodo { get; } = "PIX";
        [JsonPropertyName("out_trade_no")] public string Referencia { get; init; } = string.Empty;
        [JsonPropertyName("notify_url")] public string UrlNotificacao { get; init; } = string.Empty;
        [JsonPropertyName("timestamp")] public string DataHora { get; init; } = string.Empty;
        [JsonPropertyName("subject")] public string Assunto { get; init; } = string.Empty;
        [JsonPropertyName("content")] public string Conteudo { get; init; } = string.Empty;
        [JsonPropertyName("order_amount")] public string Valor { get; init; } = string.Empty;
        [JsonPropertyName("order_currency")] public string Moeda { get; } = "BRL";
        [JsonPropertyName("buyer_id")] public string CompradorId { get; init; } = string.Empty;
        [JsonPropertyName("customer")] public ClientePix Cliente { get; init; } = new();
    }

    private sealed class ClientePix
    {
        [JsonPropertyName("name")] public string Nome { get; init; } = string.Empty;
        [JsonPropertyName("email")] public string Email { get; init; } = string.Empty;
        [JsonPropertyName("phone")] public string? Telefone { get; init; }
        [JsonPropertyName("identify")] public IdentificacaoPix Identificacao { get; init; } = new();
    }

    private sealed class IdentificacaoPix
    {
        [JsonPropertyName("type")] public string Tipo { get; init; } = string.Empty;
        [JsonPropertyName("number")] public string Numero { get; init; } = string.Empty;
    }

    private sealed class RespostaPix
    {
        [JsonPropertyName("code")] public string? Codigo { get; init; }
        [JsonPropertyName("sub_msg")] public string? SubMensagem { get; init; }
        [JsonPropertyName("trade_no")] public string? NumeroTransacao { get; init; }
        [JsonPropertyName("trade_status")] public string? Situacao { get; init; }
        [JsonPropertyName("pay_url")] public string? UrlPagamento { get; init; }
        [JsonPropertyName("qr_code")] public string? CodigoQr { get; init; }
        [JsonPropertyName("qr_code_img")] public string? ImagemQr { get; init; }
    }
}
