using Microsoft.AspNetCore.Mvc;
using MiniPay.Application.Contratos;
using MiniPay.Application.Modelos;
using MiniPay.Application.Excecoes;

namespace MiniPay.Web.Controllers;

/// <summary>Disponibiliza as telas de cadastro e consulta de clientes.</summary>
public sealed class ClientesController(IClienteServico servico) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancelamento) =>
        View(await servico.ListarAsync(cancelamento));

    public IActionResult Criar() => View(new ClienteEntrada());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(ClienteEntrada entrada, CancellationToken cancelamento)
    {
        if (!ModelState.IsValid) return View(entrada);
        try
        {
            var cliente = await servico.CriarAsync(entrada, cancelamento);
            TempData["Sucesso"] = "Cliente cadastrado com sucesso.";
            return RedirectToAction(nameof(Detalhes), new { id = cliente.Id });
        }
        catch (RegraNegocioException excecao)
        {
            ModelState.AddModelError(nameof(entrada.Documento), excecao.Message);
            return View(entrada);
        }
    }

    public async Task<IActionResult> Detalhes(Guid id, CancellationToken cancelamento)
    {
        var cliente = await servico.ObterAsync(id, cancelamento);
        return cliente is null ? NotFound() : View(cliente);
    }
}
