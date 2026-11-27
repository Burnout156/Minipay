using System.ComponentModel.DataAnnotations;
using MiniPay.Domain.Enumeracoes;
using MiniPay.Domain.ObjetosValor;

namespace MiniPay.Application.Modelos;

/// <summary>Dados necessários para cadastrar um cliente.</summary>
public sealed class ClienteEntrada : IValidatableObject
{
    /// <summary>Nome completo ou razão social.</summary>
    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(150)]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    /// <summary>E-mail de contato.</summary>
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    /// <summary>Tipo do documento fiscal informado.</summary>
    [Display(Name = "Tipo de documento")]
    public TipoDocumentoFiscal? TipoDocumento { get; set; }

    /// <summary>Número do CPF ou CNPJ, com ou sem formatação.</summary>
    [StringLength(18)]
    [Display(Name = "Número do documento")]
    public string? Documento { get; set; }

    /// <summary>Telefone de contato.</summary>
    [StringLength(20)]
    public string? Telefone { get; set; }

    /// <summary>Valida a combinação entre tipo e número do documento.</summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var possuiTipo = TipoDocumento.HasValue;
        var possuiNumero = !string.IsNullOrWhiteSpace(Documento);

        if (!possuiTipo && !possuiNumero) yield break;

        if (!possuiTipo)
        {
            yield return new ValidationResult("Selecione CPF ou CNPJ.", [nameof(TipoDocumento)]);
            yield break;
        }

        if (!possuiNumero)
        {
            yield return new ValidationResult("Informe o número do documento.", [nameof(Documento)]);
            yield break;
        }

        DocumentoFiscal? documentoFiscal = null;
        try
        {
            documentoFiscal = DocumentoFiscal.Criar(Documento!);
        }
        catch (ArgumentException)
        {
        }

        if (documentoFiscal is null)
        {
            yield return new ValidationResult("Informe um CPF ou CNPJ válido.", [nameof(Documento)]);
            yield break;
        }

        if (documentoFiscal.Tipo != TipoDocumento)
            yield return new ValidationResult($"O número informado não corresponde ao tipo {TipoDocumento}.", [nameof(Documento)]);
    }
}
