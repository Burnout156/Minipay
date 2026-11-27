using MiniPay.Domain.Enumeracoes;
using MiniPay.Domain.ObjetosValor;

namespace MiniPay.Tests.Dominio;

/// <summary>Testa normalização, identificação e validação de documentos fiscais.</summary>
public sealed class DocumentoFiscalTests
{
    [Fact]
    public void Criar_deve_aceitar_e_formatar_cpf_valido()
    {
        var documento = DocumentoFiscal.Criar("529.982.247-25");

        Assert.Equal(TipoDocumentoFiscal.Cpf, documento.Tipo);
        Assert.Equal("52998224725", documento.Numero);
        Assert.Equal("529.982.247-25", documento.Formatado);
    }

    [Fact]
    public void Criar_deve_aceitar_e_formatar_cnpj_valido()
    {
        var documento = DocumentoFiscal.Criar("04.252.011/0001-10");

        Assert.Equal(TipoDocumentoFiscal.Cnpj, documento.Tipo);
        Assert.Equal("04.252.011/0001-10", documento.Formatado);
    }

    [Theory]
    [InlineData("111.111.111-11")]
    [InlineData("12.345.678/0001-00")]
    [InlineData("123")]
    public void Criar_deve_rejeitar_documento_invalido(string numero)
    {
        Assert.Throws<ArgumentException>(() => DocumentoFiscal.Criar(numero));
    }
}
