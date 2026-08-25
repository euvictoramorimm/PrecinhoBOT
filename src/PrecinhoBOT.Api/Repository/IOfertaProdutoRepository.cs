using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Repository;

public interface IOfertaProdutoRepository : IRepository<OfertaProduto>
{
    Task<IEnumerable<OfertaProduto>> ObterPorProdutoAsync(Guid produtoId);
}
