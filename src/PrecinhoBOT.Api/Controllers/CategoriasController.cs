using Microsoft.AspNetCore.Mvc;
using PrecinhoBOT.Api.DTOs;
using PrecinhoBOT.Api.Services;
using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet]
    public async Task<IActionResult> ObterTodas()
        => Ok(await _categoriaService.ObterTodasAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var categoria = await _categoriaService.ObterPorIdAsync(id);
        return categoria is null ? NotFound() : Ok(categoria);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(CriarCategoriaDto dados)
    {
        var categoria = new Categoria
        {
            Nome = dados.Nome,
            Slug = dados.Slug,
        };

        var criada = await _categoriaService.CriarAsync(categoria);
        return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, criada);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, Categoria categoria)
    {
        if (id != categoria.Id)
            return BadRequest("O id da rota não corresponde ao id do corpo da requisição.");

        var atualizada = await _categoriaService.AtualizarAsync(categoria);
        return atualizada ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Remover(Guid id)
    {
        var removida = await _categoriaService.RemoverAsync(id);
        return removida ? NoContent() : NotFound();
    }
}
