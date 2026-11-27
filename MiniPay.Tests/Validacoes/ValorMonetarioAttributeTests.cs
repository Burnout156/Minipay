using MiniPay.Application.Validacoes;

namespace MiniPay.Tests.Validacoes;

/// <summary>Garante que a validação monetária não dependa da cultura atual.</summary>
public sealed class ValorMonetarioAttributeTests
{
    private readonly ValorMonetarioAttribute atributo = new(0.10, 50000);

    [Theory]
    [InlineData("pt-BR")]
    [InlineData("en-US")]
    public void Deve_aceitar_valor_valido_em_qualquer_cultura(string nomeCultura)
    {
        var culturaAnterior = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(nomeCultura);
            Assert.True(atributo.IsValid(10.50m));
        }
        finally
        {
            CultureInfo.CurrentCulture = culturaAnterior;
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0.09)]
    [InlineData(50000.01)]
    [InlineData(10.999)]
    public void Deve_rejeitar_valor_fora_das_regras(double valor)
    {
        Assert.False(atributo.IsValid(Convert.ToDecimal(valor)));
    }
}
