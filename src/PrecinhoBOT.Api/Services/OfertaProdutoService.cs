using PrecinhoBOT.Api.Repository;
using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Services;

public class OfertaProdutoService : IOfertaProdutoService
{
    private readonly IOfertaProdutoRepository _ofertaRepository;
    private readonly IProdutoRepository _produtoRepository;
    private readonly ILojaRepository _lojaRepository;

    public OfertaProdutoService(
        IOfertaProdutoRepository ofertaRepository,
        IProdutoRepository produtoRepository,
        ILojaRepository lojaRepository)
    {
        _ofertaRepository = ofertaRepository;
        _produtoRepository = produtoRepository;
        _lojaRepository = lojaRepository;
    }

    public Task<IEnumerable<OfertaProduto>> ObterTodasAsync()
        => _ofertaRepository.ObterTodosAsync();

    public Task<OfertaProduto?> ObterPorIdAsync(Guid id)
        => _ofertaRepository.ObterPorIdAsync(id);

    public Task<IEnumerable<OfertaProduto>> ObterPorProdutoAsync(Guid produtoId)
        => _ofertaRepository.ObterPorProdutoAsync(produtoId);

    public async Task<OfertaProduto?> CriarAsync(OfertaProduto oferta)
    {
        if (oferta.PrecoAtual < 0)
            return null;

        var produto = await _produtoRepository.ObterPorIdAsync(oferta.ProdutoId);
        var loja = await _lojaRepository.ObterPorIdAsync(oferta.LojaId);
        if (produto is null || loja is null)
            return null;

        oferta.Id = Guid.NewGuid();
        oferta.CriadoEm = DateTime.UtcNow;
        oferta.UltimaVerificacaoEm = DateTime.UtcNow;
        oferta.Historico.Add(new HistoricoPreco
        {
            OfertaProdutoId = oferta.Id,
            Preco = oferta.PrecoAtual,
            CapturadoEm = oferta.UltimaVerificacaoEm,
        });

        await _ofertaRepository.AdicionarAsync(oferta);
        return oferta;
    }

    public async Task<bool> AtualizarPrecoAsync(Guid id, decimal novoPreco)
    {
        if (novoPreco < 0)
            return false;

        var existente = await _ofertaRepository.ObterPorIdAsync(id);
        if (existente is null)
            return false;

        existente.PrecoAtual = novoPreco;
        existente.UltimaVerificacaoEm = DateTime.UtcNow;
        existente.Historico.Add(new HistoricoPreco
        {
            OfertaProdutoId = existente.Id,
            Preco = novoPreco,
            CapturadoEm = existente.UltimaVerificacaoEm,
        });

        _ofertaRepository.Atualizar(existente);
        return true;
    }

    public async Task<bool> RemoverAsync(Guid id)
    {
        var existente = await _ofertaRepository.ObterPorIdAsync(id);
        if (existente is null)
            return false;

        _ofertaRepository.Remover(existente);
        return true;
    }
}
