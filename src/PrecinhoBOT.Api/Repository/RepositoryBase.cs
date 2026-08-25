using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Repository;

public abstract class RepositoryBase<TEntity> : IRepository<TEntity> where TEntity : Entity
{
    protected readonly List<TEntity> Dados = new();

    public Task<IEnumerable<TEntity>> ObterTodosAsync()
        => Task.FromResult(Dados.AsEnumerable());

    public Task<TEntity?> ObterPorIdAsync(Guid id)
        => Task.FromResult(Dados.FirstOrDefault(e => e.Id == id));

    public Task AdicionarAsync(TEntity entidade)
    {
        Dados.Add(entidade);
        return Task.CompletedTask;
    }

    public void Atualizar(TEntity entidade)
    {
        var index = Dados.FindIndex(e => e.Id == entidade.Id);
        if (index >= 0)
            Dados[index] = entidade;
    }

    public void Remover(TEntity entidade)
        => Dados.RemoveAll(e => e.Id == entidade.Id);
}
