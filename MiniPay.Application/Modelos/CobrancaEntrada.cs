using System.ComponentModel.DataAnnotations;
using MiniPay.Application.Validacoes;

namespace MiniPay.Application.Modelos;

/// <summary>Dados necessários para criar uma cobrança.</summary>
public sealed class CobrancaEntrada
{
    /// <summary>Cliente responsável pelo pagamento.</summary>
    [Required(ErrorMessage = "Selecione o cliente.")]
    [Display(Name = "Cliente")]
    public Guid ClienteId { get; set; }

    /// <summary>Descrição do produto ou serviço cobrado.</summary>
    [Required(ErrorMessage = "Informe a descrição.")]
    [StringLength(200)]
    public string Descricao { get; set; } = string.Empty;

    /// <summary>Valor da cobrança em reais.</summary>
    [ValorMonetario(0.10, 50000)]
    public decimal Valor { get; set; }

    /// <summary>Data opcional de vencimento.</summary>
    [DataType(DataType.Date)]
    [Display(Name = "Vencimento")]
    public DateTime? VencimentoEm { get; set; }
}
