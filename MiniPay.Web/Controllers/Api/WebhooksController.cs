using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MiniPay.Application.Contratos;
using MiniPay.Infrastructure.Pagamentos;

namespace MiniPay.Web.Controllers.Api;

/// <summary>Recebe notificações autenticadas da Pagsmile.</summary>
[ApiController]
[Route("api/webhooks/pagsmile")]
public sealed class WebhooksController(IPagamentoServico servico, IOptions<PagsmileOpcoes> opcoes) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Receber(CancellationToken cancelamento)
    {
        using var leitor = new StreamReader(Request.Body, Encoding.UTF8);
        var corpoOriginal = await leitor.ReadToEndAsync(cancelamento);
        if (!AssinaturaValida(corpoOriginal, Request.Headers["Pagsmile-Signature"].ToString(), opcoes.Value.ChaveSeguranca))
            return Unauthorized();

        using var documento = JsonDocument.Parse(corpoOriginal);
        var raiz = documento.RootElement;
        if (!decimal.TryParse(Obter(raiz, "amount"), NumberStyles.Number, CultureInfo.InvariantCulture, out var valor))
            return BadRequest();

        var atualizado = await servico.AtualizarPorNotificacaoAsync(
            Obter(raiz, "out_trade_no"), Obter(raiz, "trade_no"), Obter(raiz, "trade_status"),
            valor, Obter(raiz, "currency"), $"{Obter(raiz, "trade_no")}:{Obter(raiz, "trade_status")}:{Obter(raiz, "timestamp")}", cancelamento);
        return atualizado ? Content("success") : BadRequest();
    }

    private static bool AssinaturaValida(string corpo, string cabecalho, string chave)
    {
        if (string.IsNullOrWhiteSpace(chave)) return false;
        var partes = cabecalho.Split(',', StringSplitOptions.TrimEntries)
            .Select(parte => parte.Split('=', 2)).Where(parte => parte.Length == 2)
            .ToDictionary(parte => parte[0], parte => parte[1]);
        if (!partes.TryGetValue("t", out var textoTempo) || !long.TryParse(textoTempo, out var tempo) ||
            !partes.TryGetValue("v2", out var assinatura)) return false;
        if (Math.Abs(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - tempo) > 300) return false;

        var esperada = Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(chave), Encoding.UTF8.GetBytes(corpo)));
        return CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(esperada), Encoding.ASCII.GetBytes(assinatura.ToLowerInvariant()));
    }

    private static string Obter(JsonElement elemento, string nome) =>
        elemento.TryGetProperty(nome, out var propriedade) ? propriedade.GetString() ?? string.Empty : string.Empty;
}
