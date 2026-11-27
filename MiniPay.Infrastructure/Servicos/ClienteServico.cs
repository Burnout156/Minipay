using Microsoft.EntityFrameworkCore;
using MiniPay.Application.Contratos;
using MiniPay.Application.Modelos;
using MiniPay.Domain.Entidades;
using MiniPay.Infrastructure.Persistencia;
using MiniPay.Application.Excecoes;
using MiniPay.Domain.ObjetosValor;

namespace MiniPay.Infrastructure.Servicos;

/// <summary>Implementa o cadastro e a consulta de clientes no SQLite.</summary>
public sealed class ClienteServico(ContextoBancoDados contexto) : IClienteServico
{
    public async Task<IReadOnlyList<Cliente>> ListarAsync(CancellationToken cancelamento = default) =>
        await contexto.Clientes.AsNoTracking().OrderBy(cliente => cliente.Nome).ToListAsync(cancelamento);

    public Task<Cliente?> ObterAsync(Guid id, CancellationToken cancelamento = default) =>
        contexto.Clientes.AsNoTracking().FirstOrDefaultAsync(cliente => cliente.Id == id, cancelamento);

    public async Task<Cliente> CriarAsync(ClienteEntrada entrada, CancellationToken cancelamento = default)
    {
        var cliente = new Cliente
        {
            Nome = entrada.Nome.Trim(),
            Email = entrada.Email.Trim().ToLowerInvariant(),
            Documento = CriarDocumento(entrada.Documento, entrada.TipoDocumento),
            Telefone = LimparOpcional(entrada.Telefone)
        };

        contexto.Clientes.Add(cliente);
        await contexto.SaveChangesAsync(cancelamento);
        return cliente;
    }

    private static string? LimparOpcional(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

    private static DocumentoFiscal? CriarDocumento(string? numero, MiniPay.Domain.Enumeracoes.TipoDocumentoFiscal? tipoSelecionado)
    {
        if (string.IsNullOrWhiteSpace(numero)) return null;
        try
        {
            var documento = DocumentoFiscal.Criar(numero);
            if (tipoSelecionado.HasValue && documento.Tipo != tipoSelecionado)
                throw new RegraNegocioException($"O número informado não corresponde ao tipo {tipoSelecionado}.");
            return documento;
        }
        catch (ArgumentException excecao)
        {
            throw new RegraNegocioException(excecao.Message);
        }
    }
}
