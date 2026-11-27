using System.ComponentModel.DataAnnotations;
using MiniPay.Application.Modelos;
using MiniPay.Domain.Enumeracoes;

namespace MiniPay.Tests.Modelos;

/// <summary>Testa a coerência entre o tipo e o número do documento no formulário.</summary>
public sealed class ClienteEntradaTests
{
    [Fact]
    public void Deve_aceitar_cpf_quando_tipo_selecionado_for_cpf()
    {
        var entrada = CriarEntrada(TipoDocumentoFiscal.Cpf, "529.982.247-25");
        Assert.Empty(Validar(entrada));
    }

    [Fact]
    public void Deve_rejeitar_cnpj_quando_tipo_selecionado_for_cpf()
    {
        var entrada = CriarEntrada(TipoDocumentoFiscal.Cpf, "04.252.011/0001-10");
        Assert.Contains(Validar(entrada), resultado => resultado.MemberNames.Contains(nameof(ClienteEntrada.Documento)));
    }

    [Fact]
    public void Deve_exigir_tipo_quando_numero_for_informado()
    {
        var entrada = CriarEntrada(null, "529.982.247-25");
        Assert.Contains(Validar(entrada), resultado => resultado.MemberNames.Contains(nameof(ClienteEntrada.TipoDocumento)));
    }

    private static ClienteEntrada CriarEntrada(TipoDocumentoFiscal? tipo, string documento) => new()
    {
        Nome = "Cliente Teste",
        Email = "cliente@teste.com",
        TipoDocumento = tipo,
        Documento = documento
    };

    private static List<ValidationResult> Validar(ClienteEntrada entrada)
    {
        var resultados = new List<ValidationResult>();
        Validator.TryValidateObject(entrada, new ValidationContext(entrada), resultados, true);
        return resultados;
    }
}
