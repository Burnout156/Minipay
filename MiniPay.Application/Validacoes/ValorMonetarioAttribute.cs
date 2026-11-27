using System.ComponentModel.DataAnnotations;

namespace MiniPay.Application.Validacoes;

/// <summary>
/// Valida valores monetários sem depender do separador decimal da cultura atual.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class ValorMonetarioAttribute : ValidationAttribute
{
    /// <summary>Menor valor permitido.</summary>
    public decimal Minimo { get; }

    /// <summary>Maior valor permitido.</summary>
    public decimal Maximo { get; }

    public ValorMonetarioAttribute(double minimo, double maximo)
    {
        Minimo = Convert.ToDecimal(minimo);
        Maximo = Convert.ToDecimal(maximo);
        ErrorMessage = "Informe um valor entre R$ 0,10 e R$ 50.000,00, com no máximo duas casas decimais.";
    }

    public override bool IsValid(object? value)
    {
        if (value is not decimal valor) return false;
        return valor >= Minimo && valor <= Maximo && decimal.Round(valor, 2) == valor;
    }
}
