using EstoqueWebApi.Application.DTOs;
using EstoqueWebApi.Application.Services;
using EstoqueWebApi.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueWebApi.Web.Controllers.Api;

[ApiController]
[Area("Api")]
[Route("api/[controller]")]
public sealed class ProdutosController : ControllerBase
{
    private readonly IProdutoService _service;

    public ProdutosController(IProdutoService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Listar() =>
        Ok(await _service.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id)
    {
        var produto = await _service.ObterAsync(id);
        return produto is null ? NotFound() : Ok(produto);
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] ProdutoRequestDto request)
    {
        try
        {
            var produto = await _service.CriarAsync(request);
            return CreatedAtAction(nameof(Obter), new { id = produto.Id }, produto);
        }
        catch (RegraNegocioException ex) { return BadRequest(new { erro = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] ProdutoRequestDto request)
    {
        try
        {
            return await _service.AtualizarAsync(id, request)
                ? NoContent() : NotFound();
        }
        catch (RegraNegocioException ex) { return BadRequest(new { erro = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id) =>
        await _service.ExcluirAsync(id) ? NoContent() : NotFound();

}
