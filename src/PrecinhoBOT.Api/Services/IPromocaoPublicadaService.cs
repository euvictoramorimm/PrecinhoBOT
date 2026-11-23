using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Services;

public interface IPromocaoPublicadaService
{
    Task<IEnumerable<PromocaoPublicada>> ObterTodasAsync();
    Task<PromocaoPublicada?> ObterPorIdAsync(Guid id);
    Task<PromocaoPublicada?> CriarAsync(PromocaoPublicada promocao);
    Task<bool> AtualizarAsync(PromocaoPublicada promocao);
    Task<bool> RemoverAsync(Guid id);
}
