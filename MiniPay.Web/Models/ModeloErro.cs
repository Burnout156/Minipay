namespace MiniPay.Web.Models;

/// <summary>
/// Contém os dados seguros apresentados na página de erro.
/// </summary>
public sealed class ModeloErro
{
    /// <summary>Identificador usado para localizar a requisição nos registros.</summary>
    public string? IdentificadorRequisicao { get; set; }

    /// <summary>Indica se existe um identificador que possa ser exibido.</summary>
    public bool ExibirIdentificador => !string.IsNullOrEmpty(IdentificadorRequisicao);
}
