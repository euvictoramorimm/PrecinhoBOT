using PrecinhoBOT.Api.Repository;
using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _categoriaRepository;

    public CategoriaService(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public Task<IEnumerable<Categoria>> ObterTodasAsync()
        =>  _categoriaRepository.ObterTodosAsync();

    public Task<Categoria?> ObterPorIdAsync(Guid id)
        =>  _categoriaRepository.ObterPorIdAsync(id);

    public async Task<Categoria> CriarAsync(Categoria categoria)
    {
        categoria.Id = Guid.NewGuid();
        categoria.CriadoEm = DateTime.UtcNow;
        await _categoriaRepository.AdicionarAsync(categoria);
        return categoria;
    }

    public async Task<bool> AtualizarAsync(Categoria categoria)
    {
        var existente = await _categoriaRepository.ObterPorIdAsync(categoria.Id);
        if (existente is null)
            return false;

        existente.Nome = categoria.Nome;
        existente.Slug = categoria.Slug;
        _categoriaRepository.Atualizar(existente);
        return true;
    }

    public async Task<bool> RemoverAsync(Guid id)
    {
        var existente = await _categoriaRepository.ObterPorIdAsync(id);
        if (existente is null)
            return false;

        _categoriaRepository.Remover(existente);
        return true;
    }
}
