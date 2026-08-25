using Microsoft.AspNetCore.Mvc;
using PrecinhoBOT.Api.Services;
using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CanaisNotificacaoController : ControllerBase
{
    private readonly ICanalNotificacaoService _canalService;

    public CanaisNotificacaoController(ICanalNotificacaoService canalService)
    {
        _canalService = canalService;
    }

    [HttpGet]
    public async Task<IActionResult> ObterTodos()
        => Ok(await _canalService.ObterTodosAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var canal = await _canalService.ObterPorIdAsync(id);
        return canal is null ? NotFound() : Ok(canal);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(CanalNotificacao canal)
    {
        var criado = await _canalService.CriarAsync(canal);
        return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, CanalNotificacao canal)
    {
        if (id != canal.Id)
            return BadRequest("O id da rota não corresponde ao id do corpo da requisição.");

        var atualizado = await _canalService.AtualizarAsync(canal);
        return atualizado ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Remover(Guid id)
    {
        var removido = await _canalService.RemoverAsync(id);
        return removido ? NoContent() : NotFound();
    }
}
