using Microsoft.AspNetCore.Mvc;
using PrecinhoBOT.Api.Services;
using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _produtoService;

    public ProdutosController(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    [HttpGet]
    public async Task<IActionResult> ObterTodos([FromQuery] Guid? categoriaId)
    {
        var produtos = categoriaId is null
            ? await _produtoService.ObterTodosAsync()
            : await _produtoService.ObterPorCategoriaAsync(categoriaId.Value);

        return Ok(produtos);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var produto = await _produtoService.ObterPorIdAsync(id);
        return produto is null ? NotFound() : Ok(produto);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(Produto produto)
    {
        var criado = await _produtoService.CriarAsync(produto);
        if (criado is null)
            return BadRequest("Categoria informada não existe.");

        return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, Produto produto)
    {
        if (id != produto.Id)
            return BadRequest("O id da rota não corresponde ao id do corpo da requisição.");

        var atualizado = await _produtoService.AtualizarAsync(produto);
        return atualizado ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Remover(Guid id)
    {
        var removido = await _produtoService.RemoverAsync(id);
        return removido ? NoContent() : NotFound();
    }
}
