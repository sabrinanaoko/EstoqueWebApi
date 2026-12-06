using EstoqueWebApi.Application.Services;
using EstoqueWebApi.Domain.Exceptions;
using EstoqueWebApi.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EstoqueWebApi.Web.Controllers;

public sealed class ProdutosController : Controller
{
    private readonly IProdutoService _service;
    private readonly ICategoriaService _categorias;

    public ProdutosController(IProdutoService service, ICategoriaService categorias)
    {
        _service = service;
        _categorias = categorias;
    }

    public async Task<IActionResult> Index() => View(await _service.ListarAsync());

    public async Task<IActionResult> Criar() =>
        View("Formulario", await PrepararAsync(new ProdutoForm()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(ProdutoForm form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _service.CriarAsync(form.ParaDto());
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex) { ModelState.AddModelError("", ex.Message); }
        }
        return View("Formulario", await PrepararAsync(form));
    }

    public async Task<IActionResult> Editar(int id)
    {
        var produto = await _service.ObterAsync(id);
        return produto is null ? NotFound() : View("Formulario", await PrepararAsync(ProdutoForm.DeDto(produto)));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, ProdutoForm form)
    {
        if (ModelState.IsValid)
        {
            try
            {
                return await _service.AtualizarAsync(id, form.ParaDto())
                    ? RedirectToAction(nameof(Index)) : NotFound();
            }
            catch (RegraNegocioException ex) { ModelState.AddModelError("", ex.Message); }
        }
        return View("Formulario", await PrepararAsync(form));
    }

    public async Task<IActionResult> Excluir(int id)
    {
        var produto = await _service.ObterAsync(id);
        return produto is null ? NotFound() : View(produto);
    }

    [HttpPost, ActionName("Excluir"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarExclusao(int id) =>
        await _service.ExcluirAsync(id) ? RedirectToAction(nameof(Index)) : NotFound();

    private async Task<ProdutoForm> PrepararAsync(ProdutoForm form)
    {
        form.Categorias = (await _categorias.ListarAsync())
            .Select(x => new SelectListItem(x.Nome, x.Id.ToString()));
        return form;
    }
}
