using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Services;

public interface ICategoriaService
{
    Task<IEnumerable<Categoria>> ObterTodasAsync();
    Task<Categoria?> ObterPorIdAsync(Guid id);
    Task<Categoria> CriarAsync(Categoria categoria);
    Task<bool> AtualizarAsync(Categoria categoria);
    Task<bool> RemoverAsync(Guid id);
}
