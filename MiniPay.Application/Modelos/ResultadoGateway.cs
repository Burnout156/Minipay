using MiniPay.Domain.Enumeracoes;

namespace MiniPay.Application.Modelos;

/// <summary>Resultado normalizado devolvido por um gateway de pagamento.</summary>
public sealed record ResultadoGateway(
    string IdentificadorExterno,
    SituacaoPagamento Situacao,
    string? UrlCheckout,
    string? CodigoPix,
    string? ImagemCodigoPix);
