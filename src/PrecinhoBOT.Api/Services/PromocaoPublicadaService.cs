using PrecinhoBOT.Api.Repository;
using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Services;

public class PromocaoPublicadaService(
    IPromocaoPublicadaRepository promocaoRepository,
    IOfertaProdutoRepository ofertaRepository,
    ICanalNotificacaoRepository canalRepository) : IPromocaoPublicadaService
{
    public Task<IEnumerable<PromocaoPublicada>> ObterTodasAsync()
        => promocaoRepository.ObterTodosAsync();

    public Task<PromocaoPublicada?> ObterPorIdAsync(Guid id)
        => promocaoRepository.ObterPorIdAsync(id);

    public async Task<PromocaoPublicada?> CriarAsync(PromocaoPublicada promocao)
    {
        if (!await DadosValidosAsync(promocao))
            return null;

        var agora = DateTime.UtcNow;
        promocao.Id = Guid.NewGuid();
        promocao.CriadoEm = agora;
        promocao.PublicadoEm = agora;
        await promocaoRepository.AdicionarAsync(promocao);
        return promocao;
    }

    public async Task<bool> AtualizarAsync(PromocaoPublicada promocao)
    {
        var existente = await promocaoRepository.ObterPorIdAsync(promocao.Id);
        if (existente is null || !await DadosValidosAsync(promocao))
            return false;

        promocao.CriadoEm = existente.CriadoEm;
        promocao.PublicadoEm = existente.PublicadoEm;
        promocaoRepository.Atualizar(promocao);
        return true;
    }

    public async Task<bool> RemoverAsync(Guid id)
    {
        var existente = await promocaoRepository.ObterPorIdAsync(id);
        if (existente is null)
            return false;

        promocaoRepository.Remover(existente);
        return true;
    }

    private async Task<bool> DadosValidosAsync(PromocaoPublicada promocao)
        => promocao.PrecoNaPublicacao >= 0
            && await ofertaRepository.ObterPorIdAsync(promocao.OfertaProdutoId) is not null
            && await canalRepository.ObterPorIdAsync(promocao.CanalNotificacaoId) is not null;
}
