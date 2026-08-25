using PrecinhoBOT.Api.Repository;
using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Services;

public class CanalNotificacaoService : ICanalNotificacaoService
{
    private readonly ICanalNotificacaoRepository _canalRepository;

    public CanalNotificacaoService(ICanalNotificacaoRepository canalRepository)
    {
        _canalRepository = canalRepository;
    }

    public Task<IEnumerable<CanalNotificacao>> ObterTodosAsync()
        => _canalRepository.ObterTodosAsync();

    public Task<CanalNotificacao?> ObterPorIdAsync(Guid id)
        => _canalRepository.ObterPorIdAsync(id);

    public async Task<CanalNotificacao> CriarAsync(CanalNotificacao canal)
    {
        canal.Id = Guid.NewGuid();
        canal.CriadoEm = DateTime.UtcNow;
        await _canalRepository.AdicionarAsync(canal);
        return canal;
    }

    public async Task<bool> AtualizarAsync(CanalNotificacao canal)
    {
        var existente = await _canalRepository.ObterPorIdAsync(canal.Id);
        if (existente is null)
            return false;

        existente.Nome = canal.Nome;
        existente.Plataforma = canal.Plataforma;
        existente.IdentificadorExterno = canal.IdentificadorExterno;
        existente.Ativo = canal.Ativo;
        _canalRepository.Atualizar(existente);
        return true;
    }

    public async Task<bool> RemoverAsync(Guid id)
    {
        var existente = await _canalRepository.ObterPorIdAsync(id);
        if (existente is null)
            return false;

        _canalRepository.Remover(existente);
        return true;
    }
}
