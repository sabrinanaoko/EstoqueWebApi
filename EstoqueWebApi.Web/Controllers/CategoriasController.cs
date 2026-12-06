using EstoqueWebApi.Application.Services;
using EstoqueWebApi.Domain.Exceptions;
using EstoqueWebApi.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueWebApi.Web.Controllers;

public sealed class CategoriasController : Controller
{
    private readonly ICategoriaService _service;

    public CategoriasController(ICategoriaService service) => _service = service;

    public async Task<IActionResult> Index() => View(await _service.ListarAsync());

    public IActionResult Criar() => View("Formulario", new CategoriaForm());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(CategoriaForm form)
    {
        if (!ModelState.IsValid) return View("Formulario", form);
        try
        {
            await _service.CriarAsync(form.ParaDto());
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View("Formulario", form);
        }
    }

    public async Task<IActionResult> Editar(int id)
    {
        var categoria = await _service.ObterAsync(id);
        return categoria is null ? NotFound() : View("Formulario", CategoriaForm.DeDto(categoria));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, CategoriaForm form)
    {
        if (!ModelState.IsValid) return View("Formulario", form);
        try
        {
            return await _service.AtualizarAsync(id, form.ParaDto())
                ? RedirectToAction(nameof(Index)) : NotFound();
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View("Formulario", form);
        }
    }

    public async Task<IActionResult> Excluir(int id)
    {
        var categoria = await _service.ObterAsync(id);
        return categoria is null ? NotFound() : View(categoria);
    }

    [HttpPost, ActionName("Excluir"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarExclusao(int id)
    {
        try
        {
            return await _service.ExcluirAsync(id) ? RedirectToAction(nameof(Index)) : NotFound();
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError("", ex.Message);
            var categoria = await _service.ObterAsync(id);
            return categoria is null ? NotFound() : View("Excluir", categoria);
        }
    }
}
