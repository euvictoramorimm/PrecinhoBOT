using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Services;

public interface IOfertaProdutoService
{
    Task<IEnumerable<OfertaProduto>> ObterTodasAsync();
    Task<OfertaProduto?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<OfertaProduto>> ObterPorProdutoAsync(Guid produtoId);
    Task<OfertaProduto?> CriarAsync(OfertaProduto oferta);
    Task<bool> AtualizarAsync(OfertaProduto oferta);
    Task<bool> AtualizarPrecoAsync(Guid id, decimal novoPreco);
    Task<bool> RemoverAsync(Guid id);
}
