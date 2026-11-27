namespace MiniPay.Domain.ObjetosValor;

/// <summary>
/// Representa uma moeda aceita pelo MiniPay por meio de seu código ISO 4217.
/// </summary>
public sealed record Moeda
{
    /// <summary>Real brasileiro, única moeda aceita nesta versão.</summary>
    public static Moeda Real { get; } = new("BRL");

    /// <summary>Código ISO 4217 da moeda.</summary>
    public string Codigo { get; }

    private Moeda(string codigo)
    {
        Codigo = codigo;
    }

    /// <summary>
    /// Obtém uma moeda previamente autorizada pelo domínio.
    /// </summary>
    /// <exception cref="ArgumentException">Lançada quando o código não é suportado.</exception>
    public static Moeda Obter(string codigo)
    {
        if (string.Equals(codigo?.Trim(), Real.Codigo, StringComparison.OrdinalIgnoreCase))
            return Real;

        throw new ArgumentException($"A moeda '{codigo}' não é suportada.", nameof(codigo));
    }

    /// <summary>Retorna o código ISO para apresentação e integrações.</summary>
    public override string ToString() => Codigo;
}
