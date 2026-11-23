using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Services;

public interface IHistoricoPrecoService
{
    Task<IEnumerable<HistoricoPreco>> ObterTodosAsync();
    Task<HistoricoPreco?> ObterPorIdAsync(Guid id);
    Task<HistoricoPreco?> CriarAsync(Guid ofertaId, decimal preco);
    HistoricoPreco Registrar(OfertaProduto oferta, decimal preco, DateTime capturadoEm);
    Task<bool> AtualizarAsync(Guid id, decimal preco);
    Task<bool> RemoverAsync(Guid id);
}
