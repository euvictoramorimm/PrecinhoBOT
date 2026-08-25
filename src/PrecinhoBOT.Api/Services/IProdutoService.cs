using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Services;

public interface IProdutoService
{
    Task<IEnumerable<Produto>> ObterTodosAsync();
    Task<Produto?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<Produto>> ObterPorCategoriaAsync(Guid categoriaId);
    Task<Produto?> CriarAsync(Produto produto);
    Task<bool> AtualizarAsync(Produto produto);
    Task<bool> RemoverAsync(Guid id);
}
