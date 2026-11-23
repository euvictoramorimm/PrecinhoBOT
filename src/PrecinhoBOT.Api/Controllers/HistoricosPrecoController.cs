using Microsoft.AspNetCore.Mvc;
using PrecinhoBOT.Api.DTOs;
using PrecinhoBOT.Api.Services;

namespace PrecinhoBOT.Api.Controllers;

[ApiController]
[Route("api/historicos-preco")]
public class HistoricosPrecoController(IHistoricoPrecoService historicoService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObterTodos()
        => Ok(await historicoService.ObterTodosAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var registro = await historicoService.ObterPorIdAsync(id);
        return registro is null ? NotFound() : Ok(registro);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(CriarHistoricoPrecoDto dados)
    {
        var registro = await historicoService.CriarAsync(dados.OfertaProdutoId, dados.Preco);
        if (registro is null)
            return BadRequest("A oferta informada não existe.");

        return CreatedAtAction(nameof(ObterPorId), new { id = registro.Id }, registro);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, AtualizarHistoricoPrecoDto dados)
    {
        var atualizado = await historicoService.AtualizarAsync(id, dados.Preco);
        return atualizado ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Remover(Guid id)
    {
        var removido = await historicoService.RemoverAsync(id);
        return removido ? NoContent() : NotFound();
    }
}
