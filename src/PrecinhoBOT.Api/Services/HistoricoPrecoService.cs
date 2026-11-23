using PrecinhoBOT.Api.Repository;
using PrecinhoBOT.Business.Models;

namespace PrecinhoBOT.Api.Services;

public class HistoricoPrecoService(
    IHistoricoPrecoRepository historicoRepository,
    IOfertaProdutoRepository ofertaRepository) : IHistoricoPrecoService
{
    public Task<IEnumerable<HistoricoPreco>> ObterTodosAsync()
        => historicoRepository.ObterTodosAsync();

    public Task<HistoricoPreco?> ObterPorIdAsync(Guid id)
        => historicoRepository.ObterPorIdAsync(id);

    public async Task<HistoricoPreco?> CriarAsync(Guid ofertaId, decimal preco)
    {
        if (preco < 0)
            return null;

        var oferta = await ofertaRepository.ObterPorIdAsync(ofertaId);
        return oferta is null ? null : Registrar(oferta, preco, DateTime.UtcNow);
    }

    public HistoricoPreco Registrar(OfertaProduto oferta, decimal preco, DateTime capturadoEm)
    {
        var registro = new HistoricoPreco
        {
            Id = Guid.NewGuid(),
            CriadoEm = DateTime.UtcNow,
            OfertaProdutoId = oferta.Id,
            Preco = preco,
            CapturadoEm = capturadoEm,
        };

        historicoRepository.Adicionar(oferta, registro);
        return registro;
    }

    public async Task<bool> AtualizarAsync(Guid id, decimal preco)
    {
        if (preco < 0)
            return false;

        var registro = await historicoRepository.ObterPorIdAsync(id);
        return registro is not null && await historicoRepository.AtualizarAsync(registro, preco);
    }

    public async Task<bool> RemoverAsync(Guid id)
    {
        var registro = await historicoRepository.ObterPorIdAsync(id);
        return registro is not null && await historicoRepository.RemoverAsync(registro);
    }
}
