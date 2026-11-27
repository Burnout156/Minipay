using MiniPay.Domain.Enumeracoes;

namespace MiniPay.Domain.ObjetosValor;

/// <summary>
/// Representa um CPF ou CNPJ normalizado e com dígitos verificadores válidos.
/// </summary>
public sealed record DocumentoFiscal
{
    /// <summary>Tipo identificado a partir da quantidade de dígitos.</summary>
    public TipoDocumentoFiscal Tipo { get; }

    /// <summary>Número contendo somente dígitos.</summary>
    public string Numero { get; }

    /// <summary>Número formatado para apresentação na interface.</summary>
    public string Formatado => Tipo == TipoDocumentoFiscal.Cpf
        ? Convert.ToUInt64(Numero).ToString(@"000\.000\.000\-00")
        : Convert.ToUInt64(Numero).ToString(@"00\.000\.000\/0000\-00");

    private DocumentoFiscal(TipoDocumentoFiscal tipo, string numero)
    {
        Tipo = tipo;
        Numero = numero;
    }

    /// <summary>Cria e valida um CPF ou CNPJ.</summary>
    /// <exception cref="ArgumentException">Lançada quando o documento é inválido.</exception>
    public static DocumentoFiscal Criar(string numero)
    {
        var normalizado = new string((numero ?? string.Empty).Where(char.IsDigit).ToArray());
        var tipo = normalizado.Length switch
        {
            11 when ValidarCpf(normalizado) => TipoDocumentoFiscal.Cpf,
            14 when ValidarCnpj(normalizado) => TipoDocumentoFiscal.Cnpj,
            _ => throw new ArgumentException("Informe um CPF ou CNPJ válido.", nameof(numero))
        };

        return new DocumentoFiscal(tipo, normalizado);
    }

    /// <summary>Retorna o número normalizado para persistência e integrações.</summary>
    public override string ToString() => Numero;

    private static bool ValidarCpf(string cpf)
    {
        if (TodosDigitosIguais(cpf)) return false;
        var primeiro = CalcularDigito(cpf[..9], [10, 9, 8, 7, 6, 5, 4, 3, 2]);
        var segundo = CalcularDigito(cpf[..9] + primeiro, [11, 10, 9, 8, 7, 6, 5, 4, 3, 2]);
        return cpf[9] - '0' == primeiro && cpf[10] - '0' == segundo;
    }

    private static bool ValidarCnpj(string cnpj)
    {
        if (TodosDigitosIguais(cnpj)) return false;
        var primeiro = CalcularDigito(cnpj[..12], [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]);
        var segundo = CalcularDigito(cnpj[..12] + primeiro, [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]);
        return cnpj[12] - '0' == primeiro && cnpj[13] - '0' == segundo;
    }

    private static int CalcularDigito(string baseNumerica, int[] pesos)
    {
        var soma = baseNumerica.Select((caractere, indice) => (caractere - '0') * pesos[indice]).Sum();
        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }

    private static bool TodosDigitosIguais(string numero) => numero.All(digito => digito == numero[0]);
}
