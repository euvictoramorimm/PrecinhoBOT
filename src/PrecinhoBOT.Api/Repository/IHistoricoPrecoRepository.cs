using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Repository;

public interface IHistoricoPrecoRepository
{
    Task<IEnumerable<HistoricoPreco>> ObterTodosAsync();
    Task<HistoricoPreco?> ObterPorIdAsync(Guid id);
    void Adicionar(OfertaProduto oferta, HistoricoPreco registro);
    Task<bool> AtualizarAsync(HistoricoPreco registro, decimal preco);
    Task<bool> RemoverAsync(HistoricoPreco registro);
}
