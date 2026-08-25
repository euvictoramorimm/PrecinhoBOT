using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Services;

public interface ICanalNotificacaoService
{
    Task<IEnumerable<CanalNotificacao>> ObterTodosAsync();
    Task<CanalNotificacao?> ObterPorIdAsync(Guid id);
    Task<CanalNotificacao> CriarAsync(CanalNotificacao canal);
    Task<bool> AtualizarAsync(CanalNotificacao canal);
    Task<bool> RemoverAsync(Guid id);
}
