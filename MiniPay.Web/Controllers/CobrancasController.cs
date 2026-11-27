using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MiniPay.Application.Contratos;
using MiniPay.Application.Excecoes;
using MiniPay.Application.Modelos;

namespace MiniPay.Web.Controllers;

/// <summary>Disponibiliza as telas de criação e acompanhamento de cobranças.</summary>
public sealed class CobrancasController(ICobrancaServico servico, IClienteServico clientes) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancelamento) =>
        View(await servico.ListarAsync(cancelamento));

    public async Task<IActionResult> Criar(Guid? clienteId, CancellationToken cancelamento)
    {
        await PrepararClientesAsync(cancelamento);
        return View(new CobrancaEntrada { ClienteId = clienteId ?? Guid.Empty });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(CobrancaEntrada entrada, CancellationToken cancelamento)
    {
        if (!ModelState.IsValid)
        {
            await PrepararClientesAsync(cancelamento);
            return View(entrada);
        }

        try
        {
            var cobranca = await servico.CriarAsync(entrada, cancelamento);
            TempData["Sucesso"] = "Cobrança criada com sucesso.";
            return RedirectToAction(nameof(Detalhes), new { id = cobranca.Id });
        }
        catch (RegraNegocioException excecao)
        {
            ModelState.AddModelError(string.Empty, excecao.Message);
            await PrepararClientesAsync(cancelamento);
            return View(entrada);
        }
    }

    public async Task<IActionResult> Detalhes(Guid id, CancellationToken cancelamento)
    {
        var cobranca = await servico.ObterAsync(id, cancelamento);
        return cobranca is null ? NotFound() : View(cobranca);
    }

    private async Task PrepararClientesAsync(CancellationToken cancelamento)
    {
        ViewBag.Clientes = new SelectList(await clientes.ListarAsync(cancelamento), "Id", "Nome");
    }
}
