using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Repository;

public class OfertaProdutoRepository : RepositoryBase<OfertaProduto>, IOfertaProdutoRepository
{
    public Task<IEnumerable<OfertaProduto>> ObterPorProdutoAsync(Guid produtoId)
        => Task.FromResult(Dados.Where(o => o.ProdutoId == produtoId));
}
