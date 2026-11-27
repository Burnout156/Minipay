using System.ComponentModel.DataAnnotations;

namespace MiniPay.Infrastructure.Pagamentos;

/// <summary>Configurações necessárias para acessar o Sandbox da Pagsmile.</summary>
public sealed class PagsmileOpcoes
{
    public const string Secao = "Pagamentos:Pagsmile";

    /// <summary>Endereço base do ambiente de pagamento.</summary>
    [Required, Url]
    public string BaseUrl { get; set; } = "https://gateway-test.pagsmile.com/";

    /// <summary>Identificador da aplicação fornecido pela Pagsmile.</summary>
    public string AppId { get; set; } = string.Empty;

    /// <summary>Chave secreta fornecida pela Pagsmile.</summary>
    public string ChaveSeguranca { get; set; } = string.Empty;

    /// <summary>URL pública que receberá as notificações do gateway.</summary>
    public string UrlNotificacao { get; set; } = string.Empty;
}
