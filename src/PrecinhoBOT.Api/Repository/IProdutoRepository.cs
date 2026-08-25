using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Repository;

public interface IProdutoRepository : IRepository<Produto>
{
    Task<IEnumerable<Produto>> ObterPorCategoriaAsync(Guid categoriaId);
}
