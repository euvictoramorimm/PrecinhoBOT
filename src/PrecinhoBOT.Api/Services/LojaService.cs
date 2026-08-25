using PrecinhoBOT.Api.Repository;
using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Services;

public class LojaService : ILojaService
{
    private readonly ILojaRepository _lojaRepository;

    public LojaService(ILojaRepository lojaRepository)
    {
        _lojaRepository = lojaRepository;
    }

    public Task<IEnumerable<Loja>> ObterTodasAsync()
        => _lojaRepository.ObterTodosAsync();

    public Task<Loja?> ObterPorIdAsync(Guid id)
        => _lojaRepository.ObterPorIdAsync(id);

    public async Task<Loja> CriarAsync(Loja loja)
    {
        loja.Id = Guid.NewGuid();
        loja.CriadoEm = DateTime.UtcNow;
        await _lojaRepository.AdicionarAsync(loja);
        return loja;
    }

    public async Task<bool> AtualizarAsync(Loja loja)
    {
        var existente = await _lojaRepository.ObterPorIdAsync(loja.Id);
        if (existente is null)
            return false;

        existente.Nome = loja.Nome;
        existente.UrlBase = loja.UrlBase;
        existente.Ativa = loja.Ativa;
        _lojaRepository.Atualizar(existente);
        return true;
    }

    public async Task<bool> RemoverAsync(Guid id)
    {
        var existente = await _lojaRepository.ObterPorIdAsync(id);
        if (existente is null)
            return false;

        _lojaRepository.Remover(existente);
        return true;
    }
}
