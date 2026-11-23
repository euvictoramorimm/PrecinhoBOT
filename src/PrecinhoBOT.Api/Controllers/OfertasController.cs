using Microsoft.AspNetCore.Mvc;
using PrecinhoBOT.Api.Services;
using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OfertasController : ControllerBase
{
    private readonly IOfertaProdutoService _ofertaService;

    public OfertasController(IOfertaProdutoService ofertaService)
    {
        _ofertaService = ofertaService;
    }

    [HttpGet]
    public async Task<IActionResult> ObterTodas([FromQuery] Guid? produtoId)
    {
        var ofertas = produtoId is null
            ? await _ofertaService.ObterTodasAsync()
            : await _ofertaService.ObterPorProdutoAsync(produtoId.Value);

        return Ok(ofertas);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var oferta = await _ofertaService.ObterPorIdAsync(id);
        return oferta is null ? NotFound() : Ok(oferta);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(OfertaProduto oferta)
    {
        if (oferta.PrecoAtual < 0)
            return BadRequest("O preço não pode ser negativo.");

        var criada = await _ofertaService.CriarAsync(oferta);
        if (criada is null)
            return BadRequest("Produto ou loja informados não existem.");

        return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, criada);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, OfertaProduto oferta)
    {
        if (id != oferta.Id)
            return BadRequest("O id da rota não corresponde ao id do corpo da requisição.");
        if (oferta.PrecoAtual < 0)
            return BadRequest("O preço não pode ser negativo.");

        var atualizada = await _ofertaService.AtualizarAsync(oferta);
        return atualizada ? NoContent() : NotFound("Oferta, produto ou loja não encontrado.");
    }

    [HttpPatch("{id:guid}/preco")]
    public async Task<IActionResult> AtualizarPreco(Guid id, [FromBody] decimal novoPreco)
    {
        if (novoPreco < 0)
            return BadRequest("O preço não pode ser negativo.");

        var atualizada = await _ofertaService.AtualizarPrecoAsync(id, novoPreco);
        return atualizada ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Remover(Guid id)
    {
        var removida = await _ofertaService.RemoverAsync(id);
        return removida ? NoContent() : NotFound();
    }
}
