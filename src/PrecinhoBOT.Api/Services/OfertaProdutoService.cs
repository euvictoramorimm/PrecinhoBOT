using PrecinhoBOT.Api.Repository;
using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Services;

public class OfertaProdutoService : IOfertaProdutoService
{
    private readonly IOfertaProdutoRepository _ofertaRepository;
    private readonly IProdutoRepository _produtoRepository;
    private readonly ILojaRepository _lojaRepository;
    private readonly IHistoricoPrecoService _historicoService;

    public OfertaProdutoService(
        IOfertaProdutoRepository ofertaRepository,
        IProdutoRepository produtoRepository,
        ILojaRepository lojaRepository,
        IHistoricoPrecoService historicoService)
    {
        _ofertaRepository = ofertaRepository;
        _produtoRepository = produtoRepository;
        _lojaRepository = lojaRepository;
        _historicoService = historicoService;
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
        foreach (var registro in oferta.Historico)
        {
            registro.Id = Guid.NewGuid();
            registro.CriadoEm = oferta.CriadoEm;
            registro.OfertaProdutoId = oferta.Id;
        }
        _historicoService.Registrar(oferta, oferta.PrecoAtual, oferta.UltimaVerificacaoEm);

        await _ofertaRepository.AdicionarAsync(oferta);
        return oferta;
    }

    public async Task<bool> AtualizarAsync(OfertaProduto oferta)
    {
        if (oferta.PrecoAtual < 0)
            return false;

        var existente = await _ofertaRepository.ObterPorIdAsync(oferta.Id);
        if (existente is null
            || await _produtoRepository.ObterPorIdAsync(oferta.ProdutoId) is null
            || await _lojaRepository.ObterPorIdAsync(oferta.LojaId) is null)
            return false;

        lock (existente)
        {
            existente.ProdutoId = oferta.ProdutoId;
            existente.Produto = null;
            existente.LojaId = oferta.LojaId;
            existente.Loja = null;
            existente.UrlProduto = oferta.UrlProduto;
            existente.SkuLoja = oferta.SkuLoja;
            existente.PrecoOriginal = oferta.PrecoOriginal;
            existente.DisponivelEmEstoque = oferta.DisponivelEmEstoque;

            if (existente.PrecoAtual != oferta.PrecoAtual)
                RegistrarNovoPreco(existente, oferta.PrecoAtual);

            _ofertaRepository.Atualizar(existente);
        }
        return true;
    }

    public async Task<bool> AtualizarPrecoAsync(Guid id, decimal novoPreco)
    {
        if (novoPreco < 0)
            return false;

        var existente = await _ofertaRepository.ObterPorIdAsync(id);
        if (existente is null)
            return false;

        lock (existente)
        {
            RegistrarNovoPreco(existente, novoPreco);
            _ofertaRepository.Atualizar(existente);
        }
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

    private void RegistrarNovoPreco(OfertaProduto oferta, decimal preco)
    {
        oferta.PrecoAtual = preco;
        oferta.UltimaVerificacaoEm = DateTime.UtcNow;
        _historicoService.Registrar(oferta, preco, oferta.UltimaVerificacaoEm);
    }
}
