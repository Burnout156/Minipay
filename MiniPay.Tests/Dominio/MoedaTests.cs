using MiniPay.Domain.ObjetosValor;

namespace MiniPay.Tests.Dominio;

/// <summary>Testa a lista controlada de moedas do domínio.</summary>
public sealed class MoedaTests
{
    [Theory]
    [InlineData("BRL")]
    [InlineData("brl")]
    public void Obter_deve_aceitar_real_independentemente_de_maiusculas(string codigo)
    {
        Assert.Same(Moeda.Real, Moeda.Obter(codigo));
    }

    [Theory]
    [InlineData("USD")]
    [InlineData("EUR")]
    [InlineData("")]
    public void Obter_deve_rejeitar_moeda_nao_autorizada(string codigo)
    {
        Assert.Throws<ArgumentException>(() => Moeda.Obter(codigo));
    }
}
