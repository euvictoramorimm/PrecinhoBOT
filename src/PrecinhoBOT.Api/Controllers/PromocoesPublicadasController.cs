using Microsoft.AspNetCore.Mvc;
using PrecinhoBOT.Api.DTOs;
using PrecinhoBOT.Api.Services;
using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Controllers;

[ApiController]
[Route("api/promocoes-publicadas")]
public class PromocoesPublicadasController(IPromocaoPublicadaService promocaoService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObterTodas()
        => Ok(await promocaoService.ObterTodasAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var promocao = await promocaoService.ObterPorIdAsync(id);
        return promocao is null ? NotFound() : Ok(promocao);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(SalvarPromocaoPublicadaDto dados)
    {
        var promocao = await promocaoService.CriarAsync(ParaModelo(Guid.Empty, dados));
        if (promocao is null)
            return BadRequest("A oferta ou o canal de notificação informado não existe.");

        return CreatedAtAction(nameof(ObterPorId), new { id = promocao.Id }, promocao);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, SalvarPromocaoPublicadaDto dados)
    {
        var atualizada = await promocaoService.AtualizarAsync(ParaModelo(id, dados));
        return atualizada ? NoContent() : NotFound("Promoção, oferta ou canal de notificação não encontrado.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Remover(Guid id)
    {
        var removida = await promocaoService.RemoverAsync(id);
        return removida ? NoContent() : NotFound();
    }

    private static PromocaoPublicada ParaModelo(Guid id, SalvarPromocaoPublicadaDto dados)
        => new()
        {
            Id = id,
            OfertaProdutoId = dados.OfertaProdutoId,
            CanalNotificacaoId = dados.CanalNotificacaoId,
            PrecoNaPublicacao = dados.PrecoNaPublicacao,
        };
}
