using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Services;

public interface ILojaService
{
    Task<IEnumerable<Loja>> ObterTodasAsync();
    Task<Loja?> ObterPorIdAsync(Guid id);
    Task<Loja> CriarAsync(Loja loja);
    Task<bool> AtualizarAsync(Loja loja);
    Task<bool> RemoverAsync(Guid id);
}
