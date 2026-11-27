namespace MiniPay.Infrastructure.Pagamentos;

/// <summary>Configurações para acesso ao ambiente Sandbox do Juntos Se Faz.</summary>
public sealed class JuntosSeFazOpcoes
{
    /// <summary>Nome da seção usada no arquivo de configuração.</summary>
    public const string Secao = "Pagamentos:JuntosSeFaz";

    /// <summary>Endereço base da API v1 do Sandbox.</summary>
    public string BaseUrl { get; set; } = "https://www.juntosefaz.com.br/gateway/api/v1/";

    /// <summary>Token Bearer disponibilizado após a ativação da conta Sandbox.</summary>
    public string TokenAcesso { get; set; } = string.Empty;

    /// <summary>
    /// Estado opcional usado para testar cenários do Sandbox: pending, approved, declined ou failed.
    /// Em branco, o gateway devolve pending.
    /// </summary>
    public string SituacaoSimulada { get; set; } = string.Empty;
}
