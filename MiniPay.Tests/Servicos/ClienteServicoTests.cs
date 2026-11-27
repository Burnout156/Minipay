using MiniPay.Application.Excecoes;
using MiniPay.Application.Modelos;
using MiniPay.Domain.Enumeracoes;
using MiniPay.Infrastructure.Servicos;

namespace MiniPay.Tests.Servicos;

/// <summary>Testa normalização e consistência do cadastro de clientes.</summary>
public sealed class ClienteServicoTests
{
    [Fact]
    public async Task Criar_deve_normalizar_dados_e_persistir_documento()
    {
        await using var ambiente = await AmbienteBanco.CriarAsync();
        var servico = new ClienteServico(ambiente.Contexto);

        var cliente = await servico.CriarAsync(new ClienteEntrada
        {
            Nome = "  Maria da Silva  ",
            Email = "  MARIA@EXEMPLO.COM  ",
            TipoDocumento = TipoDocumentoFiscal.Cpf,
            Documento = "529.982.247-25",
            Telefone = "  (11) 99999-0000  "
        });

        Assert.Equal("Maria da Silva", cliente.Nome);
        Assert.Equal("maria@exemplo.com", cliente.Email);
        Assert.Equal("52998224725", cliente.Documento?.Numero);
        Assert.Equal("(11) 99999-0000", cliente.Telefone);
        Assert.Single(ambiente.Contexto.Clientes);
    }

    [Fact]
    public async Task Criar_deve_rejeitar_documento_diferente_do_tipo_selecionado()
    {
        await using var ambiente = await AmbienteBanco.CriarAsync();
        var servico = new ClienteServico(ambiente.Contexto);

        await Assert.ThrowsAsync<RegraNegocioException>(() => servico.CriarAsync(new ClienteEntrada
        {
            Nome = "Empresa",
            Email = "empresa@teste.com",
            TipoDocumento = TipoDocumentoFiscal.Cpf,
            Documento = "04.252.011/0001-10"
        }));
    }
}
