using System.Collections.Concurrent;
using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Repository;

public abstract class RepositoryBase<TEntity> : IRepository<TEntity> where TEntity : Entity
{
    protected readonly ConcurrentDictionary<Guid, TEntity> Dados = new();

    public Task<IEnumerable<TEntity>> ObterTodosAsync()
        => Task.FromResult(Dados.Values.AsEnumerable());

    public Task<TEntity?> ObterPorIdAsync(Guid id)
        => Task.FromResult(Dados.TryGetValue(id, out var entidade) ? entidade : null);

    public Task AdicionarAsync(TEntity entidade)
    {
        Dados[entidade.Id] = entidade;
        return Task.CompletedTask;
    }

    public void Atualizar(TEntity entidade)
        => Dados[entidade.Id] = entidade;

    public void Remover(TEntity entidade)
        => Dados.TryRemove(entidade.Id, out _);
}
