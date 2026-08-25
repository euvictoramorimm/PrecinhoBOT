using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Repository;

public class ProdutoRepository : RepositoryBase<Produto>, IProdutoRepository
{
    public Task<IEnumerable<Produto>> ObterPorCategoriaAsync(Guid categoriaId)
        => Task.FromResult(Dados.Values.Where(p => p.CategoriaId == categoriaId));
}
