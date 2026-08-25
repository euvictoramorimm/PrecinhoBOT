using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Repository;

public interface IRepository<TEntity> where TEntity : Entity
{
    Task<IEnumerable<TEntity>> ObterTodosAsync();
    Task<TEntity?> ObterPorIdAsync(Guid id);
    Task AdicionarAsync(TEntity entidade);
    void Atualizar(TEntity entidade);
    void Remover(TEntity entidade);
}
