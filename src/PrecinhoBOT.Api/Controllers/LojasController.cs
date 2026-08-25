using Microsoft.AspNetCore.Mvc;
using PrecinhoBOT.Api.Services;
using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LojasController : ControllerBase
{
    private readonly ILojaService _lojaService;

    public LojasController(ILojaService lojaService)
    {
        _lojaService = lojaService;
    }

    [HttpGet]
    public async Task<IActionResult> ObterTodas()
        => Ok(await _lojaService.ObterTodasAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var loja = await _lojaService.ObterPorIdAsync(id);
        return loja is null ? NotFound() : Ok(loja);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(Loja loja)
    {
        var criada = await _lojaService.CriarAsync(loja);
        return CreatedAtAction(nameof(ObterPorId), new { id = criada.Id }, criada);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, Loja loja)
    {
        if (id != loja.Id)
            return BadRequest("O id da rota não corresponde ao id do corpo da requisição.");

        var atualizada = await _lojaService.AtualizarAsync(loja);
        return atualizada ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Remover(Guid id)
    {
        var removida = await _lojaService.RemoverAsync(id);
        return removida ? NoContent() : NotFound();
    }
}
