using PrecinhoBOT.Api.Repository;
using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _produtoRepository;
    private readonly ICategoriaRepository _categoriaRepository;

    public ProdutoService(IProdutoRepository produtoRepository, ICategoriaRepository categoriaRepository)
    {
        _produtoRepository = produtoRepository;
        _categoriaRepository = categoriaRepository;
    }

    public Task<IEnumerable<Produto>> ObterTodosAsync()
        => _produtoRepository.ObterTodosAsync();

    public Task<Produto?> ObterPorIdAsync(Guid id)
        => _produtoRepository.ObterPorIdAsync(id);

    public Task<IEnumerable<Produto>> ObterPorCategoriaAsync(Guid categoriaId)
        => _produtoRepository.ObterPorCategoriaAsync(categoriaId);

    public async Task<Produto?> CriarAsync(Produto produto)
    {
        var categoria = await _categoriaRepository.ObterPorIdAsync(produto.CategoriaId);
        if (categoria is null)
            return null;

        produto.Id = Guid.NewGuid();
        produto.CriadoEm = DateTime.UtcNow;
        await _produtoRepository.AdicionarAsync(produto);
        return produto;
    }

    public async Task<bool> AtualizarAsync(Produto produto)
    {
        var existente = await _produtoRepository.ObterPorIdAsync(produto.Id);
        if (existente is null)
            return false;

        var categoria = await _categoriaRepository.ObterPorIdAsync(produto.CategoriaId);
        if (categoria is null)
            return false;

        existente.Nome = produto.Nome;
        existente.Marca = produto.Marca;
        existente.CategoriaId = produto.CategoriaId;
        _produtoRepository.Atualizar(existente);
        return true;
    }

    public async Task<bool> RemoverAsync(Guid id)
    {
        var existente = await _produtoRepository.ObterPorIdAsync(id);
        if (existente is null)
            return false;

        _produtoRepository.Remover(existente);
        return true;
    }
}
