namespace MiniPay.Domain.Entidades;

using MiniPay.Domain.ObjetosValor;

/// <summary>
/// Representa uma pessoa cadastrada para receber cobranças no MiniPay.
/// </summary>
public sealed class Cliente
{
    /// <summary>Identificador único do cliente.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Nome completo ou razão social do cliente.</summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>Endereço de e-mail usado para contato.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>CPF ou CNPJ normalizado e validado.</summary>
    public DocumentoFiscal? Documento { get; set; }

    /// <summary>Número de telefone para contato.</summary>
    public string? Telefone { get; set; }

    /// <summary>Data e hora UTC em que o cliente foi criado.</summary>
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    /// <summary>Cobranças pertencentes ao cliente.</summary>
    public ICollection<Cobranca> Cobrancas { get; set; } = [];
}
